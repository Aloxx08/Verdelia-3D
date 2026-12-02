using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static class TreePilotSetup {
 [MenuItem("Verdelia/Zone nature/Construire avec les arbres")]
 public static void Build(){
  const string folder="Assets/Resources/TreePilot";
  Directory.CreateDirectory(folder);AssetDatabase.Refresh();
  var shader=Shader.Find("Nature/Procedural Tree");
  if(shader==null||ShaderUtil.ShaderHasError(shader))throw new Exception("Shader URP des arbres invalide");
  var collection=AssetDatabase.LoadAssetAtPath<TreePilotAssets>(folder+"/Collection.asset");
  if(collection==null){collection=ScriptableObject.CreateInstance<TreePilotAssets>();AssetDatabase.CreateAsset(collection,folder+"/Collection.asset");}
  collection.prefabs=new GameObject[2];
  string[] species={"Oak","Ash"};
  for(int i=0;i<2;i++){
   var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Procedural Tree/Prefabs/"+species[i]+" Tree.prefab");
   if(source==null)throw new Exception("Arbre source absent : "+species[i]);
   var instance=Object.Instantiate(source);
   try{
    var generator=instance.GetComponent<ProceduralTree.ProceduralTree>();
    if(generator==null)throw new Exception("Generateur absent");
    generator.SendMessage("GenerateImmediate",SendMessageOptions.RequireReceiver);
    var filters=instance.GetComponentsInChildren<MeshFilter>(true);
    var meshes=new List<Mesh>();
    for(int j=0;j<filters.Length;j++){
     if(filters[j].sharedMesh==null)throw new Exception("Arbre genere sans maillage");
     var mesh=Object.Instantiate(filters[j].sharedMesh);mesh.name=species[i]+" LOD "+j;
     string path=folder+"/"+species[i]+"-"+j+".asset";
     var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
     if(existing==null){AssetDatabase.CreateAsset(mesh,path);existing=mesh;}else{EditorUtility.CopySerialized(mesh,existing);Object.DestroyImmediate(mesh);}
     meshes.Add(existing);
    }
    Object.DestroyImmediate(generator);
    for(int j=0;j<filters.Length;j++)filters[j].sharedMesh=meshes[j];
    var bounds=meshes[0].bounds;
    if(bounds.size.y<=0||meshes[0].vertexCount==0)throw new Exception("Dimensions arbre invalides");
    var holder=new GameObject(species[i]+" - Verdelia");
    try{
     instance.transform.SetParent(holder.transform,false);instance.transform.localRotation=Quaternion.identity;
     instance.transform.localScale=Vector3.one/bounds.size.y;
     instance.transform.localPosition=new Vector3(-bounds.center.x,-bounds.min.y,-bounds.center.z)/bounds.size.y;
     var lod=instance.GetComponent<LODGroup>();
     if(lod!=null){var levels=lod.GetLODs();for(int k=0;k<levels.Length;k++)levels[k].screenRelativeTransitionHeight=k==0?.12f:k==1?.045f:.007f;lod.SetLODs(levels);lod.RecalculateBounds();}
     collection.prefabs[i]=PrefabUtility.SaveAsPrefabAsset(holder,folder+"/"+species[i]+".prefab");
     if(collection.prefabs[i]==null)throw new Exception("Prefab non enregistre");
    }finally{Object.DestroyImmediate(holder);}
   }finally{if(instance!=null)Object.DestroyImmediate(instance);}
  }
  EditorUtility.SetDirty(collection);AssetDatabase.SaveAssets();
  string previous=NaturePilotSetup.OutputFolder;
  try{NaturePilotSetup.OutputFolder="player-tree-pilot";NaturePilotSetup.Build();}
  finally{NaturePilotSetup.OutputFolder=previous;}
  Debug.Log("VERDELIA_TREE_BUILD_OK");
 }
}
