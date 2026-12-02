using System;
using System.Collections.Generic;
using System.Drawing;
using Verdelia;
using UnityEngine;

namespace Verdelia3D {
 public partial class PrototypeWindow : IDisposable {
  public World World;public readonly Camera Camera=new Camera();public SceneControl Scene=new SceneControl();public AmbientLife Life;
  public readonly List<HudPane> Controls=new List<HudPane>();
  public int Selected=-1,Tab,HoverX=-1,HoverY=-1;public Building Inspected;
  public string Status="Une tribu, une vallée. Une nouvelle dimension.",SaveStatus="Sauvegarde Unity indépendante";public bool Shadows=true;
  internal void SetActorOrder(bool native){actors.UnityOrder=native;lastActorTime=-1;}
  internal void ReuploadFrozenActors(){Scene.Renderer.Upload(Scene.Renderer.Actors,actors,true);}
  readonly Mesh actors=new Mesh(),overlay=new Mesh();int sceneSignature=int.MinValue;string overlayKey;double lastActorTime=-1;int lastActorCount=-1;bool actorsDetailed;int lastConvoyId=-1;
  double debt,saveSeconds,hudSeconds;readonly string savePath;readonly bool preview;
  public int StaticRebuilds {get;private set;}
  public bool AllowInput=true;
  Size size;public Size ClientSize {get{return size;}set{size=value;LayoutHud();LayoutAtlas();InvalidateHud();}}
  public PrototypeWindow(World world,string path,bool test=false) {
   World=world;savePath=path;preview=test;Life=new AmbientLife(world);
   if(world.NeedsFoundationPlacement){Selected=Rules.MainBuilding;Status=World.FoundationRequired;}
   CreateHud();foreach(var pane in Controls)pane.Owner=Controls;
   ClientSize=new Size(1500,940);
  }
  public void Tick(double dt) {
   dt=Math.Max(0,Math.Min(2,dt));debt+=dt;bool founding=World.AwaitingFoundation;
   while(debt>=.1){Scene.Renderer?.CaptureMotion(World);World.Tick(.1);debt-=.1;}
   if(founding&&!World.AwaitingFoundation)Status="Bâtiment principal terminé. La partie commence.";
   if(!World.NeedsFoundationPlacement)Life.Tick(dt);
   saveSeconds+=dt;if(saveSeconds>=15){Save();saveSeconds=0;}
   hudSeconds+=dt;if(hudSeconds>=.2){InvalidateHud();hudSeconds=0;if(atlasBrand!=null){atlasBrand.Invalidate();atlasCard.Invalidate();atlasFacts.Invalidate();atlasDock.Invalidate();atlasPlacement.Invalidate();}}
  }
  public bool Save(){if(preview)return true;try{SaveStore.Save(World,savePath);SaveStatus="Unity sauvegardée à "+DateTime.Now.ToString("HH:mm");return true;}catch(Exception ex){SaveStatus="Échec de sauvegarde Unity";Status=ex.Message;return false;}}
  public void HoverAt(int x,int y){V3 p;if(Camera.Ground(x,y,Scene.Width,Scene.Height,out p)){HoverX=(int)Math.Floor(p.X);HoverY=(int)Math.Floor(p.Y);}else HoverX=HoverY=-1;}
  public Building PickAt(int x,int y) {
   V3 eye=Camera.Eye,ray=Camera.Ray(x,y,Scene.Width,Scene.Height);Building best=null;float nearest=float.MaxValue;
   foreach(var b in World.Data.Buildings) {
    int era=World.BuildingEra(b);float h=b.Kind==Rules.MainBuilding?1.65f:b.Kind>=7?.9f:b.Kind==3?1.8f:b.Kind==4?2.5f:b.Kind==6&&era>=6?3.1f:b.Kind==5&&era==4?2.15f:era<2?1.15f:1.95f;
    float z=Landscape.BuildingBase(b.X,b.Y),distance;
    if(RayBounds.TryHit(eye,ray,new V3(b.X+.05f,b.Y+.05f,z),new V3(b.X+.98f,b.Y+.98f,z+h+(b.Level-1)*.22f+.15f),out distance)&&distance<nearest){best=b;nearest=distance;}
   }
   V3 ground;if(best!=null&&Camera.Ground(x,y,Scene.Width,Scene.Height,out ground)&&(ground-eye).Length+.05f<nearest)return null;return best;
  }
  public void ClickScene(int x,int y) {
   HoverAt(x,y);
   if(RoadMode){BeginRoadStroke(HoverX,HoverY);EndRoadStroke();return;}
   if(World.NeedsFoundationPlacement)Selected=Rules.MainBuilding;
   if(Selected>=0){string error=World.Build(Selected,HoverX,HoverY);Status=error??Rules.Name(World.Data.Age,Selected)+" : chantier lancé.";if(error==null){if(Selected==Rules.MainBuilding){Inspected=World.At(HoverX,HoverY);Selected=-1;Status="Construction du bâtiment principal en cours.";}Save();}}
   else {if(PickConvoy(x,y))return;Inspected=PickAt(x,y);CloseBuildingDetails();}overlayKey=null;InvalidateHud();
  }
  public void Key(KeyCode key,bool control) {
   if(key==KeyCode.G){guideHidden=!guideHidden;UpdateVillageGuidance();}
   if(key==KeyCode.Escape){atlasCatalog=atlasDrawer=atlasStats=false;atlasDock?.Invalidate();CancelRoadStroke();RoadMode=false;Selected=World.NeedsFoundationPlacement?Rules.MainBuilding:-1;Inspected=null;CloseBuildingDetails();overlayKey=null;}
   if(key==KeyCode.Return&&RoadMode&&RoadStroke.Count>0)ConfirmRoadStroke();if(control&&key==KeyCode.S)Save();
   if(key==KeyCode.Home){Camera.X=Camera.Y=11.5f;Camera.Yaw=.79f;Camera.Pitch=.85f;Camera.Distance=22;}
   if(key==KeyCode.M){Camera.X=Camera.Y=Rules.MapSize*.5f;Camera.Distance=100;Camera.Pitch=.85f;}
   if(key==KeyCode.Q)Camera.Yaw-=.12f;if(key==KeyCode.E)Camera.Yaw+=.12f;
   if(key==KeyCode.LeftArrow)Camera.Pan(35,0);if(key==KeyCode.RightArrow)Camera.Pan(-35,0);if(key==KeyCode.UpArrow)Camera.Pan(0,35);if(key==KeyCode.DownArrow)Camera.Pan(0,-35);InvalidateHud();
  }
  int drag=-1;string tooltip;float tooltipSince;
  HudPane PointerPane(int x,int y){for(int i=Controls.Count-1;i>=0;i--)if(Controls[i].Visible&&Controls[i].Bounds.Contains(x,y))return Controls[i];return null;}
  public void TrackPointer(int x,int y){
   var hit=PointerPane(x,y);string hint=null;
   foreach(var pane in Controls){
    Point p=pane==hit?new Point(x-pane.Left,y-pane.Top):new Point(-1,-1);
    if(p!=pane.Pointer){
     bool changed=pane==sidebar;
     foreach(var button in pane.Buttons)changed|=button.Rect.Contains(p)!=button.Rect.Contains(pane.Pointer);
     pane.Pointer=p;
     if(changed)pane.Invalidate();
    }
    if(pane==hit)foreach(var button in pane.Buttons)if(button.Rect.Contains(p))hint=button.Hint;
   }
   if(hint!=tooltip){tooltip=hint;tooltipSince=Time.realtimeSinceStartup;}
   int oldX=HoverX,oldY=HoverY;
   if(hit==null&&Scene.Bounds.Contains(x,y))HoverAt(x-Scene.Left,y-Scene.Top);else HoverX=HoverY=-1;
   if(oldX!=HoverX||oldY!=HoverY){overlayKey=null;atlasCard?.Invalidate();atlasPlacement?.Invalidate();sidebar.Invalidate();}
  }
  public void DrawUnityHud() {
   SyncAtlas();var e=Event.current;var mouse=e.mousePosition;
   // Runtime OnGUI sends Layout/Repaint but never MouseMove. Sample the pointer
   // on every event, including frames where no mouse button is held.
   if(AllowInput)TrackPointer((int)mouse.x,(int)mouse.y);
   if(e.type==EventType.Repaint)foreach(var pane in Controls)pane.Paint();
   if(!AllowInput)return;
   HudPane hit=PointerPane((int)mouse.x,(int)mouse.y);
   if(tooltip!=null&&Time.realtimeSinceStartup-tooltipSince>.4f){var style=new GUIStyle(GUI.skin.box){wordWrap=true,alignment=TextAnchor.UpperLeft,fontSize=12};GUI.Box(new Rect(Math.Min(mouse.x+15,ClientSize.Width-370),Math.Max(90,Math.Min(mouse.y+18,ClientSize.Height-160)),355,140),tooltip,style);}
   if(e.type==EventType.KeyDown){Key(e.keyCode,e.control);e.Use();return;}
   if(DrawingRoad&&e.type==EventType.MouseDrag){if(hit==null)ExtendRoadStroke(HoverX,HoverY);e.Use();return;}
   if(e.type==EventType.MouseUp){if(DrawingRoad){if(hit==null)ExtendRoadStroke(HoverX,HoverY);EndRoadStroke();e.Use();}drag=-1;return;}
   if(drag>=0&&e.type==EventType.MouseDrag){if(drag==1)Camera.Pan(e.delta.x,e.delta.y);else {Camera.Yaw-=e.delta.x*.009f;Camera.Pitch=Math.Max(.35f,Math.Min(1.32f,Camera.Pitch+e.delta.y*.006f));}e.Use();return;}
   if(hit!=null) {
    hit.Pointer=new Point((int)mouse.x-hit.Left,(int)mouse.y-hit.Top);
    if(e.type==EventType.MouseDown&&e.button==0){for(int i=hit.Buttons.Count-1;i>=0;i--)if(hit.Buttons[i].Rect.Contains(hit.Pointer)){var action=hit.Buttons[i].Action;action?.Invoke();break;}e.Use();}
    else if(e.type==EventType.ScrollWheel){hit.Scroll?.Invoke((int)(-e.delta.y*40));e.Use();}return;
   }
   if(Scene.Bounds.Contains((int)mouse.x,(int)mouse.y)) {
    if(World.NeedsFoundationPlacement)Selected=Rules.MainBuilding;
    if(e.type==EventType.MouseDown){if(e.button==0){if(RoadMode)BeginRoadStroke(HoverX,HoverY);else ClickScene((int)mouse.x-Scene.Left,(int)mouse.y-Scene.Top);}else drag=e.button;e.Use();}
    if(e.type==EventType.ScrollWheel){Camera.Distance=Math.Max(5.5f,Math.Min(120,Camera.Distance*(e.delta.y<0?.89f:1.12f)));e.Use();}
   }
  }
  public void Dispose(){foreach(var sheet in buildingSheets)sheet?.Dispose();atlasPortraits?.Dispose();atlasArt?.Dispose();atlasTerrain?.Dispose();DisposeHud();foreach(var pane in Controls)pane.Dispose();Scene.Renderer?.Dispose();}
 }
}
