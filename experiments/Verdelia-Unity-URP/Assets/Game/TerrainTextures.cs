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
   var pilot=SoftRealism.Enabled?Resources.Load<NaturePilotAssets>("NaturePilot/Collection"):null;
   if(pilot!=null&&pilot.groundColors!=null&&pilot.groundColors.Length==3){
    material.SetTexture("_PilotGrass",pilot.groundColors[0]);material.SetTexture("_PilotSoil",pilot.groundColors[1]);material.SetTexture("_PilotRock",pilot.groundColors[2]);material.SetFloat("_NaturePilot",1);
   }
  }
 }
}
