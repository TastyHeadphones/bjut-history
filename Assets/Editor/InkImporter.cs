using UnityEditor;

// Preserve the thin rules, small type and alpha edges of the printed artwork.
sealed class InkImporter : AssetPostprocessor
{
    void OnPreprocessTexture() {
        if(!assetPath.StartsWith("Assets/Resources/Ink/"))return;
        var t=(TextureImporter)assetImporter;
        t.npotScale=TextureImporterNPOTScale.None;
        t.textureCompression=TextureImporterCompression.Uncompressed;
        t.wrapMode=UnityEngine.TextureWrapMode.Clamp;
        t.mipmapEnabled=true;
        t.alphaIsTransparency=true;
    }
}
