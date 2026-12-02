using System;
using System.Collections.Generic;
using UnityEngine;
using Verdelia;
using UMesh=UnityEngine.Mesh;

namespace Verdelia3D {
 // Heights and bone pivots are in map units. Forward is local +Z.
 internal sealed partial class PorterRig {
  const int Pelvis=0,Chest=1,Head=2,LeftLeg=3,RightLeg=6,LeftArm=9,RightArm=12;
  readonly Transform root;
  readonly Transform[] bones=new Transform[15];
  readonly Transform parcel;
  readonly MeshFilter parcelFilter; readonly UMesh[] cargoModels;

  Vector2 last;
  float phase,heading,desiredHeading,motion,load,transfer;
  bool wasCarrying;
  bool placed;
  int resource=-1;
  internal bool Pilot;
  float handling=1;
  bool picking;
  internal bool CargoVisible=>parcel.gameObject.activeSelf;
  internal bool HandsSupportCargo {
   get {
    float width=resource==0?.078f:resource==2?.085f:.075f;
    for(int s=0;s<2;s++){
     var target=bones[Chest].TransformPoint(new Vector3(s==0?-width:width,-.002f,.095f));
     if(Vector3.Distance(bones[(s==0?LeftArm:RightArm)+2].position,target)>.004f)return false;
    }
    return true;
   }
  }
  static readonly Vector3[] pivots={
   new Vector3(0,.265f,0),new Vector3(0,.32f,0),new Vector3(0,.447f,0),
   new Vector3(-.035f,.266f,0),new Vector3(-.035f,.149f,.005f),new Vector3(-.035f,.044f,0),
   new Vector3(.035f,.266f,0),new Vector3(.035f,.149f,.005f),new Vector3(.035f,.044f,0),
   new Vector3(-.072f,.407f,0),new Vector3(-.086f,.337f,0),new Vector3(-.086f,.268f,.009f),
   new Vector3(.072f,.407f,0),new Vector3(.086f,.337f,0),new Vector3(.086f,.268f,.009f)};
  static readonly int[] parents={-1,0,1,0,3,4,0,6,7,1,9,10,1,12,13};
  static readonly string[] names={"Bassin","Buste","Tête","Cuisse G","Genou G","Pied G","Cuisse D","Genou D","Pied D","Bras G","Coude G","Main G","Bras D","Coude D","Main D"};

