using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 internal sealed partial class PorterRig {
  internal Vector3 SortFruit(Building site,float clock,bool working){
   float t=Mathf.Repeat(clock*.5f,1),lift=working?Mathf.Sin(Mathf.Clamp01((t-.15f)/.65f)*Mathf.PI):0;
   root.SetPositionAndRotation(new Vector3(site.X+.54f,Landscape.BuildingBase(site.X,site.Y)+.025f,site.Y+.99f),Quaternion.Euler(0,180,0));
   for(int i=0;i<bones.Length;i++)bones[i].localRotation=Quaternion.identity;
   bones[Pelvis].localPosition=pivots[0]+new Vector3(0,-.15f,0);
   bones[Chest].localRotation=Quaternion.Euler(42-12*lift,0,0);bones[Head].localRotation=Quaternion.Euler(15-8*lift,0,0);
   for(int s=0;s<2;s++){
    int leg=s==0?LeftLeg:RightLeg;
    bones[leg].localRotation=Quaternion.Euler(-58,0,0);bones[leg+1].localRotation=Quaternion.Euler(116,0,0);bones[leg+2].localRotation=Quaternion.Euler(-58,0,0);
   }
   float sweep=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.2f,.75f,t));
   var palm=new Vector3(site.X+.51f+.06f*sweep,Landscape.BuildingBase(site.X,site.Y)+.025f+.125f+.10f*lift,site.Y+.83f);
   ReachHand(RightArm,palm+new Vector3(0,.013f,.005f));bones[RightArm+2].rotation=Quaternion.identity;
   ReachHand(LeftArm,new Vector3(site.X+.62f,Landscape.BuildingBase(site.X,site.Y)+.17f,site.Y+.86f));
   parcel.gameObject.SetActive(false);
   return bones[RightArm+2].TransformPoint(new Vector3(0,-.013f,-.005f));
  }
 }
 public sealed partial class Renderer {
  sealed class ForagerWorker {internal PorterRig Rig;internal float Clock;internal bool Active;internal GameObject Fruit;}
  readonly Dictionary<Building,ForagerWorker> foragerWorkers=new Dictionary<Building,ForagerWorker>();
  readonly List<Building> removedForagers=new List<Building>();
  UnityEngine.Mesh foragerBody;Material fruitMaterial;double lastForagerTime=-1;
  internal int ActiveForagers {get{int n=0;foreach(var w in foragerWorkers.Values)if(w.Active)n++;return n;}}
  internal float ForagerClock {get{float t=0;foreach(var w in foragerWorkers.Values)t+=w.Clock;return t;}}
  internal int HeldFruits {get{int n=0;foreach(var w in foragerWorkers.Values)if(w.Fruit.activeSelf)n++;return n;}}
  void RemoveForager(ForagerWorker worker){worker.Rig.Dispose();Object.Destroy(worker.Fruit);}
  void SyncForagers(World world,float remainder){
   double now=world.Data.Seconds+remainder;float dt=lastForagerTime<0?0:Mathf.Clamp((float)(now-lastForagerTime),0,.2f);lastForagerTime=now;
   removedForagers.Clear();foreach(var pair in foragerWorkers)if(!world.Data.Buildings.Contains(pair.Key)||pair.Key.UnderConstruction||!TentPilotAssets.Matches(pair.Key,world.Data.Age))removedForagers.Add(pair.Key);
   foreach(var b in removedForagers){RemoveForager(foragerWorkers[b]);foragerWorkers.Remove(b);}
   foreach(var b in world.Data.Buildings){
    if(b.Kind!=9||b.UnderConstruction||!TentPilotAssets.Matches(b,world.Data.Age))continue;
    if(!foragerWorkers.TryGetValue(b,out var worker)){
     if(!foragerBody)foragerBody=PorterRig.Body(0,1);
     if(!fruitMaterial){fruitMaterial=new Material(Shader.Find("Verdelia/TentSurface"));fruitMaterial.SetTexture("_BaseMap",Texture2D.whiteTexture);fruitMaterial.SetColor("_BaseColor",new Color(.40f,.075f,.035f));fruitMaterial.SetFloat("_BuildHeight",10000);}
     var fruit=GameObject.CreatePrimitive(PrimitiveType.Sphere);fruit.name="Fruit trie";fruit.transform.SetParent(root,false);fruit.transform.localScale=Vector3.one*.035f;fruit.GetComponent<MeshRenderer>().sharedMaterial=fruitMaterial;Object.Destroy(fruit.GetComponent<Collider>());
     worker=new ForagerWorker{Rig=new PorterRig(root,solid,foragerBody,emptyCargo),Fruit=fruit};foragerWorkers.Add(b,worker);
    }
    worker.Active=world.Describe(b).Output[2]>0;if(worker.Active)worker.Clock+=dt;
    worker.Fruit.transform.position=worker.Rig.SortFruit(b,worker.Clock,worker.Active);
    float phase=Mathf.Repeat(worker.Clock*.5f,1);worker.Fruit.SetActive(worker.Active&&phase>=.18f&&phase<.78f);
   }
  }
  void ClearForagers(){foreach(var w in foragerWorkers.Values)RemoveForager(w);foragerWorkers.Clear();if(foragerBody)Object.Destroy(foragerBody);if(fruitMaterial)Object.Destroy(fruitMaterial);lastForagerTime=-1;}
 }
}
