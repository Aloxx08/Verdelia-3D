using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static class ArchitectureGameSetup {
 const string Folder="Assets/Resources/Architecture";
 static readonly Dictionary<Material,Material> materials=new Dictionary<Material,Material>();
 [MenuItem("Verdelia/Batiments/Construire le jeu avec les nouveaux batiments")]
 public static void Build(){
  Directory.CreateDirectory(Folder);AssetDatabase.Refresh();materials.Clear();
  var shader=Shader.Find("Verdelia/ArchitectureSurface");if(shader==null||ShaderUtil.ShaderHasError(shader))throw new Exception("Shader architecture invalide");
  var entries=new List<ArchitectureAssets.Entry>();
  string medieval="Assets/MyDreamGameStudio/Medieval Village Pack Vol.1/Prefabs/URP/";
  for(int era=4;era<=5;era++)for(int level=1;level<=3;level++){
   int[] homes=era==4?new[]{1,2,6}:new[]{3,4,10};int[] dense=era==4?new[]{6,10,5}:new[]{7,8,9};
   Add(entries,era,0,level,medieval+"House_"+homes[level-1]+"_URP.prefab",shader);
   Add(entries,era,6,level,medieval+"House_"+dense[level-1]+"_URP.prefab",shader);
   Add(entries,era,1,level,medieval+"Tavern_URP.prefab",shader);
   Add(entries,era,2,level,medieval+"Blacksmith_URP.prefab",shader);
   Add(entries,era,5,level,medieval+(era==4?"WindMill":"Water_Wheel")+"_URP.prefab",shader);
   Add(entries,era,13,level,medieval+"Animal_Shed_URP.prefab",shader);
  }
  for(int era=6;era<=7;era++)for(int level=1;level<=3;level++){
   Add(entries,era,2,level,"Assets/LowPolyBuildings/Models/hall1.fbx",shader);
   Add(entries,era,13,level,"Assets/LowPolyBuildings/Models/house2.fbx",shader);
  }
  var collection=AssetDatabase.LoadAssetAtPath<ArchitectureAssets>(Folder+"/Collection.asset");if(collection==null){collection=ScriptableObject.CreateInstance<ArchitectureAssets>();AssetDatabase.CreateAsset(collection,Folder+"/Collection.asset");}
  collection.entries=entries.ToArray();EditorUtility.SetDirty(collection);AssetDatabase.SaveAssets();
  string previous=NaturePilotSetup.OutputFolder;try{NaturePilotSetup.OutputFolder="player-architecture";NaturePilotSetup.Build();}finally{NaturePilotSetup.OutputFolder=previous;materials.Clear();}
  Debug.Log("VERDELIA_ARCHITECTURE_GAME_OK : "+entries.Count+" variantes");
 }
 static void Add(List<ArchitectureAssets.Entry> entries,int era,int kind,int level,string path,Shader shader){
  var source=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(source==null)throw new Exception("Modele absent : "+path);
  var holder=new GameObject("Architecture "+era+"-"+kind+"-"+level);
  try{
   var sizing=new GameObject("Echelle");sizing.transform.SetParent(holder.transform,false);var item=Object.Instantiate(source,sizing.transform);
   foreach(var collider in item.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(collider);
   var renderers=item.GetComponentsInChildren<MeshRenderer>();if(renderers.Length==0)throw new Exception("Modele vide : "+path);Bounds bounds=renderers[0].bounds;
   foreach(var r in renderers){bounds.Encapsulate(r.bounds);var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++)mats[i]=Convert(mats[i],shader);r.sharedMaterials=mats;}
   float extent=Mathf.Max(bounds.size.x,bounds.size.z);if(extent<=.001f)throw new Exception("Dimensions nulles : "+path);
   item.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);sizing.transform.localScale=Vector3.one*((.80f+level*.04f)/extent);
   var prefab=PrefabUtility.SaveAsPrefabAsset(holder,Folder+"/Building-"+era+"-"+kind+"-"+level+".prefab");entries.Add(new ArchitectureAssets.Entry{Era=era,Kind=kind,Level=level,Prefab=prefab});
  }finally{Object.DestroyImmediate(holder);}
 }
 static Material Convert(Material source,Shader shader){
  if(source==null)throw new Exception("Materiau manquant");if(materials.TryGetValue(source,out var result))return result;
  string guid;long id;if(!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source,out guid,out id))throw new Exception("Identifiant materiau absent");
  string path=Folder+"/Material-"+guid+"-"+id+".mat";result=AssetDatabase.LoadAssetAtPath<Material>(path);if(result==null){result=new Material(shader);AssetDatabase.CreateAsset(result,path);}else result.shader=shader;
  string texture=source.HasProperty("_BaseMap")?"_BaseMap":"_MainTex";string color=source.HasProperty("_BaseColor")?"_BaseColor":"_Color";
  if(source.HasProperty(texture)){result.SetTexture("_BaseMap",source.GetTexture(texture));result.SetTextureScale("_BaseMap",source.GetTextureScale(texture));result.SetTextureOffset("_BaseMap",source.GetTextureOffset(texture));}
  result.SetColor("_BaseColor",source.HasProperty(color)?source.GetColor(color):Color.white);result.SetFloat("_BuildHeight",10000);EditorUtility.SetDirty(result);materials.Add(source,result);return result;
 }
}
