using UnityEditor;
using UnityEngine;
namespace RainSevenThree {
 // Treat the transparent sprite sheet like a cutout in the player. Do not change the source PNG.
 public sealed class PrintImport:AssetPostprocessor {
    bool Ours=>assetPath.StartsWith("Assets/Opinion73/Art/");
    void OnPreprocessTexture(){
        if(!Ours)return;
        var i=(TextureImporter)assetImporter;
        i.mipmapEnabled=false;i.filterMode=FilterMode.Point;i.npotScale=TextureImporterNPOTScale.None;
        i.textureCompression=TextureImporterCompression.Uncompressed;i.alphaIsTransparency=true;
        i.wrapMode=TextureWrapMode.Clamp;
    }
 }
}
