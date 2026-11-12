using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MigrationSetup {
 [MenuItem("Verdelia/Préparer le jeu complet")]
 public static void Create() {
  PrototypeSetup.Create();
  PlayerSettings.SetApiCompatibilityLevel(UnityEditor.Build.NamedBuildTarget.Standalone,ApiCompatibilityLevel.NET_Unity_4_8);
  PlayerSettings.productName="Verdelia Unity";
  PlayerSettings.runInBackground=true;
  PlayerSettings.resizableWindow=true;PlayerSettings.defaultScreenWidth=1500;PlayerSettings.defaultScreenHeight=940;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  new GameObject("Verdelia - jeu").AddComponent<VerdeliaGame>();
  EditorSceneManager.SaveScene(scene,"Assets/Generated/Jeu.unity");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Generated/Jeu.unity",true)};
  AssetDatabase.SaveAssets();
 }
 [MenuItem("Verdelia/Construire le jeu Windows")]
 public static void Build() {
  Create();
  PrototypeTests.Run();
  var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Game/Verdelia-Unity.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Compilation Unity du jeu échouée");
  Debug.Log("VERDELIA_GAME_BUILD_OK");
 }
}
