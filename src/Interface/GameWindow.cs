using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow:Form {
  public World World;public readonly Camera Camera=new Camera();public SceneControl Scene=new SceneControl();public AmbientLife Life;
  readonly bool preview;readonly Stopwatch clock=Stopwatch.StartNew();double previous,debt,saveSeconds,nextDiagnostic=5;FramePump pump;readonly Timer uiTimer=new Timer();
  readonly Mesh actors=new Mesh(),overlay=new Mesh();int sceneSignature=int.MinValue;string overlayKey;double lastActorTime=-1;int lastActorCount=-1;bool actorsDetailed;int lastConvoyId=-1;
  public int Selected=-1,Tab,HoverX=-1,HoverY=-1;public Building Inspected;public string Status="Une tribu, une vallée. Une nouvelle dimension.",SaveStatus="Sauvegarde 3D indépendante";public bool Shadows=true;Point lastMouse;MouseButtons dragging=MouseButtons.None;
  public int StaticRebuilds {get;private set;}
  public PrototypeWindow(World world,bool isPreview){World=world;preview=isPreview;if(World.NeedsFoundationPlacement){Selected=Rules.MainBuilding;Status=World.FoundationRequired;}if(World.FoundationSite!=null)Status="Construction du bâtiment principal en cours.";Life=new AmbientLife(world);Text="Verdélia 3D — Prototype indépendant";ClientSize=new Size(1500,940);MinimumSize=new Size(1120,740);StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(17,25,29);AutoScaleMode=AutoScaleMode.None;KeyPreview=true;
   try{Icon=new Icon(ProjectPaths.Asset("Verdelia.ico"));}catch{}
   Controls.Add(Scene);CreateHud();Scene.Render=RenderScene;Scene.Failed=delegate(Exception ex){if(pump!=null)pump.SetActive(false);Status="Erreur graphique : "+ex.Message;InvalidateHud();};
   Scene.MouseDown+=SceneDown;Scene.MouseMove+=SceneMove;Scene.MouseUp+=delegate{dragging=MouseButtons.None;Scene.Capture=false;};Scene.MouseLeave+=delegate{if(dragging==MouseButtons.None){HoverX=HoverY=-1;overlayKey=null;}};
   Scene.MouseCaptureChanged+=delegate{if(!Scene.Capture)dragging=MouseButtons.None;};
   Scene.MouseWheel+=delegate(object sender,MouseEventArgs e){Camera.Distance=Math.Max(5.5f,Math.Min(120,Camera.Distance*(e.Delta>0?.89f:1.12f)));};
   KeyDown+=delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Escape){RoadMode=false;Selected=World.NeedsFoundationPlacement?Rules.MainBuilding:-1;Inspected=null;CloseBuildingDetails();overlayKey=null;}if(e.KeyCode==Keys.Space){World.Gather();e.SuppressKeyPress=true;}if(e.Control&&e.KeyCode==Keys.S){Save();e.SuppressKeyPress=true;}if(e.KeyCode==Keys.Home){Camera.X=Camera.Y=11.5f;Camera.Yaw=.79f;Camera.Pitch=.85f;Camera.Distance=22;}if(e.KeyCode==Keys.M){Camera.X=Camera.Y=Rules.MapSize*.5f;Camera.Distance=100;Camera.Pitch=.85f;}if(e.KeyCode==Keys.Q)Camera.Yaw-=.12f;if(e.KeyCode==Keys.E)Camera.Yaw+=.12f;if(e.KeyCode==Keys.Left)Camera.Pan(35,0);if(e.KeyCode==Keys.Right)Camera.Pan(-35,0);if(e.KeyCode==Keys.Up)Camera.Pan(0,35);if(e.KeyCode==Keys.Down)Camera.Pan(0,-35);InvalidateHud();};
   Resize+=delegate{LayoutHud();if(pump!=null)pump.SetActive(Visible&&WindowState!=FormWindowState.Minimized);};
   uiTimer.Interval=200;uiTimer.Tick+=delegate{AdvanceClock();InvalidateHud();};
   FormClosing+=delegate(object sender,FormClosingEventArgs e){if(!preview&&!Save()&&MessageBox.Show("La sauvegarde 3D a échoué. Quitter quand même ?","Verdélia 3D",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)e.Cancel=true;};LayoutHud();
  }
  protected override void OnShown(EventArgs e){base.OnShown(e);try{InitializeRenderer();if(!preview){pump=new FramePump(Scene,delegate{AdvanceClock();Scene.Refresh();Diagnostics();},delegate{return 60;});previous=clock.Elapsed.TotalSeconds;pump.SetActive(true);uiTimer.Start();}}catch(Exception ex){MessageBox.Show(ex.Message,"Initialisation du prototype 3D",MessageBoxButtons.OK,MessageBoxIcon.Error);Close();}}
  public void InitializeRenderer(){if(Scene.Renderer==null)Scene.Initialize();}
  void AdvanceClock(){if(preview)return;double now=clock.Elapsed.TotalSeconds,dt=Math.Max(0,Math.Min(2,now-previous));previous=now;debt+=dt;bool founding=World.AwaitingFoundation;while(debt>=.1){World.Tick(.1);debt-=.1;}if(founding&&!World.AwaitingFoundation)Status="Bâtiment principal terminé. La partie commence.";if(!World.NeedsFoundationPlacement)Life.Tick(dt);saveSeconds+=dt;if(saveSeconds>=15){Save();saveSeconds=0;}}
  public bool Save(){if(preview)return true;try{SaveStore.Save(World,SaveStore.DefaultPath);SaveStatus="3D sauvegardée à "+DateTime.Now.ToString("HH:mm");return true;}catch(Exception ex){SaveStatus="Échec de sauvegarde 3D";Status=ex.Message;return false;}}
  void Diagnostics(){if(preview||clock.Elapsed.TotalSeconds<nextDiagnostic)return;nextDiagnostic=clock.Elapsed.TotalSeconds+5;try{using(Process p=Process.GetCurrentProcess())File.WriteAllText(ProjectPaths.Log("performance-3d.log"),DateTime.Now.ToString("s")+"\nGPU : "+Scene.Renderer.Device+"\nBoucle rendu : "+pump.Fps.ToString("F1")+" images/s\nGeometrie statique : "+(Scene.Renderer.Land.Count+Scene.Renderer.Objects.Count)+" sommets\nRAM : "+p.WorkingSet64/1048576+" Mio\nOmbres : 2048 x 2048\nSauvegarde : "+SaveStore.DefaultPath);}catch{}}
  protected override void Dispose(bool disposing){if(disposing){if(pump!=null)pump.Dispose();uiTimer.Dispose();DisposeHud();if(Icon!=null)Icon.Dispose();}base.Dispose(disposing);}
 }
}


