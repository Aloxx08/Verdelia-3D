using System;
using System.Drawing;
using System.Linq;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static void PlayerExperienceChecks(){
  var sourceMesh=new Mesh();sourceMesh.Tri(new V3(0,0,0),new V3(1,0,2),new V3(0,1,2),Color.SandyBrown);
  var source=sourceMesh.Data();var reveal=new Mesh();reveal.RevealBelow(source,-1);Check(reveal.Count==0,"Chantier : rien sous la base");
  reveal.RevealBelow(source,3);Check(reveal.Data().SequenceEqual(source),"Chantier : géométrie finale identique");
  reveal.RevealBelow(source,1);var clipped=reveal.Data();bool bounded=reveal.Count==3;float highest=0;
  for(int i=2;i<clipped.Length;i+=11){bounded&=clipped[i]<=1;highest=Math.Max(highest,clipped[i]);}
  Check(bounded&&highest==1&&source.SequenceEqual(sourceMesh.Data()),"Chantier : coupe continue sans modifier la source");
  reveal.RevealBelow(source,1.01f);Check(reveal.Data()[13]!=clipped[13],"Chantier : progression entre deux petites fractions");
  var fresh=new World();Check(fresh.Data.Money==600&&fresh.Data.Resources.SequenceEqual(new double[]{100,80,100,20}),"Démarrage : dotation validée");
  var saved=new SaveData{FoundingState=0,Money=17,Resources=new double[]{9,8,7,6}};saved.Buildings.Add(new Building(0,11,11));
  var restored=new World(saved);Check(restored.Data.Money==17&&restored.Data.Resources.SequenceEqual(new double[]{9,8,7,6}),"Chargement : les stocks existants ne sont pas remplacés");
  var w=LogisticsWorld();double gold=w.Data.Money;string state=StateXml(w);w.Gather();w.Harvest(0);w.Harvest(1);w.Harvest(2);Check(StateXml(w)==state,"Économie : aucune création par clic");
  w.Data.Money=0;var depot=w.At(9,11);for(int i=0;i<4;i++)depot.LocalStock[i]=0;w.SyncDepotTotals();
  var deficits=w.BudgetShortages(50,new[]{10,5,8,3});Check(deficits.Length==5&&deficits[0]=="50 or"&&deficits[4]=="3 outils","Budget : tous les manques et quantités sont réunis");
  var cells=new[]{new Point(6,9),new Point(7,9),new Point(7,9),new Point(8,9)};
  w.Data.Money=2;state=StateXml(w);Check(w.CommitRoadPlan(cells,false)!=null&&StateXml(w)==state,"Chemins : fonds insuffisants, aucun débit partiel");
  w.Data.Money=10;Check(w.CommitRoadPlan(cells,false)==null&&w.Data.Money==7,"Chemins : doublons comptés une fois");
  Check(w.PorterSpeed(7,9)==.645&&w.PorterSpeed(7,8)==.43,"Chemins : bonus existant de 50 % préservé");
  var blocked=new[]{new Point(8,8),new Point(9,11)};state=StateXml(w);Check(w.CommitRoadPlan(blocked,false)!=null&&StateXml(w)==state,"Chemins : tracé occupé refusé atomiquement");
  Check(w.CommitRoadPlan(cells,true)==null&&w.Data.Money==7&&!w.HasRoad(7,9),"Chemins : retrait sans remboursement");
  using(var game=new PrototypeWindow(w,"unused",true)){
   game.EnableAtlas();game.ClientSize=new Size(1500,940);game.Selected=7;
   foreach(var pane in game.Controls)if(pane.Visible)Paint(pane);
   var target=game.Camera.Project(new V3(8.5f,8.5f,Landscape.Surface(8.5f,8.5f)),game.Scene.Width,game.Scene.Height);
   game.TrackPointer((int)target.X,(int)target.Y);Check(game.HoverX==8&&game.HoverY==8,"Placement : suivi sans évènement MouseMove");
   game.TrackPointer(320,30);Check(game.HoverX==-1,"Placement : aperçu suspendu sur le HUD");
   game.BeginRoadStroke(5,8);game.ExtendRoadStroke(9,10);game.EndRoadStroke();
   bool adjacent=true;for(int i=1;i<game.RoadStroke.Count;i++)adjacent&=Math.Abs(game.RoadStroke[i].X-game.RoadStroke[i-1].X)+Math.Abs(game.RoadStroke[i].Y-game.RoadStroke[i-1].Y)==1;
   Check(adjacent&&game.RoadStroke.Count==7,"Chemins : glissement rapide sans trous diagonaux");
   game.CancelRoadStroke();Check(game.RoadStroke.Count==0,"Chemins : annulation sans pose");
   foreach(var size in new[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}){
    game.ClientSize=size;foreach(var pane in game.Controls)if(pane.Visible){Paint(pane);Check(pane.Bounds.Left>=0&&pane.Bounds.Right<=size.Width,"HUD Atlas : panneau dans la fenêtre "+pane.Name+" / "+size.Width);}
   }
  }
  // A real new village: no grants after initialization, automatic deliveries,
  // construction delays, and fifteen minutes of simulation.
  var village=new World();Check(village.Build(Rules.MainBuilding,9,11)==null,"Autonomie : fondation");Advance(village,30);
  // Leave the depot's eastern gate and the paths between buildings open.
  int[] kinds={7,8,9,1,2};int[] xs={7,7,10,11,7},ys={10,13,9,9,12};
  for(int i=0;i<kinds.Length;i++)Check(village.Build(kinds[i],xs[i],ys[i])==null,"Autonomie : construction "+Rules.Types[kinds[i]].Name);
  Check(village.Data.Money==180,"Autonomie : les cinq filières coûtent 420 or");
  Advance(village,20);double initialGold=village.Data.Money;bool nourished=true;for(int i=0;i<450;i++){village.Tick(2);nourished&=village.Calculate().FoodSupply>.99;}
  Check(village.Data.Money>initialGold&&nourished,"Autonomie : revenus et nourriture pendant quinze minutes sans clic");
  Check(village.Data.Resources[3]>20&&village.Data.Porters.Count==2,"Autonomie : outils livrés par les porteurs");World.Validate(village.Data);
  report.WriteLine("VILLAGE_15_MIN : or="+village.Data.Money+" ; stocks="+string.Join(",",village.Data.Resources));
  for(int age=0;age<8;age++){
   var colors=new System.Collections.Generic.HashSet<UnityEngine.Color>();
   for(int variant=0;variant<6;variant++)colors.Add(CharacterWardrobe.Cloth(age,variant));
   Check(colors.Count==6,"Personnages : six tenues distinctes à l'âge "+age);
  }
 }
}
