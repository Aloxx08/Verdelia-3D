using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 public sealed partial class Renderer {
  sealed class ResidentView {
   internal PorterRig Rig;
   internal Porter Pose=new Porter();
   internal Vector2 Position,Velocity;
  }
  readonly Dictionary<AmbientActor,ResidentView> residents=new Dictionary<AmbientActor,ResidentView>();
  readonly List<AmbientActor> oldResidents=new List<AmbientActor>();
  void ClearResidents(){foreach(var v in residents.Values)v.Rig.Dispose();residents.Clear();}
  internal void SyncResidents(AmbientLife life,int age){
   foreach(var actor in life.Actors){
    if(actor.Kind!=AmbientKind.Villager)continue;
    ResidentView v;
    if(!residents.TryGetValue(actor,out v)){
     int slot=actor.Id%6;
     if(!porterBodies[slot])porterBodies[slot]=PorterRig.Body(age,slot);
     v=new ResidentView{Position=new Vector2(actor.X,actor.Y),Rig=new PorterRig(root,solid,porterBodies[slot],cargoMeshes)};
     residents.Add(actor,v);
    }
    var target=new Vector2(actor.X,actor.Y);
    if(Vector2.Distance(v.Position,target)>1)v.Position=target;
    else v.Position=Vector2.SmoothDamp(v.Position,target,ref v.Velocity,.07f,10,Time.unscaledDeltaTime);
    v.Pose.X=v.Position.x;v.Pose.Y=v.Position.y;
    v.Rig.Update(v.Pose,Time.unscaledDeltaTime,v.Position);
   }
   oldResidents.Clear();foreach(var a in residents.Keys)if(!life.Actors.Contains(a))oldResidents.Add(a);
   foreach(var a in oldResidents){residents[a].Rig.Dispose();residents.Remove(a);}
  }
 }
}
