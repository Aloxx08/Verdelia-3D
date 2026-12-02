using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Verdelia;
using Color=System.Drawing.Color;

namespace Verdelia3D {
 internal static class SoftRealism {
  internal static bool Enabled=Array.IndexOf(Environment.GetCommandLineArgs(),"-originalLook")<0;
  // The starting clearing is the study area. Simulation, resources and collision stay unchanged.
  internal static bool Study(float x,float y)=>Enabled&&x>=4&&x<18&&y>=4&&y<20;
  static float Seed(float x,float y){double n=Math.Sin(x*127.1+y*311.7)*43758.5453;return (float)(n-Math.Floor(n));}
  internal static void Configure(UnityEngine.Camera camera,Light sun){
   if(!Enabled)return;
   sun.transform.rotation=Quaternion.LookRotation(new Vector3(22,-35,25));sun.shadowStrength=.72f;sun.shadowNormalBias=.045f;
   camera.GetUniversalAdditionalCameraData().renderPostProcessing=true;
   var holder=camera.gameObject.AddComponent<SoftRealisticCamera>();
   holder.Profile=ScriptableObject.CreateInstance<VolumeProfile>();
   var volume=camera.gameObject.AddComponent<Volume>();volume.isGlobal=true;volume.priority=20;volume.sharedProfile=holder.Profile;
   var color=holder.Profile.Add<ColorAdjustments>(true);color.postExposure.Override(.12f);color.contrast.Override(4);color.saturation.Override(-5);
   color.colorFilter.Override(new UnityEngine.Color(1,.98f,.93f));
  }
  internal static V3 RoadPoint(float x,float y,float z){
   if(!Study(x,y))return new V3(x,y,z);
   // Continuous across tile edges, so adjoining cells cannot develop cracks.
   float fade=Mathf.Clamp01(Mathf.Min(Mathf.Min(x-4,18-x),Mathf.Min(y-4,20-y)));
   return new V3(x+fade*(.027f*Mathf.Sin(y*9)+.012f*Mathf.Sin(x*7+y*11)),y+fade*(.027f*Mathf.Sin(x*9)+.012f*Mathf.Sin(y*8+x*7)),z);
  }
  internal static void Meadow(Mesh m,int x,int y){
   if(!Study(x,y)||World.Water(x,y)||Landscape.Slope(x,y)>.5f)return;
   float patch=Mathf.PerlinNoise(x*.36f+17,y*.36f+9);
   if(patch<.46f)return;
   m.Ox=m.Oy=m.Oz=m.Angle=0;m.FollowTerrain=true;m.Material=6;
   int clumps=5+(int)(patch*9);
   float centreX=x+.25f+Seed(x+19,y)*.5f,centreY=y+.25f+Seed(x,y+31)*.5f;
   for(int i=0;i<clumps;i++){
    float px=centreX+(Seed(x+i*7,y)-.5f)*.42f,py=centreY+(Seed(y+i*3,x)-.5f)*.42f;
    float height=.08f+Seed(x+i,y+3)*.14f;
    var green=Color.FromArgb(99+(int)(Seed(x,i)*25),118+(int)(Seed(y,i)*25),57+(int)(Seed(i,x+y)*20));
    for(int j=0;j<5;j++){
     float angle=j*2.4f+i,dx=Mathf.Cos(angle)*.018f,dy=Mathf.Sin(angle)*.018f;
     var root=new V3(px+dx,py+dy,.008f);var mid=root+new V3(dx*.7f,dy*.7f,height*.6f);var tip=root+new V3(dx*1.7f,dy*1.7f,height);
     var side=new V3(-dy*.32f,dx*.32f,0);
     m.Quad(root-side,root+side,mid+side*.5f,mid-side*.5f,green);m.Tri(mid-side*.5f,mid+side*.5f,tip,green);
    }
    if(i<2&&Seed(x+9,y)>.68f){m.Material=7;var flower=Color.FromArgb(222,211,164);m.LowSphere(px,py,height,.019f,.019f,.009f,flower);m.Material=6;}
   }
   m.Material=0;m.FollowTerrain=false;
  }
  internal static void Foliage(Mesh m,V3 center,float rx,float ry,float rz,Color color,float seed){
   // Small inner crown plus separate folded leaf groups break the balloon silhouette.
   m.OriginalLeafCluster(center,rx*.65f,ry*.65f,rz*.65f,color,seed);
   for(int i=0;i<24;i++){
    float angle=i*2.39996f+seed,z=Seed(i,seed)*1.8f-.9f,radial=Mathf.Sqrt(1-z*z);
    var direction=new V3(Mathf.Cos(angle),Mathf.Sin(angle),0);var side=new V3(-direction.Y,direction.X,0);
    var point=center+new V3(direction.X*rx*radial,direction.Y*ry*radial,z*rz);
    float length=rx*(.28f+Seed(seed,i)*.24f),width=length*.35f;
    V3 end=point+direction*length+new V3(0,0,-length*.17f),mid=(point+end)*.5f,ridge=mid+new V3(0,0,width*.4f);
    float shade=.83f+Seed(i+5,seed)*.39f;
    var tint=Color.FromArgb(Math.Min(255,(int)(color.R*shade)),Math.Min(255,(int)(color.G*shade)),Math.Min(255,(int)(color.B*shade)));
    m.Tri(point,mid-side*width,ridge,tint);m.Tri(mid-side*width,end,ridge,tint);m.Tri(ridge,end,mid+side*width,tint);m.Tri(ridge,mid+side*width,point,tint);
   }
  }
 }
 internal sealed class SoftRealisticCamera:MonoBehaviour {
  internal VolumeProfile Profile;
  void OnDestroy(){if(Profile!=null){foreach(var component in Profile.components)Destroy(component);Destroy(Profile);}}
 }
 public sealed partial class Mesh {
  public void LeafCluster(V3 center,float rx,float ry,float rz,Color color,float seed){
   if(SoftRealism.Study(Ox,Oy))SoftRealism.Foliage(this,center,rx,ry,rz,color,seed);
   else OriginalLeafCluster(center,rx,ry,rz,color,seed);
  }
 }
}
