using System;
using System.Drawing;
using Verdelia;
namespace Verdelia3D {
 public partial class PrototypeWindow {
  string MarketRole {get{return World.LocalMarkets?"Rapporte des pièces et dessert les logements dans un rayon de 10 parcelles à vol d'oiseau. Couverture active après construction, sans cumul de bonus.":BuildingRoles[1];}}
  void DrawMarketCoverage(Mesh mesh,int x,int y){
   mesh.Ox=mesh.Oy=mesh.Oz=mesh.Angle=0;mesh.FollowTerrain=true;
   for(int i=0;i<160;i++){double a=i*Math.PI*2/160;float px=x+.5f+(float)Math.Cos(a)*10,py=y+.5f+(float)Math.Sin(a)*10;if(px>=0&&py>=0&&px<Rules.MapSize&&py<Rules.MapSize)mesh.Box(px,py,.045f,.16f,.16f,.018f,Gold);}
   foreach(Building b in World.Data.Buildings)if((b.Kind==0||b.Kind==6)&&World.InMarketRange(x,y,b)){
    mesh.Box(b.X+.02f,b.Y+.02f,.04f,.96f,.05f,.02f,Green);mesh.Box(b.X+.02f,b.Y+.93f,.04f,.96f,.05f,.02f,Green);mesh.Box(b.X+.02f,b.Y+.02f,.04f,.05f,.96f,.02f,Green);mesh.Box(b.X+.93f,b.Y+.02f,.04f,.05f,.96f,.02f,Green);
   }mesh.FollowTerrain=false;
  }
 }
}
