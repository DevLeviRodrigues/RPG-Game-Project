using UnityEditor;
using UnityEngine;

public class TextureFilterFixer
{
    [MenuItem("Tools/Fixar filtro de textura para Point")]
    static void FixTextures()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

            if (importer != null)
            {
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.CompressedLQ;
                importer.SaveAndReimport();
            }
        }

        Debug.Log("Todas as texturas foram ajustadas para usar filtro Point.");
    }
}
