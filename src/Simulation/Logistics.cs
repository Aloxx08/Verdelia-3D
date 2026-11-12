using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Verdelia {
 public partial class Building {
  public double[] LocalStock=new double[4];
  public double[] RequestSince=new double[]{-1,-1,-1,-1};
 }
 public class Porter {
  public int DepotX,DepotY,Slot,TargetX,TargetY,Resource,Phase;
  public double Amount,X,Y;
 }
 public partial class SaveData {
  public int LogisticsVersion;
  public List<Porter> Porters=new List<Porter>();
 }
 public partial class World {
  public bool LogisticsEnabled {get{return Data.FoundingState==2;}}
  public static bool IsDepot(Building b){return b!=null&&!b.UnderConstruction&&(b.Kind==Rules.MainBuilding||b.Kind==Rules.Warehouse);}
  public void EnsureLogistics(){
   if(!LogisticsEnabled)return;
   if(Data.LogisticsVersion==0){Building main=Data.Buildings.Find(delegate(Building b){return b.Kind==Rules.MainBuilding;});if(main==null)return;Array.Copy(Data.Resources,main.LocalStock,4);Data.LogisticsVersion=1;}
   foreach(Building b in Data.Buildings)if(IsDepot(b))for(int slot=0;slot<2;slot++){
    int s=slot;if(!Data.Porters.Exists(delegate(Porter p){return p.DepotX==b.X&&p.DepotY==b.Y&&p.Slot==s;})){
     Point? gate=DepotGate(b);if(gate.HasValue)Data.Porters.Add(new Porter(){DepotX=b.X,DepotY=b.Y,Slot=slot,X=gate.Value.X+.5,Y=gate.Value.Y+.5});
    }
   }
   SyncDepotTotals();
  }
  public void SyncDepotTotals(){if(!LogisticsEnabled||Data.LogisticsVersion==0)return;Array.Clear(Data.Resources,0,4);foreach(Building b in Data.Buildings)if(IsDepot(b))for(int r=0;r<4;r++)Data.Resources[r]+=b.LocalStock[r];}
  public double DepotSpace(int r){if(!LogisticsEnabled)return double.MaxValue;double n=0;foreach(Building b in Data.Buildings)if(IsDepot(b))n+=Math.Max(0,200-b.LocalStock[r]-Incoming(b,r));return n;}
  public double[] DepotRates=new double[4];
  public void ChangeResource(int r,double amount){
   if(!LogisticsEnabled){Data.Resources[r]=Math.Max(0,Data.Resources[r]+amount);return;}
   EnsureLogistics();foreach(Building b in Data.Buildings)if(IsDepot(b)){
    double part=amount>=0?Math.Min(amount,Math.Max(0,200-b.LocalStock[r]-Incoming(b,r))):-Math.Min(-amount,b.LocalStock[r]);b.LocalStock[r]+=part;amount-=part;if(Math.Abs(amount)<1e-9)break;
   }SyncDepotTotals();
  }
  bool Walkable(int x,int y){return x>=0&&y>=0&&x<Rules.MapSize&&y<Rules.MapSize&&!Water(x,y)&&At(x,y)==null;}
  static readonly int[] LogisticsDx={1,0,-1,0},LogisticsDy={0,1,0,-1};
  Point? DepotGate(Building b){for(int i=0;i<4;i++){int x=b.X+LogisticsDx[i],y=b.Y+LogisticsDy[i];if(Walkable(x,y))return new Point(x,y);}return null;}
  // Cardinal routes stop beside buildings, never inside their footprint.
  internal List<Point> UncachedLogisticsRoute(int x,int y,Building target){
   if(target==null||!Walkable(x,y))return null;if(Array.IndexOf(Data.Roads,true)>=0)return FastestRoadRoute(x,y,target);
   int size=Rules.MapSize,start=x*size+y;int[] prev=new int[size*size];for(int i=0;i<prev.Length;i++)prev[i]=-2;
   Queue<int> queue=new Queue<int>();queue.Enqueue(start);prev[start]=-1;int end=-1;
   while(queue.Count>0){int cell=queue.Dequeue(),cx=cell/size,cy=cell%size;if(Math.Abs(cx-target.X)+Math.Abs(cy-target.Y)==1){end=cell;break;}
    for(int i=0;i<4;i++){int nx=cx+LogisticsDx[i],ny=cy+LogisticsDy[i];if(!Walkable(nx,ny))continue;int next=nx*size+ny;if(prev[next]!=-2)continue;prev[next]=cell;queue.Enqueue(next);}
   }
   if(end<0)return null;List<Point> result=new List<Point>();for(int c=end;c>=0;c=prev[c])result.Add(new Point(c/size,c%size));result.Reverse();return result;
  }
  public Building AssignedDepot(Building b){
   Building best=null;double distance=double.MaxValue;
   foreach(Building d in Data.Buildings)if(IsDepot(d)){double dx=d.X-b.X,dy=d.Y-b.Y,dist=dx*dx+dy*dy;if(dist>144||dist>=distance)continue;Point? gate=DepotGate(d);if(gate.HasValue&&LogisticsRoute(gate.Value.X,gate.Value.Y,b)!=null){best=d;distance=dist;}}
   return best;
  }
  double Incoming(Building b,int r){double n=0;foreach(Porter p in Data.Porters)if(p.Phase!=0&&p.Resource==r&&((p.Phase<=2&&p.DepotX==b.X&&p.DepotY==b.Y)||(p.Phase==3&&p.TargetX==b.X&&p.TargetY==b.Y)))n+=p.Amount;return n;}
  double Reserved(Building b,int r){double n=0;foreach(Porter p in Data.Porters)if(p.Phase==1&&p.Resource==r&&p.TargetX==b.X&&p.TargetY==b.Y)n+=p.Amount;return n;}
  public string LogisticsStatus(Building b){
   if(!LogisticsEnabled)return "Logistique historique : stocks communs.";
   if(IsDepot(b)){int busy=0;foreach(Porter p in Data.Porters)if(p.DepotX==b.X&&p.DepotY==b.Y&&p.Phase!=0)busy++;return busy+" / 2 porteurs en livraison · portée 12 parcelles";}
   if(b.UnderConstruction)return "Construction en cours.";
   Building depot=AssignedDepot(b);if(depot==null)return "Aucun dépôt accessible";
   int r=ResourceIndex(b.Kind);if(b.Kind==2)r=3;
   if(r>=0&&b.LocalStock[r]>=30-1e-8)return "Stock plein";
   if(r>=0&&depot.LocalStock[r]+Incoming(depot,r)>=200-1e-8)return "Dépôt plein";
   foreach(Porter p in Data.Porters)if(p.Phase!=0&&p.TargetX==b.X&&p.TargetY==b.Y)return "Livraison en attente";
   if(b.Kind==2&&(b.LocalStock[0]<=0||b.LocalStock[1]<=0))return b.LocalStock[0]<=0?"Manque de bois":"Manque de pierre";
   return "Attend un porteur";
  }
  void TickLogistics(double dt,Economy e){
   EnsureLogistics();
   double[] previous=(double[])Data.Resources.Clone();
   foreach(Building b in Data.Buildings){if(b.UnderConstruction)continue;double rate=BuildingBoost(b)*e.Employment*ProductionResearchBonus;int r=ResourceIndex(b.Kind);
    if(r>=0)b.LocalStock[r]=Math.Min(30,b.LocalStock[r]+rate*SiteBonus(b.Kind,b.X,b.Y)*ResourceYield(b.Kind)*dt);
    if(b.Kind==2){double tools=Math.Min(30-b.LocalStock[3],Math.Min(rate*.25*e.Coverage*dt,Math.Min(b.LocalStock[0],b.LocalStock[1])));b.LocalStock[0]-=tools;b.LocalStock[1]-=tools;b.LocalStock[3]+=tools;}
    for(int resource=0;resource<4;resource++){bool request=(resource==r||b.Kind==2&&resource==3)?b.LocalStock[resource]-Reserved(b,resource)>1e-8:b.Kind==2&&resource<2&&b.LocalStock[resource]+Incoming(b,resource)<10-1e-8;
     if(!request)b.RequestSince[resource]=-1;else if(b.RequestSince[resource]<0)b.RequestSince[resource]=Data.Seconds;}
   }
   foreach(Porter p in Data.Porters){if(p.Phase==0)AssignPorter(p);MovePorter(p,dt);}
   ChangeResource(2,-e.FoodNeed*dt);SyncDepotTotals();for(int r=0;r<4;r++)DepotRates[r]=(Data.Resources[r]-previous[r])/dt;
  }
  void AssignPorter(Porter p){
   Building depot=At(p.DepotX,p.DepotY),choice=null;int resource=-1;double oldest=double.MaxValue,amount=0;bool supply=false;
   foreach(Building b in Data.Buildings){if(b.UnderConstruction||(ResourceIndex(b.Kind)<0&&b.Kind!=2)||AssignedDepot(b)!=depot)continue;
    for(int r=0;r<4;r++){if(b.RequestSince[r]<0||b.RequestSince[r]>=oldest)continue;bool input=b.Kind==2&&r<2;double available=input?Math.Min(depot.LocalStock[r],10-b.LocalStock[r]-Incoming(b,r)):Math.Min(b.LocalStock[r]-Reserved(b,r),200-depot.LocalStock[r]-Incoming(depot,r));
     if(available<=1e-8)continue;choice=b;resource=r;oldest=b.RequestSince[r];amount=Math.Min(10,available);supply=input;}
   }
   if(choice==null)return;p.TargetX=choice.X;p.TargetY=choice.Y;p.Resource=resource;p.Amount=amount;
   p.Phase=supply?3:1;if(supply){depot.LocalStock[resource]-=amount;SyncDepotTotals();}choice.RequestSince[resource]=-1;
  }
  void MovePorter(Porter p,double dt){
   if(p.Phase==0)return;Building target=At(p.Phase==2||p.Phase==4?p.DepotX:p.TargetX,p.Phase==2||p.Phase==4?p.DepotY:p.TargetY);
   List<Point> route=LogisticsRoute((int)p.X,(int)p.Y,target);if(route==null)return;
   double remaining=dt;
   int first=0;if(route.Count>1){Point here=route[0],next=route[1];double cx=here.X+.5,cy=here.Y+.5;bool aligned=next.X!=here.X?Math.Abs(p.Y-cy)<1e-8:Math.Abs(p.X-cx)<1e-8;if(aligned)first=1;}
   for(int index=first;index<route.Count;index++){Point cell=route[index];double tx=cell.X+.5,ty=cell.Y+.5;WalkRoadSegment(p,tx,ty,ref remaining);if(Math.Abs(p.X-tx)+Math.Abs(p.Y-ty)>1e-8)return;}
   if(p.Phase==1){target.LocalStock[p.Resource]-=p.Amount;p.Phase=2;}
   else if(p.Phase==2){target.LocalStock[p.Resource]+=p.Amount;p.Amount=0;p.Phase=0;SyncDepotTotals();}
   else if(p.Phase==3){target.LocalStock[p.Resource]+=p.Amount;p.Amount=0;p.Phase=4;}
   else p.Phase=0;
  }
  static void ValidateLogistics(SaveData d){
   if(d.LogisticsVersion<0||d.LogisticsVersion>1||d.Porters==null||d.Porters.Count>d.Buildings.Count*2||d.LogisticsVersion==1&&d.FoundingState!=2||d.LogisticsVersion==0&&d.Porters.Count!=0)throw new InvalidDataException("Logistique invalide.");
   foreach(Building b in d.Buildings){if(b==null)continue;if(b.LocalStock==null||b.LocalStock.Length!=4||b.RequestSince==null||b.RequestSince.Length!=4)throw new InvalidDataException("Stock local invalide.");for(int r=0;r<4;r++)if(!Finite(b.LocalStock[r])||b.LocalStock[r]<0||!Finite(b.RequestSince[r])||b.RequestSince[r]<-1)throw new InvalidDataException("Stock local invalide.");}
   HashSet<string> slots=new HashSet<string>();foreach(Porter p in d.Porters){if(p==null||p.Slot<0||p.Slot>1||p.Phase<0||p.Phase>4||p.Resource<0||p.Resource>3||!Finite(p.Amount)||p.Amount<0||p.Amount>10||((p.Phase==0||p.Phase==4)?p.Amount!=0:p.Amount<=0)||!Finite(p.X)||!Finite(p.Y)||p.X<0||p.Y<0||p.X>=Rules.MapSize||p.Y>=Rules.MapSize||Water((int)p.X,(int)p.Y)||!slots.Add(p.DepotX+"/"+p.DepotY+"/"+p.Slot))throw new InvalidDataException("Porteur invalide.");Building depot=d.Buildings.Find(delegate(Building b){return b!=null&&b.X==p.DepotX&&b.Y==p.DepotY;});if(!IsDepot(depot))throw new InvalidDataException("Dépôt invalide.");if(p.Phase!=0&&p.Phase!=4&&!d.Buildings.Exists(delegate(Building b){return b!=null&&b.X==p.TargetX&&b.Y==p.TargetY&&!b.UnderConstruction&&(ResourceIndex(b.Kind)>=0||b.Kind==2);}))throw new InvalidDataException("Livraison invalide.");}
   if(d.LogisticsVersion==1)for(int r=0;r<4;r++){double total=0;foreach(Building b in d.Buildings){if(b==null)continue;if(IsDepot(b))total+=b.LocalStock[r];else {double capacity=b.Kind==2?(r<2?10:r==3?30:0):ResourceIndex(b.Kind)==r?30:0;if(b.LocalStock[r]>capacity+1e-7)throw new InvalidDataException("Capacité locale invalide.");}double reserved=0,incoming=0;foreach(Porter p in d.Porters){if(p.Resource!=r)continue;if(p.Phase==1&&p.TargetX==b.X&&p.TargetY==b.Y)reserved+=p.Amount;if(p.Phase==3&&p.TargetX==b.X&&p.TargetY==b.Y)incoming+=p.Amount;}if(reserved>b.LocalStock[r]+1e-7||incoming>0&&(b.Kind!=2||r>1||b.LocalStock[r]+incoming>10+1e-7))throw new InvalidDataException("Réservation invalide.");}if(Math.Abs(total-d.Resources[r])>1e-6)throw new InvalidDataException("Total des dépôts incohérent.");}
  }
 }
}
