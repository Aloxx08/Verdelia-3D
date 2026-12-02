using System;
using System.Drawing;
using Verdelia;
namespace Verdelia3D {
 public partial class PrototypeWindow {
  public bool RoadMode,RemoveRoad;
  void LegacyStartRoad(bool remove){RoadMode=true;RemoveRoad=remove;Selected=-1;Inspected=null;CloseBuildingDetails();overlayKey=null;InvalidateHud();Scene.Focus();}
  void LegacyDrawRoadCommands(Graphics g){RectangleF a=CommandArea;Title(g,"Chemins de transport",new RectangleF(a.X,a.Y,a.Width,24),17,Gold);Wrap(g,"1 pièce par parcelle · pose immédiate · aucun entretien. Porteurs : +50 % sur les chemins tracés. Clique une parcelle pour valider le coût affiché.",new RectangleF(a.X,a.Y+30,a.Width,50),12,Ink);Button(g,sidebar,"Tracer : 1 pièce",new RectangleF(a.X,a.Y+90,150,30),delegate{StartRoad(false);},RoadMode&&!RemoveRoad);Button(g,sidebar,"Retirer : sans remboursement",new RectangleF(a.X+158,a.Y+90,Math.Min(230,a.Width-158),30),delegate{StartRoad(true);},RoadMode&&RemoveRoad);if(RoadMode){string error=World.CanRoad(HoverX,HoverY,RemoveRoad);FitText(g,error??(RemoveRoad?"Clic : retirer · aucun remboursement":"Clic : poser · coût total 1 pièce"),new RectangleF(a.X,a.Y+130,a.Width,22),12,error==null?Green:Gold,false);}}
  void DrawRoadNetwork(Mesh m){m.Ox=m.Oy=m.Oz=m.Angle=0;m.FollowTerrain=true;m.Material=0;for(int x=0;x<Rules.MapSize;x++)for(int y=0;y<Rules.MapSize;y++)if(World.HasRoad(x,y)){
   for(int i=0;i<4;i++)for(int j=0;j<4;j++)m.Box(x+.12f+i*.19f,y+.12f+j*.19f,.045f,.18f,.18f,.018f,Color.FromArgb(158,164,165));
  }m.FollowTerrain=false;}
 }
}
