using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class NaturePilotSetup {
 public static string OutputFolder="player-nature-pilot";
 [MenuItem("Verdelia/Zone nature/Preparer et construire")]
 public static void Build(){
  const string folder="Assets/Resources/NaturePilot";
  Directory.CreateDirectory(folder);AssetDatabase.Refresh();
  var collection=AssetDatabase.LoadAssetAtPath<NaturePilotAssets>(folder+"/Collection.asset");
  if(collection==null){collection=ScriptableObject.CreateInstance<NaturePilotAssets>();AssetDatabase.CreateAsset(collection,folder+"/Collection.asset");}
  string[] models={"Grass_A","Fern_A","Bush_A"},textures={"Grass_A","Fern","Bush_A"};
  collection.meshes=new Mesh[3];collection.materials=new Material[3];
  var shader=Shader.Find("Universal Render Pipeline/Lit");
  if(shader==null)throw new Exception("Shader URP Lit absent");
  for(int i=0;i<3;i++){
   collection.meshes[i]=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/TerrainSampleAssets/Models/"+models[i]+".asset");
   var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TerrainSampleAssets/Textures/Details/"+textures[i]+"_BaseColor.tif");
   if(collection.meshes[i]==null||texture==null)throw new Exception("Ressource Unity manquante : "+models[i]);
   string path=folder+"/"+models[i]+".mat";
   var material=AssetDatabase.LoadAssetAtPath<Material>(path);
   if(material==null){material=new Material(shader);AssetDatabase.CreateAsset(material,path);}
   material.SetTexture("_BaseMap",texture);material.SetFloat("_AlphaClip",1);material.SetFloat("_Cutoff",.35f);material.SetFloat("_Cull",0);material.SetFloat("_Smoothness",.15f);
   material.EnableKeyword("_ALPHATEST_ON");material.renderQueue=2450;material.enableInstancing=true;
   EditorUtility.SetDirty(material);collection.materials[i]=material;
  }
  collection.groundColors=new Texture2D[3];
  string[] ground={"Grass_A","Grass_Soil","Soil_Rocks"};
  for(int i=0;i<3;i++){
   collection.groundColors[i]=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TerrainSampleAssets/Textures/Terrain/"+ground[i]+"_BaseColor.tif");
   if(collection.groundColors[i]==null)throw new Exception("Texture de sol absente : "+ground[i]);
  }
  EditorUtility.SetDirty(collection);AssetDatabase.SaveAssets();
  MigrationSetup.Create();PrototypeTests.Run();
  var output=Path.GetFullPath("../../artifacts/"+OutputFolder+"/Verdelia-Unity.exe");
  Directory.CreateDirectory(Path.GetDirectoryName(output));
  var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,output,BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Compilation zone nature echouee");
  Debug.Log("VERDELIA_NATURE_BUILD_OK : "+output);
 }
}
