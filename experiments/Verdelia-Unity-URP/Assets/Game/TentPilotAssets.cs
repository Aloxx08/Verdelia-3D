using UnityEngine;
using Verdelia;
public sealed class TentPilotAssets : ScriptableObject {
 public GameObject[] prefabs;
 static TentPilotAssets cache;static bool loaded;
 public static TentPilotAssets Current {get{if(!loaded){cache=Resources.Load<TentPilotAssets>("TentPilot/Collection");loaded=true;}return cache;}}
 public static bool Matches(Building b,int age)=>b!=null&&Verdelia3D.SoftRealism.Study(b.X,b.Y)&&(b.Era<0?age:b.Era)==0&&b.Level==1&&(b.Kind==0||b.Kind==7||b.Kind==8||b.Kind==9||b.Kind==Rules.MainBuilding)&&Current!=null&&Current.prefabs!=null&&Current.prefabs.Length==2;
}
