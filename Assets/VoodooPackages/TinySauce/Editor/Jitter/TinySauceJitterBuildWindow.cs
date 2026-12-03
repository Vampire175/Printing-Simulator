using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Voodoo.Runtime.Jitter
{
    [Serializable]
    internal sealed class JitterBuildRequest
    {
        public string[] scenes;
        public int options;
        public string[] extraScriptingDefines;
        public string assetBundleManifestPath;
        public int subtarget;
        public bool allowIncompleteSettings;
    }

    // Stage before compilation: changing a DLL identity in the postprocessor is too late
    // for Unity's build graph and serialized MonoScript assembly references.
    [InitializeOnLoad]
    internal static class TinySauceJitterBuildWindow
    {
        private static Process running;
        private static readonly ConcurrentQueue<string> messages = new ConcurrentQueue<string>();
        private static string requestPath;

        static TinySauceJitterBuildWindow()
        {
            if (!Application.isBatchMode && TinySauceJitterPostProcessor.TargetAssembly == "TinySauce")
                BuildPlayerWindow.RegisterBuildPlayerHandler(Build);
        }

        private static void Build(BuildPlayerOptions options)
        {
            bool ios = options.target == BuildTarget.iOS;
            if ((!ios && options.target != BuildTarget.Android) || TinySauceJitterPostProcessor.IsDisabled())
            {
                BuildPlayerWindow.DefaultBuildMethods.BuildPlayer(options);
                return;
            }
            if (running != null) throw new BuildFailedException("An assembly-jittered build is already running.");
            bool appBundle = !ios && EditorUserBuildSettings.buildAppBundle;
            bool exportProject = ios || EditorUserBuildSettings.exportAsGoogleAndroidProject;
            var group = BuildPipeline.GetBuildTargetGroup(options.target);
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.FromBuildTargetGroup(group)) != ScriptingImplementation.IL2CPP)
                throw new BuildFailedException("Assembly jitter requires IL2CPP for " + options.target + ".");
            string output = Path.GetFullPath(options.locationPathName);
            TinySauceJitterBuild.ValidateOutputPath(output, appBundle, exportProject, options.target);
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            // A staging copy cannot include unsaved scene changes.
            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
                if (UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)
                    throw new BuildFailedException("Save modified scenes before starting an assembly-jittered build.");
            // This checker lives in Assembly-CSharp-Editor, which an asmdef cannot reference.
            var checker = System.Linq.Enumerable.FirstOrDefault(
                System.Linq.Enumerable.Select(AppDomain.CurrentDomain.GetAssemblies(),
                    assembly => assembly.GetType("TinySauceSettingsWarning")), type => type != null);
            var confirm = checker?.GetMethod("ConfirmBuildSettings", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (confirm == null)
                throw new BuildFailedException("Update TinySauceSettingsWarning.cs along with the Jitter folder before building.");
            bool allowIncompleteSettings;
            try { allowIncompleteSettings = (bool)confirm.Invoke(null, null); }
            catch (System.Reflection.TargetInvocationException error)
            { throw new BuildFailedException(error.InnerException?.Message ?? error.Message); }
            AssetDatabase.SaveAssets();
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string script = Path.Combine(project, "Assets/VoodooPackages/TinySauce/Editor/Jitter/Tools/build_android.py");
            requestPath = Path.Combine(Path.GetTempPath(), "jitter-request-" + Guid.NewGuid().ToString("N") + ".json");
            string python = Environment.GetEnvironmentVariable("TINYSAUCE_JITTER_PYTHON");
            if (string.IsNullOrEmpty(python)) python = Application.platform == RuntimePlatform.WindowsEditor ? "python" : "/usr/bin/python3";
            var start = new ProcessStartInfo
            {
                FileName = python,
                Arguments = Quote(script) + " --project " + Quote(project) + " --output " + Quote(output) +
                    " --build-request " + Quote(requestPath) + (ios ? " --target ios" : "") +
                    (appBundle ? " --app-bundle" : "") + (!ios && exportProject ? " --export-project" : ""),
                WorkingDirectory = project,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            if (!exportProject && PlayerSettings.Android.useCustomKeystore)
            {
                if (string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) ||
                    string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
                    throw new BuildFailedException("Enter the Android keystore and key alias passwords in Player Settings > Publishing Settings before building.");
                string keystore = Path.GetFullPath(PlayerSettings.Android.keystoreName);
                if (!File.Exists(keystore))
                    throw new BuildFailedException("The configured Android keystore file was not found. Check Publishing Settings.");
                start.EnvironmentVariables["TINYSAUCE_JITTER_KEYSTORE"] = keystore;
                start.EnvironmentVariables["TINYSAUCE_JITTER_KEY_ALIAS"] = PlayerSettings.Android.keyaliasName;
                start.EnvironmentVariables["TINYSAUCE_JITTER_KEYSTORE_PASSWORD"] = PlayerSettings.Android.keystorePass;
                start.EnvironmentVariables["TINYSAUCE_JITTER_KEY_ALIAS_PASSWORD"] = PlayerSettings.Android.keyaliasPass;
            }
            File.WriteAllText(requestPath, JsonUtility.ToJson(new JitterBuildRequest
            {
                scenes = options.scenes,
                options = (int)options.options,
                extraScriptingDefines = options.extraScriptingDefines,
                assetBundleManifestPath = options.assetBundleManifestPath,
                subtarget = options.subtarget,
                allowIncompleteSettings = allowIncompleteSettings
            }));
            EditorApplication.LockReloadAssemblies();
            try
            {
                running = new Process { StartInfo = start };
                running.OutputDataReceived += (_, e) => { if (e.Data != null) messages.Enqueue(e.Data); };
                running.ErrorDataReceived += (_, e) => { if (e.Data != null) messages.Enqueue(e.Data); };
                running.Start();
                running.BeginOutputReadLine();
                running.BeginErrorReadLine();
                EditorApplication.update += Poll;
                EditorApplication.wantsToQuit += CanQuit;
                Debug.Log("[RuntimeJitter] Building in an isolated project. Progress and audit results appear in the Console. Output: " + output);
            }
            catch
            {
                Cleanup();
                throw;
            }
        }

        private static bool CanQuit()
        {
            Debug.LogWarning("[RuntimeJitter] Wait for the isolated build to finish before closing this Editor.");
            return false;
        }

        private static void Poll()
        {
            while (messages.TryDequeue(out string message)) Debug.Log("[RuntimeJitter] " + message);
            if (running == null || !running.HasExited) return;
            running.WaitForExit(); // Drain asynchronous stdout/stderr callbacks after process exit.
            while (messages.TryDequeue(out string message)) Debug.Log("[RuntimeJitter] " + message);
            int code = running.ExitCode;
            Cleanup();
            if (code == 0) Debug.Log("[RuntimeJitter] Build and serialized asset jitter completed.");
            else Debug.LogError("[RuntimeJitter] Build or jitter validation failed (exit " + code + "). See the build log printed above; do not distribute this output.");
        }

        private static void Cleanup()
        {
            EditorApplication.update -= Poll;
            EditorApplication.wantsToQuit -= CanQuit;
            running?.Dispose();
            running = null;
            EditorApplication.UnlockReloadAssemblies();
            if (requestPath != null && File.Exists(requestPath)) File.Delete(requestPath);
            requestPath = null;
        }

        internal static string Quote(string value)
        {
            var result = new System.Text.StringBuilder("\"");
            int slashes = 0;
            foreach (char c in value)
            {
                if (c == '\\') { slashes++; continue; }
                result.Append('\\', c == '"' ? slashes * 2 + 1 : slashes);
                result.Append(c);
                slashes = 0;
            }
            result.Append('\\', slashes * 2);
            return result.Append('"').ToString();
        }
    }
}
