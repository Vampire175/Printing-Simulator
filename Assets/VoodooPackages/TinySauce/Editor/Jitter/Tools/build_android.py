#!/usr/bin/env python3
"""Build Android or export iOS with a per-build SDK assembly name in an isolated project."""
import argparse
import base64
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
import uuid
import xml.etree.ElementTree as ET
import importlib.util

SDK_ASMDEF = Path('Assets/VoodooPackages/TinySauce/TinySauce.asmdef')
PRELOAD_SCENE = 'Assets/VoodooPackages/TinySauce/Preload/Scene/TSPreloadScene.unity'


def assembly_alias(seed):
    digest = hashlib.sha256(('assembly:TinySauce|' + seed).encode()).digest()
    return 'A' + base64.b32encode(digest).decode().lower()[:12]


def jitter_preload_scene(stage, alias):
    """Move only the staged scene, preserving its GUID and build-list position."""
    source = stage / PRELOAD_SCENE
    if not source.exists():
        return {}
    token = 'S' + hashlib.sha256(('preload:' + alias).encode()).hexdigest()[:16]
    destination = 'Assets/' + token + '.unity'
    target = stage / destination
    if target.exists() or Path(str(target) + '.meta').exists():
        raise ValueError('Generated preload scene path already exists')
    meta = Path(str(source) + '.meta')
    if not meta.is_file():
        raise ValueError('Preload scene GUID metadata is missing')
    source.rename(target)
    meta.rename(Path(str(target) + '.meta'))
    for root in (stage / 'Assets', stage / 'Packages', stage / 'ProjectSettings'):
        for path in root.rglob('*'):
            if not path.is_file() or path.suffix not in ('.cs', '.asset', '.prefab', '.unity', '.json'):
                continue
            raw = path.read_bytes()
            if b'TSPreloadScene' not in raw:
                continue
            try:
                text = raw.decode('utf-8')
            except UnicodeDecodeError:
                raise ValueError('Binary preload reference requires text serialization: ' + str(path))
            updated = text.replace(PRELOAD_SCENE, destination)
            updated = updated.replace(PRELOAD_SCENE[:-6], destination[:-6])
            # Exact short-name string literals used by SceneManager callers.
            updated = updated.replace('"TSPreloadScene"', '"' + token + '"')
            if updated != text:
                path.write_bytes(updated.encode('utf-8'))
    return {PRELOAD_SCENE: destination}


