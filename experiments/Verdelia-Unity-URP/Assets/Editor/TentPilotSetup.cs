using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;
public static class TentPilotSetup {
 [MenuItem("Verdelia/Batiments/Construire les tentes du village")]
 public static void Build(){
  const string folder="Assets/Resources/TentPilot";
  Directory.CreateDirectory(folder);AssetDatabase.Refresh();
  var shader=Shader.Find("Verdelia/TentSurface");
  if(shader==null||ShaderUtil.ShaderHasError(shader))throw new Exception("Shader des tentes invalide");
  var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TentPack/Textures/tent_no_symbol_d.png");
  if(texture==null)throw new Exception("Texture absente");
  var material=AssetDatabase.LoadAssetAtPath<Material>(folder+"/Hide.mat");
  if(material==null){material=new Material(shader);AssetDatabase.CreateAsset(material,folder+"/Hide.mat");}
  material.SetTexture("_BaseMap",texture);material.SetColor("_BaseColor",new Color(.64f,.46f,.29f,1));EditorUtility.SetDirty(material);
  var collection=AssetDatabase.LoadAssetAtPath<TentPilotAssets>(folder+"/Collection.asset");
  if(collection==null){collection=ScriptableObject.CreateInstance<TentPilotAssets>();AssetDatabase.CreateAsset(collection,folder+"/Collection.asset");}
  collection.prefabs=new GameObject[2];int[] models={1,5};
  for(int i=0;i<2;i++){
   var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/TentPack/Objects/tent_purple_"+models[i].ToString("00")+".fbx");
   if(source==null)throw new Exception("Modele absent");
   var holder=new GameObject(i==0?"Abri communautaire":"Habitation en peaux");
   try{
    var item=Object.Instantiate(source,holder.transform);var renderers=item.GetComponentsInChildren<MeshRenderer>();
    if(renderers.Length==0)throw new Exception("Geometrie absente");
    Bounds bounds=renderers[0].bounds;
    foreach(var r in renderers){bounds.Encapsulate(r.bounds);var mats=r.sharedMaterials;for(int j=0;j<mats.Length;j++)mats[j]=material;r.sharedMaterials=mats;}
    float scale=(i==0?.88f:.78f)/Mathf.Max(bounds.size.x,bounds.size.z);
    item.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
    // Keep the root at unit scale for placement, with the model normalized below it.
    var sizing=new GameObject("Echelle");sizing.transform.SetParent(holder.transform,false);item.transform.SetParent(sizing.transform,true);sizing.transform.localScale=Vector3.one*scale;
    collection.prefabs[i]=PrefabUtility.SaveAsPrefabAsset(holder,folder+"/Tent"+models[i]+".prefab");
   }finally{Object.DestroyImmediate(holder);}
  }
  EditorUtility.SetDirty(collection);AssetDatabase.SaveAssets();
  string previous=NaturePilotSetup.OutputFolder;
  try{NaturePilotSetup.OutputFolder="player-tent-pilot";NaturePilotSetup.Build();}
  finally{NaturePilotSetup.OutputFolder=previous;}
  Debug.Log("VERDELIA_TENT_BUILD_OK");
 }
}
