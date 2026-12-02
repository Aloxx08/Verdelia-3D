using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UMesh=UnityEngine.Mesh;

namespace Verdelia3D {
 public sealed partial class Renderer : IDisposable {
  [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
  internal struct Vertex {public Vector3 position,normal;public UnityEngine.Color color;public float material;}
  public sealed class Batch {
   internal Batch[] Parts; internal UMesh mesh;internal GameObject item;
   internal float[] source;internal Vertex[] vertices;internal int[] indices;internal int count;internal int capacity;
   public int Count {get{int n=count;if(Parts!=null)foreach(var b in Parts)n+=b.Count;return n;}}
  }
  public readonly Batch Land=new Batch(),Objects=new Batch(),Water=new Batch(),Actors=new Batch(),Overlay=new Batch(),Roads=new Batch();
  public bool LegacyActorBuffers=true;
  readonly Transform root;readonly UnityEngine.Camera camera;readonly Light sun;
  readonly Material solid,water,overlay;readonly List<Batch> allocated=new List<Batch>();
  public Renderer(Transform parent,UnityEngine.Camera view,Light light) {
   root=parent;camera=view;sun=light;
   solid=new Material(Shader.Find("Verdelia/GameSurface"));TerrainTextures.Apply(solid);CitySurfaces.Apply(solid);ShelterMaterials.Apply(solid);water=new Material(solid);water.SetFloat("_Water",1);water.SetFloat("_TerrainTextures",0);
   overlay=new Material(solid);overlay.SetFloat("_TerrainTextures",0);overlay.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);overlay.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);overlay.SetInt("_ZWrite",0);overlay.renderQueue=3000;
  }
  static readonly VertexAttributeDescriptor[] DefaultLayout={new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3),new VertexAttributeDescriptor(VertexAttribute.Normal,VertexAttributeFormat.Float32,3),new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.Float32,4),new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,1)};
  static readonly VertexAttributeDescriptor[] ActorLayout=Array.ConvertAll(new[]{0,1,2,3,4},i=>i<4?DefaultLayout[i]:new VertexAttributeDescriptor(VertexAttribute.TexCoord1,VertexAttributeFormat.Float32,3,1));
  public static Vector3 Convert(V3 p){return new Vector3(p.X,p.Z,p.Y);}
  public void Upload(Batch batch,Mesh original,bool dynamic) {
   int n=original.Count;
   long start=Models.MeasuringWalk && batch==Actors?Models.WalkClock():0;
   if(batch.mesh==null) {
    batch.item=new GameObject(batch==Land?"Relief":batch==Water?"Eau":batch==Actors?"Habitants et convois":batch==Overlay?"Sélection et chemins":"Quartier");batch.item.transform.SetParent(root,false);
    batch.mesh=new UMesh{name=batch.item.name,indexFormat=IndexFormat.UInt32};if(dynamic)batch.mesh.MarkDynamic();
    batch.item.AddComponent<MeshFilter>().sharedMesh=batch.mesh;
    var renderer=batch.item.AddComponent<MeshRenderer>();renderer.sharedMaterial=batch==Water?water:batch==Overlay?overlay:solid;
    if(batch==Water||batch==Overlay)renderer.shadowCastingMode=ShadowCastingMode.Off;
    allocated.Add(batch);
   }
   if(batch==Actors&&!LegacyActorBuffers){UploadActors(batch,original);RecordUpload(start);return;}
   if(n==0){batch.mesh.Clear();batch.count=0;return;}
   long stage=start;
   if(!original.UnityOrder){
   original.CopyData(ref batch.source);
   MarkStage(ref stage,ref CopyTicks);
   if(batch.vertices==null||batch.vertices.Length<n)batch.vertices=new Vertex[n+n/2];
   for(int i=0,j=0;i<n;i++,j+=11) {
    var a=batch.source;batch.vertices[i].position=new Vector3(a[j],a[j+2],a[j+1]);batch.vertices[i].normal=new Vector3(a[j+3],a[j+5],a[j+4]);
    batch.vertices[i].color=new UnityEngine.Color(a[j+6],a[j+7],a[j+8],a[j+9]);batch.vertices[i].material=a[j+10];
   }
   MarkStage(ref stage,ref ConversionTicks);
   }
   if(batch.count!=n) {
    batch.mesh.Clear();batch.mesh.SetVertexBufferParams(n,batch==Actors?ActorLayout:DefaultLayout);
    batch.indices=new int[n];for(int i=0;i<n;i++)batch.indices[i]=i%3==1?i+1:i%3==2?i-1:i;
   }
   MarkStage(ref stage,ref LayoutTicks);
   if(original.UnityOrder)original.UploadUnityStream(batch.mesh);
   else
   batch.mesh.SetVertexBufferData(batch.vertices,0,0,n,0,MeshUpdateFlags.DontRecalculateBounds);
   if(batch==Actors)batch.mesh.SetVertexBufferData(original.GetCharacterUV(n),0,0,n,1,MeshUpdateFlags.DontRecalculateBounds);
   if(batch.count!=n)batch.mesh.SetIndices(batch.indices,MeshTopology.Triangles,0,false);
   MarkStage(ref stage,ref TransferTicks);
   batch.mesh.RecalculateBounds();batch.count=n;
   MarkStage(ref stage,ref BoundsTicks);
   RecordUpload(start);
  }
  internal static long CopyTicks,ConversionTicks,LayoutTicks,TransferTicks,BoundsTicks;
  static void MarkStage(ref long previous,ref long total){
   if(previous==0)return;
   long now=Models.WalkClock();total+=now-previous;previous=now;
  }
  static void RecordUpload(long start){
   if(start!=0){Models.UploadTicks+=Models.WalkClock()-start;Models.UploadSamples++;}
  }
  // Retain capacity across changing poses; only active triangles are submitted.
  void UploadActors(Batch batch,Mesh original) {
   int n=original.Count;
   if(n==0){if(batch.capacity>0)batch.mesh.SetSubMesh(0,new SubMeshDescriptor(0,0,MeshTopology.Triangles),MeshUpdateFlags.DontRecalculateBounds);batch.mesh.bounds=new Bounds();batch.count=0;return;}
   original.CopyData(ref batch.source);
   if(n>batch.capacity) {
    batch.capacity=((n+n/2+2)/3)*3;
    batch.vertices=new Vertex[batch.capacity];batch.indices=new int[batch.capacity];
    for(int i=0;i<batch.capacity;i++)batch.indices[i]=i%3==1?i+1:i%3==2?i-1:i;
    batch.mesh.SetVertexBufferParams(batch.capacity,ActorLayout);
    batch.mesh.SetIndexBufferParams(batch.capacity,IndexFormat.UInt32);
    batch.mesh.SetIndexBufferData(batch.indices,0,0,batch.capacity);
   }
   var a=batch.source;
   for(int i=0,j=0;i<n;i++,j+=11){
    var position=new Vector3(a[j],a[j+2],a[j+1]);
    batch.vertices[i].position=position;batch.vertices[i].normal=new Vector3(a[j+3],a[j+5],a[j+4]);
    batch.vertices[i].color=new UnityEngine.Color(a[j+6],a[j+7],a[j+8],a[j+9]);batch.vertices[i].material=a[j+10];
   }

   batch.mesh.SetVertexBufferData(batch.vertices,0,0,n,0,MeshUpdateFlags.DontRecalculateBounds);
   if(batch==Actors)batch.mesh.SetVertexBufferData(original.GetCharacterUV(n),0,0,n,1,MeshUpdateFlags.DontRecalculateBounds);
   batch.mesh.subMeshCount=1;
   batch.mesh.SetSubMesh(0,new SubMeshDescriptor(0,n,MeshTopology.Triangles));
   batch.mesh.bounds=batch.mesh.GetSubMesh(0).bounds;batch.count=n;
  }
  public void DrawFrame(Camera model,int width,int height,double time,float opacity,bool shadows) {
   camera.transform.position=Convert(model.Eye);UpdateTreeDetail();camera.transform.LookAt(Convert(model.Target));
   sun.shadows=shadows?LightShadows.Soft:LightShadows.None;overlay.SetFloat("_Opacity",opacity);
   solid.SetFloat("_GameTime",(float)time);water.SetFloat("_GameTime",(float)time);
  }
  public void Dispose(){ClearTents();ClearBuilders();ClearRigs();foreach(var b in allocated){UnityEngine.Object.Destroy(b.mesh);UnityEngine.Object.Destroy(b.item);}UnityEngine.Object.Destroy(solid);UnityEngine.Object.Destroy(water);UnityEngine.Object.Destroy(overlay);}
 }
}










