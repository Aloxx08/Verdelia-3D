using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Serialization;
using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 static string StateXml(World w){using(StringWriter output=new StringWriter()){new XmlSerializer(typeof(SaveData)).Serialize(output,w.Data);return output.ToString();}}
 static void FoundationChecks() {
  World w=new World();string initial=StateXml(w);
  Advance(w,120);w.Gather();w.Harvest(0);w.Harvest(1);w.Harvest(2);
  Check(w.AwaitingFoundation&&StateXml(w)==initial,"Fondation : temps, stocks, population, savoir, trésor et convois figés");
  bool blocked=w.Research(0)!=null&&w.Advance()!=null&&w.Upgrade(w.Data.Buildings[0])!=null&&w.Trade(0,1,true)!=null;
  for(int kind=0;kind<Rules.MainBuilding;kind++)blocked&=w.Build(kind,10,10)!=null;
  Check(blocked&&StateXml(w)==initial,"Fondation : toutes les actions économiques refusées sans mutation");
  Check(w.Build(Rules.MainBuilding,-1,0)!=null&&w.Build(Rules.MainBuilding,11,11)!=null&&w.Build(Rules.MainBuilding,20,11)!=null&&StateXml(w)==initial,"Fondation : hors carte, occupation et eau refusés sans mutation");
  bool slope=false;for(int x=0;x<Rules.MapSize&&!slope;x++)for(int y=0;y<Rules.MapSize&&!slope;y++)if(!World.Water(x,y)&&Landscape.Slope(x,y)>.5f)slope=w.Build(Rules.MainBuilding,x,y)!=null;
  Check(slope&&StateXml(w)==initial,"Fondation : pente forte refusée sans mutation");
  Economy before=LegacyWorld().Calculate();
  string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"fondation-"+Guid.NewGuid().ToString("N")+".xml");
  try {
   SaveStore.Save(w,path);string message;w=SaveStore.Load(path,out message);
   Check(w.AwaitingFoundation&&StateXml(w)==initial,"Fondation : sauvegarde et reprise avant placement");
   Check(w.Build(Rules.MainBuilding,10,10)==null&&w.AwaitingFoundation&&w.Data.Money==160&&w.Data.Resources[0]==40&&w.Data.Resources[1]==30&&w.Data.Resources[2]==40&&w.Data.Resources[3]==10&&w.At(11,11).Kind==0&&w.At(12,11).Kind==5,"Fondation : placement gratuit conserve habitat, foyer et ressources initiales");
   string founded=StateXml(w);Check(w.Build(Rules.MainBuilding,9,10)!=null&&StateXml(w)==founded,"Fondation : second bâtiment principal refusé");
   Advance(w,30);Economy after=w.Calculate();Check(before.Net==after.Net&&before.Science==after.Science&&before.Growth==after.Growth&&before.Happiness==after.Happiness&&before.Power==after.Power&&before.Capacity==after.Capacity&&before.Jobs==after.Jobs,"Fondation : aucun entretien ni bonus économique ajouté");
   SaveStore.Save(w,path);w=SaveStore.Load(path,out message);w.Tick(1);
   Check(!w.AwaitingFoundation&&w.Count(Rules.MainBuilding)==1&&w.Data.Seconds==1&&w.Data.Knowledge>0,"Fondation : reprise après placement et simulation active");
   string legacyXml=StateXml(LegacyWorld()).Replace("<FoundingState>0</FoundingState>","");
   using(StringReader input=new StringReader(legacyXml)){World legacy=new World((SaveData)new XmlSerializer(typeof(SaveData)).Deserialize(input));legacy.Tick(1);Check(!legacy.AwaitingFoundation&&legacy.Count(Rules.MainBuilding)==0&&legacy.Data.Seconds==1,"Fondation : ancien XML sans marqueur continue sans ajout de bâtiment");}
  } finally {foreach(string suffix in new string[]{"",".bak",".tmp"})if(File.Exists(path+suffix))File.Delete(path+suffix);}
  World ages=new World();ages.Build(Rules.MainBuilding,10,10);Advance(ages,30);Building main=ages.At(10,10),home=ages.At(11,11);
  for(int x=1;x<=14;x++){ages.Data.Buildings.Add(new Building(0,x,2){Era=0,Level=3});ages.Data.Buildings.Add(new Building(3,x,3){Era=0});ages.Data.Buildings.Add(new Building(5,x,4){Era=0});}
  foreach(int kind in new int[]{2,7,8,9})ages.Data.Buildings.Add(new Building(kind,kind,5){Era=0});
  for(int age=0;age<7;age++) {
   ages.Data.Money=100000;ages.Data.Resources=new double[]{10000,10000,10000,10000};ages.Data.Population=Rules.Ages[age].Population;
   ages.Data.Research[age*2]=ages.Data.Research[age*2+1]=true;
   Check(ages.Advance()==null&&main.Era==age+1&&main.Level==1&&home.Era==0&&ages.Count(Rules.MainBuilding)==1,"Fondation : passage réel à l'âge "+(age+1)+", principal évolué et habitat inchangé");
   World.Validate(ages.Data);
  }
  string end=StateXml(ages);Check(ages.Upgrade(main)!=null&&StateXml(ages)==end,"Fondation : pas d'amélioration manuelle du principal");
  ages.Data.Buildings.Add(new Building(Rules.MainBuilding,1,1){Era=7});bool rejected=false;try{World.Validate(ages.Data);}catch(InvalidDataException){rejected=true;}Check(rejected,"Fondation : sauvegarde avec deux principaux refusée");
 }

 static void FoundationPreviews() {
  using(PrototypeWindow game=new PrototypeWindow(new World(),true)) {
   game.CreateControl();game.InitializeRenderer();
   foreach(Size size in new Size[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}) {
    game.ClientSize=size;PaintPane(Pane(game,"Commands"));CheckHud(Pane(game,"Commands"),"Fondation en "+size.Width+" × "+size.Height);
    Check(Pane(game,"Commands").Buttons.Count==1&&Command(Pane(game,"Commands"),"Sauvegarder")!=null,"Fondation : seules commandes de sauvegarde avant placement");
   }
   game.ClientSize=new Size(1120,740);string initial=StateXml(game.World);
   MethodInfo key=typeof(Control).GetMethod("OnKeyDown",BindingFlags.Instance|BindingFlags.NonPublic);
   key.Invoke(game,new object[]{new KeyEventArgs(Keys.Escape)});key.Invoke(game,new object[]{new KeyEventArgs(Keys.Space)});
   Check(game.Selected==Rules.MainBuilding&&StateXml(game.World)==initial,"Fondation : Échap et Espace ne contournent pas le placement");
   game.Camera.X=10.5f;game.Camera.Y=10.5f;game.Camera.Distance=12;game.HoverX=10;game.HoverY=10;
   FullPreview(game,"fondation-placement.png");
   PointF point=game.Camera.Project(new V3(10.5f,10.5f,Landscape.Surface(10.5f,10.5f)),game.Scene.Width,game.Scene.Height);
   typeof(PrototypeWindow).GetMethod("SceneDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(game,new object[]{game.Scene,new MouseEventArgs(MouseButtons.Left,1,(int)point.X,(int)point.Y,0)});
   Check(game.World.AwaitingFoundation&&game.World.FoundationSite!=null&&game.Selected==-1&&game.Inspected!=null&&game.Inspected.Kind==Rules.MainBuilding,"Fondation : clic sur la carte lance le chantier et quitte le mode placement");
   Advance(game.World,30);PaintPane(Pane(game,"Commands"));CheckHud(Pane(game,"Commands"),"Principal sélectionné");
   game.ShowBuildingDetails(Rules.MainBuilding,game.Inspected);PaintPane(Pane(game,"BuildingDetails"));CheckHud(Pane(game,"BuildingDetails"),"Fiche du principal");
   FullPreview(game,"fondation-construite.png");
  }
  using(Bitmap sheet=new Bitmap(1200,600))using(Graphics g=Graphics.FromImage(sheet))using(Font font=new Font("Segoe UI",13)) {
   g.Clear(Color.FromArgb(29,28,24));long previous=0;
   for(int age=0;age<8;age++)using(PrototypeWindow game=new PrototypeWindow(new World(),true)) {
    game.World.Build(Rules.MainBuilding,10,10);Advance(game.World,30);game.World.Data.Age=age;game.World.At(10,10).Era=age;game.Selected=-1;
    game.CreateControl();game.InitializeRenderer();game.Camera.X=10.5f;game.Camera.Y=10.5f;game.Camera.Distance=5.5f;game.Camera.Pitch=.72f;game.Camera.Yaw=3.93f;
    game.RenderScene();using(Bitmap shot=game.Scene.Renderer.Capture(game.Scene.Width,game.Scene.Height)) {
     long hash=ImageHash(shot);Check(hash!=previous,"Principal : rendu distinct à l'âge "+age);previous=hash;
     int x=age%4*300,y=age/4*300;int side=Math.Min(shot.Width,shot.Height);
     g.DrawImage(shot,new Rectangle(x,y+30,300,270),new Rectangle((shot.Width-side)/2,(shot.Height-side)/2,side,side),GraphicsUnit.Pixel);
     g.DrawString(Rules.Ages[age].Name,font,Brushes.Wheat,x+8,y+5);
    }
    PointF roof=game.Camera.Project(new V3(10.5f,10.5f,Landscape.BuildingBase(10,10)+.7f),game.Scene.Width,game.Scene.Height);
    Check(game.PickAt((int)roof.X,(int)roof.Y)==game.World.At(10,10),"Principal : sélection 3D à l'âge "+age);
   }
   sheet.Save("batiment-principal-huit-ages.png",System.Drawing.Imaging.ImageFormat.Png);
  }
 }
}
