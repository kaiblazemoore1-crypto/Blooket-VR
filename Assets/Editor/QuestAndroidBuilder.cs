#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using BlooketVRUnofficial;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

namespace BlooketVRUnofficial.Editor
{
    /// <summary>
    /// CI entry point for a Meta Quest 3 Android ARM64 APK.
    /// Generates the startup scene, assigns OpenXR, enables Quest/hand/controller
    /// features, sets Android player settings, and builds the APK.
    /// </summary>
    public static class QuestAndroidBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string OutputPath = "Builds/Blooket-VR-Unofficial-Quest3.apk";
        private const string XrSettingsFolder = "Assets/XR";
        private const string XrSettingsPath = XrSettingsFolder + "/XRGeneralSettingsPerBuildTarget.asset";
        private const string OpenXrLoaderType = "UnityEngine.XR.OpenXR.OpenXRLoader";

        public static void Build()
        {
            try
            {
                Directory.CreateDirectory("Assets/Scenes");
                Directory.CreateDirectory("Builds");

                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                    throw new InvalidOperationException("Unity could not switch to the Android build target.");

                ConfigureAndroidPlayer();
                ConfigureOpenXRForQuest();
                CreateStartupScene();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = OutputPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.Development
                };

                Debug.Log("Blooket VR Unofficial: building Quest 3 Android ARM64 APK.");
                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;

                Debug.Log("Quest APK build: " + summary.result
                    + " | output: " + OutputPath
                    + " | bytes: " + summary.totalSize
                    + " | errors: " + summary.totalErrors
                    + " | warnings: " + summary.totalWarnings);

                if (summary.result != BuildResult.Succeeded || summary.totalErrors > 0)
                    throw new InvalidOperationException("Unity Android build did not succeed. See the Editor log above.");

                if (!File.Exists(OutputPath) || new FileInfo(OutputPath).Length == 0)
                    throw new FileNotFoundException("Unity reported success but did not create a non-empty APK.", OutputPath);

                Debug.Log("Blooket VR Unofficial APK created: " + Path.GetFullPath(OutputPath));
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private static void ConfigureAndroidPlayer()
        {
            PlayerSettings.productName = "Blooket VR Unofficial";
            PlayerSettings.companyName = "Independent Fan Project";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.bvru.quizquest");

            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Landscape;
            PlayerSettings.runInBackground = true;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            EditorUserBuildSettings.development = true;

            // Use Unity's debug signing for this development prototype. A
            // production release should later use a private keystore via secrets.
            PlayerSettings.Android.useCustomKeystore = false;

            Debug.Log("Android Player Settings configured: ARM64, IL2CPP, Vulkan, APK.");
        }

        private static void ConfigureOpenXRForQuest()
        {
            const BuildTargetGroup target = BuildTargetGroup.Android;
            XRGeneralSettingsPerBuildTarget perTarget = GetOrCreateXrSettings();

            if (!perTarget.HasSettingsForBuildTarget(target))
                perTarget.CreateDefaultSettingsForBuildTarget(target);

            if (!perTarget.HasManagerSettingsForBuildTarget(target))
                perTarget.CreateDefaultManagerSettingsForBuildTarget(target);

            XRGeneralSettings generalSettings = perTarget.SettingsForBuildTarget(target);
            if (generalSettings == null || generalSettings.Manager == null)
                throw new InvalidOperationException("XR Management did not create Android XR manager settings.");

            bool hasOpenXrLoader = generalSettings.Manager.activeLoaders.Any(
                loader => loader != null && loader.GetType().FullName == OpenXrLoaderType);

            if (!hasOpenXrLoader &&
                !XRPackageMetadataStore.AssignLoader(generalSettings.Manager, OpenXrLoaderType, target))
            {
                throw new InvalidOperationException("Could not assign Unity OpenXR Loader to the Android XR manager.");
            }

            generalSettings.InitManagerOnStart = true;
            EditorUtility.SetDirty(generalSettings);
            EditorUtility.SetDirty(perTarget);

            OpenXRSettings openXrSettings = OpenXRSettings.GetSettingsForBuildTargetGroup(target);
            if (openXrSettings == null)
                throw new InvalidOperationException(
                    "OpenXR Android settings were not created. Install/resolve com.unity.xr.openxr and reimport the project.");

            OpenXRFeature[] features = openXrSettings.GetFeatures();
            bool metaQuestEnabled = false;
            bool handTrackingEnabled = false;
            bool touchProfileEnabled = false;

            foreach (OpenXRFeature feature in features)
            {
                if (feature == null) continue;

                string identity = (feature.GetType().FullName + " " + feature.name).ToLowerInvariant();

                if (identity.Contains("metaquest"))
                {
                    feature.enabled = true;
                    metaQuestEnabled = true;
                    Debug.Log("Enabled OpenXR feature: Meta Quest Support (" + feature.GetType().Name + ").");
                }

                // XR Hands supplies the OpenXR hand provider; this feature turns
                // on XR_EXT_hand_tracking for the Android runtime.
                if (identity.Contains("handtracking") && !identity.Contains("aim"))
                {
                    feature.enabled = true;
                    handTrackingEnabled = true;
                    Debug.Log("Enabled OpenXR feature: Hand Tracking Subsystem (" + feature.GetType().Name + ").");
                }

                if (identity.Contains("oculustouchcontrollerprofile"))
                {
                    feature.enabled = true;
                    touchProfileEnabled = true;
                    Debug.Log("Enabled OpenXR feature: Oculus Touch Controller Profile.");
                }
            }

            if (!metaQuestEnabled || !handTrackingEnabled || !touchProfileEnabled)
            {
                throw new InvalidOperationException(
                    "Required OpenXR features were not found. Expected Meta Quest Support, Hand Tracking Subsystem, and Oculus Touch Controller Profile. "
                    + "Found features: " + string.Join(", ", features.Where(x => x != null).Select(x => x.GetType().Name)));
            }

            EditorUtility.SetDirty(openXrSettings);
            AssetDatabase.SaveAssets();

            Debug.Log("Quest OpenXR configuration complete. Loader, Quest support, articulated hand tracking, and Touch controller profile are enabled.");
        }

        private static XRGeneralSettingsPerBuildTarget GetOrCreateXrSettings()
        {
            if (EditorBuildSettings.TryGetConfigObject(
                    XRGeneralSettings.k_SettingsKey,
                    out XRGeneralSettingsPerBuildTarget existing) &&
                existing != null)
            {
                return existing;
            }

            if (!AssetDatabase.IsValidFolder(XrSettingsFolder))
                AssetDatabase.CreateFolder("Assets", "XR");

            XRGeneralSettingsPerBuildTarget created =
                ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();

            AssetDatabase.CreateAsset(created, XrSettingsPath);
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, created, true);
            AssetDatabase.SaveAssets();
            return created;
        }

        private static void CreateStartupScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var runtime = new GameObject("Blooket VR Unofficial Runtime");
            runtime.AddComponent<QuizQuestRuntime>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Could not save generated startup scene.");

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            Debug.Log("Generated startup scene: " + ScenePath);
        }
    }
}
#endif
