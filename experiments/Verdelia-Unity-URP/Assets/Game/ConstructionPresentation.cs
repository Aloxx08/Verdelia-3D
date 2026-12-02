using System;
using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 public sealed partial class Renderer {
  sealed class SiteView {
   internal Batch Batch;
   internal float Bottom,Top,LastHeight=float.NaN;
   internal float[] Source;
   internal readonly Mesh Reveal=new Mesh();
  }
  readonly Dictionary<Building,SiteView> sites=new Dictionary<Building,SiteView>();
  readonly List<Building> finished=new List<Building>();
  internal int ActiveSiteViews=>sites.Count+tentSites+architectureSites;
  internal void UpdateSites(World world,float remainder){
   SyncTents(world,remainder);
   SyncArchitecture(world,remainder);
   SyncWoodworkers(world,remainder);
   SyncQuarryWorkers(world,remainder);
   SyncForagers(world,remainder);
   foreach(var site in world.Data.Buildings){
    if(TentPilotAssets.Matches(site,world.Data.Age)||ArchitectureAssets.Matches(site,world.Data.Age))continue;
    if(!site.UnderConstruction)continue;
    SiteView visual;
    if(!sites.TryGetValue(site,out visual)){
     var geometry=new Mesh();Models.Building(geometry,new Building(site.Kind,site.X,site.Y){Level=site.Level,Era=site.Era},world.Data.Age);
     var data=geometry.Data();float bottom=float.MaxValue,top=float.MinValue;
     for(int i=2;i<data.Length;i+=11){bottom=Math.Min(bottom,data[i]);top=Math.Max(top,data[i]);}
     // Domes and foundations extend below ground. Reveal the visible building
     // from ground level so that its first seconds do not happen underground.
     bottom=Math.Max(bottom,Landscape.BuildingBase(site.X,site.Y));
     visual=new SiteView{Batch=new Batch(),Bottom=bottom,Top=top,Source=data};sites.Add(site,visual);
    }
    float progress=Mathf.Clamp01((float)(1-(site.ConstructionRemaining-remainder)/site.ConstructionTotal));
    float height=Mathf.Lerp(visual.Bottom-.005f,visual.Top+.005f,progress);
    if(float.IsNaN(visual.LastHeight)||Mathf.Abs(height-visual.LastHeight)>.0001f){
     visual.Reveal.RevealBelow(visual.Source,height);Upload(visual.Batch,visual.Reveal,true);visual.LastHeight=height;
     visual.Batch.item.name="Construction progressive";
    }
   }
   finished.Clear();foreach(var pair in sites)if(!pair.Key.UnderConstruction||!world.Data.Buildings.Contains(pair.Key))finished.Add(pair.Key);
   foreach(var site in finished){var b=sites[site].Batch;allocated.Remove(b);UnityEngine.Object.Destroy(b.item);UnityEngine.Object.Destroy(b.mesh);sites.Remove(site);}
  }
 }
 public sealed partial class Mesh {
  readonly float[] clippedTriangle=new float[44];
  // Clip crossing triangles instead of revealing whole floors in four jumps.
  // Reuse source geometry and scratch storage for the entire construction.
  internal void RevealBelow(float[] source,float ceiling){
   Clear();
   for(int first=0;first<source.Length;first+=33){
    bool a=source[first+2]<=ceiling,b=source[first+13]<=ceiling,c=source[first+24]<=ceiling;
    if(a&&b&&c){ReserveVertices(33);Array.Copy(source,first,vertices,vertexLength,33);vertexLength+=33;continue;}
    if(!a&&!b&&!c)continue;
    int count=0;
    for(int edge=0;edge<3;edge++){
     int from=first+edge*11,to=first+(edge+1)%3*11;
     bool inside=source[from+2]<=ceiling,next=source[to+2]<=ceiling;
     if(inside){Array.Copy(source,from,clippedTriangle,count*11,11);count++;}
     if(inside!=next){float t=(ceiling-source[from+2])/(source[to+2]-source[from+2]);for(int k=0;k<11;k++)clippedTriangle[count*11+k]=source[from+k]+(source[to+k]-source[from+k])*t;count++;}
    }
    for(int face=1;face<count-1;face++){
     ReserveVertices(33);Array.Copy(clippedTriangle,0,vertices,vertexLength,11);Array.Copy(clippedTriangle,face*11,vertices,vertexLength+11,11);Array.Copy(clippedTriangle,(face+1)*11,vertices,vertexLength+22,11);vertexLength+=33;
    }
   }
  }
 }
}
