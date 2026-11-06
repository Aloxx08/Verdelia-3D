using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
namespace Verdelia {
 public partial class SaveData { public bool[] Roads=new bool[Rules.MapSize*Rules.MapSize]; }
 public partial class World {
  public int RoadRevision;
  public bool HasRoad(int x,int y){return x>=0&&y>=0&&x<Rules.MapSize&&y<Rules.MapSize&&Data.Roads[x*Rules.MapSize+y];}
  public string CanRoad(int x,int y,bool remove){if(AwaitingFoundation)return FoundationRequired;if(x<0||y<0||x>=Rules.MapSize||y>=Rules.MapSize)return "Choisis une parcelle sur la carte.";if(remove)return HasRoad(x,y)?null:"Aucun chemin ici.";if(Water(x,y))return "Impossible de tracer sur l'eau.";if(At(x,y)!=null)return "Cette parcelle est occupée.";if(HasRoad(x,y))return "Chemin déjà présent.";return Data.Money<1?"Il manque une pièce.":null;}
  public string SetRoad(int x,int y,bool remove){string error=CanRoad(x,y,remove);if(error!=null)return error;Data.Roads[x*Rules.MapSize+y]=!remove;if(!remove)Data.Money--;RoadRevision++;return null;}
  public double TravelTime(int x,int y,int nx,int ny){return .5/PorterSpeed(x,y)+.5/PorterSpeed(nx,ny);}
  public double PorterSpeed(int x,int y){return HasRoad(x,y)?.645:.43;}
  static void ValidateRoads(SaveData d){if(d.Roads==null||d.Roads.Length!=Rules.MapSize*Rules.MapSize)throw new InvalidDataException("Réseau de chemins invalide.");for(int i=0;i<d.Roads.Length;i++)if(d.Roads[i]&&(Water(i/Rules.MapSize,i%Rules.MapSize)||d.Buildings.Exists(delegate(Building b){return b!=null&&b.X==i/Rules.MapSize&&b.Y==i%Rules.MapSize;})))throw new InvalidDataException("Chemin sur une parcelle occupée.");}
  // Dijkstra: cost is travel time across both half-cells, not geometric distance.
  List<Point> FastestRoadRoute(int x,int y,Building target){
   int size=Rules.MapSize,n=size*size,start=x*size+y,end=-1;double[] cost=new double[n];int[] prev=new int[n];bool[] blocked=new bool[n];foreach(Building b in Data.Buildings)blocked[b.X*size+b.Y]=true;for(int i=0;i<n;i++){cost[i]=double.MaxValue;prev[i]=-1;}
   SortedSet<Tuple<double,int>> queue=new SortedSet<Tuple<double,int>>();cost[start]=0;queue.Add(Tuple.Create(0.0,start));
   while(queue.Count>0){Tuple<double,int> node=queue.Min;queue.Remove(node);int cell=node.Item2,cx=cell/size,cy=cell%size;if(Math.Abs(cx-target.X)+Math.Abs(cy-target.Y)==1){end=cell;break;}
    for(int k=0;k<4;k++){int nx=cx+LogisticsDx[k],ny=cy+LogisticsDy[k];if(nx<0||ny<0||nx>=size||ny>=size)continue;int next=nx*size+ny;if(blocked[next]||Water(nx,ny))continue;double value=cost[cell]+TravelTime(cx,cy,nx,ny);if(value+1e-9>=cost[next])continue;queue.Remove(Tuple.Create(cost[next],next));cost[next]=value;prev[next]=cell;queue.Add(Tuple.Create(value,next));}
   }if(end<0)return null;List<Point> route=new List<Point>();for(int i=end;i>=0;i=prev[i])route.Add(new Point(i/size,i%size));route.Reverse();return route;
  }
  void WalkRoadSegment(Porter p,double tx,double ty,ref double seconds){
   // Split motion at cell boundaries so the bonus only applies inside road cells.
   while(seconds>1e-10){double dx=tx-p.X,dy=ty-p.Y,length=Math.Sqrt(dx*dx+dy*dy);if(length<1e-9){p.X=tx;p.Y=ty;return;}double ux=dx/length,uy=dy/length;
    int cx=(int)Math.Floor(p.X+ux*1e-8),cy=(int)Math.Floor(p.Y+uy*1e-8);double boundary=length;
    if(Math.Abs(ux)>1e-9)boundary=Math.Min(boundary,((ux>0?cx+1:cx)-p.X)/ux);
    if(Math.Abs(uy)>1e-9)boundary=Math.Min(boundary,((uy>0?cy+1:cy)-p.Y)/uy);
    double speed=PorterSpeed(cx,cy),distance=Math.Min(boundary,seconds*speed);p.X+=ux*distance;p.Y+=uy*distance;seconds-=distance/speed;if(distance<1e-10)return;
   }
  }
 }
}
