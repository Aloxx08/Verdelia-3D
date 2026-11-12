using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public sealed partial class Mesh {
  // Keep original vertex attributes; only the unfinished upper triangles are omitted.
  internal void AppendConstructionPart(Mesh source,float fraction){
   float low=float.MaxValue,high=float.MinValue;
   for(int i=2;i<source.vertexLength;i+=11){low=Math.Min(low,source.vertices[i]);high=Math.Max(high,source.vertices[i]);}
   float ceiling=low+(high-low)*fraction;
   for(int i=0;i<source.vertexLength;i+=33)if(source.vertices[i+2]<=ceiling&&source.vertices[i+13]<=ceiling&&source.vertices[i+24]<=ceiling)
    {ReserveVertices(33);Array.Copy(source.vertices,i,vertices,vertexLength,33);vertexLength+=33;}
  }
 }
 public static partial class Models {
  static void ConstructionSite(Mesh mesh,Building site,int age){
   Mesh finished=new Mesh();FinishedBuilding(finished,site,age);
   mesh.AppendConstructionPart(finished,site.ConstructionStage*.23f);
   mesh.Ox=site.X;mesh.Oy=site.Y;mesh.Oz=Landscape.BuildingBase(site.X,site.Y);mesh.Angle=0;mesh.Material=3;
   float h=.65f+site.ConstructionStage*.22f;
   for(int x=0;x<2;x++)for(int y=0;y<2;y++)mesh.Box(.08f+x*.8f,.08f+y*.8f,0,.025f,.025f,h,Timber);
   for(int y=0;y<2;y++){
    mesh.Beam(new V3(.08f,.08f+y*.8f,.15f),new V3(.9f,.08f+y*.8f,h),.012f,Timber);
    mesh.Box(.05f,.06f+y*.8f,h*.65f,.9f,.09f,.025f,Timber);
   }
   mesh.Material=2;mesh.Box(.3f,.08f,.02f,.22f,.14f,.08f,Stone);
   mesh.Material=0;
  }
  public static void ConstructionWorkers(Mesh mesh,Building site,int age){
   double elapsed=site.ConstructionTotal-site.ConstructionRemaining;
   float approach=(float)Math.Min(1,elapsed/3);
   for(int i=0;i<2;i++){
    AmbientActor worker=new AmbientActor(){Id=i+2,Kind=AmbientKind.Villager,X=site.X+.05f+i*.9f,Y=site.Y+.12f+approach*.4f,
     DirectionX=approach<1?0:(i==0?1:-1),DirectionY=approach<1?1:0,Phase=elapsed*8+i*2,
     ConstructionWalking=approach<1,Working=approach>=1};
    Resident(mesh,worker,age,false);
   }
  }
 }
}
