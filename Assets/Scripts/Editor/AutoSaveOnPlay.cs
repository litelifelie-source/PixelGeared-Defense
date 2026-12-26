#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixelRandomDefense.Editor
{
    [InitializeOnLoad]
    public static class AutoSaveOnPlay
    {
        private const string PrefKey = "PixelRandomDefense.AutoSaveOnPlay";
        private const string MenuPath = "Tools/Auto-Save On Play";

        static AutoSaveOnPlay()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.delayCall += () => Menu.SetChecked(MenuPath, IsEnabled);
        }

        private static bool IsEnabled
        {
            get => EditorPrefs.GetBool(PrefKey, true);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            IsEnabled = !IsEnabled;
            Menu.SetChecked(MenuPath, IsEnabled);
            Debug.Log($"[AutoSave] Play 버튼 오토저장: {(IsEnabled ? "ON" : "OFF")}");
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode || !IsEnabled)
                return;

            bool savedAnyScene = false;
            int sceneCount = SceneManager.sceneCount;
            for (int i = 0; i < sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.isDirty && !string.IsNullOrEmpty(scene.path))
                {
                    EditorSceneManager.SaveScene(scene);
                    savedAnyScene = true;
                }
            }

            AssetDatabase.SaveAssets();

            if (savedAnyScene)
                Debug.Log("[AutoSave] 플레이 진입 전 변경된 씬과 에셋을 자동 저장했습니다.");
        }
    }
}
#endif
