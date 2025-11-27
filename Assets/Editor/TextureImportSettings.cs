using UnityEditor;
using UnityEngine;

public class TextureImportSettings : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        TextureImporter importer = (TextureImporter)assetImporter;

        // Define o filtro como Point (no filter)
        importer.filterMode = FilterMode.Point;

        // (Opcional) Define o formato de compressão como None
        importer.textureCompression = TextureImporterCompression.CompressedLQ;

        // (Opcional) Muda Max Size padrão
        importer.maxTextureSize = 1024;
    }
}
