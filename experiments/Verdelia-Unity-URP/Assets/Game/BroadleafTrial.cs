using System;
using System.Drawing;
using Verdelia;
using UnityEngine;

namespace Verdelia3D {
 internal static class BroadleafTrial {
  internal const int X=10,Y=12;
  internal static readonly float Px=X+.22f+Landscape.Seed(X+21,Y)*.56f;
  internal static readonly float Py=Y+.22f+Landscape.Seed(X,Y+17)*.56f;
  internal static readonly float Height=1.25f+(X+Y)%3*.3f;
  internal static bool Enabled=true;

  static float Next(System.Random random){return (float)random.NextDouble();}
  static V3 Radial(float a){return new V3((float)Math.Cos(a),(float)Math.Sin(a),0);}
  static System.Drawing.Color LeafColor(float light) {
   return System.Drawing.Color.FromArgb((int)(65+49*light),(int)(91+44*light),(int)(39+22*light));
  }
  internal static Mesh Generate(bool near) {
   var mesh=new Mesh{Ox=Px,Oy=Py,Oz=Landscape.Height(Px,Py)};
   var bark=System.Drawing.Color.FromArgb(105,84,60);
   float h=Height;
   V3 fork=new V3(.035f*h,-.02f*h,.4f*h);
   mesh.Material=14;
   mesh.Taper(new V3(0,0,0),fork,.055f*h,.031f*h,bark,near?10:6);
   for(int i=0;i<5;i++)mesh.Taper(fork*.26f,Radial(i*1.25f)*(.115f*h),.03f*h,.006f*h,bark,5);
   var layout=new System.Random(3412);
   for(int i=0;i<10;i++){
    float tier=i/9f,angle=i*2.4f+Next(layout)*.31f;
    V3 outward=Radial(angle),side=Radial(angle+1.571f);
    V3 end=outward*(h*(.31f-.23f*tier))+new V3(.025f*h,0,h*(.62f+.31f*tier));
    V3 elbow=fork+(end-fork)*.55f+outward*(.04f*h);
    mesh.Material=14;
    mesh.Taper(fork,elbow,h*.022f,h*.012f,bark,near?7:4);
    mesh.Taper(elbow,end,h*.012f,h*.004f,bark,near?5:3);
    for(int j=0;j<3;j++){
     float scale=h*(.095f+.036f*Next(layout));
     V3 center=end+side*((j-1)*.10f*h)+outward*(j==1?.065f*h:0)+new V3(0,0,scale*.26f);
     mesh.Material=14;mesh.Taper(end,center,.005f*h,.0018f*h,bark,4);
     var leaves=new System.Random(31+i*129+j*1015);
     mesh.Material=6;
     // An inner mass carries the silhouette; outer leaves break the contour.
     mesh.LowSphere(center.X,center.Y,center.Z,scale*.85f,scale*.79f,scale*.68f,LeafColor(.26f+.25f*tier));
     int count=near?65:12;
     for(int k=0;k<count;k++){
      float az=Next(leaves)*6.283f,z=Next(leaves)*2-1;
      float radial=(float)Math.Sqrt(1-z*z);
      V3 heading=Radial(az),across=Radial(az+1.571f);
      V3 basePoint=center+heading*(radial*scale*.83f)+new V3(0,0,z*scale*.67f);
      float length=scale*(near?.30f:.53f)*(.65f+Next(leaves)*.8f);
      V3 axis=heading*length+new V3(0,0,length*(.55f*z-.27f));
      V3 mid=basePoint+axis*.5f;
      float width=length*(near?.31f:.44f);
      V3 ridge=mid+new V3(0,0,width*.48f),left=mid+across*width,right=mid-across*width,tip=basePoint+axis;
      var col=LeafColor(Math.Min(1,.28f+.24f*z+.27f*tier+.21f*Next(leaves)));
      mesh.Tri(basePoint,left,ridge,col);mesh.Tri(left,tip,ridge,col);
      mesh.Tri(ridge,tip,right,col);mesh.Tri(ridge,right,basePoint,col);
     }
    }
   }
   return mesh;
  }
 }
 public sealed partial class Renderer {
  Batch treeNear,treeFar;
  bool treeVisible,close;
  internal void HideTrialTree(){
   treeVisible=false;
   if(treeNear!=null){treeNear.item.SetActive(false);treeFar.item.SetActive(false);}
  }
  internal void ShowTrialTree(){
   if(treeNear==null){
    treeNear=new Batch();treeFar=new Batch();
    Upload(treeNear,BroadleafTrial.Generate(true),false);
    Upload(treeFar,BroadleafTrial.Generate(false),false);
   }
   treeVisible=true;SetTreeDetail(close);
  }
  void SetTreeDetail(bool near){
   close=near;treeNear.item.SetActive(near);treeFar.item.SetActive(!near);
  }
  void UpdateTreeDetail(){
   if(!treeVisible)return;
   var center=new Vector3(BroadleafTrial.Px,Landscape.Height(BroadleafTrial.Px,BroadleafTrial.Py)+BroadleafTrial.Height*.6f,BroadleafTrial.Py);
   float squared=(camera.transform.position-center).sqrMagnitude;
   bool near=squared<(close?100:81);
   if(close!=near)SetTreeDetail(near);
  }
  internal bool TreeVisible=>treeVisible;
  internal bool TreeClose=>close;
 }
}
