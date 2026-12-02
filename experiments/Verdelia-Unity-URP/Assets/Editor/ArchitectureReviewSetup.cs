using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public static class ArchitectureReviewSetup {
 const string Output="Assets/Generated/ArchitectureReview";
 static readonly Dictionary<Material,Material> converted=new Dictionary<Material,Material>();
 [MenuItem("Verdelia/Batiments/Preparer les apercus medieval et industriel")]
 public static void Build(){
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  var previous=EditorSceneManager.GetSceneManagerSetup();
  try{
   Directory.CreateDirectory(Output);AssetDatabase.Refresh();converted.Clear();
   var shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)throw new Exception("URP Lit absent");
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var camera=new GameObject("Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=4.5f;
   camera.transform.position=new Vector3(0,10,-13);camera.transform.LookAt(new Vector3(0,.3f,0));camera.backgroundColor=new Color(.20f,.24f,.22f);camera.clearFlags=CameraClearFlags.SolidColor;
   var sun=new GameObject("Sun").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.2f;sun.transform.rotation=Quaternion.Euler(45,-30,0);sun.shadows=LightShadows.Soft;
   RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.45f,.45f,.45f);
   var review=new GameObject("Architecture review").AddComponent<ArchitectureReview>();var pages=new List<GameObject>();var models=new List<Transform>();var report=new List<string>();
   string medieval="Assets/MyDreamGameStudio/Medieval Village Pack Vol.1/Prefabs/URP/";
   var paths=Enumerable.Range(1,10).Select(i=>medieval+"House_"+i+"_URP.prefab").Concat(new[]{"Tavern","Blacksmith","WindMill","Water_Wheel","Animal_Shed"}.Select(n=>medieval+n+"_URP.prefab")).ToArray();
   AddPages("Moyen Age",paths,pages,models,report,shader);
   string industrial="Assets/LowPolyBuildings/";
   AddPages("Industrie",new[]{"Models/hall1.fbx","Prefabs/house1.fbx","Models/house2.fbx","Prefabs/house3.fbx","Models/house4.fbx","Prefabs/garage.fbx","Prefabs/silo.fbx","Models/oiltank.fbx","Models/generator.fbx","Models/container.fbx"}.Select(n=>industrial+n).ToArray(),pages,models,report,shader);
   review.pages=pages.ToArray();review.models=models.ToArray();for(int i=0;i<pages.Count;i++)pages[i].SetActive(i==0);
   string scenePath=Output+"/Review.unity";EditorSceneManager.SaveScene(scene,scenePath);AssetDatabase.SaveAssets();
   string target=Path.GetFullPath("../../artifacts/architecture-review/Apercu-Batiments.exe");Directory.CreateDirectory(Path.GetDirectoryName(target));
   File.WriteAllLines(Path.Combine(Path.GetDirectoryName(target),"models-report.txt"),report);
   var result=BuildPipeline.BuildPlayer(new[]{scenePath},target,BuildTarget.StandaloneWindows64,BuildOptions.None);
   if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Echec compilation apercu architecture");
   Debug.Log("VERDELIA_ARCHITECTURE_REVIEW_OK : "+target);
  }finally{converted.Clear();if(previous.Length>0)EditorSceneManager.RestoreSceneManagerSetup(previous);}
 }
 static void AddPages(string title,string[] paths,List<GameObject> pages,List<Transform> models,List<string> report,Shader shader){
  GameObject page=null;
  for(int i=0;i<paths.Length;i++){
   if(i%6==0){page=new GameObject(title+" - "+(i/6+1));pages.Add(page);}
   var source=AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]);if(source==null)throw new Exception("Modele manquant : "+paths[i]);
   var holder=new GameObject(Path.GetFileNameWithoutExtension(paths[i]));holder.transform.SetParent(page.transform,false);
   var sizing=new GameObject("Normalization");sizing.transform.SetParent(holder.transform,false);
   var item=Object.Instantiate(source,sizing.transform);item.transform.localRotation=Quaternion.Euler(0,180,0);
   foreach(var collider in item.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(collider);
   foreach(var lod in item.GetComponentsInChildren<LODGroup>(true))lod.ForceLOD(0);
   var renderers=item.GetComponentsInChildren<MeshRenderer>();if(renderers.Length==0)throw new Exception("Geometrie absente : "+paths[i]);
   Bounds bounds=renderers[0].bounds;foreach(var r in renderers){bounds.Encapsulate(r.bounds);var mats=r.sharedMaterials;for(int j=0;j<mats.Length;j++)mats[j]=Convert(mats[j],shader);r.sharedMaterials=mats;}
   float extent=Mathf.Max(bounds.size.x,bounds.size.z,bounds.size.y);if(extent<=.001f)throw new Exception("Dimensions invalides : "+paths[i]);
   item.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);sizing.transform.localScale=Vector3.one*(1.9f/extent);
   holder.transform.position=new Vector3((i%3-1)*3.2f,0,(i%6<3?1.8f:-1.8f));models.Add(holder.transform);
   long triangles=0;foreach(var filter in item.GetComponentsInChildren<MeshFilter>())if(filter.sharedMesh)for(int s=0;s<filter.sharedMesh.subMeshCount;s++)triangles+=filter.sharedMesh.GetIndexCount(s)/3;
   report.Add(paths[i]+" | triangles="+triangles+" | dimensions="+bounds.size);
  }
 }
 static Material Convert(Material source,Shader shader){
  if(source==null)throw new Exception("Materiau manquant dans un modele");
  if(source.shader!=null&&source.shader.name.StartsWith("Universal Render Pipeline/"))return source;
  if(converted.TryGetValue(source,out var cached))return cached;
  string guid;long id;if(!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source,out guid,out id))throw new Exception("Materiau sans identifiant : "+source.name);
  string path=Output+"/"+guid+"-"+id+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(material==null){material=new Material(shader);AssetDatabase.CreateAsset(material,path);}else material.shader=shader;
  if(source.HasProperty("_MainTex")){material.SetTexture("_BaseMap",source.GetTexture("_MainTex"));material.SetTextureScale("_BaseMap",source.GetTextureScale("_MainTex"));material.SetTextureOffset("_BaseMap",source.GetTextureOffset("_MainTex"));}
  material.SetColor("_BaseColor",source.HasProperty("_Color")?source.GetColor("_Color"):Color.white);
  foreach(var field in new[]{"_BumpMap","_OcclusionMap","_MetallicGlossMap"})if(source.HasProperty(field))material.SetTexture(field,source.GetTexture(field));
  if(material.GetTexture("_BumpMap"))material.EnableKeyword("_NORMALMAP");
  if(material.GetTexture("_MetallicGlossMap"))material.EnableKeyword("_METALLICSPECGLOSSMAP");
  if(material.GetTexture("_OcclusionMap"))material.EnableKeyword("_OCCLUSIONMAP");
  material.SetFloat("_Smoothness",source.HasProperty("_Glossiness")?source.GetFloat("_Glossiness"):.2f);material.SetFloat("_Metallic",source.HasProperty("_Metallic")?source.GetFloat("_Metallic"):0);
  EditorUtility.SetDirty(material);converted.Add(source,material);return material;
 }
}
