using UnityEngine;
namespace Verdelia3D {
 public static class TerrainTextures {
  public static bool Enabled=true;
  public static readonly string[] Assets={"Grass004","Ground004","Rock030","Ground030"};
  public static void Apply(Material material) {
   string[] names={"Grass","Soil","Rock","Shore"};
   for(int i=0;i<Assets.Length;i++) {
    string path="Terrain/"+Assets[i]+"_1K-JPG_";
    material.SetTexture("_"+names[i]+"Color",Resources.Load<Texture2D>(path+"Color"));
    material.SetTexture("_"+names[i]+"Normal",Resources.Load<Texture2D>(path+"NormalGL"));
    material.SetTexture("_"+names[i]+"Rough",Resources.Load<Texture2D>(path+"Roughness"));
   }
   material.SetFloat("_TerrainTextures",Enabled?1:0);
  }
 }
}
