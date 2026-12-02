using System;
using System.Drawing;
using System.IO;
using System.Reflection;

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
  string path=Path.Combine(TestRoot,"fondation-"+Guid.NewGuid().ToString("N")+".xml");
  try {
   SaveStore.Save(w,path);string message;w=SaveStore.Load(path,out message);
   Check(w.AwaitingFoundation&&StateXml(w)==initial,"Fondation : sauvegarde et reprise avant placement");
   Check(w.Build(Rules.MainBuilding,10,10)==null&&w.AwaitingFoundation&&w.Data.Money==600&&w.Data.Resources[0]==100&&w.Data.Resources[1]==80&&w.Data.Resources[2]==100&&w.Data.Resources[3]==20&&w.At(11,11).Kind==0&&w.At(12,11).Kind==5,"Fondation : placement gratuit conserve habitat, foyer et ressources initiales");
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
}