  internal PorterRig(Transform parent,Material material,UMesh body,UMesh[] cargo){
   root=new GameObject("Porteur articulé").transform;root.SetParent(parent,false);
   for(int i=0;i<bones.Length;i++){
    var bone=new GameObject(names[i]).transform;bones[i]=bone;
    bone.SetParent(parents[i]<0?root:bones[parents[i]],false);
    bone.localPosition=pivots[i]-(parents[i]<0?Vector3.zero:pivots[parents[i]]);
   }
   var skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
   skin.sharedMaterial=material;skin.sharedMesh=body;skin.bones=bones;skin.rootBone=bones[Pelvis];
   skin.localBounds=new Bounds(new Vector3(0,.28f,0),new Vector3(.52f,.8f,.6f));
   parcel=new GameObject("Charge").transform;parcel.SetParent(bones[Chest],false);
   parcel.localPosition=new Vector3(0,.018f,.082f);
   cargoModels=cargo;parcelFilter=parcel.gameObject.AddComponent<MeshFilter>();
   parcel.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
  }
  internal void Dispose(){if(builderGrip)UnityEngine.Object.Destroy(builderGrip);UnityEngine.Object.Destroy(root.gameObject);}
  // Contact, compression, passing foot, push-off and swing, sampled over one stride.
  static readonly float[] thigh={-24,-17,-5,12,22,10,-14,-29,-24};
  static readonly float[] knee={8,20,13,8,24,55,49,19,8};
  static readonly float[] foot={4,-4,-7,-15,-25,-12,2,9,4};
  static readonly float[] loadedThigh={-18,-15,-6,6,16,9,-8,-19,-18};
  static readonly float[] loadedKnee={11,24,18,10,19,39,32,16,11};
  static readonly float[] loadedFoot={2,-2,-6,-11,-17,-8,1,5,2};
  static float Sample(float[] keys,float t){
   float f=Mathf.Repeat(t,1)*8;int i=(int)f;
   return Mathf.Lerp(keys[i],keys[i+1],Mathf.SmoothStep(0,1,f-i));
  }
  internal void Update(Porter p,float dt,Vector2? display=null){
   var pos=display??new Vector2((float)p.X,(float)p.Y);
   bool carrying=p.Amount>0&&(p.Phase==2||p.Phase==3);
   if(Pilot&&placed){
    if(carrying!=wasCarrying){handling=0;picking=carrying;}
    handling=Mathf.Min(1,handling+Mathf.Max(0,dt)/.75f);
    // Hold the presentation during handling, then catch up without changing simulation.
    if(handling<1)pos=last;
    else pos=Vector2.Lerp(last,pos,1-Mathf.Exp(-Mathf.Max(0,dt)*12));
   }
   if(!placed)phase=Mathf.Repeat(pos.x*.73f+pos.y*.37f,1);
   var delta=placed?pos-last:Vector2.zero;
   float distance=delta.magnitude;
   if(placed&&carrying!=wasCarrying)transfer=1;
   wasCarrying=carrying;transfer=Mathf.Max(0,transfer-dt*1.8f);
   load=placed?Mathf.MoveTowards(load,carrying?1:0,dt*6):(carrying?1:0);
   if(distance>.00001f)desiredHeading=Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg;
   float old=heading;heading=Mathf.MoveTowardsAngle(heading,desiredHeading,dt*390);
   float pivot=Mathf.Abs(Mathf.DeltaAngle(old,heading));
   phase=Mathf.Repeat(phase+distance/Mathf.Lerp(.34f,.25f,load)+pivot/600,1);
   motion=Mathf.MoveTowards(motion,distance>.00001f||pivot>.2f?1:0,dt*7);
   root.SetPositionAndRotation(new Vector3(pos.x,Landscape.Height(pos.x,pos.y),pos.y),Quaternion.Euler(0,heading,0));
   float wave=Mathf.Sin(phase*2*Mathf.PI)*motion;
   bones[Pelvis].localPosition=pivots[0]+new Vector3(.006f*wave,-.009f*Mathf.Abs(wave),0);
   bones[Pelvis].localRotation=Quaternion.Euler(0,5*wave,3*wave);
   bones[Chest].localRotation=Quaternion.Euler(3+11*load,-10*wave,-5*wave);
   bones[Head].localRotation=Quaternion.Euler(-3-8*load,4*wave,2*wave);
   float breath=Mathf.Sin(Time.time*2.1f+phase*6)*(1-motion);
   float reach=Mathf.Sin(transfer*Mathf.PI);
   bones[Chest].localRotation*=Quaternion.Euler(breath*1.8f+reach*19,0,0);
   bones[Head].localRotation*=Quaternion.Euler(-reach*12,Mathf.Sin(Time.time*.65f+phase*9)*(1-motion)*12,0);
   for(int s=0;s<2;s++){
    int leg=s==0?LeftLeg:RightLeg,arm=s==0?LeftArm:RightArm;
    float t=phase+s*.5f;
    float hip=Mathf.Lerp(Sample(thigh,t),Sample(loadedThigh,t),load)*motion;
    float bend=3+Mathf.Lerp(Sample(knee,t),Sample(loadedKnee,t),load)*motion;
    bones[leg].localRotation=Quaternion.Euler(hip,0,0);
    bones[leg+1].localRotation=Quaternion.Euler(bend,0,0);
    bones[leg+2].localRotation=Quaternion.Euler(-hip-bend+Mathf.Lerp(Sample(foot,t),Sample(loadedFoot,t),load)*motion,0,0);
    bones[arm].localRotation=Quaternion.Euler(Mathf.Lerp(-hip*.76f,-13,load),0,0);
    bones[arm+1].localRotation=Quaternion.Euler(Mathf.Lerp(-13-Mathf.Max(0,hip)*.35f,-83,load),0,0);
    if(s==1){float gesture=Mathf.Pow(Mathf.Max(0,Mathf.Sin(Time.time*.65f+phase*6)),8)*(1-motion)*(1-load);bones[arm].localRotation*=Quaternion.Euler(-25*gesture,0,0);bones[arm+1].localRotation*=Quaternion.Euler(-45*gesture,0,0);}
   }
   bool visible=Pilot&&handling<1?(picking?handling>=.35f:handling<.65f):carrying;
   parcel.gameObject.SetActive(visible);
   if(resource!=p.Resource&&!(Pilot&&handling<1&&!picking)){
    resource=p.Resource;
    parcelFilter.sharedMesh=cargoModels[Mathf.Clamp(resource,0,cargoModels.Length-1)];
   }
   last=pos;placed=true;
   if(Pilot)RefinePose(visible,wave,breath);
  }

