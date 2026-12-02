using System;
using System.Collections;
using System.IO;
using UnityEngine;

public sealed class TentReview : MonoBehaviour {
 public Transform[] tents;
 IEnumerator Start(){
  if(Array.IndexOf(Environment.GetCommandLineArgs(),"-captureTents")<0)yield break;
  yield return new WaitForSecondsRealtime(2);
  yield return new WaitForEndOfFrame();
  ScreenCapture.CaptureScreenshot(Path.GetFullPath(Path.Combine(Application.dataPath,"..","tentes.png")));
  yield return null;yield return new WaitForEndOfFrame();yield return new WaitForSecondsRealtime(1);
  Application.Quit();
 }
 void OnGUI(){
  var title=new GUIStyle(GUI.skin.label){fontSize=22,alignment=TextAnchor.MiddleCenter};
  GUI.Label(new Rect(0,8,Screen.width,45),"Tent Pack : sept formes originales, texture sans emblemes",title);
  var label=new GUIStyle(GUI.skin.box){fontSize=20};
  foreach(var tent in tents){var p=Camera.main.WorldToScreenPoint(tent.position);GUI.Box(new Rect(p.x-45,Screen.height-p.y+8,90,32),tent.name,label);}
 }
}
