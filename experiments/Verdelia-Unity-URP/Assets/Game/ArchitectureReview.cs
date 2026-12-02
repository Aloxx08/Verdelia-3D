using System;
using System.Collections;
using System.IO;
using UnityEngine;

public sealed class ArchitectureReview : MonoBehaviour {
 public GameObject[] pages;
 public Transform[] models;
 int page;
 bool capturing;
 void Show(int index){page=(index+pages.Length)%pages.Length;for(int i=0;i<pages.Length;i++)pages[i].SetActive(i==page);}
 IEnumerator Start(){
  Show(0);capturing=Array.IndexOf(Environment.GetCommandLineArgs(),"-captureArchitecture")>=0;
  if(!capturing)yield break;
  string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"..","Captures"));Directory.CreateDirectory(folder);
  for(int i=0;i<pages.Length;i++){
   Show(i);yield return new WaitForSecondsRealtime(1);yield return new WaitForEndOfFrame();
   ScreenCapture.CaptureScreenshot(Path.Combine(folder,"architecture-"+i.ToString("D2")+".png"));
   yield return null;yield return new WaitForEndOfFrame();yield return new WaitForSecondsRealtime(.3f);
  }
  File.WriteAllText(Path.Combine(folder,"capture-complete.txt"),pages.Length+" pages capturees");Application.Quit();
 }
 void OnGUI(){
  var title=new GUIStyle(GUI.skin.box){fontSize=22,alignment=TextAnchor.MiddleCenter};
  GUI.Box(new Rect(0,0,Screen.width,45),"Verdelia - modeles importes : "+pages[page].name+" ("+(page+1)+"/"+pages.Length+")",title);
  var label=new GUIStyle(GUI.skin.box){fontSize=16,alignment=TextAnchor.MiddleCenter};
  foreach(var model in models)if(model.gameObject.activeInHierarchy){var p=Camera.main.WorldToScreenPoint(model.position);GUI.Box(new Rect(p.x-110,Screen.height-p.y+5,220,30),model.name,label);}
  if(!capturing){if(GUI.Button(new Rect(20,Screen.height-45,160,32),"Page precedente"))Show(page-1);if(GUI.Button(new Rect(190,Screen.height-45,160,32),"Page suivante"))Show(page+1);if(GUI.Button(new Rect(Screen.width-130,Screen.height-45,110,32),"Quitter"))Application.Quit();}
 }
}
