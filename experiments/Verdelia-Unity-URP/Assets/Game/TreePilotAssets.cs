using UnityEngine;
public sealed class TreePilotAssets : ScriptableObject {
 public GameObject[] prefabs;
 static TreePilotAssets cached;
 static bool loaded;
 public static TreePilotAssets Current {
  get{if(!loaded){cached=Resources.Load<TreePilotAssets>("TreePilot/Collection");loaded=true;}return cached;}
 }
 public static bool Replaces(int x,int y)=>Verdelia3D.SoftRealism.Study(x,y)&&Current!=null&&Current.prefabs!=null&&Current.prefabs.Length==2;
}
