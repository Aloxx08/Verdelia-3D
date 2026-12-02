using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 internal sealed partial class PorterRig {
  internal void Chop(Building site,float clock,bool working,bool quarry=false){
   float t=Mathf.Repeat(clock*.8f,1);
   float lift=working?(t<.65f?Mathf.SmoothStep(0,1,t/.65f):1-Mathf.SmoothStep(0,1,(t-.65f)/.22f)):0;
   root.SetPositionAndRotation(new Vector3(site.X+.27f,Landscape.BuildingBase(site.X,site.Y)+.025f,site.Y+(quarry?.62f:.94f)),Quaternion.Euler(0,180,0));
   for(int i=0;i<bones.Length;i++)bones[i].localRotation=Quaternion.identity;
   bones[Pelvis].localPosition=pivots[0]+new Vector3(0,quarry?-.015f:-.055f,0);
   bones[Chest].localRotation=Quaternion.Euler((quarry?30:24)-8*lift,0,0);bones[Head].localRotation=Quaternion.Euler(12,0,0);
   for(int s=0;s<2;s++){
    int leg=s==0?LeftLeg:RightLeg;
    bones[leg].localRotation=Quaternion.Euler(quarry?-8:-24,0,0);bones[leg+1].localRotation=Quaternion.Euler(quarry?16:48,0,0);bones[leg+2].localRotation=Quaternion.Euler(quarry?-8:-24,0,0);
   }
   var palm=new Vector3(site.X+.27f,Landscape.BuildingBase(site.X,site.Y)+.025f+(quarry?.39f:.245f)+lift*(quarry?.065f:.095f),site.Y+(quarry?.46f:.80f));
   ReachHand(RightArm,palm+new Vector3(0,.013f,.005f));bones[RightArm+2].rotation=Quaternion.identity;
   ReachHand(LeftArm,palm+new Vector3(.012f,.025f,.005f));bones[LeftArm+2].rotation=Quaternion.identity;
   builderHandle.rotation=Quaternion.Euler(20*lift,0,180);
   parcel.gameObject.SetActive(false);
  }
  internal static UnityEngine.Mesh StoneAxe(){
   var form=new Form();
   form.Tube(new Color32(115,77,43,255),1,0,0,R(-.025f,.007f,.007f,0),R(.105f,.007f,.007f,0));
   form.Tube(new Color32(120,124,112,255),9,0,0,R(.075f,.034f,.014f,0),R(.10f,.039f,.017f,0),R(.115f,.026f,.01f,0));
   return form.Finish(false);
  }
 }
 public sealed partial class Renderer {
  sealed class Woodworker {internal PorterRig Rig;internal float Clock;internal bool Active;}
  readonly Dictionary<Building,Woodworker> woodworkers=new Dictionary<Building,Woodworker>();
  readonly List<Building> removedWorkers=new List<Building>();
  UnityEngine.Mesh woodworkerBody,woodworkerTool;
  double lastWorkerTime=-1;
  internal int ActiveWoodworkers {get{int count=0;foreach(var w in woodworkers.Values)if(w.Active)count++;return count;}}
  internal float WoodworkerClock {get{float clock=0;foreach(var w in woodworkers.Values)clock+=w.Clock;return clock;}}
  void SyncWoodworkers(World world,float remainder){
   double now=world.Data.Seconds+remainder;float dt=lastWorkerTime<0?0:Mathf.Clamp((float)(now-lastWorkerTime),0,.2f);lastWorkerTime=now;
   removedWorkers.Clear();foreach(var pair in woodworkers)if(!world.Data.Buildings.Contains(pair.Key)||pair.Key.UnderConstruction||!TentPilotAssets.Matches(pair.Key,world.Data.Age))removedWorkers.Add(pair.Key);
   foreach(var b in removedWorkers){woodworkers[b].Rig.Dispose();woodworkers.Remove(b);}
   foreach(var b in world.Data.Buildings){
    if(b.Kind!=7||b.UnderConstruction||!TentPilotAssets.Matches(b,world.Data.Age))continue;
    if(!woodworkers.TryGetValue(b,out var worker)){
     if(!woodworkerBody)woodworkerBody=PorterRig.BuilderBody(0,2);
     if(!woodworkerTool)woodworkerTool=PorterRig.StoneAxe();
     worker=new Woodworker{Rig=new PorterRig(root,solid,woodworkerBody,emptyCargo)};
     worker.Rig.EquipBuilder(woodworkerTool,solid,CharacterWardrobe.Skin(2));woodworkers.Add(b,worker);
     if(tents.TryGetValue(b,out var view))foreach(string name in new[]{"Manche de hache","Lame de pierre"}){var spare=view.Root.transform.Find(name);if(spare)spare.gameObject.SetActive(false);}
    }
    worker.Active=world.Describe(b).Output[0]>0;
    if(worker.Active)worker.Clock+=dt;
    worker.Rig.Chop(b,worker.Clock,worker.Active);
   }
  }
  void ClearWoodworkers(){foreach(var w in woodworkers.Values)w.Rig.Dispose();woodworkers.Clear();if(woodworkerBody)Object.Destroy(woodworkerBody);if(woodworkerTool)Object.Destroy(woodworkerTool);lastWorkerTime=-1;}
 }
}