def stage_project(source, stage, alias):
    """Only mutate the newly created staging copy; asset GUIDs stay unchanged."""
    if not re.fullmatch(r'A[a-z2-7]{12}', alias):
        raise ValueError('Invalid generated assembly name')
    source, stage = Path(source).resolve(), Path(stage).resolve()
    if source == stage or source in stage.parents or stage in source.parents:
        raise ValueError('Staging must be outside the source project')
    if not (source / SDK_ASMDEF).is_file():
        raise ValueError('TinySauce.asmdef was not found in the source project')
    if json.loads((source / SDK_ASMDEF).read_text())['name'] != 'TinySauce':
        raise ValueError('Expected the source runtime assembly to be named TinySauce')
    stage.mkdir(exist_ok=False)
    for folder in ('Assets', 'Packages', 'ProjectSettings'):
        shutil.copytree(source / folder, stage / folder)
    cache = source / 'Library/PackageCache'
    if cache.is_dir():
        shutil.copytree(cache, stage / 'Library/PackageCache')
    # Resolve local package paths against the original project's Packages folder.
    manifest_path = stage / 'Packages/manifest.json'
    manifest = json.loads(manifest_path.read_text())
    for package, version in manifest.get('dependencies', {}).items():
        if version.startswith('file:'):
            original = Path(version[5:])
            if not original.is_absolute():
                original = source / 'Packages' / original
            if not original.is_dir():
                raise ValueError('Local package must be a directory: ' + package)
            destination = stage / 'Packages' / package
            if not destination.exists():
                shutil.copytree(original.resolve(), destination)
            manifest['dependencies'][package] = 'file:' + package
    manifest_path.write_text(json.dumps(manifest, indent=2) + '\n')
    # Packages in Library are normally immutable and can be replaced by UPM.
    # Embed SDK consumers in the staged project so their rewritten references persist.
    staged_cache = stage / 'Library/PackageCache'
    embedded_consumers = set()
    for package in sorted(staged_cache.iterdir()) if staged_cache.is_dir() else ():
        descriptor = package / 'package.json'
        if not descriptor.is_file():
            continue
        candidates = (path for path in package.rglob('*') if path.is_file() and
                      (path.suffix.lower() in ('.asmdef', '.asmref', '.asset', '.prefab', '.unity', '.dll')
                       or path.name == 'link.xml'))
        if not any(b'TinySauce' in path.read_bytes() for path in candidates):
            continue
        name = json.loads(descriptor.read_text())['name']
        if not re.fullmatch(r'[a-z0-9][a-z0-9._-]*', name):
            raise ValueError('Invalid cached package name: ' + name)
        destination = stage / 'Packages' / name
        if name in embedded_consumers:
            raise ValueError('Multiple cached versions of SDK consumer; embed the active package first: ' + name)
        if destination.exists():
            # An embedded/local package takes precedence over registry cache entries.
            continue
        shutil.copytree(package, destination)
        embedded_consumers.add(name)
    runtime = stage / SDK_ASMDEF
    data = json.loads(runtime.read_text())
    data['name'] = alias
    runtime.write_text(json.dumps(data, indent=2) + '\n')
    for root in (stage / 'Assets', stage / 'Packages'):
        for path in root.rglob('*'):
            if not path.is_file():
                continue
            if path.suffix in ('.asmdef', '.asmref'):
                data = json.loads(path.read_text())
                if 'references' in data:
                    data['references'] = [alias if value == 'TinySauce' else value for value in data['references']]
                if data.get('reference') == 'TinySauce':
                    data['reference'] = alias
                path.write_text(json.dumps(data, indent=2) + '\n')
            elif path.name == 'link.xml':
                tree = ET.parse(path)
                changed = False
                for assembly in tree.iter('assembly'):
                    if assembly.get('fullname') in ('TinySauce', 'TinySauce.dll'):
                        old = assembly.get('fullname')
                        assembly.set('fullname', alias + ('.dll' if old.endswith('.dll') else ''))
                        changed = True
                if changed:
                    tree.write(path, encoding='utf-8', xml_declaration=True)
            elif path.suffix in ('.asset', '.prefab', '.unity'):
                raw = path.read_bytes()
                if not raw.startswith((b'%YAML', b'\xef\xbb\xbf%YAML')):
                    if b'TinySauce.dll' in raw or b'\x09\x00\x00\x00TinySauce' in raw:
                        raise ValueError('Binary asset has an SDK assembly reference; use Force Text serialization: ' + str(path.relative_to(stage)))
                    continue
                text = raw.decode('utf-8-sig')
                text = re.sub(r'(?m)(m_EditorClassIdentifier:\s*)TinySauce(?=::)', lambda m: m[1] + alias, text)
                text = re.sub(r'(\btype:\s*\{[^}\n]*\basm:\s*)TinySauce(?=\s*[,}])', lambda m: m[1] + alias, text)
                text = re.sub(r'''(?m)^(\s*(?:m_TargetAssemblyTypeName|m_ObjectArgumentAssemblyTypeName):[^\r\n]*?,\s*)TinySauce(?=[,\s"']|$)''',
                              lambda m: m[1] + alias, text)
                text = re.sub(r'''(?m)^(\s*m_AssemblyName:\s*["']?)TinySauce(?=(?:\.dll)?["']?\s*$)''',
                              lambda m: m[1] + alias, text)
                path.write_text(text, encoding='utf-8')
            elif path.suffix == '.dll':
                raw = path.read_bytes()
                if b'TinySauce\0' in raw or b'TinySauce.dll' in raw:
                    raise ValueError('Precompiled DLL may reference TinySauce; rebuild that consumer from source for the staged assembly: ' + str(path.relative_to(stage)))
    helper_spec = importlib.util.spec_from_file_location('stage_identifiers', Path(__file__).with_name('stage_identifiers.py'))
    helper = importlib.util.module_from_spec(helper_spec)
    helper_spec.loader.exec_module(helper)
    helper.prepare(stage, alias)
    scene_paths = jitter_preload_scene(stage, alias)
    (stage / 'jitter-build.json').write_text(json.dumps({'assembly': alias, 'scenePaths': scene_paths}, indent=2) + '\n')
    return scene_paths


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--project', type=Path, default=Path(__file__).resolve().parents[6])
    parser.add_argument('--target', choices=('android', 'ios'), default='android')
    parser.add_argument('--output', type=Path, required=True, help='New package path or a new or empty export folder')
    parser.add_argument('--app-bundle', action='store_true', help='Build or export for App Bundle (implied by .aab output)')
    parser.add_argument('--export-project', action='store_true', help='Export a stand-alone Gradle project')
    parser.add_argument('--seed', default=os.environ.get('TINYSAUCE_JITTER_SEED'))
    parser.add_argument('--stage-only', action='store_true', help='Prepare the isolated project without launching Unity')
    parser.add_argument('--development', action='store_true')
    parser.add_argument('--build-request', type=Path, help='Build window scenes and options JSON')
    args = parser.parse_args()
    output = args.output.resolve()
    ios = args.target == 'ios'
    if ios and args.app_bundle:
        parser.error('--app-bundle is only supported on Android')
    export_project = ios or args.export_project
    app_bundle = args.app_bundle or (not export_project and output.suffix.lower() == '.aab')
    if export_project:
        if output.exists() and (not output.is_dir() or any(output.iterdir())):
            parser.error('--output must be a new or empty export folder')
    else:
        extension = '.aab' if app_bundle else '.apk'
        if output.suffix.lower() != extension or output.exists():
            parser.error('--output must be a new ' + extension + ' path')
    source = args.project.resolve()
    seed = args.seed or uuid.uuid4().hex
    alias = assembly_alias(seed)
    work = Path(tempfile.mkdtemp(prefix='tinysauce-assembly-jitter-'))
    stage = work / 'Project'
    scene_paths = stage_project(source, stage, alias)
    request_path = None
    allow_incomplete_settings = False
    if args.build_request:
        request = json.loads(args.build_request.read_text())
        scenes = request.get('scenes')
        if not isinstance(scenes, list) or not scenes:
            raise ValueError('Build request must contain selected scenes')
        scenes = [scene_paths.get(scene, scene) for scene in scenes]
        request['scenes'] = scenes
        for scene in scenes:
            relative = Path(scene)
            if relative.is_absolute() or '..' in relative.parts or not (stage / relative).is_file():
                raise ValueError('Build scene is missing from the staging copy: ' + str(scene))
        allow_incomplete_settings = request.get('allowIncompleteSettings') is True
        request_path = work / 'build-request.json'
        request_path.write_text(json.dumps(request))
    print('Prepared isolated project:', stage, flush=True)
    print('Player assembly:', alias + '.dll', flush=True)
    print('Build log:', work / 'build.log', flush=True)
    if args.stage_only:
        return 0
    cli = shutil.which('unity')
    if not cli:
        installed = Path.home() / '.unity/bin' / ('unity.exe' if os.name == 'nt' else 'unity')
        if installed.is_file():
            cli = str(installed)
    if not cli:
        raise RuntimeError('Unity CLI is required to launch the isolated build')
    # Use a pinned parser in a private environment; never alter the user's Python.
    asset_python = work / 'asset-tools' / ('Scripts/python.exe' if os.name == 'nt' else 'bin/python')
    subprocess.run([sys.executable, '-m', 'venv', str(work / 'asset-tools')], check=True)
    subprocess.run([str(asset_python), '-m', 'pip', 'install', '--disable-pip-version-check',
                    'UnityPy==1.25.4'], check=True)
    version = re.search(r'^m_EditorVersion: (.+)$', (source / 'ProjectSettings/ProjectVersion.txt').read_text(), re.M)[1]
    env = os.environ.copy()
    env.update(TINYSAUCE_JITTER_SEED=seed, TINYSAUCE_JITTER_ASSEMBLY=alias,
               TINYSAUCE_JITTER_OUTPUT=str(output), TINYSAUCE_JITTER_DEVELOPMENT='1' if args.development else '0',
               TINYSAUCE_JITTER_APP_BUNDLE='1' if app_bundle else '0',
               TINYSAUCE_JITTER_EXPORT_PROJECT='1' if export_project else '0')
    env['TINYSAUCE_JITTER_PYTHON'] = str(asset_python)
    env['TINYSAUCE_JITTER_ASSET_MAP'] = str(work / 'serialized-types.json')
    env.pop('TINYSAUCE_JITTER_BUILD_REQUEST', None)
    env.pop('TINYSAUCE_JITTER_ALLOW_INCOMPLETE_SETTINGS', None)
    if allow_incomplete_settings:
        env['TINYSAUCE_JITTER_ALLOW_INCOMPLETE_SETTINGS'] = '1'
    if request_path:
        env['TINYSAUCE_JITTER_BUILD_REQUEST'] = str(request_path)
    # An explicitly requested jitter build must not inherit a diagnostic disable switch.
    env.pop('TINYSAUCE_JITTER_DISABLE', None)
    signing_variables = ('TINYSAUCE_JITTER_KEYSTORE', 'TINYSAUCE_JITTER_KEY_ALIAS',
                         'TINYSAUCE_JITTER_KEYSTORE_PASSWORD', 'TINYSAUCE_JITTER_KEY_ALIAS_PASSWORD')
    if export_project:
        for key in signing_variables:
            env.pop(key, None)
    output.parent.mkdir(parents=True, exist_ok=True)
    target = 'iOS' if ios else 'Android'
    method = 'BuildIos' if ios else 'BuildAndroid'
    result = subprocess.run([cli, 'run', str(stage), '--editor-version', version,
                             '--timeout', '1800', '--log-file', str(work / 'build.log'), '--no-tail',
                             '--', '-buildTarget', target, '-executeMethod',
                             'Voodoo.Runtime.Jitter.TinySauceJitterBuild.' + method], env=env)
    if result.returncode:
        return result.returncode
    if ios:
        if not (output / 'Unity-iPhone.xcodeproj' / 'project.pbxproj').is_file():
            raise RuntimeError('Unity did not produce an Xcode project: ' + str(output))
        return 0
    if not (output.is_dir() if export_project else output.is_file()):
        raise RuntimeError('Unity returned success without producing the requested output: ' + str(output))
    # The audit needs no signing credentials. Do not propagate them further.
    for key in signing_variables:
        env.pop(key, None)
    audit = Path(__file__).resolve().with_name('audit_apk.py')
    return subprocess.run([str(asset_python), str(audit), str(output), '--require-assembly-jitter', '--require-asset-jitter', '--require-identifier-jitter',
                           '--expected-assembly', alias], env=env).returncode


if __name__ == '__main__':
    raise SystemExit(main())
