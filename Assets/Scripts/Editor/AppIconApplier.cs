#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace PixelRandomDefense.Editor
{
    [InitializeOnLoad]
    public static class AppIconApplier
    {
        private const string IconPath = "Assets/Art/AppIcon.png";
        private const string MenuPath = "Tools/PixelGeared Defense/Apply App Icon";

        static AppIconApplier()
        {
            EditorApplication.delayCall += AutoApplyIfUnset;
        }

        private static void AutoApplyIfUnset()
        {
            var current = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
            if (current != null && current.Length > 0 && current[0] != null)
                return;
            ApplyIcon(false);
        }

        [MenuItem(MenuPath)]
        private static void ApplyIconMenu() => ApplyIcon(true);

        private static void ApplyIcon(bool logIfMissing)
        {
            var importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
            if (importer == null)
            {
                if (logIfMissing)
                    Debug.LogWarning($"[AppIcon] 아이콘 파일을 찾을 수 없습니다: {IconPath}");
                return;
            }

            bool dirty = false;
            if (importer.textureType != TextureImporterType.Default) { importer.textureType = TextureImporterType.Default; dirty = true; }
            if (importer.npotScale != TextureImporterNPOTScale.None) { importer.npotScale = TextureImporterNPOTScale.None; dirty = true; }
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; dirty = true; }
            if (importer.maxTextureSize != 512) { importer.maxTextureSize = 512; dirty = true; }
            if (importer.filterMode != FilterMode.Bilinear) { importer.filterMode = FilterMode.Bilinear; dirty = true; }
            if (importer.textureCompression != TextureImporterCompression.Uncompressed) { importer.textureCompression = TextureImporterCompression.Uncompressed; dirty = true; }
            if (dirty) importer.SaveAndReimport();

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (tex == null) return;

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { tex }, IconKind.Any);
            AssetDatabase.SaveAssets();
            Debug.Log("[AppIcon] Assets/Art/AppIcon.png 를 기본 앱 아이콘으로 적용했습니다.");
        }
    }
}
#endif
