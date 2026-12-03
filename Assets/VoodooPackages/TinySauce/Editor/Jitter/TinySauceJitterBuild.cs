using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;
using UnityEngine;

namespace Voodoo.Runtime.Jitter
{
    // Invoked only by Assets/VoodooPackages/TinySauce/Editor/Jitter/Tools/build_android.py in an isolated project.
    public static class TinySauceJitterBuild
    {
        public static void BuildAndroid() => Build(BuildTarget.Android);

        public static void BuildIos() => Build(BuildTarget.iOS);

        private static void Build(BuildTarget target)
        {
            bool ios = target == BuildTarget.iOS;
            string assembly = TinySauceJitterPostProcessor.TargetAssembly;
            string output = Environment.GetEnvironmentVariable("TINYSAUCE_JITTER_OUTPUT");
            bool appBundle = Environment.GetEnvironmentVariable("TINYSAUCE_JITTER_APP_BUNDLE") == "1";
            bool exportProject = ios || Environment.GetEnvironmentVariable("TINYSAUCE_JITTER_EXPORT_PROJECT") == "1";
            string compiledName = CompilationPipeline.GetAssemblyNameFromScriptPath(
                "Assets/VoodooPackages/TinySauce/TinySauce.cs");
            if (assembly == "TinySauce" || compiledName != assembly + ".dll" ||
                !File.Exists("jitter-build.json"))
                throw new BuildFailedException("Assembly jitter requires the isolated build runner.");
            ValidateOutputPath(output, appBundle, exportProject, target);
            string requestPath = Environment.GetEnvironmentVariable("TINYSAUCE_JITTER_BUILD_REQUEST");
            JitterBuildRequest request = string.IsNullOrEmpty(requestPath) ? null :
                JsonUtility.FromJson<JitterBuildRequest>(File.ReadAllText(requestPath));
            string[] scenes = request != null ? request.scenes : EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes == null || scenes.Length == 0) throw new BuildFailedException("No enabled build scenes.");
            var group = BuildPipeline.GetBuildTargetGroup(target);
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.FromBuildTargetGroup(group)) != ScriptingImplementation.IL2CPP)
                throw new BuildFailedException("Assembly jitter requires IL2CPP for " + target + ".");
            if (!ios)
            {
                ApplySigningSettings(exportProject);
                EditorUserBuildSettings.exportAsGoogleAndroidProject = exportProject;
                EditorUserBuildSettings.buildAppBundle = appBundle;
            }
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = target,
                targetGroup = group,
                subtarget = request?.subtarget ?? 0,
                extraScriptingDefines = request?.extraScriptingDefines,
                assetBundleManifestPath = request?.assetBundleManifestPath,
                options = request != null ? (BuildOptions)request.options : Environment.GetEnvironmentVariable("TINYSAUCE_JITTER_DEVELOPMENT") == "1"
                    ? BuildOptions.Development : BuildOptions.None
            };
            if (exportProject)
            {
                // The exported project must outlive the temporary Unity source tree.
                EditorUserBuildSettings.symlinkSources = false;
                options.options &= ~(BuildOptions.SymlinkSources | BuildOptions.AutoRunPlayer);
                if (ios)
                    options.options &= ~BuildOptions.AcceptExternalModificationsToPlayer;
            }
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Assembly-jittered " + target + " build failed: " + report.summary.result);
            TinySauceJitterPostProcessor.RequireSuccessfulRewrite();
            if (ios)
                TinySauceJitterPostProcessor.RequireSuccessfulIosAssetRewrite();
        }

        internal static void ValidateOutputPath(string output, bool appBundle, bool exportProject, BuildTarget target)
        {
            if (string.IsNullOrEmpty(output) || !Path.IsPathRooted(output))
                throw new BuildFailedException("Assembly jitter requires an absolute output path.");
            if (exportProject)
            {
                if (File.Exists(output) || (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any()))
                    throw new BuildFailedException("Choose a new or empty folder for the assembly-jittered " + target + " export.");
                return;
            }
            string extension = appBundle ? ".aab" : ".apk";
            if (!output.EndsWith(extension, StringComparison.OrdinalIgnoreCase) || File.Exists(output) || Directory.Exists(output))
                throw new BuildFailedException("Choose a new " + extension + " filename for the assembly-jittered build.");
        }

        private static void ApplySigningSettings(bool exportProject)
        {
            string keystore = TakeEnvironmentValue("TINYSAUCE_JITTER_KEYSTORE");
            string alias = TakeEnvironmentValue("TINYSAUCE_JITTER_KEY_ALIAS");
            string storePassword = TakeEnvironmentValue("TINYSAUCE_JITTER_KEYSTORE_PASSWORD");
            string aliasPassword = TakeEnvironmentValue("TINYSAUCE_JITTER_KEY_ALIAS_PASSWORD");
            if (exportProject)
            {
                // Release signing belongs in the downstream Gradle build.
                PlayerSettings.Android.useCustomKeystore = false;
                return;
            }
            if (!PlayerSettings.Android.useCustomKeystore) return;
            if (!string.IsNullOrEmpty(keystore)) PlayerSettings.Android.keystoreName = keystore;
            if (!string.IsNullOrEmpty(alias)) PlayerSettings.Android.keyaliasName = alias;
            if (!string.IsNullOrEmpty(storePassword)) PlayerSettings.Android.keystorePass = storePassword;
            if (!string.IsNullOrEmpty(aliasPassword)) PlayerSettings.Android.keyaliasPass = aliasPassword;
            if (string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) ||
                string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
                throw new BuildFailedException("Android signing passwords are missing. Build through the Unity Build window with passwords entered in Publishing Settings, " +
                    "or supply TINYSAUCE_JITTER_KEYSTORE_PASSWORD and TINYSAUCE_JITTER_KEY_ALIAS_PASSWORD to the runner.");
            if (!File.Exists(PlayerSettings.Android.keystoreName))
                throw new BuildFailedException("Android signing keystore was not found in the staged build. Supply an absolute TINYSAUCE_JITTER_KEYSTORE path.");
        }

        private static string TakeEnvironmentValue(string name)
        {
            string value = Environment.GetEnvironmentVariable(name);
            Environment.SetEnvironmentVariable(name, null);
            return value;
        }
    }
}
