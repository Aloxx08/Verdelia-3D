using System;
using System.Drawing;

namespace Verdelia3D {
 public sealed partial class Mesh {
  // A small, irregular closed crown: smooth normals, broken silhouette and no alpha overdraw.
  internal void OriginalLeafCluster(V3 center,float rx,float ry,float rz,Color color,float seed) {
   const int rings=6,sides=12;
   for(int ring=0;ring<rings;ring++)for(int side=0;side<sides;side++) {
    float a=ring*(float)Math.PI/rings-(float)Math.PI/2;
    float b=(ring+1)*(float)Math.PI/rings-(float)Math.PI/2;
    float c=side*(float)Math.PI*2/sides,d=(side+1)*(float)Math.PI*2/sides;
    V3 p=CrownPoint(center,rx,ry,rz,a,c,seed),q=CrownPoint(center,rx,ry,rz,a,d,seed);
    V3 pp=CrownPoint(center,rx,ry,rz,b,c,seed),qq=CrownPoint(center,rx,ry,rz,b,d,seed);
    V3 np=EllipsoidNormal(p-center,rx,ry,rz),nq=EllipsoidNormal(q-center,rx,ry,rz);
    V3 npp=EllipsoidNormal(pp-center,rx,ry,rz),nqq=EllipsoidNormal(qq-center,rx,ry,rz);
    SmoothTri(p,np,q,nq,qq,nqq,color);SmoothTri(p,np,qq,nqq,pp,npp,color);
   }
  }

  static V3 CrownPoint(V3 center,float rx,float ry,float rz,float latitude,float longitude,float seed) {
   float lobe=1+.12f*(float)Math.Sin(longitude*5+seed)* (float)Math.Cos(latitude)
    +.09f*(float)Math.Cos(latitude*7+longitude*3+seed);
   return center+new V3(rx*(float)Math.Cos(latitude)*(float)Math.Cos(longitude)*lobe,
    ry*(float)Math.Cos(latitude)*(float)Math.Sin(longitude)*lobe,rz*(float)Math.Sin(latitude)*lobe);
  }

  public void RoofCourses(V3 eaveA,V3 eaveB,V3 ridgeA,V3 ridgeB,Color color,bool straw) {
   int previous=Material;
   if(straw) {
    Material=12;
    int bundles=Math.Max(3,(int)((eaveB-eaveA).Length/.027f));
    for(int i=0;i<bundles;i++) {
     float t=(i+.5f)/bundles;
     V3 lower=eaveA+(eaveB-eaveA)*t+new V3(0,0,.003f);
     V3 upper=ridgeA+(ridgeB-ridgeA)*t+new V3(0,0,.005f);
     Taper(lower,upper,.008f,.003f,color,5);
    }
   } else {
    Material=5;
    bool clay=color.R>color.B*1.35f;
    int rows=Math.Max(2,Math.Min(10,(int)((ridgeA-eaveA).Length/.058f)));
    int columns=Math.Max(2,Math.Min(16,(int)((eaveB-eaveA).Length/.055f)));
    for(int row=0;row<rows;row++)for(int column=0;column<columns;column++) {
     float v0=row/(float)rows,v1=Math.Min(1,(row+1.12f)/rows);
     float u0=(column+.035f)/columns,u1=(column+.965f)/columns;
     V3 loA=eaveA+(ridgeA-eaveA)*v0,loB=eaveB+(ridgeB-eaveB)*v0;
     V3 hiA=eaveA+(ridgeA-eaveA)*v1,hiB=eaveB+(ridgeB-eaveB)*v1;
     int slices=clay?3:1;
     float variation=.91f+.13f*(float)Math.Abs(Math.Sin(row*11.73+column*7.17));
     Color tile=Color.FromArgb((int)(color.R*variation),(int)(color.G*variation),(int)(color.B*variation));
     for(int slice=0;slice<slices;slice++) {
      float s0=slice/(float)slices,s1=(slice+1)/(float)slices;
      float x0=u0+(u1-u0)*s0,x1=u0+(u1-u0)*s1;
      float z0=.004f+(clay?.008f*(float)Math.Sin(s0*Math.PI):0);
      float z1=.004f+(clay?.008f*(float)Math.Sin(s1*Math.PI):0);
      V3 a=loA+(loB-loA)*x0+new V3(0,0,z0+.003f);
      V3 b=loA+(loB-loA)*x1+new V3(0,0,z1+.003f);
      V3 c=hiA+(hiB-hiA)*x1+new V3(0,0,z1);
      V3 d=hiA+(hiB-hiA)*x0+new V3(0,0,z0);
      Quad(a,b,c,d,tile);
     }
    }
   }
   Material=previous;
  }
 }
}
