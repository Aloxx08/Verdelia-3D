using UnityEngine;
using UnityEditor;
using Verdelia3D;
public static partial class PrototypeTests {
 static void TerrainTextureChecks() {
  foreach(string id in TerrainTextures.Assets)foreach(string map in new[]{"Color","NormalGL","Roughness"}) {
   string path="Assets/Resources/Terrain/"+id+"_1K-JPG_"+map+".jpg";
   var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
   var importer=(TextureImporter)AssetImporter.GetAtPath(path);
   Check(texture!=null&&texture.width<=1024&&texture.height<=1024&&texture.mipmapCount>1,"Terrain : texture et mipmaps "+id+" "+map);
   Check(importer!=null&&importer.sRGBTexture==(map=="Color")&&!importer.isReadable&&importer.wrapMode==TextureWrapMode.Repeat,"Terrain : espace couleur et mémoire "+id+" "+map);
  }
  var shader=Shader.Find("Verdelia/GameSurface");
  Check(shader!=null&&!ShaderUtil.ShaderHasError(shader),"Terrain : shader sans erreur");
  var material=new Material(shader);TerrainTextures.Apply(material);
  Check(material.GetTexture("_GrassColor")!=null&&material.GetTexture("_ShoreNormal")!=null&&material.GetTexture("_RockRough")!=null,"Terrain : textures reliées au matériau");
  Object.DestroyImmediate(material);
 }
}
