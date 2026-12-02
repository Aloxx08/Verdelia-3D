using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class TentReviewSetup {
 [MenuItem("Verdelia/Batiments/Construire l'apercu des tentes")]
 public static void Build(){
  var previous=EditorBuildSettings.scenes;
  try{
   PrototypeSetup.Create();
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var camera=new GameObject("Camera").AddComponent<Camera>();camera.tag="MainCamera";
   camera.orthographic=true;camera.orthographicSize=4.3f;camera.transform.position=new Vector3(0,10,-11);camera.transform.LookAt(new Vector3(0,0,0));
   camera.backgroundColor=new Color(.16f,.19f,.19f);camera.clearFlags=CameraClearFlags.SolidColor;
   var sun=new GameObject("Sun").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.2f;sun.transform.rotation=Quaternion.Euler(45,-30,0);sun.shadows=LightShadows.Soft;
   RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.4f,.4f,.4f);
   var shader=Shader.Find("Universal Render Pipeline/Lit");
   if(shader==null)throw new Exception("URP Lit absent");
   var material=new Material(shader);material.SetFloat("_Cull",0);material.SetFloat("_Smoothness",.12f);
   var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TentPack/Textures/tent_no_symbol_d.png");
   if(texture==null)throw new Exception("Texture sans emblemes absente");
   material.SetTexture("_BaseMap",texture);
   string matPath="Assets/Generated/TentReview.mat";
   var saved=AssetDatabase.LoadAssetAtPath<Material>(matPath);
   if(saved==null){AssetDatabase.CreateAsset(material,matPath);saved=material;}else{EditorUtility.CopySerialized(material,saved);UnityEngine.Object.DestroyImmediate(material);}
   var review=new GameObject("Apercu").AddComponent<TentReview>();review.tents=new Transform[7];
   for(int i=0;i<7;i++){
    string name="tent_purple_"+(i+1).ToString("00");
    var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/TentPack/Objects/"+name+".fbx");
    if(source==null)throw new Exception("Modele absent : "+name);
    var holder=new GameObject("Tente "+(i+1));
    var instance=UnityEngine.Object.Instantiate(source,holder.transform);
    var renderers=instance.GetComponentsInChildren<MeshRenderer>();
    if(renderers.Length==0)throw new Exception("Modele sans geometrie");
    Bounds bounds=renderers[0].bounds;
    foreach(var r in renderers){bounds.Encapsulate(r.bounds);var mats=r.sharedMaterials;for(int j=0;j<mats.Length;j++)mats[j]=saved;r.sharedMaterials=mats;}
    float scale=1.8f/Mathf.Max(bounds.size.x,bounds.size.z);
    instance.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
    holder.transform.localScale=Vector3.one*scale;
    holder.transform.position=new Vector3((i%4-1.5f)*2.5f,0,i<4?2:-2);
    review.tents[i]=holder.transform;
   }
   const string scenePath="Assets/Generated/TentReview.unity";
   EditorSceneManager.SaveScene(scene,scenePath);AssetDatabase.SaveAssets();
   string output=Path.GetFullPath("../../artifacts/tent-review/Apercu-Tentes.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));
   var report=BuildPipeline.BuildPlayer(new[]{scenePath},output,BuildTarget.StandaloneWindows64,BuildOptions.None);
   if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Compilation apercu echouee");
   Debug.Log("VERDELIA_TENT_REVIEW_OK");
  }finally{EditorBuildSettings.scenes=previous;}
 }
}
