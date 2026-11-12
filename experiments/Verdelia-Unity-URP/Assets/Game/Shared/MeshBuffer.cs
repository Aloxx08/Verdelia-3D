using System;
using System.Drawing;
namespace Verdelia3D {
 public sealed partial class Mesh {
  float[] vertices=new float[12000];int vertexLength;
  bool hasVertexColor;int vertexArgb,vertexMaterial;float red,green,blue,alpha,surface;
  public int Count {get{return vertexLength/11;}}
  public float[] Data(){float[] result=new float[vertexLength];Array.Copy(vertices,result,vertexLength);return result;}
  public void Clear(){ClearCharacterUV();vertexLength=0;Material=0;FollowTerrain=false;}
  void ReserveVertices(int extra){int required=checked(vertexLength+extra);if(required>vertices.Length)Array.Resize(ref vertices,Math.Max(required,checked(vertices.Length*2)));}
  public int CopyData(ref float[] destination){if(destination==null||destination.Length<vertexLength)destination=new float[Math.Max(vertexLength,vertexLength*3/2)];Array.Copy(vertices,destination,vertexLength);return vertexLength;}
  void Vertex(V3 p,V3 normal,Color color){
   int argb=color.ToArgb();
   if(!hasVertexColor||argb!=vertexArgb||Material!=vertexMaterial){
    hasVertexColor=true;vertexArgb=argb;vertexMaterial=Material;
    red=color.R/255f;green=color.G/255f;blue=color.B/255f;alpha=color.A/255f;surface=Material==0?Surface(color):Material;
   }
   ReserveVertices(11);int i=vertexLength;
   vertices[i]=p.X;vertices[i+1]=UnityOrder?p.Z:p.Y;vertices[i+2]=UnityOrder?p.Y:p.Z;
   vertices[i+3]=normal.X;vertices[i+4]=UnityOrder?normal.Z:normal.Y;vertices[i+5]=UnityOrder?normal.Y:normal.Z;
   vertices[i+6]=red;vertices[i+7]=green;vertices[i+8]=blue;vertices[i+9]=alpha;vertices[i+10]=surface;vertexLength+=11;
  }
 }
}

