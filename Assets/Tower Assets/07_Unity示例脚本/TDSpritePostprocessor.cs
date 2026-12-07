#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// 把 Assets/TowerDefense/ 下的贴图自动按 2D 精灵导入：
/// PPU 64、双线性过滤、不压缩、关闭 mipmap、轴心居中。
/// 放到 Assets/Editor/ 下即可生效（Editor 文件夹里的脚本不会被打进包体）。
/// </summary>
public class TDSpritePostprocessor : AssetPostprocessor
{
    // 只处理这个目录下的贴图，改成你自己的目录也行
    const string RootFolder = "Assets/TowerDefense/";
    const int PixelsPerUnit = 64;

    void OnPreprocessTexture()
    {
        if (!assetPath.Replace('\\', '/').StartsWith(RootFolder)) return;

        var importer = assetImporter as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        importer.SetTextureSettings(settings);
    }

    // 已经导入过的老资源不会重新走 OnPreprocessTexture，右键 Reimport 一下即可
    [MenuItem("Tools/Tower Defense/按 64 PPU 重新导入塔防素材")]
    static void ReimportTowerDefenseFolder()
    {
        if (!AssetDatabase.IsValidFolder(RootFolder.TrimEnd('/')))
        {
            Debug.LogWarning("找不到目录：" + RootFolder);
            return;
        }

        AssetDatabase.ImportAsset(
            RootFolder.TrimEnd('/'),
            ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);

        Debug.Log("已按 64 PPU 重新导入：" + RootFolder);
    }
}
#endif
