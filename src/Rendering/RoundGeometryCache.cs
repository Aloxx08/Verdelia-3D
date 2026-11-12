using System;
using System.Collections.Generic;
using System.Drawing;
namespace Verdelia3D {
 public sealed partial class Mesh {
  static readonly Dictionary<int,V3[]> roundDirections=new Dictionary<int,V3[]>();
  internal bool UncachedRounds=false;
  static V3[] RoundDirections(int rings,int sides){
   int key=rings*1024+sides;V3[] result;
   lock(roundDirections){if(roundDirections.TryGetValue(key,out result))return result;
    result=new V3[(rings+1)*(sides+1)];
    for(int r=0;r<=rings;r++)for(int s=0;s<=sides;s++){
     double a=r*Math.PI/rings-Math.PI/2,b=s*Math.PI*2/sides;
     result[r*(sides+1)+s]=new V3((float)(Math.Cos(a)*Math.Cos(b)),(float)(Math.Cos(a)*Math.Sin(b)),(float)Math.Sin(a));
    }
    roundDirections.Add(key,result);return result;
   }
  }
  static V3 ScaleRound(V3 direction,float x,float y,float z,float rx,float ry,float rz){return new V3(x+rx*direction.X,y+ry*direction.Y,z+rz*direction.Z);}
  void RoundSurface(float x,float y,float z,float rx,float ry,float rz,Color color,int rings,int sides){
   if(UncachedRounds){RoundSurfaceOriginal(x,y,z,rx,ry,rz,color,rings,sides);return;}
   V3[] directions=RoundDirections(rings,sides);V3 center=new V3(x,y,z);
   for(int r=0;r<rings;r++)for(int s=0;s<sides;s++){
    int i=r*(sides+1)+s,j=i+sides+1;
    V3 p=ScaleRound(directions[i],x,y,z,rx,ry,rz),q=ScaleRound(directions[i+1],x,y,z,rx,ry,rz),pp=ScaleRound(directions[j],x,y,z,rx,ry,rz),qq=ScaleRound(directions[j+1],x,y,z,rx,ry,rz);
    V3 np=EllipsoidNormal(p-center,rx,ry,rz),nq=EllipsoidNormal(q-center,rx,ry,rz),npp=EllipsoidNormal(pp-center,rx,ry,rz),nqq=EllipsoidNormal(qq-center,rx,ry,rz);
    SmoothTri(p,np,q,nq,qq,nqq,color);SmoothTri(p,np,qq,nqq,pp,npp,color);
   }
  }
 }
}
