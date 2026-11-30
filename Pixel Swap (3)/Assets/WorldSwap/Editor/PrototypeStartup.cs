using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace PixelSwap.Editor
{
    [InitializeOnLoad]
    internal static class PrototypeStartup
    {
        private const string Meadow = "Assets/Scenes/Meadow_2D.unity";
        private const string Rift = "Assets/Scenes/Prototype_3D.unity";

        static PrototypeStartup()
        {
            EditorSceneManager.activeSceneChangedInEditMode += ChangeStartScene;
            EditorApplication.delayCall += () => ChangeStartScene(default, SceneManager.GetActiveScene());
        }

        private static void ChangeStartScene(Scene oldScene, Scene active)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            SceneAsset startingScene = EditorSceneManager.playModeStartScene;
            if (active.path == Meadow || active.path == Rift)
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Meadow);
            else if (startingScene != null && AssetDatabase.GetAssetPath(startingScene) == Meadow)
                EditorSceneManager.playModeStartScene = null;
        }
    }
}
