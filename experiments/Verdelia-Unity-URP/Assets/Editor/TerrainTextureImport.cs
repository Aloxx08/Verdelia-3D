using UnityEditor;
using UnityEngine;
public sealed class TerrainTextureImport : AssetPostprocessor {
 void OnPreprocessTexture() {
  if(!(assetPath.StartsWith("Assets/Resources/Terrain/")||assetPath.StartsWith("Assets/Resources/Shelter/"))||!assetPath.EndsWith(".jpg"))return;
  var importer=(TextureImporter)assetImporter;
  importer.textureType=TextureImporterType.Default;
  importer.sRGBTexture=assetPath.Contains("_Color.");
  importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Repeat;
  importer.filterMode=FilterMode.Trilinear;importer.anisoLevel=4;
  importer.maxTextureSize=1024;importer.isReadable=false;
  importer.textureCompression=TextureImporterCompression.CompressedHQ;
  importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name="Standalone",overridden=true,maxTextureSize=1024,format=TextureImporterFormat.BC7,compressionQuality=100});
 }
}

