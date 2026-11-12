using System;
namespace Verdelia3D {
 internal struct ClipBounds {
  float minX,minY,minZ,maxX,maxY,maxZ;
  public void Set(float[] data,int length){
   minX=minY=minZ=float.MaxValue;maxX=maxY=maxZ=float.MinValue;
   for(int i=0;i<length;i+=11){minX=Math.Min(minX,data[i]);maxX=Math.Max(maxX,data[i]);minY=Math.Min(minY,data[i+1]);maxY=Math.Max(maxY,data[i+1]);minZ=Math.Min(minZ,data[i+2]);maxZ=Math.Max(maxZ,data[i+2]);}
  }
  public bool Outside(float[] m){
   // Reject only if the whole bounding box lies beyond a clip plane.
   // The shadow pass uses its own matrix, preserving off-screen shadow casters.
   for(int axis=0;axis<3;axis++)for(int sign=-1;sign<=1;sign+=2){
    double a=m[3]+sign*m[axis],b=m[7]+sign*m[4+axis],c=m[11]+sign*m[8+axis],d=m[15]+sign*m[12+axis];
    double maximum=a*(a>=0?maxX:minX)+b*(b>=0?maxY:minY)+c*(c>=0?maxZ:minZ)+d;
    if(maximum<-.01)return true;
   }
   return false;
  }
 }
}
