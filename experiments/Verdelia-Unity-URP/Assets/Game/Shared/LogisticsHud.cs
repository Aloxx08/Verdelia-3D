using System;
using System.Drawing;
using Verdelia;
namespace Verdelia3D {
 public partial class PrototypeWindow {
  string LogisticsDetails(Building b){
   string text=World.LogisticsStatus(b)+"\n";for(int r=0;r<4;r++)if(World.IsDepot(b)||World.ResourceIndex(b.Kind)==r||b.Kind==2&&(r<2||r==3))text+=Rules.ResourceNames[r]+" : "+N(b.LocalStock[r])+" / "+(World.IsDepot(b)?200:b.Kind==2&&r<2?10:30)+"   ";
   Building depot=World.IsDepot(b)?b:World.AssignedDepot(b);if(depot!=null)text+="\nDépôt : "+Rules.Name(World.BuildingEra(depot),depot.Kind)+" ("+depot.X+", "+depot.Y+")";
   foreach(Porter p in World.Data.Porters)if(p.Phase!=0&&(World.IsDepot(b)?p.DepotX==b.X&&p.DepotY==b.Y:p.TargetX==b.X&&p.TargetY==b.Y))text+="\nPorteur "+(p.Slot+1)+" : "+(p.Phase==1?"collecte prévue":p.Phase==4?"retour au dépôt":"en transit")+" · "+N(p.Amount)+" "+Rules.ResourceNames[p.Resource];
   return text;
  }
  void DrawLogisticsCommands(Graphics g,Building b){RectangleF a=CommandArea;Title(g,"Stockage et livraisons",new RectangleF(a.X,a.Y,a.Width,24),17,Gold);Wrap(g,LogisticsDetails(b),new RectangleF(a.X,a.Y+30,a.Width,a.Height-30),12,Ink);}
  void DrawLogisticsCard(Graphics g){
   Title(g,Rules.Types[detailKind].Name,new RectangleF(20,16,buildingCard.Width-40,25),18,Gold);
   string text=detailBuilding!=null?LogisticsDetails(detailBuilding):"200 unités par ressource · 2 porteurs\nPortée : 12 parcelles avec accès terrestre.\nCoût : 80 pièces, 20 bois et 10 pierre.\nConstruction : 20 secondes.\nCapacités fixes à toutes les époques.";
   Wrap(g,text,new RectangleF(20,54,buildingCard.Width-40,buildingCard.Height-140),12,Ink);
   if(detailBuilding==null)Button(g,buildingCard,"Choisir un emplacement",new RectangleF(18,buildingCard.Height-76,buildingCard.Width-36,29),delegate{SelectConstruction(detailKind);},true);
   Button(g,buildingCard,"Fermer les détails",new RectangleF(18,buildingCard.Height-38,buildingCard.Width-36,27),delegate{CloseBuildingDetails();Scene.Focus();},false);
  }
  void DrawDepotCoverage(Mesh mesh,int x,int y){
   mesh.Ox=mesh.Oy=mesh.Oz=mesh.Angle=0;mesh.FollowTerrain=true;
   for(int i=0;i<96;i++){double a=i*Math.PI*2/96;float px=x+.5f+(float)Math.Cos(a)*12,py=y+.5f+(float)Math.Sin(a)*12;if(px>=0&&py>=0&&px<Rules.MapSize&&py<Rules.MapSize)mesh.Box(px,py,.04f,.12f,.12f,.015f,Gold);}
   foreach(Building b in World.Data.Buildings)if(World.ResourceIndex(b.Kind)>=0||b.Kind==2){double dx=b.X-x,dy=b.Y-y;if(dx*dx+dy*dy<=144){bool reachable=false;for(int i=0;i<4;i++){int gx=x+(i==0?1:i==2?-1:0),gy=y+(i==1?1:i==3?-1:0);if(World.LogisticsRoute(gx,gy,b)!=null)reachable=true;}mesh.Box(b.X+.02f,b.Y+.02f,.035f,.96f,.96f,.015f,reachable?Green:Color.IndianRed);}}
   mesh.FollowTerrain=false;
  }
 }
}
