using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class PrototypeSetup {
 [MenuItem("Verdelia/Préparer la scène URP")]
 public static void Create() {
  System.IO.Directory.CreateDirectory("Assets/Generated");
  var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Generated/VerdeliaURP.asset");
  if(pipeline==null) {
   var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
   AssetDatabase.CreateAsset(renderer,"Assets/Generated/VerdeliaRenderer.asset");
   pipeline=UniversalRenderPipelineAsset.Create(renderer);
   pipeline.msaaSampleCount=4;pipeline.shadowDistance=65;pipeline.supportsHDR=true;
   AssetDatabase.CreateAsset(pipeline,"Assets/Generated/VerdeliaURP.asset");
  }
  GraphicsSettings.defaultRenderPipeline=pipeline;QualitySettings.renderPipeline=pipeline;
  PlayerSettings.colorSpace=ColorSpace.Linear;
  PlayerSettings.companyName="Verdelia";PlayerSettings.productName="Verdelia - Essai Unity";
  PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  new GameObject("Verdelia - scène de comparaison").AddComponent<VerdeliaPreview>();
  EditorSceneManager.SaveScene(scene,"Assets/Generated/Comparaison.unity");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Generated/Comparaison.unity",true)};
  AssetDatabase.SaveAssets();
  Debug.Log("VERDELIA_SETUP_OK");
 }
 [MenuItem("Verdelia/Construire la démo Windows")]
 public static void Build() {
  Create();
  var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Verdelia-Unity.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Échec de compilation Windows");
 }
}
