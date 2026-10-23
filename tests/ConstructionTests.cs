using System;
using System.Drawing;
using System.IO;
using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 // Fixtures for older economy/river checks require already completed buildings.
 static void FinishSites(World world){foreach(Building b in world.Data.Buildings)b.ConstructionRemaining=0;if(world.Data.FoundingState==3)world.Data.FoundingState=2;}
 static void ConstructionChecks(){
  World main=new World();Check(main.Build(Rules.MainBuilding,10,10)==null,"Chantier principal : lancement");
  Building site=main.At(10,10);Check(site.ConstructionRemaining==30&&main.AwaitingFoundation&&!main.NeedsFoundationPlacement,"Chantier principal : duree 30 s et placement unique");
  main.Tick(double.NaN);main.Tick(-1);Check(site.ConstructionRemaining==30,"Chantier : deltas invalides ignores");
  Advance(main,29);Check(site.UnderConstruction&&main.Data.Seconds==0&&main.Data.Money==160&&main.Data.Knowledge==0&&main.Data.Resources[2]==40,"Chantier principal : economie figee pendant les travaux");
  Check(main.Build(0,8,8)!=null&&main.Build(Rules.MainBuilding,9,9)!=null,"Chantier principal : autres constructions bloquees");
  string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"chantier-"+Guid.NewGuid().ToString("N")+".xml");
  try{
   SaveStore.Save(main,path);string message;World loaded=SaveStore.Load(path,out message);
   Check(loaded.FoundationSite!=null&&loaded.FoundationSite.ConstructionRemaining==1&&loaded.Data.Seconds==0,"Chantier principal : reprise exacte apres sauvegarde");
   loaded.Tick(1);Check(!loaded.AwaitingFoundation&&!loaded.At(10,10).UnderConstruction&&loaded.Data.Seconds==0,"Chantier principal : fin a 30 secondes");loaded.Tick(1);Check(loaded.Data.Seconds==1&&loaded.Data.Knowledge>0,"Chantier principal : demarrage de la simulation apres livraison");
   SaveStore.Save(loaded,path);loaded=SaveStore.Load(path,out message);Check(!loaded.At(10,10).UnderConstruction,"Chantier termine : persistance");
   site.ConstructionRemaining=double.NaN;bool invalid=false;try{World.Validate(main.Data);}catch(InvalidDataException){invalid=true;}Check(invalid,"Chantier : sauvegarde corrompue refusee");site.ConstructionRemaining=1;
  }finally{foreach(string suffix in new string[]{"",".bak",".tmp"})if(File.Exists(path+suffix))File.Delete(path+suffix);}
  World w=LegacyWorld();w.Data.Money=10000;w.Data.Resources=new double[]{1000,1000,1000,1000};int capacity=w.Calculate().Capacity;double money=w.Data.Money,price=w.Price(0),wood=w.Data.Resources[0];
  Check(w.Build(0,8,8)==null&&w.Data.Money==money-price&&w.Data.Resources[0]==wood-10,"Chantier : paiement unique au lancement");
  Building house=w.At(8,8);Check(house.ConstructionRemaining==20&&w.Calculate().Capacity==capacity&&w.Describe(house).Capacity==0&&w.CanUpgrade(house)!=null,"Chantier habitat : aucune capacite ni amelioration avant livraison");
  Advance(w,19);Check(house.UnderConstruction&&w.Calculate().Capacity==capacity,"Chantier habitat : toujours inactif a 19 secondes");w.Tick(1);Check(!house.UnderConstruction&&w.Calculate().Capacity==capacity+12,"Chantier habitat : actif a 20 secondes");
  w.Build(1,9,8);Check(w.CompletedCount(1)==0&&w.CanUpgrade(w.At(11,11))!=null,"Chantier marche : ne satisfait pas les besoins avant livraison");Advance(w,20);Check(w.CompletedCount(1)==1&&w.CanUpgrade(w.At(11,11))==null,"Marche termine : besoins satisfaits");
  w.Build(10,18,11);Check(w.TradingPort==null,"Chantier port : aucune escale avant livraison");Advance(w,20);Check(w.TradingPort!=null,"Port termine : escales disponibles");
  World producer=LegacyWorld();producer.Data.Money=10000;producer.Build(7,8,8);double startingWood=producer.Data.Resources[0];Advance(producer,20);
  Check(producer.Data.Resources[0]==startingWood,"Chantier : aucune production attribuee retroactivement au tick de livraison");producer.Tick(1);Check(producer.Data.Resources[0]>startingWood,"Chantier : production active apres livraison");
  Check(new Building(0,1,1).ConstructionProgress==1&&!new Building(0,1,1).UnderConstruction,"Ancien batiment sans champs de chantier : deja termine");
 }
 static void ConstructionPreviews(){
  using(PrototypeWindow game=new PrototypeWindow(new World(),true)){
   game.World.Build(Rules.MainBuilding,10,10);game.Selected=-1;game.Inspected=game.World.At(10,10);game.CreateControl();game.InitializeRenderer();game.Camera.X=10.5f;game.Camera.Y=10.5f;game.Camera.Distance=5.5f;game.Camera.Yaw=3.93f;
   game.RenderScene();int builds=game.StaticRebuilds;game.World.Tick(.1);game.Life.Tick(.1);game.RenderScene();Check(game.StaticRebuilds==builds,"Chantier : aucune reconstruction statique a chaque image");
   Advance(game.World,10);game.Life.Tick(1);game.RenderScene();Check(game.LastRegionsUpdated<=4&&game.TerrainBuilds==1,"Chantier : etape visuelle limitee aux regions touchees");
   Mesh a=new Mesh(),b=new Mesh();Models.ConstructionWorkers(a,game.Inspected,0);game.World.Tick(.2);Models.ConstructionWorkers(b,game.Inspected,0);float[] av=a.Data(),bv=b.Data();bool different=av.Length!=bv.Length;for(int i=0;i<Math.Min(av.Length,bv.Length);i++)if(av[i]!=bv[i])different=true;Check(a.Count>100&&different,"Chantier : villageois et gestes de travail animes");
   foreach(Size size in new Size[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}){game.ClientSize=size;PaintPane(Pane(game,"Commands"));CheckHud(Pane(game,"Commands"),"Chantier principal "+size.Width);}
   game.ClientSize=new Size(1500,940);FullPreview(game,"chantier-principal.png");
   Advance(game.World,30);game.World.Data.Money=10000;game.World.Data.Resources=new double[]{1000,1000,1000,1000};game.World.Build(0,9,10);game.Inspected=game.World.At(9,10);game.Camera.X=9.5f;game.Camera.Y=10.5f;Advance(game.World,10);game.Life.Tick(1);
   PaintPane(Pane(game,"Commands"));CheckHud(Pane(game,"Commands"),"Chantier ordinaire");Check(!Pane(game,"Commands").Buttons.Exists(delegate(HudButton button){return button.Label!=null&&button.Label.StartsWith("Améliorer");}),"Chantier : aucune commande d'amelioration prematuree");
   game.ShowBuildingDetails(0,game.Inspected);PaintPane(Pane(game,"BuildingDetails"));CheckHud(Pane(game,"BuildingDetails"),"Fiche chantier");FullPreview(game,"chantier-habitat.png");
  }
 }
}
