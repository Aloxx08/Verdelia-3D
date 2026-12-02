using System;
using System.Collections.Generic;
using System.Drawing;
using Verdelia;
namespace Verdelia3D {
 public partial class PrototypeWindow {
  internal readonly List<Point> RoadStroke=new List<Point>();
  internal bool DrawingRoad;
  int roadSceneRevision=-1,roadPreviewRevision;
  public void BeginRoadStroke(int x,int y){CancelRoadStroke();DrawingRoad=true;ExtendRoadStroke(x,y);}
  public void ExtendRoadStroke(int x,int y){
   if(!DrawingRoad||x<0||y<0||x>=Rules.MapSize||y>=Rules.MapSize)return;
   var end=new Point(x,y);
   if(RoadStroke.Count==0)RoadStroke.Add(end);
   else{
    Point at=RoadStroke[RoadStroke.Count-1];int dx=Math.Abs(x-at.X),dy=Math.Abs(y-at.Y),sx=Math.Sign(x-at.X),sy=Math.Sign(y-at.Y),ix=0,iy=0;
    while(at!=end){
     if(ix<dx&&(iy>=dy||(1+2*ix)*dy<(1+2*iy)*dx)){at.X+=sx;ix++;}else{at.Y+=sy;iy++;}
     RoadStroke.Add(at);
    }
   }
   roadPreviewRevision++;overlayKey=null;InvalidateHud();
  }
  public void EndRoadStroke(){DrawingRoad=false;InvalidateHud();}
  public void CancelRoadStroke(){DrawingRoad=false;RoadStroke.Clear();roadPreviewRevision++;overlayKey=null;InvalidateHud();}
  public string ConfirmRoadStroke(){
   string error=World.CommitRoadPlan(RoadStroke,RemoveRoad);
   Status=error??(RemoveRoad?"Chemin retiré.":"Chemin construit. Porteurs : +50 % sur ce réseau.");
   if(error==null){CancelRoadStroke();Save();}InvalidateHud();return error;
  }
  void StartRoad(bool remove){CancelRoadStroke();RoadMode=true;RemoveRoad=remove;Selected=-1;Inspected=null;CloseBuildingDetails();overlayKey=null;InvalidateHud();Scene.Focus();}
  void DrawRoadCommands(Graphics g){
   RectangleF a=CommandArea;
   Title(g,"Chemins de transport",new RectangleF(a.X,a.Y,a.Width,25),18,Gold);
   Wrap(g,"Clique et glisse sur le terrain. Relâche pour examiner le tracé, puis confirme. 1 or par nouvelle parcelle · porteurs +50 %.",new RectangleF(a.X,a.Y+30,a.Width,43),13,Ink);
   Button(g,sidebar,"Tracer : 1 or / parcelle",new RectangleF(a.X,a.Y+82,190,32),()=>StartRoad(false),RoadMode&&!RemoveRoad);
   Button(g,sidebar,"Retirer un chemin",new RectangleF(a.X+200,a.Y+82,Math.Min(200,a.Width-200),32),()=>StartRoad(true),RoadMode&&RemoveRoad);
   if(RoadStroke.Count>0){
    int count;string error=World.ValidateRoadPlan(RoadStroke,RemoveRoad,out count);
    FitText(g,error??(count+" parcelles · "+(RemoveRoad?"aucun remboursement":count+" or")),new RectangleF(a.X,a.Y+122,a.Width,22),14,error==null?Green:Gold,true);
   }else FitText(g,"Le tracé reste gratuit tant que tu ne l’as pas confirmé.",new RectangleF(a.X,a.Y+125,a.Width,24),13,Muted,false);
  }
  int roadBuildingCount=-1;
  void UpdateRoadScene(){
   if(roadSceneRevision==World.RoadRevision&&roadBuildingCount==World.Data.Buildings.Count)return;
   var m=new Mesh();var paths=RoadVisuals.Network(World);
   for(int x=0;x<Rules.MapSize;x++)for(int y=0;y<Rules.MapSize;y++)if(World.HasRoad(x,y))RoadVisuals.Surface(m,x,y,paths);
   Scene.Renderer.Upload(Scene.Renderer.Roads,m,false);roadSceneRevision=World.RoadRevision;roadBuildingCount=World.Data.Buildings.Count;
  }
  void DrawRoadPreview(Mesh m){
   if(!RoadMode||RoadStroke.Count==0)return;
   int count;bool blocked=World.ValidateRoadPlan(RoadStroke,RemoveRoad,out count)!=null;
   m.FollowTerrain=true;m.Material=0;
   foreach(var p in new HashSet<Point>(RoadStroke))m.Box(p.X+.06f,p.Y+.06f,.11f,.88f,.88f,.012f,blocked?Color.FromArgb(229,82,61):Color.FromArgb(86,213,135));
   m.FollowTerrain=false;
  }
 }
}
