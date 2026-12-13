using UnityEditor;
using UnityEngine;

// Keep source-sheet pixel coordinates intact, including on low-resolution build targets.
class ArtImporter : AssetPostprocessor
{
    bool Sheet => assetPath.StartsWith("Assets/Resources/Art/");
    void OnPreprocessTexture()
    {
        if (!Sheet) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Default;
        t.maxTextureSize = 4096;
        t.npotScale = TextureImporterNPOTScale.None;
        t.mipmapEnabled = true;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.alphaIsTransparency = true;
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Trilinear;
    }
    void OnPostprocessTexture(Texture2D texture)
    {
        if (!Sheet) return;
        if (assetPath.EndsWith("/relics.png"))
        {
            // Bake distance haze into the island, keeping its silhouette opaque.
            var island = texture.GetPixels32();
            for (int y=0;y<texture.height;y++)
                for (int x=1488;x<texture.width;x++)
                {
                    int i=y*texture.width+x;
                    Color c=island[i];
                    var mist=new Color(.48f,.84f,.95f,c.a);
                    island[i]=Color.Lerp(c,mist,.27f);
                }
            texture.SetPixels32(island);
            texture.Apply();
        }
        if (!assetPath.EndsWith("/bella.png")) return;
        // Suppress the studio glow between poses while keeping the fur edge soft.
        var pixels = texture.GetPixels32();
        for (int i=0; i<pixels.Length; ++i)
            pixels[i].a = (byte)Mathf.Clamp((pixels[i].a-105)*2,0,255);
        texture.SetPixels32(pixels);
        texture.Apply();
    }
}
