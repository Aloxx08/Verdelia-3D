using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  string ConstructionLabel(Building site){return "Construction : "+Math.Floor(site.ConstructionProgress*100)+" % · "+Math.Ceiling(site.ConstructionRemaining)+" s restantes";}
  void DrawConstructionProgress(Graphics g,Building site,RectangleF area){
   Title(g,"Chantier en cours",new RectangleF(area.X,area.Y,area.Width,25),18,Gold);
   FitText(g,ConstructionLabel(site),new RectangleF(area.X,area.Y+35,area.Width,22),13,Ink,true);
   RectangleF bar=new RectangleF(area.X,area.Y+68,area.Width,12);Fill(g,Line,bar);bar.Width*=(float)site.ConstructionProgress;Fill(g,Gold,bar);
   Wrap(g,"Les villageois construisent ce bâtiment. Il sera utilisable à la fin du chantier.",new RectangleF(area.X,area.Y+94,area.Width,43),12,Muted);
  }
  void DrawConstructionCard(Graphics g,Building site){
   DrawConstructionProgress(g,site,new RectangleF(20,20,buildingCard.Width-40,150));
   Button(g,buildingCard,"Fermer les détails",new RectangleF(18,buildingCard.Height-38,buildingCard.Width-36,27),delegate{CloseBuildingDetails();Scene.Focus();},false);
  }
 }
}
