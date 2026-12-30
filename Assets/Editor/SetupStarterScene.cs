#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using BlooketVRUnofficial;

namespace BlooketVRUnofficial.Editor
{
    public static class SetupStarterScene
    {
        [MenuItem("Blooket VR Unofficial/Create Starter Scene")]
        public static void CreateStarterScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var runtime = new GameObject("Blooket VR Unofficial Runtime");
            runtime.AddComponent<QuizQuestRuntime>();

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            const string scenePath = "Assets/Scenes/Main.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog(
                "Blooket VR Unofficial",
                "Starter scene created at Assets/Scenes/Main.unity and added to Build Settings.\n\nPress Play to test the quiz prototype.",
                "OK");
        }
    }
}
#endif
