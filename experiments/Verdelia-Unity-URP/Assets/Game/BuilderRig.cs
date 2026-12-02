using System;
using System.Collections.Generic;
using UnityEngine;
using Verdelia;
using UMesh=UnityEngine.Mesh;
namespace Verdelia3D {
 internal sealed partial class PorterRig {
  readonly Porter builderPosition=new Porter();
  Transform builderHandle;
  UMesh builderGrip;
  internal void EquipBuilder(UMesh tool,Material material,Color skin){
   root.name="Bâtisseur articulé";
   var handle=new GameObject("Maillet").transform;
   builderHandle=handle;
   handle.SetParent(bones[RightArm+2],false);
   handle.localPosition=new Vector3(0,-.013f,-.005f);
   handle.localRotation=Quaternion.Euler(90,0,0);
   handle.gameObject.AddComponent<MeshFilter>().sharedMesh=tool;
   handle.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
   var fingers=new Form();
   for(int i=0;i<3;i++)fingers.Tube(skin,11,0,0,R(-.012f+i*.008f,.012f,.011f,0),R(-.006f+i*.008f,.012f,.011f,0));
   builderGrip=fingers.Finish(false);
   var grip=new GameObject("Doigts autour du manche");grip.transform.SetParent(handle,false);
   grip.AddComponent<MeshFilter>().sharedMesh=builderGrip;grip.AddComponent<MeshRenderer>().sharedMaterial=material;
  }
  internal bool MalletInPalm(){
   if(builderHandle==null)return false;
   var skin=root.GetComponent<SkinnedMeshRenderer>();var baked=new UMesh();skin.BakeMesh(baked);
   var points=baked.vertices;var weights=skin.sharedMesh.boneWeights;var bounds=new Bounds();bool found=false;
   for(int i=0;i<points.Length;i++)if(weights[i].boneIndex0==RightArm+2&&weights[i].weight0>.9f){if(!found){bounds=new Bounds(points[i],Vector3.zero);found=true;}else bounds.Encapsulate(points[i]);}
   UnityEngine.Object.Destroy(baked);return found&&bounds.Contains(root.InverseTransformPoint(builderHandle.position));
  }
  internal void Build(Building site,int slot,float elapsed,float dt){
   float approach=Mathf.Clamp01(elapsed/3);
   float departure=Mathf.Clamp01(elapsed-(float)site.ConstructionTotal);
   builderPosition.X=site.X+.05f+slot*.9f;
   builderPosition.Y=site.Y+.12f+approach*.4f-departure*.4f;
   Update(builderPosition,dt);
   float active=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed-3))*(1-Mathf.SmoothStep(0,1,departure*3));
   if(active<=0)return;
   heading=Mathf.MoveTowardsAngle(heading,slot==0?90:270,dt*270);
   root.rotation=Quaternion.Euler(0,heading,0);
   float t=elapsed*1.1f+slot*.43f+(site.X*7+site.Y*11)%9*.13f;
   float cycle=Mathf.Repeat(t,1);
   // Three strikes, then a short inspection; simulation duration is unchanged.
   float rest=Pilot?Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.05f,3.3f,Mathf.Repeat(t,4.2f)))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.95f,4.2f,Mathf.Repeat(t,4.2f)))):0;
   float lift=cycle<.65f?Mathf.SmoothStep(0,1,cycle/.65f):1-Mathf.SmoothStep(0,1,(cycle-.65f)/.22f);
   float low=(Mathf.Sin(t*.63f)+1)*.5f;
   if(Pilot){lift*=1-rest;low*=1-rest;}
   bones[Pelvis].localPosition=pivots[0]+new Vector3(0,-active*(.018f+.022f*low),0);
   bones[Chest].localRotation=Quaternion.Euler(active*(21+18*low-7*lift),active*4,0);
   bones[Head].localRotation=Quaternion.Euler(active*(-9+7*low),0,0);
   for(int i=0;i<2;i++){
    int leg=i==0?LeftLeg:RightLeg;
    bones[leg].localRotation=Quaternion.Euler(-active*(13+9*low),0,0);
    bones[leg+1].localRotation=Quaternion.Euler(active*(25+18*low),0,0);
    bones[leg+2].localRotation=Quaternion.Euler(-active*(12+9*low),0,0);
   }
   bones[RightArm].localRotation=Quaternion.Euler(active*(-48-55*lift),0,active*-5);
   bones[RightArm+1].localRotation=Quaternion.Euler(active*(-26-47*lift),0,0);
   bones[LeftArm].localRotation=Quaternion.Euler(active*-37,0,active*8);
   bones[LeftArm+1].localRotation=Quaternion.Euler(active*-48,0,0);
   if(Pilot){
    bones[Chest].localRotation*=Quaternion.Euler(-12*rest,-4*lift,2*lift);
    bones[Head].localRotation*=Quaternion.Euler(-8*rest,14*rest,0);
    bones[RightArm+2].localRotation=Quaternion.Euler(-8*lift,0,0);
   }
  }
  internal static UMesh BuilderBody(int age,int slot){
   var body=Body(age,slot);var colors=body.colors;var materials=new List<Vector3>();body.GetUVs(1,materials);
   for(int i=0;i<colors.Length;i++){
    if(Mathf.RoundToInt(materials[i].z)==5)
     colors[i]=Color.Lerp(colors[i],slot%2==0?(Color)new Color32(137,104,65,255):new Color32(117,124,101,255),.35f);
   }
   body.colors=colors;body.name="Tenue de bâtisseur";return body;
  }
  internal static UMesh Mallet(){
   var b=new Form();
   b.Tube(new Color32(128,88,49,255),1,0,0,R(-.025f,.007f,.007f,0),R(.105f,.007f,.007f,0));
   b.Tube(new Color32(91,70,48,255),1,0,0,R(.075f,.033f,.019f,0),R(.113f,.033f,.019f,0));
   return b.Finish(false);
  }
 }
 public sealed partial class Renderer {
  internal bool ArticulatedBuilders=true;
  internal int BuilderCount=>builderSites.Count*2;
  internal bool BuilderToolsHeld {get{foreach(var crew in builderSites.Values)foreach(var person in crew.People)if(!person.MalletInPalm())return false;return builderSites.Count>0;}}
  sealed class Crew {
   internal readonly PorterRig[] People=new PorterRig[2];
   internal float Exit=-1;
  }
  readonly Dictionary<Building,Crew> builderSites=new Dictionary<Building,Crew>();
  readonly List<Building> finishedSites=new List<Building>();
  readonly Dictionary<int,UMesh> builderBodies=new Dictionary<int,UMesh>();
  UMesh builderMallet;
  readonly UMesh[] emptyCargo=new UMesh[4];
  void ClearBuilders(){
   foreach(var crew in builderSites.Values)foreach(var person in crew.People)person.Dispose();
   builderSites.Clear();
   foreach(var mesh in builderBodies.Values)UnityEngine.Object.Destroy(mesh);
   builderBodies.Clear();if(builderMallet)UnityEngine.Object.Destroy(builderMallet);
  }
  internal void SyncBuilders(World world,float remainder=0){
   if(!ArticulatedBuilders){if(builderSites.Count>0)ClearBuilders();return;}
   if(!builderMallet)builderMallet=PorterRig.Mallet();
   foreach(var site in world.Data.Buildings){
    if(!site.UnderConstruction||builderSites.ContainsKey(site))continue;
    var crew=new Crew();
    for(int slot=0;slot<2;slot++){
     int variant=CharacterWardrobe.Variant(site.X,site.Y,slot),key=world.BuildingEra(site)*6+variant;UMesh mesh;
     if(!builderBodies.TryGetValue(key,out mesh)){mesh=PorterRig.BuilderBody(key/6,variant);builderBodies.Add(key,mesh);}
     crew.People[slot]=new PorterRig(root,solid,mesh,emptyCargo);
     crew.People[slot].EquipBuilder(builderMallet,solid,CharacterWardrobe.Skin(variant));
    }
    builderSites.Add(site,crew);
   }
   finishedSites.Clear();
   foreach(var pair in builderSites){
    Building site=pair.Key;Crew crew=pair.Value;
    float elapsed=(float)(site.ConstructionTotal-site.ConstructionRemaining)+remainder;
    if(!site.UnderConstruction){
     if(crew.Exit<0)crew.Exit=Time.unscaledTime;
     elapsed=(float)site.ConstructionTotal+Time.unscaledTime-crew.Exit;
     if(Time.unscaledTime-crew.Exit>=1.4f){finishedSites.Add(site);continue;}
    }
    for(int slot=0;slot<2;slot++){crew.People[slot].Pilot=world.BuildingEra(site)==0;crew.People[slot].Build(site,slot,elapsed,Time.unscaledDeltaTime);}
   }
   foreach(var site in finishedSites){foreach(var person in builderSites[site].People)person.Dispose();builderSites.Remove(site);}
  }
 }
}
