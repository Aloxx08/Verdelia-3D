using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  public void HoverAt(int px,int py){V3 ground;if(Camera.Ground(px,py,Scene.Width,Scene.Height,out ground)){HoverX=(int)Math.Floor(ground.X);HoverY=(int)Math.Floor(ground.Y);}else HoverX=HoverY=-1;}
  public Building PickAt(int px, int py) {
   V3 eye = Camera.Eye, ray = Camera.Ray(px, py, Scene.Width, Scene.Height);
   Building best = null;
   float nearest = float.MaxValue;
   foreach (Building building in World.Data.Buildings) {
    int era = building.Era < 0 ? World.Data.Age : building.Era;
    float height = building.Kind == Rules.MainBuilding ? 1.65f : building.Kind >= 7 ? .9f : building.Kind == 3 ? 1.8f
     : building.Kind == 4 ? 2.5f : building.Kind == 6 && era >= 6 ? 3.1f
     : building.Kind == 5 && era == 4 ? 2.15f : era < 2 ? 1.15f : 1.95f;
    float ground = Landscape.BuildingBase(building.X, building.Y);
    V3 minimum = new V3(building.X + .05f, building.Y + .05f, ground);
    V3 maximum = new V3(building.X + .98f, building.Y + .98f,
     ground + height + (building.Level - 1) * .22f + .15f);
    float distance;
    if (RayBounds.TryHit(eye, ray, minimum, maximum, out distance) && distance < nearest) {
     nearest = distance;
     best = building;
    }
   }
   V3 terrainHit;
   if (best != null && Camera.Ground(px, py, Scene.Width, Scene.Height, out terrainHit)
    && (terrainHit - eye).Length + .05f < nearest)
    return null;
   return best;
  }
  void SceneDown(object sender,MouseEventArgs e){Scene.Focus();lastMouse=e.Location;if(e.Button==MouseButtons.Right||e.Button==MouseButtons.Middle){dragging=e.Button;Scene.Capture=true;return;}if(e.Button!=MouseButtons.Left)return;HoverAt(e.X,e.Y);if(RoadMode){Status=World.SetRoad(HoverX,HoverY,RemoveRoad)??(RemoveRoad?"Chemin retiré.":"Chemin posé : 1 pièce.");overlayKey=null;Save();InvalidateHud();return;}if(World.NeedsFoundationPlacement)Selected=Rules.MainBuilding;if(Selected>=0){string error=World.Build(Selected,HoverX,HoverY);Status=error??Rules.Name(World.Data.Age,Selected)+" : chantier lancé.";if(error==null){if(Selected==Rules.MainBuilding){Inspected=World.At(HoverX,HoverY);Selected=-1;Status="Construction du bâtiment principal en cours.";}Save();}}else{if(PickConvoy(e.X,e.Y))return;Inspected=PickAt(e.X,e.Y);CloseBuildingDetails();}overlayKey=null;InvalidateHud();}
  void SceneMove(object sender,MouseEventArgs e){if(dragging==MouseButtons.Right)Camera.Pan(e.X-lastMouse.X,e.Y-lastMouse.Y);else if(dragging==MouseButtons.Middle){Camera.Yaw-=(e.X-lastMouse.X)*.009f;Camera.Pitch=Math.Max(.35f,Math.Min(1.32f,Camera.Pitch+(e.Y-lastMouse.Y)*.006f));}else{HoverAt(e.X,e.Y);if(World.NeedsFoundationPlacement)Selected=Rules.MainBuilding;if(Selected>=0||RoadMode)InvalidateHud();}lastMouse=e.Location;}
 }
}



