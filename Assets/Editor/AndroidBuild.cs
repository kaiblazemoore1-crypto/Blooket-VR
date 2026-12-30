using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace QuizRealmsVR.Editor
{
    public static class AndroidBuild
    {
        private const string ScenePath = "Assets/Scenes/QuizRealmsMain.unity";

        public static void Build()
        {
            EnsureBootstrapScene();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            PlayerSettings.productName = "Quiz Realms VR";
            PlayerSettings.companyName = "Quiz Realms Studio";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kaiblazemoore.quizrealmsvr");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            Directory.CreateDirectory("Builds/Android");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Android/QuizRealmsVR.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Android APK build failed: " + report.summary.result);
            Debug.Log("Quiz Realms VR APK created at Builds/Android/QuizRealmsVR.apk");
        }

        private static void EnsureBootstrapScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            if (File.Exists(ScenePath))
            {
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var bootstrap = new GameObject("Quiz Realms Bootstrap");
            bootstrap.AddComponent<QuizRealmsVR.GameBootstrap>();

            GameObject cameraObject = GameObject.FindGameObjectWithTag("MainCamera");
            if (cameraObject != null && cameraObject.GetComponent<QuizRealmsVR.VrHeadsetCamera>() == null)
                cameraObject.AddComponent<QuizRealmsVR.VrHeadsetCamera>();

            var hands = new GameObject("Visible VR Hands");
            hands.AddComponent<QuizRealmsVR.VisibleTrackedHands>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }
    }
}