  void RefinePose(bool carrying,float wave,float breath){
   // Counter-rotation keeps the head and the load steadier than the hips.
   bones[Chest].localRotation=Quaternion.Euler(3+7*load+breath,-5*wave,-2*wave);
   bones[Head].localRotation=Quaternion.Euler(-3-6*load,2*wave,wave);
   if(handling<1){
    float bend=Mathf.Sin(handling*Mathf.PI);
    bones[Pelvis].localPosition=pivots[0]+new Vector3(0,-.045f*bend,0);
    bones[Chest].localRotation=Quaternion.Euler(8+30*bend,0,0);
    bones[Head].localRotation=Quaternion.Euler(-12*bend,0,0);
    for(int s=0;s<2;s++){
     int leg=s==0?LeftLeg:RightLeg;
     bones[leg].localRotation=Quaternion.Euler(-20*bend,0,0);
     bones[leg+1].localRotation=Quaternion.Euler(40*bend,0,0);
     bones[leg+2].localRotation=Quaternion.Euler(-20*bend,0,0);
    }
   }
   parcel.localPosition=new Vector3(0,.008f,.105f);
   parcel.localRotation=resource==0?Quaternion.Euler(0,0,90):Quaternion.identity;
   if(!carrying&&handling>=1)return;
   float width=resource==0?.078f:resource==2?.085f:.075f;
   for(int s=0;s<2;s++){
    int arm=s==0?LeftArm:RightArm;
    var target=bones[Chest].TransformPoint(new Vector3(s==0?-width:width,-.002f,.095f));
    ReachHand(arm,target);
   }
  }
  void ReachHand(int arm,Vector3 target){
   var shoulder=bones[arm];var elbow=bones[arm+1];var hand=bones[arm+2];
   Vector3 start=shoulder.position,delta=target-start;
   float upper=Vector3.Distance(start,elbow.position),lower=Vector3.Distance(elbow.position,hand.position);
   float distance=Mathf.Clamp(delta.magnitude,.01f,upper+lower-.0001f);
   var direction=delta.normalized;
   var bend=Vector3.ProjectOnPlane(-root.up,direction).normalized;
   float along=(upper*upper-lower*lower+distance*distance)/(2*distance);
   var joint=start+direction*along+bend*Mathf.Sqrt(Mathf.Max(0,upper*upper-along*along));
   shoulder.rotation=Quaternion.FromToRotation(elbow.position-start,joint-start)*shoulder.rotation;
   elbow.rotation=Quaternion.FromToRotation(hand.position-elbow.position,target-elbow.position)*elbow.rotation;
  }

