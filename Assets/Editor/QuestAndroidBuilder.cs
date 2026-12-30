#if UNITY_EDITOR
using System;
using System.IO;
using BlooketVRUnofficial;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlooketVRUnofficial.Editor
{
    /// <summary>
    /// Headless CI entry point. Generates the prototype scene, configures the
    /// Android player, builds an ARM64 IL2CPP APK, and returns a failing process
    /// exit code when Unity reports a failed build.
    ///
    /// XR provider / tracked-camera setup is still a separate project task:
    /// this automated output is an Android prototype APK until that work is done.
    /// </summary>
    public static class QuestAndroidBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string OutputPath = "Builds/Blooket-VR-Unofficial-Quest3.apk";

        public static void Build()
        {
            try
            {
                Directory.CreateDirectory("Assets/Scenes");
                Directory.CreateDirectory("Builds");

                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var runtime = new GameObject("Blooket VR Unofficial Runtime");
                runtime.AddComponent<QuizQuestRuntime>();

                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                    throw new InvalidOperationException("Could not save generated startup scene.");

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                    throw new InvalidOperationException("Could not switch Unity to the Android build target.");

                PlayerSettings.productName = "Blooket VR Unofficial";
                PlayerSettings.companyName = "Independent Fan Project";
                PlayerSettings.bundleVersion = "0.1.0";
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.bvru.quizquest");
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
                EditorUserBuildSettings.buildAppBundle = false;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

                EditorBuildSettings.scenes = new[]
                {
                    new EditorBuildSettingsScene(ScenePath, true)
                };

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = OutputPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                Debug.Log("Blooket VR Unofficial: starting Android ARM64 IL2CPP prototype build.");
                Debug.LogWarning("This APK is not yet a verified VR release. A configured Quest OpenXR loader and tracked XR camera rig still need to be added and tested.");

                BuildReport report = BuildPipeline.BuildPlayer(options);
                Debug.Log("Blooket VR Unofficial build result: " + report.summary.result
                    + " | output: " + OutputPath
                    + " | size: " + report.summary.totalSize
                    + " | errors: " + report.summary.totalErrors);

                if (report.summary.result != BuildResult.Succeeded || report.summary.totalErrors > 0)
                {
                    EditorApplication.Exit(1);
                    return;
                }

                if (!File.Exists(OutputPath))
                {
                    Debug.LogError("Unity reported success but the expected APK was not found: " + OutputPath);
                    EditorApplication.Exit(1);
                    return;
                }

                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }
    }
}
#endif
