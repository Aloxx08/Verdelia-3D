using System;
using System.Collections;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;
using Verdelia;
using Verdelia3D;

public sealed partial class VerdeliaGame : MonoBehaviour {
 public PrototypeWindow Game {get;private set;}
 UnityEngine.Camera view;Light sun;string error;bool confirmNew,quitFailed,halted;
 string SavePath=>Reviewing?Path.GetFullPath(Path.Combine(Application.dataPath,"..","Review","civilisation-3d.xml")):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VerdeliaUnity","civilisation-3d.xml");
 bool Testing=>Array.IndexOf(Environment.GetCommandLineArgs(),"-verdeliaGameTest")>=0;
 double tickMs,renderMs,hudMs;int updateCount,hudCount;
 static long Clock()=>System.Diagnostics.Stopwatch.GetTimestamp();
 static double Milliseconds(long start)=>(Clock()-start)*1000.0/System.Diagnostics.Stopwatch.Frequency;
 void Start(){LoadOptions();CitySurfaces.Enabled=!(Testing&&Array.IndexOf(Environment.GetCommandLineArgs(),"-originalCity")>=0);TerrainTextures.Enabled=!(Testing&&Array.IndexOf(Environment.GetCommandLineArgs(),"-originalGround")>=0);Models.UseResidentCache=!(Testing&&Array.IndexOf(Environment.GetCommandLineArgs(),"-uncachedResidents")>=0);QualitySettings.vSyncCount=0;Application.targetFrameRate=Testing&&Array.IndexOf(Environment.GetCommandLineArgs(),"-uncapped")>=0?-1:60;Application.runInBackground=true;Application.wantsToQuit+=OnQuit;if(Testing)StartCoroutine(Array.IndexOf(Environment.GetCommandLineArgs(),"-experienceTest")>=0?ExperienceValidation():Array.IndexOf(Environment.GetCommandLineArgs(),"-builderTest")>=0?BuilderTest():Array.IndexOf(Environment.GetCommandLineArgs(),"-atlasFilm")>=0?AtlasFilm():Array.IndexOf(Environment.GetCommandLineArgs(),"-rigFilm")>=0?RigFilm():Array.IndexOf(Environment.GetCommandLineArgs(),"-walkProfile")>=0?WalkProfile():Array.IndexOf(Environment.GetCommandLineArgs(),"-porterPerf")>=0?PorterPerf():Array.IndexOf(Environment.GetCommandLineArgs(),"-porterTest")>=0?PorterViews():Array.IndexOf(Environment.GetCommandLineArgs(),"-treeTest")>=0?TreeViews():Array.IndexOf(Environment.GetCommandLineArgs(),"-shelterTest")>=0?ShelterViews():Smoke());else BeginMenu();}
 void Open(World world,bool preview=false) {
  foreach(var pilot in GetComponentsInChildren<NaturePilot>())Destroy(pilot.gameObject);
  if(Game!=null){Game.Dispose();Game=null;}if(view!=null)Destroy(view.gameObject);if(sun!=null)Destroy(sun.gameObject);halted=false;
  view=new GameObject("Caméra du jeu").AddComponent<UnityEngine.Camera>();view.tag="MainCamera";view.fieldOfView=45;view.nearClipPlane=.25f;view.farClipPlane=320;
  view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new UnityEngine.Color(.63f,.73f,.77f);
  sun=new GameObject("Soleil").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.LookRotation(new Vector3(26,-43,32));sun.intensity=1;sun.shadowBias=.03f;sun.shadowNormalBias=.08f;sun.shadows=LightShadows.Soft;
  SoftRealism.Configure(view,sun);
  var nature=new GameObject("Zone temoin - vegetation Unity");nature.transform.SetParent(transform,false);nature.AddComponent<NaturePilot>().Populate(world);
  SetPause(false);mainMenu=false;Game=new PrototypeWindow(world,SavePath,Testing||Reviewing||preview);Game.EnableAtlas();Game.AllowInput=!Testing;Game.Scene.Renderer=new Verdelia3D.Renderer(transform,view,sun);Game.Scene.Renderer.LegacyActorBuffers=!(Testing&&Array.IndexOf(Environment.GetCommandLineArgs(),"-pooledActorBuffers")>=0);Game.Scene.Renderer.ArticulatedPorters=!Testing;Game.SetActorOrder(!Testing);Resize();ApplyOptions(false);
 }
 System.Drawing.Size HudSize(){float scale=Mathf.Min(1,Mathf.Min(Screen.width/1120f,Screen.height/740f));return new System.Drawing.Size(Mathf.CeilToInt(Screen.width/scale),Mathf.CeilToInt(Screen.height/scale));}
 void Resize(){Game.ClientSize=HudSize();var r=Game.Scene.Bounds;float sx=Screen.width/(float)Game.ClientSize.Width,sy=Screen.height/(float)Game.ClientSize.Height;view.pixelRect=new Rect(r.X*sx,Screen.height-r.Bottom*sy,r.Width*sx,r.Height*sy);}
 void Update(){if(Game==null||halted)return;try{AnimateMenu();if(Game.ClientSize!=HudSize())Resize();long stamp=Clock();if(!paused)Game.Tick(Time.unscaledDeltaTime);UpdateVillageAudio();if(Testing)tickMs+=Milliseconds(stamp);stamp=Clock();Game.RenderScene();if(Testing){renderMs+=Milliseconds(stamp);updateCount++;}}catch(Exception ex){error=ex.ToString();Debug.LogException(ex);halted=true;if(Testing)Application.Quit(1);}}
 void OnGUI() {
  PauseInput();
  if(mainMenu){DrawMainMenu();}
  else if(Game!=null){GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/(float)Game.ClientSize.Width,Screen.height/(float)Game.ClientSize.Height,1));long stamp=Clock();Game.DrawUnityHud();AtlasMouse();if(Testing&&Event.current.type==EventType.Repaint){hudMs+=Milliseconds(stamp);hudCount++;}GUI.matrix=Matrix4x4.identity;}
  else {
   var box=new Rect(Screen.width/2-240,Screen.height/2-190,480,380);GUI.Box(box,"VERDÉLIA — UNITY");GUILayout.BeginArea(new Rect(box.x+25,box.y+42,430,320));
   GUILayout.Label("Retrouve ta civilisation dans Unity. Les parties Unity sont enregistrées séparément de la version précédente.");GUILayout.Space(18);
   GUI.enabled=File.Exists(SavePath);if(GUILayout.Button("Continuer la partie Unity",GUILayout.Height(38)))Try(()=>{string message;var world=SaveStore.Load(SavePath,out message);Open(world);if(message!=null)Game.Status=message;});GUI.enabled=true;
   if(GUILayout.Button(confirmNew?"Confirmer la nouvelle partie Unity":"Nouvelle partie",GUILayout.Height(38))){if(File.Exists(SavePath)&&!confirmNew)confirmNew=true;else Try(()=>{Open(new World());Game.Save();});}
   GUI.enabled=!File.Exists(SavePath)&&File.Exists(SaveStore.DefaultPath);
   if(GUILayout.Button("Importer une copie de ma partie 3D",GUILayout.Height(38)))Try(()=>Open(UnitySaveImport.Copy(SaveStore.DefaultPath,SavePath)));GUI.enabled=true;
   GUILayout.Label("L’import conserve l’original. Il est proposé lorsqu’aucune partie Unity n’existe encore.");GUILayout.EndArea();
  }
  if(paused)DrawPauseMenu();
  if(error!=null){GUI.Box(new Rect(30,100,Screen.width-60,200),error);if(GUI.Button(new Rect(40,255,160,32),"Fermer le message"))error=null;}
  if(quitFailed){GUI.Box(new Rect(30,100,600,130),"La sauvegarde a échoué. Réessayer avant de quitter ?");if(GUI.Button(new Rect(45,160,180,35),"Réessayer")){quitFailed=false;Application.Quit();}if(GUI.Button(new Rect(240,160,210,35),"Quitter sans sauvegarder")){Application.wantsToQuit-=OnQuit;Application.Quit();}}
 }
 void Try(Action action){try{action();error=null;}catch(Exception ex){error=ex.Message;Debug.LogException(ex);}}
 bool OnQuit(){if(Game==null||Testing||Game.Save())return true;quitFailed=true;return false;}
 void OnDestroy(){Application.wantsToQuit-=OnQuit;Game?.Dispose();}
 IEnumerator WalkProfile(){
  string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","WalkProfile"));
  Directory.CreateDirectory(dir);
  bool nativeTest=Array.IndexOf(Environment.GetCommandLineArgs(),"-nativeActorTest")>=0;
  bool rigTest=Array.IndexOf(Environment.GetCommandLineArgs(),"-rigPerf")>=0;
  bool compare=rigTest||nativeTest||Array.IndexOf(Environment.GetCommandLineArgs(),"-compareBuffers")>=0;
  string report=Path.Combine(dir,rigTest?"porteur-articule.csv":nativeTest?"native.csv":compare?"buffers.csv":"mesures.csv");
  File.WriteAllText(report,"methode,charge,images,fps,p50_ms,p95_ms,p99_ms,max_ms,pose16_ms,corps16_ms,accessoires16_ms,envoi_acteurs_ms,poses,envois\n");
  string stages=Path.Combine(dir,"etapes.csv");
  bool detail=!compare&&Array.IndexOf(Environment.GetCommandLineArgs(),"-uploadStages")>=0;
  if(detail)File.WriteAllText(stages,"charge,envois,copie_ms,conversion_ms,format_indices_ms,transfert_ms,limites_ms,total_ms\n");
  int pass=0;
  foreach(bool loaded in compare?new[]{false,false,true,true,true,true,false,false}:new[]{false,true,true,false}){
   bool pooled=compare&&(pass==1||pass==2||pass==5||pass==6);pass++;
   World world=VisualWorld(2,80);
   Open(world);if(rigTest){Game.SetActorOrder(true);Game.Scene.Renderer.ArticulatedPorters=pooled;}else if(nativeTest)Game.SetActorOrder(pooled);else if(compare)Game.Scene.Renderer.LegacyActorBuffers=!pooled;Game.Camera.X=10;Game.Camera.Y=10;Game.Camera.Distance=13;
   for(int i=0;i<16;i++)world.Data.Porters.Add(new Porter{Slot=i%2,Phase=loaded?3:1,Amount=loaded?4:0});
   var frames=new System.Collections.Generic.List<double>(2400);
   double start=Time.realtimeSinceStartupAsDouble,last=start;
   bool measuring=false;
   while(true){
    double now=Time.realtimeSinceStartupAsDouble, elapsed=now-start;
    if(measuring)frames.Add((now-last)*1000);
    if(measuring&&elapsed>=13)break;
    if(!measuring&&elapsed>=3){
     Models.PoseTicks=Models.BodyTicks=Models.GearTicks=Models.UploadTicks=0;
     Verdelia3D.Renderer.CopyTicks=Verdelia3D.Renderer.ConversionTicks=Verdelia3D.Renderer.LayoutTicks=Verdelia3D.Renderer.TransferTicks=Verdelia3D.Renderer.BoundsTicks=0;
     Models.PoseSamples=Models.UploadSamples=0;
     measuring=Models.MeasuringWalk=true;
    }
    for(int i=0;i<16;i++){
     var porter=world.Data.Porters[i];
     double leg=(elapsed*.8+(i%4)*.7)%6;
     porter.X=8.5+(leg<3?leg:6-leg);porter.Y=9.25+i/4*.42;
    }
    last=now;yield return null;
   }
   Models.MeasuringWalk=false;
   if((Models.PoseSamples==0&&!(rigTest&&pooled))||Models.UploadSamples==0||world.Data.Porters.Count!=16)throw new InvalidOperationException("Mesure incomplète");
   frames.Sort();double total=0;foreach(double ms in frames)total+=ms;
   double unit=1000.0/System.Diagnostics.Stopwatch.Frequency,group=unit*16/Math.Max(1,Models.PoseSamples);
   File.AppendAllText(report,string.Format(System.Globalization.CultureInfo.InvariantCulture,
    (rigTest&&pooled?"articule,":nativeTest&&pooled?"natif,":Game.Scene.Renderer.LegacyActorBuffers?"direct,":"reserve,")+"{0},{1},{2:F2},{3:F2},{4:F2},{5:F2},{6:F2},{7:F3},{8:F3},{9:F3},{10:F3},{11},{12}\n",
    loaded?1:0,frames.Count,1000*frames.Count/total,frames[frames.Count/2],frames[(int)(frames.Count*.95)],frames[(int)(frames.Count*.99)],frames[frames.Count-1],
    Models.PoseTicks*group,Models.BodyTicks*group,Models.GearTicks*group,Models.UploadTicks*unit/Models.UploadSamples,Models.PoseSamples,Models.UploadSamples));
   if(detail){
    double ms=unit/Models.UploadSamples;
    File.AppendAllText(stages,string.Format(System.Globalization.CultureInfo.InvariantCulture,"{0},{1},{2:F4},{3:F4},{4:F4},{5:F4},{6:F4},{7:F4}\n",loaded?1:0,Models.UploadSamples,
     Verdelia3D.Renderer.CopyTicks*ms,Verdelia3D.Renderer.ConversionTicks*ms,Verdelia3D.Renderer.LayoutTicks*ms,Verdelia3D.Renderer.TransferTicks*ms,Verdelia3D.Renderer.BoundsTicks*ms,Models.UploadTicks*ms));
   }
   if(compare&&!rigTest&&(pass==1||pass==4)){
    halted=true;
    string label=(nativeTest?"natif-":"")+(loaded?"charge":"vide");
    if(nativeTest){Game.SetActorOrder(false);Game.RenderScene();yield return null;}
    yield return new WaitForEndOfFrame();
    ScreenCapture.CaptureScreenshot(Path.Combine(dir,label+"-direct.png"));
    yield return null;yield return new WaitForEndOfFrame();
    if(nativeTest){Game.SetActorOrder(true);Game.RenderScene();}else{Game.Scene.Renderer.LegacyActorBuffers=false;Game.ReuploadFrozenActors();}
    yield return null;yield return new WaitForEndOfFrame();
    ScreenCapture.CaptureScreenshot(Path.Combine(dir,label+"-reserve.png"));
    yield return null;yield return new WaitForEndOfFrame();
   }
  }
  Application.Quit();
 }
 IEnumerator PorterPerf(){
  string root=Path.GetFullPath(Path.Combine(Application.dataPath,"..","IdlePorterValidation"));
  Models.PorterPilot=true;
  var town=VisualWorld(3,12);
  var worker=new Porter{X=8.5,Y=8.5,Slot=1};
  var direct=new Verdelia3D.Mesh();
  var copy=new Verdelia3D.Mesh();
  Models.ReuseIdlePorters=false;
  Models.DrawPilotPorter(direct,town,worker);
  Models.ReuseIdlePorters=true;
  Models.DrawPilotPorter(copy,town,worker);
  copy.Clear();
  Models.DrawPilotPorter(copy,town,worker);
  bool same=System.Linq.Enumerable.SequenceEqual(direct.Data(),copy.Data());
  var uv=direct.GetCharacterUV(direct.Count);
  var cachedUv=copy.GetCharacterUV(copy.Count);
  for(int i=0;same&&i<direct.Count;i++)same=uv[i].Equals(cachedUv[i]);
  if(!same){Debug.LogError("Géométrie ou texture du porteur au repos différente");Application.Quit(1);yield break;}
  Debug.Log("Porteur au repos identique : "+direct.Count+" sommets et coordonnées de texture");
  foreach(bool reuse in new[]{false,true,true,false}){
   Models.ReuseIdlePorters=reuse;
   string dir=Path.Combine(root,reuse?"cache":"direct");
   Directory.CreateDirectory(dir);
   yield return LocalStress(dir);
  }
  Application.Quit();
 }
 int atlasMouseStep;
 Vector2 atlasMouse;
 void AtlasMouse(){
  var original=Event.current;
  if(atlasMouseStep==0||original.type!=EventType.Repaint)return;
  int step=atlasMouseStep;atlasMouseStep=0;Game.AllowInput=true;
  try{
   Game.TrackPointer((int)atlasMouse.x,(int)atlasMouse.y);
   if(step==2){Event.current=new Event{type=EventType.MouseDown,button=0,mousePosition=atlasMouse};Game.DrawUnityHud();
    Event.current=new Event{type=EventType.MouseUp,button=0,mousePosition=atlasMouse};Game.DrawUnityHud();}
  }finally{Event.current=original;Game.AllowInput=false;}
 }
 IEnumerator AtlasFilm(){
  string path=Path.Combine(Application.dataPath,"..","AtlasValidation",Screen.width.ToString());Directory.CreateDirectory(path);
  var world=VisualWorld(0,12);world.Data.Resources[0]=world.Data.Resources[1]=100;Open(world);
  Game.Camera.X=10;Game.Camera.Y=11;Game.Camera.Distance=12;
  yield return new WaitForSecondsRealtime(2);
  var nav=Game.Controls.Find(p=>p.Name=="AtlasCommandes");var card=Game.Controls.Find(p=>p.Name=="AtlasConstruction");
  atlasMouse=new Vector2(nav.Left+58,nav.Top+22);atlasMouseStep=2;
  if(Array.IndexOf(Environment.GetCommandLineArgs(),"-portraits")>=0){
   yield return new WaitForSecondsRealtime(.4f);
   if(Array.IndexOf(Environment.GetCommandLineArgs(),"-atlasComplet")>=0)Game.ExportAtlasProofs(path);
   for(int kind=1;kind<=6;kind++){
    atlasMouse=new Vector2(card.Left+234,card.Top+220);atlasMouseStep=2;
    while(atlasMouseStep!=0)yield return null;
    yield return new WaitForSecondsRealtime(.35f);
    ScreenCapture.CaptureScreenshot(Path.Combine(path,"portrait-"+kind+".png"));
    yield return new WaitForSecondsRealtime(.3f);
   }
   Application.Quit();yield break;
  }
  for(int frame=0;frame<34;frame++){
   if(frame==6){if(!card.Visible)throw new Exception("Catalogue absent");atlasMouse=new Vector2(card.Left+120,card.Top+318);atlasMouseStep=2;}
   if(frame==10||frame==15||frame==22){
    if(Game.Selected!=0)throw new Exception("Abri non sélectionné");
    int x=frame==10?9:8;var point=Game.Camera.Project(new V3(x+.5f,9.5f,Landscape.Surface(x+.5f,9.5f)),Game.Scene.Width,Game.Scene.Height);
    atlasMouse=new Vector2(point.X,point.Y);atlasMouseStep=frame==22?2:1;
   }
   yield return new WaitForSecondsRealtime(.12f);
   ScreenCapture.CaptureScreenshot(Path.Combine(path,frame.ToString("D2")+".png"));
   yield return new WaitForEndOfFrame();
  }
  if(world.At(8,9)==null||!world.At(8,9).UnderConstruction)throw new Exception("Chantier absent");
  var map=Game.Controls.Find(p=>p.Name=="MiniMap");
  float oldX=Game.Camera.X,oldY=Game.Camera.Y;
  atlasMouse=new Vector2(map.Left+83,map.Top+71);atlasMouseStep=2;
  for(int i=0;i<20&&atlasMouseStep!=0;i++)yield return null;
  if(Game.Camera.X==oldX&&Game.Camera.Y==oldY)throw new Exception("Navigation carte absente: "+map.Visible+" "+map.Pointer+" "+map.Bounds+" "+map.Buttons.Count+" "+atlasMouseStep);
  Game.Camera.X=oldX;Game.Camera.Y=oldY;
  hudMs=0;hudCount=0;int first=Time.frameCount;float start=Time.realtimeSinceStartup;
  yield return new WaitForSecondsRealtime(10);
  File.WriteAllText(Path.Combine(path,"resultat.txt"),"Placement OK\nFPS="+((Time.frameCount-first)/(Time.realtimeSinceStartup-start))+"\nHUD CPU ms="+hudMs/hudCount);
  Application.Quit();
 }
 IEnumerator BuilderTest(){
  string dir=Path.Combine(Application.dataPath,"..","BuilderValidation");Directory.CreateDirectory(dir);
  foreach(bool rig in new[]{false,true}){
   string name=rig?"apres":"avant";
   var world=VisualWorld(0,12);
   var site=world.At(7,7);site.ConstructionTotal=20;site.ConstructionRemaining=20;
   Open(world);Game.Scene.Renderer.ArticulatedBuilders=rig;
   Game.Camera.X=7.04f;Game.Camera.Y=7.5f;Game.Camera.Distance=1.6f;Game.Camera.Pitch=.5f;Game.Camera.Yaw=2.6f;
   float start=Time.unscaledTime;int frame=0;
   while(Time.unscaledTime-start<23){
    if(Time.unscaledTime-start>=frame*.12f){
     ScreenCapture.CaptureScreenshot(Path.Combine(dir,name+frame.ToString("D3")+".png"));frame++;
    }
    yield return null;
   }
   if(site.UnderConstruction||Game.Scene.Renderer.BuilderCount!=0)throw new Exception("Fin du chantier incorrecte");
  }
  foreach(bool rig in new[]{false,true,true,false}){
   var world=VisualWorld(2,80);
   for(int i=0;i<8;i++){world.Data.Buildings[i].ConstructionTotal=20;world.Data.Buildings[i].ConstructionRemaining=20;}
   Open(world);Game.Scene.Renderer.ArticulatedBuilders=rig;Game.Camera.Distance=15;Game.Camera.X=7;Game.Camera.Y=4;
   yield return new WaitForSecondsRealtime(4);
   int first=Time.frameCount;float start=Time.unscaledTime;
   yield return new WaitForSecondsRealtime(10);
   File.AppendAllText(Path.Combine(dir,"mesures.txt"),(rig?"Articulés":"Anciens")+" FPS="+((Time.frameCount-first)/(Time.unscaledTime-start))+"\n");
   if(rig&&Game.Scene.Renderer.BuilderCount!=16)throw new Exception("Effectif incorrect");
  }
  Application.Quit();
 }
 IEnumerator RigFilm(){
  string root=Path.GetFullPath(Path.Combine(Application.dataPath,"..","RigFilm"));
  foreach(bool rig in new[]{false,true}){
   foreach(bool close in new[]{true,false}){
    string dir=Path.Combine(root,rig?"apres":"avant",close?"pres":"ville");
    Directory.CreateDirectory(dir);
    var world=VisualWorld(2,12);Open(world);Game.SetActorOrder(true);Game.Scene.Renderer.ArticulatedPorters=rig;
    var p=new Porter{TargetX=10,TargetY=7,DepotX=7,DepotY=7};world.Data.Porters.Add(p);
    Game.Camera.X=9;Game.Camera.Y=8.5f;Game.Camera.Distance=close?1.6f:9;
    double start=Time.realtimeSinceStartupAsDouble;int frame=0;
    while(frame<48){
     float t=(float)(Time.realtimeSinceStartupAsDouble-start);
     p.X=8.6+Mathf.Clamp(t-.3f,0,1.2f)*.55f;
     p.Y=8.35+Mathf.Clamp(t-2,0,1.3f)*.5f;
     if(close){Game.Camera.X=(float)p.X;Game.Camera.Y=(float)p.Y;Game.Camera.Pitch=.48f;Game.Camera.Distance=1.4f;}
     p.Phase=t<.3f||t>3.3f?0:t<1.8f?1:3;p.Amount=p.Phase==3?4:0;
     if(t>=frame*.08f){
      ScreenCapture.CaptureScreenshot(Path.Combine(dir,frame.ToString("D2")+".png"));frame++;
     }
     yield return null;
    }
    yield return new WaitForSecondsRealtime(.2f);
   }
  }
  Application.Quit();
 }
 IEnumerator PorterViews() {
  string root=Path.GetFullPath(Path.Combine(Application.dataPath,"..","PorterValidation"));
  foreach(bool pilot in new[]{false,true}){
   Models.PorterPilot=pilot;
   string dir=Path.Combine(root,pilot?"apres":"avant");
   Directory.CreateDirectory(dir);
   foreach(bool close in new[]{true,false}){
    World world=VisualWorld(2,12);
    Open(world);
    var porter=new Porter{X=9,Y=8.5,TargetX=10,TargetY=7,Phase=1};
    world.Data.Porters.Add(porter);
    Game.Camera.Distance=close?1.8f:10;
    Game.Camera.X=9;Game.Camera.Y=8.5f;
    for(int i=0;i<32;i++){
     float step=i<=14?i:Math.Max(0,29-i);
     porter.X=8.65+step*.048;
     porter.Amount=i>=15&&i<30?4:0;
     porter.Phase=i<15?1:i<30?2:0;
     porter.DepotX=7;porter.DepotY=7;
     world.Data.Seconds=i*.08;
     if(!world.Data.Porters.Contains(porter))world.Data.Porters.Add(porter);
     yield return new WaitForSecondsRealtime(.08f);
     ScreenCapture.CaptureScreenshot(Path.Combine(dir,(close?"pres":"ville")+i.ToString("D2")+".png"));
     
    yield return new WaitForEndOfFrame();
    }
   }
   yield return LocalStress(dir);
  }
  Application.Quit();
 }
 IEnumerator TreeViews() {
  string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","TreeValidation"));
  Directory.CreateDirectory(dir);
  foreach(bool enabled in new[]{false,true}){
   BroadleafTrial.Enabled=enabled;Open(VisualWorld(0,12));
   var renderer=Game.Scene.Renderer;
   Game.Camera.X=BroadleafTrial.Px;Game.Camera.Y=BroadleafTrial.Py;Game.Camera.Distance=4.5f;
   string name=enabled?"apres":"avant";
   yield return new WaitForSecondsRealtime(2);
   if(enabled&&(!renderer.TreeVisible||!renderer.TreeClose)){Debug.LogError("Feuillu de proximité absent");Application.Quit(1);yield break;}
   ScreenCapture.CaptureScreenshot(Path.Combine(dir,name+"-proche.png"));
   yield return new WaitForSecondsRealtime(1);
   Game.Camera.Distance=13;
   yield return new WaitForSecondsRealtime(3);
   if(enabled&&(!renderer.TreeVisible||renderer.TreeClose)){Debug.LogError("Feuillu distant absent");Application.Quit(1);yield break;}
   ScreenCapture.CaptureScreenshot(Path.Combine(dir,name+"-lisiere.png"));
   yield return new WaitForSecondsRealtime(1);
   int first=Time.frameCount;float start=Time.realtimeSinceStartup;
   yield return new WaitForSecondsRealtime(10);
   File.WriteAllText(Path.Combine(dir,name+".txt"),"FPS="+((Time.frameCount-first)/(Time.realtimeSinceStartup-start))+"\nGPU="+SystemInfo.graphicsDeviceName);
  }
  File.AppendAllText(Path.Combine(dir,"apres.txt"),"\nTriangles proches="+BroadleafTrial.Generate(true).Count/3+"\nTriangles lointains="+BroadleafTrial.Generate(false).Count/3);
  Application.Quit();
 }
 IEnumerator ShelterViews() {
  string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","ShelterValidation"));
  Directory.CreateDirectory(dir);
  foreach(bool enabled in new[]{false,true}) {
   ShelterMaterials.Enabled=enabled;
   Open(VisualWorld(0,12));
   string label=enabled?"apres":"avant";
   Game.Camera.X=7.5f;Game.Camera.Y=7.46f;Game.Camera.Distance=2.1f;
   yield return new WaitForSecondsRealtime(2);
   ScreenCapture.CaptureScreenshot(Path.Combine(dir,label+"-proche.png"));
   yield return new WaitForSecondsRealtime(1);
   Game.Camera.Distance=16;
   yield return new WaitForSecondsRealtime(2);
   ScreenCapture.CaptureScreenshot(Path.Combine(dir,label+"-village.png"));
   yield return new WaitForSecondsRealtime(1);
   int first=Time.frameCount;float start=Time.realtimeSinceStartup;
   yield return new WaitForSecondsRealtime(10);
   File.WriteAllText(Path.Combine(dir,label+".txt"),"FPS="+((Time.frameCount-first)/(Time.realtimeSinceStartup-start))+"\nGPU="+SystemInfo.graphicsDeviceName);
  }
  Application.Quit();
 }
 IEnumerator Smoke() {
  Open(new World());var click=Game.Camera.Project(new V3(9.5f,11.5f,Landscape.Surface(9.5f,11.5f)),Game.Scene.Width,Game.Scene.Height);Game.ClickScene((int)click.X,(int)click.Y);
  for(int i=0;i<301;i++)Game.World.Tick(.1);
  Game.World.Data.Money=5000;
  Game.World.Build(7,7,11);Game.World.Build(9,7,9);
  for(int i=0;i<400;i++)Game.World.Tick(.1);
  Game.Tab=0;Game.Selected=-1;Game.Inspected=null;Game.Status="Partie de validation Unity — sauvegarde personnelle non chargée";Game.Camera.Distance=16;
  yield return new WaitForSecondsRealtime(5);
  string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","ValidationGame"));Directory.CreateDirectory(dir);
  ScreenCapture.CaptureScreenshot(Path.Combine(dir,"jeu.png"));
  int first=Time.frameCount;float start=Time.realtimeSinceStartup;
  yield return new WaitForSecondsRealtime(10);
  File.WriteAllText(Path.Combine(dir,"smoke.txt"),"GPU="+SystemInfo.graphicsDeviceName+"\nFPS="+((Time.frameCount-first)/(Time.realtimeSinceStartup-start))+"\nBuildings="+Game.World.Data.Buildings.Count+"\nSeconds="+Game.World.Data.Seconds+"\nPorters="+Game.World.Data.Porters.Count);
  Game.ShowBuildingDetails(7,Game.World.At(7,11));yield return new WaitForSecondsRealtime(1);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"fiche.png"));
  yield return new WaitForSecondsRealtime(1);
  for(int age=0;age<8;age++) {
   Open(VisualWorld(age,12));Game.Camera.Distance=21;Game.Camera.X=11.5f;Game.Camera.Y=10.5f;
   yield return new WaitForSecondsRealtime(1);
   ScreenCapture.CaptureScreenshot(Path.Combine(dir,"epoque-"+age+".png"));
   yield return new WaitForSecondsRealtime(.5f);
  }
  Open(VisualWorld(4,80));yield return new WaitForSecondsRealtime(3);
  tickMs=renderMs=hudMs=0;updateCount=hudCount=0;
  first=Time.frameCount;start=Time.realtimeSinceStartup;yield return new WaitForSecondsRealtime(10);
  File.AppendAllText(Path.Combine(dir,"smoke.txt"),"\nStressBuildings="+Game.World.Data.Buildings.Count+"\nStressFPS="+((Time.frameCount-first)/(Time.realtimeSinceStartup-start)));
  File.AppendAllText(Path.Combine(dir,"smoke.txt"),"\nCPU_Tick_ms="+(tickMs/updateCount)+"\nCPU_RenderSubmit_ms="+(renderMs/updateCount)+"\nCPU_Hud_ms="+(hudMs/hudCount)+"\nActorVertices="+Game.Scene.Renderer.Actors.Count+"\nStaticVertices="+Game.Scene.Renderer.Objects.Count);
  ScreenCapture.CaptureScreenshot(Path.Combine(dir,"ville-80.png"));yield return new WaitForSecondsRealtime(1);yield return LocalStress(dir);yield return TerrainViews(dir);yield return CityPortrait(dir);Application.Quit();
 }
 IEnumerator LocalStress(string dir) {
  var world=new World();world.Data.FoundingState=2;world.Data.Buildings.Clear();world.Data.Money=50000;
  // Spaced, dry plots keep pedestrian routes open. This is a synthetic workload.
  for(int y=5;y<55&&world.Data.Buildings.Count<80;y+=2)for(int x=5;x<55&&world.Data.Buildings.Count<80;x+=2){
   if(World.Water(x,y))continue;
   int i=world.Data.Buildings.Count;int kind=i==0?Rules.MainBuilding:i%10==0?Rules.Warehouse:i%4==0?0:i%3==0?9:i%3==1?7:8;
   var b=new Building(kind,x,y){Era=0};world.Data.Buildings.Add(b);
  }
  world.EnsureLogistics();world.Data.Population=Math.Min(100,world.Calculate().Capacity);
  Open(world);yield return new WaitForSecondsRealtime(5);
  tickMs=renderMs=hudMs=0;updateCount=hudCount=0;int first=Time.frameCount;float start=Time.realtimeSinceStartup;
  yield return new WaitForSecondsRealtime(10);
  File.AppendAllText(Path.Combine(dir,"smoke.txt"),"\nLocalBuildings="+world.Data.Buildings.Count+"\nLocalPorters="+world.Data.Porters.Count+"\nLocalFPS="+((Time.frameCount-first)/(Time.realtimeSinceStartup-start))+"\nLocalTick_ms="+tickMs/updateCount+"\nLocalRender_ms="+renderMs/updateCount);
  ScreenCapture.CaptureScreenshot(Path.Combine(dir,"local-80.png"));yield return new WaitForSecondsRealtime(1);
 }
 IEnumerator CityPortrait(string dir) {
  Open(VisualWorld(4,12));
  Game.Camera.X=7.5f;Game.Camera.Y=7.5f;Game.Camera.Distance=3;
  yield return new WaitForSecondsRealtime(2);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"city-building.png"));
  yield return new WaitForSecondsRealtime(1);
  foreach(var actor in Game.Life.Actors)if(actor.Kind==AmbientKind.Villager){
   Game.Camera.X=actor.X;Game.Camera.Y=actor.Y;Game.Camera.Distance=1.9f;
   yield return null;yield return null;
   ScreenCapture.CaptureScreenshot(Path.Combine(dir,"city-resident.png"));
   yield return new WaitForSecondsRealtime(1);break;
  }
 }
 IEnumerator TerrainViews(string dir) {
  Open(VisualWorld(0,12));Game.Camera.Distance=9;Game.Camera.X=10;Game.Camera.Y=10;
  yield return new WaitForSecondsRealtime(2);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"terrain-close.png"));
  yield return new WaitForSecondsRealtime(1);Game.Camera.Distance=25;Game.Camera.X=35;Game.Camera.Y=35;
  yield return new WaitForSecondsRealtime(2);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"terrain-relief.png"));
  yield return new WaitForSecondsRealtime(1);
 }
 static World VisualWorld(int age,int count) {
  var world=new World();world.Data.FoundingState=0;world.Data.Age=age;world.Data.Money=50000;world.Data.Knowledge=2000;world.Data.Buildings.Clear();
  for(int i=0;i<age*2;i++)world.Data.Research[i]=true;
  for(int i=0;i<count;i++){int x=count<=16?7+i%4*3:3+i%15,y=count<=16?7+i/4*3:3+i/15;world.Data.Buildings.Add(new Building(age<2?i%6:i%7,x,y){Era=age});}
  world.Data.Population=Math.Min(100,world.Calculate().Capacity);return world;
 }
}









