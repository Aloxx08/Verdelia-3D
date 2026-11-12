using System;
using System.Collections.Generic;
using System.Drawing;
namespace Verdelia {
 public partial class World {
  readonly Dictionary<long,List<Point>> logisticsRoutes=new Dictionary<long,List<Point>>();
  readonly List<Point> routeBuildings=new List<Point>();
  readonly bool[] routeRoads=new bool[Rules.MapSize*Rules.MapSize];
  bool routesInitialized;internal bool UncachedRoutes=false;
  // Compare actual topology, including direct edits by fixtures and loaded worlds.
  void RefreshRouteTopology(){
   bool changed=!routesInitialized||routeBuildings.Count!=Data.Buildings.Count;
   if(!changed)for(int i=0;i<routeBuildings.Count;i++)if(routeBuildings[i].X!=Data.Buildings[i].X||routeBuildings[i].Y!=Data.Buildings[i].Y){changed=true;break;}
   if(!changed)for(int i=0;i<routeRoads.Length;i++)if(routeRoads[i]!=Data.Roads[i]){changed=true;break;}
   if(!changed)return;
   logisticsRoutes.Clear();routeBuildings.Clear();foreach(Building b in Data.Buildings)routeBuildings.Add(new Point(b.X,b.Y));
   Array.Copy(Data.Roads,routeRoads,routeRoads.Length);routesInitialized=true;
  }
  public List<Point> LogisticsRoute(int x,int y,Building target){
   if(UncachedRoutes)return UncachedLogisticsRoute(x,y,target);if(target==null)return null;
   RefreshRouteTopology();
   if(!Walkable(x,y))return null;
   long key=((long)(x*Rules.MapSize+y)<<32)|(uint)(target.X*Rules.MapSize+target.Y);
   List<Point> route;
   if(!logisticsRoutes.TryGetValue(key,out route)){
    route=UncachedLogisticsRoute(x,y,target);
    // Bound memory even when the player visits many different routes.
    if(logisticsRoutes.Count>=4096)logisticsRoutes.Clear();
    logisticsRoutes.Add(key,route);
   }
   return route==null?null:new List<Point>(route);
  }
 }
}