  internal static UMesh Body(int age,int slot){
   var b=new Form();
   slot=Math.Abs(slot)%6;
   Color skin=CharacterWardrobe.Skin(slot),shirt=CharacterWardrobe.Cloth(age,slot);
   Color pants=Color.Lerp(new Color32(92,80,64,255),shirt,.22f),boot=new Color32(73,55,41,255),hair=CharacterWardrobe.Hair(slot);
   b.Tube(shirt,5,0,0, R(.245f,.061f,.039f,0),R(.277f,.067f,.041f,0),R(.312f,.054f,.035f,0,1,.35f),R(.365f,.066f,.043f,1),R(.393f,.076f,.043f,1),R(.41f,.072f,.038f,1),R(.426f,.032f,.025f,1));
   b.Tube(boot,10,0,0,R(.299f,.057f,.038f,0),R(.31f,.057f,.038f,0));
   b.Tube(skin,11,0,.002f,R(.423f,.021f,.021f,1),R(.455f,.019f,.019f,2),R(.464f,.023f,.025f,2),R(.474f,.03f,.034f,2),R(.498f,.036f,.037f,2),R(.524f,.034f,.034f,2),R(.54f,.02f,.021f,2));
   b.Tube(hair,12,0,-.003f,R(.509f,.036f,.036f,2),R(.531f,.035f,.033f,2),R(.543f,.024f,.024f,2),R(.547f,.007f,.008f,2));
   if(slot==1||slot==4)b.Tube(hair,12,0,-.026f,R(.444f,.022f,.015f,2),R(.482f,.033f,.019f,2),R(.524f,.032f,.019f,2));
   if(slot==2||slot==5)b.Tube(hair,12,0,.018f,R(.448f,.009f,.01f,2),R(.472f,.024f,.023f,2),R(.482f,.027f,.018f,2));
   if(slot==3){b.Tube(shirt,5,0,-.003f,R(.514f,.038f,.038f,2),R(.525f,.039f,.038f,2));}
   if(age>=4&&slot%2==0)b.Tube(shirt,5,0,-.006f,R(.524f,.042f,.043f,2),R(.535f,.039f,.038f,2),R(.558f,.029f,.028f,2));
   b.Tube(skin,11,0,.034f,R(.481f,.006f,.005f,2),R(.49f,.008f,.011f,2),R(.502f,.004f,.004f,2));
   for(int s=0;s<2;s++){
    float side=s==0?-1:1;int l=s==0?LeftLeg:RightLeg,a=s==0?LeftArm:RightArm;
    b.Tube(pants,5,side*.035f,0,R(.044f,.014f,.015f,l+1),R(.085f,.019f,.022f,l+1),R(.115f,.023f,.026f,l+1),R(.15f,.022f,.024f,l,l+1,.55f),R(.194f,.027f,.03f,l),R(.24f,.031f,.034f,l),R(.273f,.031f,.034f,l,0,.35f));
    b.Tube(boot,10,side*.035f,.012f,R(.004f,.021f,.039f,l+2),R(.017f,.023f,.043f,l+2),R(.034f,.021f,.036f,l+2),R(.052f,.018f,.021f,l+1,l+2,.6f),R(.074f,.019f,.02f,l+1));
    b.Tube(shirt,5,side*.08f,0,R(.334f,.019f,.021f,a,a+1,.5f),R(.359f,.022f,.023f,a),R(.393f,.026f,.027f,a),R(.411f,.025f,.025f,a,1,.25f),R(.42f,.013f,.015f,a,1,.45f));
    b.Tube(skin,11,side*.086f,.004f,R(.247f,.011f,.012f,a+2),R(.259f,.014f,.017f,a+2),R(.277f,.011f,.012f,a+1,a+2,.5f),R(.309f,.016f,.019f,a+1),R(.337f,.018f,.019f,a,a+1,.6f));
    b.Tube(hair,12,side*.014f,.035f,R(.498f,.004f,.0025f,2),R(.502f,.005f,.003f,2));
   }
   // Diagonal leather carrying strap across the tunic.
   b.Strap(boot);
   if(slot%2==1)b.Tube(boot,10,.056f,.024f,R(.246f,.023f,.014f,0),R(.291f,.023f,.014f,0));
   return b.Finish(true);
  }
  struct Ring {internal float h,w,d,blend;internal int a,b;}
  static Ring R(float h,float w,float d,int a,int b=0,float blend=0){return new Ring{h=h,w=w,d=d,a=a,b=b,blend=blend};}
  internal static UMesh Cargo(int type){
   var b=new Form();Color wood=new Color32(108,68,37,255),cut=new Color32(218,181,116,255);
   if(type==0){
    for(int i=0;i<3;i++){
     float x=(i-1)*.055f;
     b.Tube(wood,1,x,0,R(-.09f,.026f,.025f,0),R(.09f,.026f,.025f,0));
     b.Tube(cut,1,x,0,R(.09f,.023f,.022f,0),R(.093f,.023f,.022f,0));
    }
    b.Tube(new Color32(190,169,116,255),10,0,0,R(-.006f,.087f,.029f,0),R(.006f,.087f,.029f,0));
   }else if(type==1){
    for(int i=0;i<3;i++)b.Tube(new Color32((byte)(139+i*13),(byte)(140+i*12),(byte)(133+i*10),255),9,(i-1)*.047f,i==1?.016f:0,R(-.035f,.022f,.025f,0),R(-.012f,.039f,.035f,0),R(.025f,.031f,.029f,0),R(.05f,.009f,.012f,0));
   }else if(type==2){
    b.Tube(new Color32(163,116,61,255),1,0,0,R(-.055f,.052f,.035f,0),R(.025f,.092f,.056f,0));
    for(int i=0;i<4;i++)b.Tube(cut,1,0,0,R(-.04f+i*.021f,.06f+i*.009f,.04f+i*.004f,0),R(-.035f+i*.021f,.06f+i*.009f,.04f+i*.004f,0));
    for(int i=0;i<5;i++)b.Tube(i%2==0?new Color32(181,63,36,255):new Color32(111,145,49,255),0,(i-2)*.031f,0,R(.018f,.01f,.012f,0),R(.04f,.021f,.021f,0),R(.056f,.009f,.008f,0));
   }else{
    for(int i=0;i<2;i++){
     float x=(i==0?-.038f:.038f);
     b.Tube(wood,1,x,0,R(-.085f,.009f,.009f,0),R(.07f,.009f,.009f,0));
     b.Tube(new Color32(102,113,118,255),9,x,0,R(.035f,.04f,.018f,0),R(.068f,.043f,.021f,0),R(.075f,.032f,.014f,0));
    }
   }
   return b.Finish(false);
  }
  sealed class Form {
   readonly List<Vector3> v=new List<Vector3>(),uv=new List<Vector3>();
   readonly List<Color> colors=new List<Color>();readonly List<int> tris=new List<int>();
   readonly List<BoneWeight> weights=new List<BoneWeight>();
   void Point(Vector3 p,Color c,int layer,Ring r){
    v.Add(p);colors.Add(c);uv.Add(new Vector3((p.x+p.z*.35f)*7,p.y*7,layer));
    weights.Add(new BoneWeight{boneIndex0=r.a,boneIndex1=r.b,weight0=1-r.blend,weight1=r.blend});
   }
   internal void Tube(Color c,int layer,float x,float z,params Ring[] rings){
    const int n=16;int start=v.Count;
    for(int row=0;row<rings.Length;row++){
     Ring r=rings[row];
     for(int i=0;i<n;i++){
      float theta=i*Mathf.PI*2/n;
      Point(new Vector3(x+r.w*Mathf.Cos(theta),r.h,z+r.d*Mathf.Sin(theta)),c,layer,r);
      if(row==0)continue;
      int a=start+(row-1)*n+i,b=start+(row-1)*n+(i+1)%n;
      tris.Add(a);tris.Add(a+n);tris.Add(b);tris.Add(b);tris.Add(a+n);tris.Add(b+n);
     }
    }
    Cap(start,n,true);Cap(start+(rings.Length-1)*n,n,false);
   }
   void Cap(int first,int n,bool bottom){
    for(int i=1;i<n-1;i++){tris.Add(first);tris.Add(first+(bottom?i:i+1));tris.Add(first+(bottom?i+1:i));}
   }
   internal void Strap(Color c){
    for(int i=0;i<8;i++){
     float t=i/7f,x=Mathf.Lerp(-.047f,.046f,t),y=Mathf.Lerp(.417f,.302f,t);
     Ring r=R(y,0,0,1,0,t*t);int j=v.Count;
     float z=.034f+.011f*Mathf.Sin(t*Mathf.PI);
     Point(new Vector3(x-.005f,y,z),c,10,r);Point(new Vector3(x+.005f,y,z),c,10,r);
     if(i>0){tris.Add(j-2);tris.Add(j-1);tris.Add(j);tris.Add(j);tris.Add(j-1);tris.Add(j+1);}
    }
   }
   internal UMesh Finish(bool skinned){
    var mesh=new UMesh{name=skinned?"Porteur articulé":"Colis lié"};
    mesh.SetVertices(v);mesh.SetTriangles(tris,0);mesh.SetColors(colors);mesh.SetUVs(1,uv);
    if(skinned){
     var bind=new Matrix4x4[pivots.Length];for(int i=0;i<bind.Length;i++)bind[i]=Matrix4x4.Translate(-pivots[i]);
     mesh.bindposes=bind;mesh.boneWeights=weights.ToArray();
    }
    mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
   }
  }
 }

