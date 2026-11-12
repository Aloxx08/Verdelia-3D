using System;
using System.Collections.Generic;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public static partial class Models {
  public static bool UseResidentCache=true;
  public static void Resident(Mesh mesh,AmbientActor actor,int age,bool detailed=false) {
   bool previous=mesh.CacheResidentParts;
   mesh.CacheResidentParts=UseResidentCache;
   int first=mesh.Count;try {ResidentUncached(mesh,actor,age,detailed);MapResident(mesh,first,actor,age,detailed);}
   finally {mesh.CacheResidentParts=previous;}
  }
 }
 public sealed partial class Mesh {
  internal bool CacheResidentParts,UnityOrder;
  internal void UploadUnityStream(UnityEngine.Mesh target){
   target.SetVertexBufferData(vertices,0,0,vertexLength,0,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
  }
  struct BodyKey : IEquatable<BodyKey> {
   public float[] Heights,Widths,Depths;public int Color,Material,Sides;
   public bool Equals(BodyKey other){return ReferenceEquals(Heights,other.Heights)&&ReferenceEquals(Widths,other.Widths)&&ReferenceEquals(Depths,other.Depths)&&Color==other.Color&&Material==other.Material&&Sides==other.Sides;}
   public override bool Equals(object other){return other is BodyKey&&Equals((BodyKey)other);}
   public override int GetHashCode(){unchecked{return Heights.GetHashCode()*397^Widths.GetHashCode()*31^Depths.GetHashCode()^Color^Material*17^Sides;}}
  }
  // Only immutable resident profiles enter this bounded, main-thread cache.
  static readonly Dictionary<BodyKey,float[]> residentBodies=new Dictionary<BodyKey,float[]>();
  const int BodyCacheLimit=128;
  public void Body(float[] heights,float[] widths,float[] depths,Color color,int sides=10) {
   if(!CacheResidentParts||FollowTerrain){BodyUncached(heights,widths,depths,color,sides);return;}
   var key=new BodyKey{Heights=heights,Widths=widths,Depths=depths,Color=color.ToArgb(),Material=Material,Sides=sides};
   float[] data;
   if(!residentBodies.TryGetValue(key,out data)) {
    if(residentBodies.Count>=BodyCacheLimit){BodyUncached(heights,widths,depths,color,sides);return;}
    var local=new Mesh{Material=Material};local.BodyUncached(heights,widths,depths,color,sides);
    data=local.Data();residentBodies.Add(key,data);
   }
   int y=UnityOrder?2:1,z=3-y;
   ReserveVertices(data.Length);
   for(int j=0;j<data.Length;j+=11) {
    int i=vertexLength;
    vertices[i]=Ox+cosine*data[j]-sine*data[j+1];
    vertices[i+y]=Oy+sine*data[j]+cosine*data[j+1];vertices[i+z]=Oz+data[j+2];
    vertices[i+3]=cosine*data[j+3]-sine*data[j+4];
    vertices[i+y+3]=sine*data[j+3]+cosine*data[j+4];vertices[i+z+3]=data[j+5];
    for(int k=6;k<11;k++)vertices[i+k]=data[j+k];
    vertexLength+=11;
   }
  }
 }
}

