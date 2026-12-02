using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;
using Verdelia;
using Verdelia3D;

public sealed partial class VerdeliaGame {
 string experienceDirectory;
 void ExperienceCheck(bool condition,string label){
  File.AppendAllText(Path.Combine(experienceDirectory,"runtime.txt"),(condition?"OK : ":"ECHEC : ")+label+"\n");
  if(!condition){Application.Quit(1);throw new InvalidOperationException(label);}
 }
 IEnumerator ExperienceCapture(string name){
  yield return null;
  yield return new WaitForEndOfFrame();
  ScreenCapture.CaptureScreenshot(Path.Combine(experienceDirectory,name+".png"));
  yield return null;yield return new WaitForEndOfFrame();
 }
 IEnumerator ExperienceValidation(){
  experienceDirectory=Path.GetFullPath(Path.Combine(Application.dataPath,"..","ExperienceValidation",Screen.width.ToString()));
  Directory.CreateDirectory(experienceDirectory);
  File.WriteAllText(Path.Combine(experienceDirectory,"runtime.txt"),"Validation du lecteur Unity — "+Screen.width+" x "+Screen.height+"\n");
  bool passed=false;
  try{
   if(Array.IndexOf(Environment.GetCommandLineArgs(),"-experienceViewsOnly")<0){
    var tests=Assembly.LoadFrom(Path.GetFullPath(Path.Combine(Application.dataPath,"..","Assembly-CSharp-Editor.dll")));
    tests.GetType("PrototypeTests").GetMethod("Run",BindingFlags.Public|BindingFlags.Static).Invoke(null,null);
   }
   passed=true;
  }catch(Exception ex){File.AppendAllText(Path.Combine(experienceDirectory,"runtime.txt"),ex+"\n");Debug.LogException(ex);}
  if(!passed){Application.Quit(1);yield break;}
  BeginMenu();yield return new WaitForSecondsRealtime(1);
  yield return ExperienceCapture("01-accueil");
  float yaw=Game.Camera.Yaw;yield return new WaitForSecondsRealtime(1);
  ExperienceCheck(mainMenu&&Game.Camera.Yaw!=yaw,"Accueil animé");
  ExperienceCheck(villageAudio!=null&&villageAudio.Ready,"Ambiance : onze sons générés et source active");
  ExperienceCheck(Math.Abs(Screen.width/(double)Game.ClientSize.Width-Screen.height/(double)Game.ClientSize.Height)<.002,"Interface : mise à l'échelle uniforme");
  var cargoCounts=new System.Collections.Generic.HashSet<int>();
  for(int r=0;r<4;r++){var cargo=PorterRig.Cargo(r);cargoCounts.Add(cargo.vertexCount);ExperienceCheck(cargo.bounds.size.magnitude>.1f,"Charge identifiable : "+Rules.ResourceNames[r]);Destroy(cargo);}
  ExperienceCheck(cargoCounts.Count==4,"Quatre géométries de ressources distinctes");
  var world=new World();Open(world);Game.Camera.X=9.5f;Game.Camera.Y=11.5f;Game.Camera.Distance=12;
  yield return new WaitForSecondsRealtime(.3f);
  var point=Game.Camera.Project(new V3(9.5f,11.5f,Landscape.Surface(9.5f,11.5f)),Game.Scene.Width,Game.Scene.Height);
  Game.TrackPointer((int)point.X,(int)point.Y);
  ExperienceCheck(Game.HoverX==9&&Game.HoverY==11&&world.At(9,11)==null,"Aperçu avant tout clic");
  yield return ExperienceCapture("02-placement");Game.ExportAtlasProofs(experienceDirectory);
  Game.ClickScene((int)point.X,(int)point.Y);
  ExperienceCheck(world.At(9,11)!=null&&world.At(9,11).UnderConstruction,"Placement du bâtiment principal");
  Game.Tick(2);Game.RenderScene();yield return ExperienceCapture("03-construction-debut");
  var site=world.At(9,11);int rebuilds=Game.StaticRebuilds;
  Game.Tick(2);Game.Tick(2);Game.Tick(2);Game.RenderScene();
  ExperienceCheck(Game.StaticRebuilds==rebuilds&&Game.Scene.Renderer.ActiveSiteViews==1,"Progression du chantier sans reconstruction du quartier");
  yield return ExperienceCapture("04-construction-suite");
  float builderDistance=Game.Camera.Distance;Game.Camera.Distance=6.5f;
  yield return new WaitForSecondsRealtime(.2f);
  for(int i=0;i<5;i++){ExperienceCheck(Game.Scene.Renderer.BuilderToolsHeld,"Marteaux dans les paumes animées : pose "+i);yield return new WaitForSecondsRealtime(.16f);}
  yield return ExperienceCapture("14-batisseurs-marteaux");Game.Camera.Distance=builderDistance;
  while(site.UnderConstruction)Game.Tick(2);Game.RenderScene();
  ExperienceCheck(Game.Scene.Renderer.ActiveSiteViews==0,"Nettoyage de la vue de chantier terminé");
  int strikes=villageAudio.ConstructionEvents;
  yield return new WaitForSecondsRealtime(1.5f);
  ExperienceCheck(villageAudio.ConstructionEvents==strikes,"Aucun coup de chantier après construction");
  SetPause(true);double pausedSeconds=world.Data.Seconds;
  yield return new WaitForSecondsRealtime(.4f);yield return ExperienceCapture("15-menu-echap");
  ExperienceCheck(world.Data.Seconds==pausedSeconds&&!Game.AllowInput,"Pause : simulation arrêtée et carte non interactive");
  optionsOpen=true;yield return ExperienceCapture("16-options");
  float originalMaster=masterVolume;masterVolume=0;ApplyOptions(false);
  ExperienceCheck(villageAudio.MasterVolume==0,"Option : volume général nul appliqué");masterVolume=originalMaster;ApplyOptions(false);
  SetPause(false);yield return new WaitForSecondsRealtime(.3f);
  ExperienceCheck(world.Data.Seconds>pausedSeconds,"Reprise de la simulation");
  var porter=world.Data.Porters[0];double px=porter.X;
  Game.Scene.Renderer.CaptureMotion(world);porter.X+=1;
  ExperienceCheck(Math.Abs(Game.Scene.Renderer.DisplayPosition(porter,.5f).x-(px+.5))<.001&&porter.X==px+1,"Interpolation visuelle entre les pas de simulation");
  porter.X=px;Game.Scene.Renderer.CaptureMotion(world);
  Game.Inspected=null;Game.Selected=-1;
  yield return new WaitForSecondsRealtime(.3f);yield return ExperienceCapture("09-guide-village");
  ExperienceCheck(world.Build(9,7,10)==null,"Guide : ferme accessible construite");
  for(int i=0;i<11;i++)Game.Tick(2);
  Game.Inspected=world.At(7,10);
  yield return new WaitForSecondsRealtime(.5f);yield return ExperienceCapture("10-logistique-ferme");
  var inspection=Game.Controls.Find(p=>p.Name=="ModernInspection");
  ExperienceCheck(inspection.Visible&&inspection.Right<=Game.ClientSize.Width&&inspection.Left>Game.ClientSize.Width/2&&!Game.Controls.Find(p=>p.Name=="Commands").Visible,"HUD moderne : fiche à droite, vue dégagée");
  inspection.Buttons.Find(b=>b.Label=="Tous les détails").Action();yield return null;yield return new WaitForEndOfFrame();
  ExperienceCheck(Game.Controls.Find(p=>p.Name=="BuildingDetails").Visible&&!inspection.Visible,"HUD moderne : accès aux détails complets");
  Game.Controls.Find(p=>p.Name=="BuildingDetails").Buttons.Find(b=>b.Label=="Fermer les détails").Action();
  yield return new WaitForSecondsRealtime(.3f);
  Game.Key(KeyCode.G,false);yield return null;
  ExperienceCheck(!Game.Controls.Find(p=>p.Name=="VillageGuidance").Visible,"Guide masquable");
  Game.Key(KeyCode.G,false);yield return null;
  ExperienceCheck(Game.Controls.Find(p=>p.Name=="VillageGuidance").Visible,"Guide réaffichable");
  Game.TrackPointer(320,30);
  var ledger=Game.Controls.Find(p=>p.Bounds.Left==296&&p.Bounds.Top==15);
  ledger.Dirty=false;
  for(int i=0;i<100;i++)Game.TrackPointer(320+i%20,30);
  ExperienceCheck(!ledger.Dirty,"HUD : cent mouvements internes sans redessin du bandeau");
  float studyDistance=Game.Camera.Distance;Game.Camera.Distance=8.5f;Game.Inspected=null;Game.Key(KeyCode.G,false);
  yield return new WaitForSecondsRealtime(.4f);yield return ExperienceCapture("13-clairiere-graphique");
  Game.Key(KeyCode.G,false);Game.Camera.Distance=studyDistance;
  Game.Selected=7;Game.Inspected=null;world.Data.Money=0;for(int i=0;i<4;i++)site.LocalStock[i]=0;world.SyncDepotTotals();
  Game.Selected=-1;Game.Inspected=world.At(7,10);
  yield return new WaitForSecondsRealtime(.4f);yield return ExperienceCapture("12-hud-moderne-penurie");
  ExperienceCheck(inspection.Buttons.Find(b=>b.Label=="Améliorer").Action==null,"HUD moderne : amélioration bloquée sans ressources");
  Game.Selected=7;Game.Inspected=null;
  Game.HoverAt((int)point.X+140,(int)point.Y);
  yield return new WaitForSecondsRealtime(.3f);yield return ExperienceCapture("05-ressources-manquantes");
  world=VisualWorld(0,12);Open(world);Game.Camera.X=9.5f;Game.Camera.Y=11;Game.Camera.Distance=12;
  Game.Scene.Renderer.ArticulatedPorters=true;Game.SetActorOrder(true);
  Game.RoadMode=true;Game.BeginRoadStroke(8,8);Game.ExtendRoadStroke(8,16);Game.EndRoadStroke();
  yield return new WaitForSecondsRealtime(.3f);yield return ExperienceCapture("06-chemin-apercu");
  double gold=world.Data.Money;ExperienceCheck(Game.ConfirmRoadStroke()==null&&world.Data.Money==gold-9,"Confirmation du tracé et coût exact");
  Game.RoadMode=false;
  yield return new WaitForSecondsRealtime(.3f);yield return ExperienceCapture("07-chemin-construit");
  world=VisualWorld(2,12);Open(world);Game.Camera.X=9.5f;Game.Camera.Y=9.5f;Game.Camera.Distance=6;
  Game.Scene.Renderer.ArticulatedPorters=true;Game.SetActorOrder(true);
  for(int i=0;i<6;i++)world.Data.Porters.Add(new Porter{DepotX=7+i/2,DepotY=7,Slot=i%2,X=8.5+i*.4,Y=9.5,Phase=3,Amount=4});
  yield return new WaitForSecondsRealtime(.5f);yield return ExperienceCapture("08-transporteurs");
  int frame=Time.frameCount;float start=Time.realtimeSinceStartup;yield return new WaitForSecondsRealtime(5);
  File.AppendAllText(Path.Combine(experienceDirectory,"runtime.txt"),"FPS scène : "+((Time.frameCount-frame)/(Time.realtimeSinceStartup-start)).ToString("F1")+"\n");
  world=new World();world.Data.Buildings.Clear();world.Data.Population=0;world.Data.FoundingState=2;Open(world);
  Game.Key(KeyCode.G,false);Game.Selected=-1;Game.Camera.X=9.5f;Game.Camera.Y=10.6f;Game.Camera.Distance=4.5f;
  var proofs=new System.Collections.Generic.List<PorterRig>();
  for(int r=0;r<4;r++)proofs.Add(Game.Scene.Renderer.CargoProof(new Porter{X=8.6+r*.6,Y=11.5-r*.6,Resource=r,Amount=5,Phase=3}));
  yield return new WaitForSecondsRealtime(.3f);yield return ExperienceCapture("11-charges-bois-pierre-nourriture-outils");
   for(int frameIndex=0;frameIndex<16;frameIndex++){
    for(int r=0;r<4;r++){
     var pose=new Porter{X=8.6+r*.6+frameIndex*.015,Y=11.5-r*.6,Resource=r,Amount=5,Phase=3};
     proofs[r].Update(pose,.05f);
     ExperienceCheck(proofs[r].HandsSupportCargo,"Appui des mains : ressource "+r+", pose "+frameIndex);
    }
    yield return new WaitForSecondsRealtime(.05f);
    yield return ExperienceCapture("marche-"+frameIndex.ToString("D2"));
   }
   yield return ExperienceCapture("17-porteurs-animes");
   for(int stage=0;stage<3;stage++)for(int f=0;f<16;f++){
    bool loaded=stage==1;
    for(int r=0;r<4;r++){
     var pose=new Porter{X=8.825+r*.6,Y=11.5-r*.6,Resource=r,Amount=loaded?5:0,Phase=loaded?2:0};
     proofs[r].Update(pose,.05f);
     ExperienceCheck(pose.Amount==(loaded?5:0)&&pose.Phase==(loaded?2:0),"Manutention sans mutation : "+stage+"/"+f+"/"+r);
     if(proofs[r].CargoVisible)ExperienceCheck(proofs[r].HandsSupportCargo,"Prise en main : "+stage+"/"+f+"/"+r);
     if(f==15)ExperienceCheck(proofs[r].CargoVisible==loaded,"Charge apres transition : "+stage+"/"+r);
    }
    if(stage>0)yield return ExperienceCapture("manutention-"+((stage-1)*16+f).ToString("D2"));
    yield return new WaitForSecondsRealtime(.05f);
   }
   foreach(var rig in proofs)rig.Dispose();
   world=new World();world.Data.Buildings.Clear();world.Data.Population=0;world.Data.FoundingState=2;Open(world);
   var crossing=new System.Collections.Generic.List<System.Drawing.Point>();
   for(int i=8;i<=12;i++){crossing.Add(new System.Drawing.Point(i,10));if(i!=10)crossing.Add(new System.Drawing.Point(10,i));}
   crossing.Add(new System.Drawing.Point(12,9));crossing.Add(new System.Drawing.Point(12,8));
   double crossingGold=world.Data.Money;
   ExperienceCheck(world.CommitRoadPlan(crossing,false)==null&&world.Data.Money==crossingGold-crossing.Count,"Croisement et virage : cout inchange");
   Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=6;Game.Key(KeyCode.G,false);
   yield return new WaitForSecondsRealtime(.3f);yield return ExperienceCapture("18-croisement-et-virage");
   ExperienceCheck(world.CommitRoadPlan(new[]{new System.Drawing.Point(10,10)},true)==null&&!world.HasRoad(10,10),"Suppression au croisement");
   world=new World();world.Data.Buildings.Clear();world.Data.Population=0;world.Data.FoundingState=2;
   var woodcutter=new Building(7,10,10){Era=0};world.Data.Buildings.Add(woodcutter);Open(world);
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=3.2f;Game.Key(KeyCode.G,false);
   yield return new WaitForSecondsRealtime(.3f);
   ExperienceCheck(FindObjectsByType<WoodcuttersShelter>(FindObjectsSortMode.None).Length==1,"Bucheron : nouvel abri present");
   yield return ExperienceCapture("19-bucheron");
   woodcutter.Level=2;Game.RenderScene();yield return null;yield return null;
   ExperienceCheck(FindObjectsByType<WoodcuttersShelter>(FindObjectsSortMode.None).Length==0,"Bucheron : retrait apres amelioration");
   world.Data.Buildings.Clear();var quarry=new Building(8,10,10){Era=0};world.Data.Buildings.Add(quarry);Open(world);
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=3.2f;Game.Key(KeyCode.G,false);
   yield return new WaitForSecondsRealtime(.3f);
   ExperienceCheck(FindObjectsByType<QuarryShelter>(FindObjectsSortMode.None).Length==1,"Carriere : nouvel abri present");
   yield return ExperienceCapture("20-carriere");
   quarry.Level=2;Game.RenderScene();yield return null;yield return null;
   ExperienceCheck(FindObjectsByType<QuarryShelter>(FindObjectsSortMode.None).Length==0,"Carriere : retrait apres amelioration");
   world.Data.Buildings.Clear();var forager=new Building(9,10,10){Era=0};world.Data.Buildings.Add(forager);Open(world);
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=3.2f;Game.Key(KeyCode.G,false);
   yield return new WaitForSecondsRealtime(.3f);
   ExperienceCheck(FindObjectsByType<ForagersShelter>(FindObjectsSortMode.None).Length==1,"Cueillette : nouvel abri present");
   yield return ExperienceCapture("21-cueillette");
   forager.Level=2;Game.RenderScene();yield return null;yield return null;
   ExperienceCheck(FindObjectsByType<ForagersShelter>(FindObjectsSortMode.None).Length==0,"Cueillette : retrait apres amelioration");
   world=new World();world.Data.Buildings.Clear();world.Data.Population=8;world.Data.FoundingState=2;
   var workingWood=new Building(7,10,10){Era=0};world.Data.Buildings.Add(workingWood);world.Data.Buildings.Add(new Building(0,14,14){Era=0});Open(world);
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=3.2f;Game.Key(KeyCode.G,false);
   yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.ActiveWoodworkers==1,"Bucheron : travail pendant production");
   float workClock=Game.Scene.Renderer.WoodworkerClock;
   for(int i=0;i<20;i++){yield return new WaitForSecondsRealtime(.07f);yield return ExperienceCapture("bucheron-travail-"+i.ToString("D2"));}
   ExperienceCheck(Game.Scene.Renderer.WoodworkerClock>workClock,"Bucheron : animation avance");
   workingWood.LocalStock[0]=30;Game.RenderScene();float stoppedClock=Game.Scene.Renderer.WoodworkerClock;
   yield return new WaitForSecondsRealtime(.3f);
   ExperienceCheck(Game.Scene.Renderer.ActiveWoodworkers==0&&Game.Scene.Renderer.WoodworkerClock==stoppedClock,"Bucheron : arret stock plein");
   workingWood.LocalStock[0]=0;world.Data.Population=0;Game.RenderScene();
   ExperienceCheck(Game.Scene.Renderer.ActiveWoodworkers==0,"Bucheron : arret sans main-d'oeuvre");
   world.Data.Population=8;yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.ActiveWoodworkers==1,"Bucheron : reprise production");
   SetPause(true);float pausedClock=Game.Scene.Renderer.WoodworkerClock;yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.WoodworkerClock==pausedClock,"Bucheron : animation suspendue en pause");SetPause(false);
   world=new World();world.Data.Buildings.Clear();world.Data.Population=8;world.Data.FoundingState=2;
   var workingQuarry=new Building(8,10,10){Era=0};world.Data.Buildings.Add(workingQuarry);world.Data.Buildings.Add(new Building(0,14,14){Era=0});Open(world);
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=3.2f;Game.Key(KeyCode.G,false);
   yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.ActiveQuarryWorkers==1,"Carrier : travail pendant production");
   float quarryClock=Game.Scene.Renderer.QuarryWorkerClock;bool chipsSeen=false;
   for(int i=0;i<24;i++){yield return new WaitForSecondsRealtime(.07f);chipsSeen|=Game.Scene.Renderer.QuarryChipsVisible>0;yield return ExperienceCapture("carrier-travail-"+i.ToString("D2"));}
   ExperienceCheck(Game.Scene.Renderer.QuarryWorkerClock>quarryClock&&chipsSeen,"Carrier : frappe et eclats actifs");
   workingQuarry.LocalStock[1]=30;Game.RenderScene();float quarryStopped=Game.Scene.Renderer.QuarryWorkerClock;
   yield return new WaitForSecondsRealtime(.3f);
   ExperienceCheck(Game.Scene.Renderer.ActiveQuarryWorkers==0&&Game.Scene.Renderer.QuarryWorkerClock==quarryStopped&&Game.Scene.Renderer.QuarryChipsVisible==0,"Carrier : arret et nettoyage des eclats stock plein");
   workingQuarry.LocalStock[1]=0;world.Data.Population=0;Game.RenderScene();
   ExperienceCheck(Game.Scene.Renderer.ActiveQuarryWorkers==0,"Carrier : arret sans main-d'oeuvre");
   world.Data.Population=8;yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.ActiveQuarryWorkers==1,"Carrier : reprise production");
   SetPause(true);float quarryPaused=Game.Scene.Renderer.QuarryWorkerClock;yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.QuarryWorkerClock==quarryPaused,"Carrier : animation suspendue en pause");SetPause(false);
   workingQuarry.Level=2;Game.RenderScene();yield return null;
   ExperienceCheck(Game.Scene.Renderer.ActiveQuarryWorkers==0&&Game.Scene.Renderer.QuarryChipsVisible==0,"Carrier : retrait apres amelioration");
   world=new World();world.Data.Buildings.Clear();world.Data.Population=8;world.Data.FoundingState=2;
   var workingForager=new Building(9,10,10){Era=0};world.Data.Buildings.Add(workingForager);world.Data.Buildings.Add(new Building(0,14,14){Era=0});Open(world);
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=3.2f;Game.Key(KeyCode.G,false);
   yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.ActiveForagers==1,"Cueillette : travail pendant production");
   float foragerClock=Game.Scene.Renderer.ForagerClock;bool heldFruitSeen=false;
   for(int i=0;i<24;i++){yield return new WaitForSecondsRealtime(.07f);heldFruitSeen|=Game.Scene.Renderer.HeldFruits>0;yield return ExperienceCapture("cueillette-travail-"+i.ToString("D2"));}
   ExperienceCheck(Game.Scene.Renderer.ForagerClock>foragerClock&&heldFruitSeen,"Cueillette : tri et fruit en main");
   workingForager.LocalStock[2]=30;Game.RenderScene();float foragerStopped=Game.Scene.Renderer.ForagerClock;
   yield return new WaitForSecondsRealtime(.3f);
   ExperienceCheck(Game.Scene.Renderer.ActiveForagers==0&&Game.Scene.Renderer.ForagerClock==foragerStopped&&Game.Scene.Renderer.HeldFruits==0,"Cueillette : arret stock plein");
   workingForager.LocalStock[2]=0;world.Data.Population=0;Game.RenderScene();
   ExperienceCheck(Game.Scene.Renderer.ActiveForagers==0,"Cueillette : arret sans main-d'oeuvre");
   world.Data.Population=8;yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.ActiveForagers==1,"Cueillette : reprise production");
   SetPause(true);float foragerPaused=Game.Scene.Renderer.ForagerClock;yield return new WaitForSecondsRealtime(.2f);
   ExperienceCheck(Game.Scene.Renderer.ForagerClock==foragerPaused,"Cueillette : animation suspendue en pause");SetPause(false);
   workingForager.Level=2;Game.RenderScene();yield return null;
   ExperienceCheck(Game.Scene.Renderer.ActiveForagers==0&&Game.Scene.Renderer.HeldFruits==0,"Cueillette : retrait apres amelioration");
   world=new World();world.Data.Buildings.Clear();world.Data.Population=8;world.Data.FoundingState=2;
   var stockBuildings=new[]{new Building(7,9,10){Era=0},new Building(8,10,10){Era=0},new Building(9,11,10){Era=0}};
   world.Data.Buildings.AddRange(stockBuildings);world.Data.Buildings.Add(new Building(Rules.MainBuilding,10,13){Era=0});world.Data.Buildings.Add(new Building(0,14,14){Era=0});world.Data.Population=0;Open(world);enabled=false;
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=5.5f;Game.Key(KeyCode.G,false);
   for(int state=0;state<3;state++){
    for(int r=0;r<3;r++)stockBuildings[r].LocalStock[r]=state==0?0:state==1?15:30;
    Game.RenderScene();yield return null;
    foreach(var display in FindObjectsByType<LocalStockDisplay>(FindObjectsSortMode.None))ExperienceCheck(state==0?display.VisibleGroups==0:display.VisibleGroups>0,"Stocks visibles : etat "+state);
    for(int r=0;r<3;r++)ExperienceCheck(stockBuildings[r].LocalStock[r]==(state==0?0:state==1?15:30),"Affichage sans mutation du stock "+r);
    yield return ExperienceCapture("stocks-"+state);
   }
   var beforeStocks=new System.Collections.Generic.Dictionary<LocalStockDisplay,int>();foreach(var display in FindObjectsByType<LocalStockDisplay>(FindObjectsSortMode.None))beforeStocks.Add(display,display.VisibleGroups);
   world.EnsureLogistics();world.Data.Porters.Clear();
   for(int r=0;r<3;r++){
    world.Data.Porters.Clear();var collector=new Porter{DepotX=10,DepotY=13,Slot=0,TargetX=stockBuildings[r].X,TargetY=10,Resource=r,Phase=1,Amount=10,X=stockBuildings[r].X+.5,Y=11.5};world.Data.Porters.Add(collector);
    world.Tick(.01);
    ExperienceCheck(stockBuildings[r].LocalStock[r]<30&&collector.Phase==2,"Collecte reelle du porteur : "+r);
   }
   Game.RenderScene();yield return null;
   foreach(var pair in beforeStocks)ExperienceCheck(pair.Key.VisibleGroups<pair.Value,"Reserve visuelle reduite apres collecte");
   yield return ExperienceCapture("stocks-3-apres-collecte");enabled=true;
   world=new World();world.Data.Buildings.Clear();world.Data.Population=8;world.Data.FoundingState=2;
   var houseSite=new Building(0,10,10){Era=0,ConstructionTotal=20,ConstructionRemaining=19};world.Data.Buildings.Add(houseSite);Open(world);enabled=false;
   Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=3.2f;Game.Key(KeyCode.G,false);
   int previousSupplies=99;
   for(int step=0;step<4;step++){
    double remaining=step==0?19:step==1?12:step==2?5:0;houseSite.ConstructionRemaining=remaining;Game.RenderScene();yield return null;
    var supplies=FindObjectsByType<HouseConstructionMaterials>(FindObjectsSortMode.None);
    ExperienceCheck(supplies.Length==1,"Maison : presentation de chantier unique");
    ExperienceCheck(supplies[0].VisibleSupplies<previousSupplies,"Maison : materiaux diminues etape "+step);previousSupplies=supplies[0].VisibleSupplies;
    ExperienceCheck(houseSite.ConstructionRemaining==remaining&&houseSite.ConstructionTotal==20,"Maison : delai non modifie par affichage");
    if(step==3)ExperienceCheck(previousSupplies==0,"Maison : aucun materiau restant apres finition");
    yield return ExperienceCapture("maison-chantier-"+step);
   }
   houseSite.Level=2;Game.RenderScene();yield return null;yield return null;
   ExperienceCheck(FindObjectsByType<HouseConstructionMaterials>(FindObjectsSortMode.None).Length==0,"Maison : nettoyage apres amelioration");
   houseSite.Level=1;houseSite.ConstructionRemaining=10;Game.RenderScene();yield return null;
   world.Data.Buildings.Clear();Game.RenderScene();yield return null;yield return null;
   ExperienceCheck(FindObjectsByType<HouseConstructionMaterials>(FindObjectsSortMode.None).Length==0,"Maison : nettoyage apres suppression");enabled=true;
   for(int kind=7;kind<=9;kind++){
    world=new World();world.Data.Buildings.Clear();world.Data.Population=0;world.Data.FoundingState=2;
    var productionSite=new Building(kind,10,10){Era=0,ConstructionTotal=20,ConstructionRemaining=19};world.Data.Buildings.Add(productionSite);Open(world);enabled=false;
    Game.Selected=-1;Game.Camera.X=10.5f;Game.Camera.Y=10.5f;Game.Camera.Distance=4f;Game.Key(KeyCode.G,false);
    int lastCount=99;
    for(int step=0;step<4;step++){
     double remaining=step==0?19:step==1?12:step==2?5:0;productionSite.ConstructionRemaining=remaining;Game.RenderScene();yield return null;
     var materials=FindObjectsByType<HouseConstructionMaterials>(FindObjectsSortMode.None);
     ExperienceCheck(materials.Length==1,"Production : chantier unique "+kind);
     ExperienceCheck(materials[0].VisibleSupplies<lastCount,"Production : materiaux diminues "+kind+"/"+step);lastCount=materials[0].VisibleSupplies;
     ExperienceCheck(productionSite.ConstructionRemaining==remaining&&productionSite.ConstructionTotal==20&&productionSite.LocalStock[kind-7]==0,"Production : delai et stock preserves "+kind);
     if(step==3)ExperienceCheck(lastCount==0,"Production : chantier range "+kind);
     yield return ExperienceCapture("production-chantier-"+kind+"-"+step);
    }
    productionSite.Level=2;Game.RenderScene();yield return null;yield return null;
    ExperienceCheck(FindObjectsByType<HouseConstructionMaterials>(FindObjectsSortMode.None).Length==0,"Production : nettoyage amelioration "+kind);
    productionSite.Level=1;productionSite.ConstructionRemaining=10;Game.RenderScene();yield return null;
    world.Data.Buildings.Clear();Game.RenderScene();yield return null;yield return null;
    ExperienceCheck(FindObjectsByType<HouseConstructionMaterials>(FindObjectsSortMode.None).Length==0,"Production : nettoyage suppression "+kind);enabled=true;
   }
   if(Array.IndexOf(Environment.GetCommandLineArgs(),"-architectureTest")>=0){
    for(int era=4;era<=7;era++){
     world=new World();world.Data.Age=era;world.Data.Buildings.Clear();world.Data.Population=0;world.Data.FoundingState=2;
     int[] kinds=era<6?new[]{0,6,1,2,5,13}:new[]{2,13};
     for(int k=0;k<kinds.Length;k++)for(int level=1;level<=3;level++){
      var b=new Building(kinds[k],7+k*2,8+level*2){Era=era,Level=level};world.Data.Buildings.Add(b);
      ExperienceCheck(ArchitectureAssets.Matches(b,era),"Architecture : prefab "+era+"/"+kinds[k]+"/"+level);
     }
     Open(world);enabled=false;Game.Selected=-1;Game.Camera.X=era<6?12.5f:8.5f;Game.Camera.Y=12;Game.Camera.Distance=era<6?14:8;Game.Key(KeyCode.G,false);Game.RenderScene();yield return null;yield return null;
     ExperienceCheck(Game.Scene.Renderer.NativeArchitectureCount==kinds.Length*3,"Architecture : variantes visibles "+era);
     yield return ExperienceCapture("architecture-village-"+era);
     var construction=world.Data.Buildings[0];construction.ConstructionTotal=20;construction.ConstructionRemaining=10;Game.RenderScene();yield return null;
     ExperienceCheck(Game.Scene.Renderer.ActiveSiteViews==1&&construction.ConstructionRemaining==10,"Architecture : construction sans mutation "+era);
     yield return ExperienceCapture("architecture-chantier-"+era);
     world.Data.Buildings.Clear();Game.RenderScene();yield return null;yield return null;
     ExperienceCheck(Game.Scene.Renderer.NativeArchitectureCount==0,"Architecture : retrait des modeles "+era);enabled=true;
    }
   }
  File.AppendAllText(Path.Combine(experienceDirectory,"runtime.txt"),"TOTAL : SUCCES\n");
  Application.Quit();
 }
}