 public sealed partial class Renderer {
  internal bool ArticulatedPorters=true;
  readonly Dictionary<Porter,PorterRig> rigs=new Dictionary<Porter,PorterRig>();
  readonly List<Porter> departed=new List<Porter>();
  readonly UMesh[] porterBodies=new UMesh[6],cargoMeshes=new UMesh[4];
  int costumeAge=-1;
  internal PorterRig CargoProof(Porter p){
   if(!porterBodies[0])porterBodies[0]=PorterRig.Body(0,0);
   for(int i=0;i<4;i++)if(!cargoMeshes[i])cargoMeshes[i]=PorterRig.Cargo(i);
   var rig=new PorterRig(root,solid,porterBodies[0],cargoMeshes);rig.Pilot=true;rig.Update(p,.016f);return rig;
  }
  void ClearRigs(){ClearResidents();
   foreach(var rig in rigs.Values)rig.Dispose();
   rigs.Clear();
   for(int i=0;i<porterBodies.Length;i++)if(porterBodies[i])UnityEngine.Object.Destroy(porterBodies[i]);
   for(int i=0;i<4;i++)if(cargoMeshes[i])UnityEngine.Object.Destroy(cargoMeshes[i]);
  }
  internal bool SyncPorters(World world,float alpha=1){
   if(!ArticulatedPorters){if(rigs.Count>0)ClearRigs();return false;}
   if(costumeAge!=world.Data.Age){ClearRigs();costumeAge=world.Data.Age;}
   var porters=world.Data.Porters;
   foreach(var p in porters){
    PorterRig rig;
    if(!rigs.TryGetValue(p,out rig)){
     int slot=CharacterWardrobe.Variant(p.DepotX,p.DepotY,p.Slot);
     if(!porterBodies[slot])porterBodies[slot]=PorterRig.Body(costumeAge,slot);
     for(int i=0;i<4;i++)if(!cargoMeshes[i])cargoMeshes[i]=PorterRig.Cargo(i);
     rig=new PorterRig(root,solid,porterBodies[slot],cargoMeshes);rigs.Add(p,rig);
    }
    rig.Pilot=world.Data.Age==0;
    rig.Update(p,Time.unscaledDeltaTime,DisplayPosition(p,alpha));
   }
   if(rigs.Count!=porters.Count){
    departed.Clear();foreach(var p in rigs.Keys)if(!porters.Contains(p))departed.Add(p);
    foreach(var p in departed){rigs[p].Dispose();rigs.Remove(p);}
   }
   return true;
  }
 }
}
