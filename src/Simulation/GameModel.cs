using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Verdelia {
 public partial class Building {
  public int Kind, X, Y, Level=1, Era=-1;
  public Building() { }
  public Building(int kind, int x, int y) { Kind=kind; X=x; Y=y; }
 }
 public partial class SaveData {
  // 0: partie historique, 1: placement initial, 2: communauté fondée, 3: chantier initial.
  // Le zéro par défaut conserve le comportement des anciennes sauvegardes XML.
  public int FoundingState;
  public int Version=1, Age=0;
  public double Money=160, Knowledge=0, Population=8, Seconds=0;
  public double[] Resources={40,30,40,10};
  public bool[] Research=new bool[16];
  public List<Building> Buildings=new List<Building>();
  public int ConvoyCount;public double NextConvoyAt=35;public ConvoyState Convoy;
 }
 public class BuildingType {
  public string Name, Description; public int Price, Capacity, Jobs, Power, Demand, Pollution, Comfort, Unlock;
  public double Revenue, Science;
  public BuildingType(string name,string description,int price,int capacity,int jobs,double revenue,double science,int power,int demand,int pollution,int comfort,int unlock) {
   Name=name;Description=description;Price=price;Capacity=capacity;Jobs=jobs;Revenue=revenue;Science=science;Power=power;Demand=demand;Pollution=pollution;Comfort=comfort;Unlock=unlock;
  }
 }
 public class AgeInfo {
  public string Name, Dates, Society, Discovery, Engineering; public int Population, Money, Science;
  public AgeInfo(string name,string dates,string society,string discovery,string engineering,int pop,int money,int science) { Name=name;Dates=dates;Society=society;Discovery=discovery;Engineering=engineering;Population=pop;Money=money;Science=science; }
 }
 // Valeurs d'equilibrage du prototype : toutes les regles numeriques sont reunies ici.
 // Reperes historiques indicatifs : les dates se recouvrent selon les regions.
 public static class Rules {
  public const int MapSize=64;
  public const int MainBuilding=12;
  public const int Warehouse=13;
  public static readonly AgeInfo[] Ages={
   new AgeInfo("Paléolithique","Avant 10 000 av. J.-C.","Tribu","Outils taillés","Maîtrise du feu",20,260,18),
   new AgeInfo("Néolithique","Vers 10 000–3 300 av. J.-C.","Village","Agriculture","Roue et traction",40,900,65),
   new AgeInfo("Âges des métaux","Vers 3 300–50 av. J.-C.","Bourg","Métallurgie","Forge et alliages",75,2400,150),
   new AgeInfo("Antiquité","Vers 3 300 av. J.-C.–476", "Cité","Écriture et échanges","Hydraulique",120,5800,330),
   new AgeInfo("Moyen Âge","476–vers 1500","Ville","Corporations","Moulins et engrenages",180,13000,650),
   new AgeInfo("Époque moderne","Vers 1500–1800","Ville marchande","Méthode scientifique","Mécanisation",260,26000,1100),
   new AgeInfo("Ère industrielle","Vers 1800–1950","Métropole","Production en série","Électrification",380,52000,1900),
   new AgeInfo("Époque contemporaine","Depuis le milieu du XXe siècle","Métropole durable","Informatique","Transition énergétique",0,0,0)
  };
  public static readonly BuildingType[] Types={
   new BuildingType("Habitat","Accueille 12 habitants. Une population satisfaite s'installe progressivement.",55,12,0,0,0,0,1,1,0,0),
   new BuildingType("Commerce","Produit des pièces et permet d'améliorer les logements. Emploie 4 habitants.",85,0,4,3.2,0,0,2,2,2,0),
   new BuildingType("Atelier","Transforme bois et pierre en outils. Emploie 8 habitants et rapporte aussi des pièces.",150,0,8,8,0,0,4,9,-2,0),
   new BuildingType("Nature","Réduit la pollution et améliore le bien-être de la communauté.",65,0,0,0,0,0,0,-10,5,0),
   new BuildingType("Savoir","Produit du savoir pour les recherches et ouvre les logements de niveau 3. Emploie 3 habitants.",140,0,3,0,0.8,0,2,0,2,0),
   new BuildingType("Énergie","Fournit la puissance nécessaire aux habitats et aux activités.",95,0,2,0,0,18,0,4,0,0),
   new BuildingType("Quartier dense","Accueille 36 habitants dans un habitat plus compact.",350,36,0,0,0,0,4,4,-1,2),
   new BuildingType("Bûcheron","Récolte le bois. Production accrue près des arbres.",60,0,2,0,0,0,0,1,0,0),
   new BuildingType("Carrière","Extrait de la pierre. Production accrue sur les gisements.",70,0,3,0,0,0,0,2,-1,0),
   new BuildingType("Ferme","Produit la nourriture consommée par les habitants. Sol fertile près de la rivière.",55,0,2,0,0,0,0,0,1,0),
   new BuildingType("Port","Accueille les convois de la rivière pour acheter et vendre des ressources.",180,0,3,0,0,0,1,1,1,0),
   new BuildingType("Pêche","Produit de la nourriture sur les berges de la rivière ou du lac.",95,0,3,0,0,0,0,0,1,0),
   new BuildingType("Bâtiment principal","Fonde la communauté. Son apparence suit automatiquement les huit âges.",0,0,0,0,0,0,0,0,0,0),
   new BuildingType("Entrepôt","Stocke les marchandises et dessert les productions proches avec deux porteurs.",80,0,0,0,0,0,0,0,0,0)
  };
  public static readonly string[] ResourceNames={"Bois","Pierre","Nourriture","Outils"};
  public static string Name(int age,int kind){return kind<7?Names[age,kind]:kind==10?RiverRules.PortNames[age]:kind==11?RiverRules.FishingNames[age]:Types[kind].Name;}
  public static readonly string[,] Names={
   {"Abri de peaux","Lieu de troc","Atelier de silex","Bosquet préservé","Cercle des anciens","Foyer collectif","Campement"},
   {"Maison de terre","Marché du village","Atelier de poterie","Verger","Maison des savoirs","Traction animale","Hameau"},
   {"Maison de torchis","Comptoir","Forge de bronze","Bois sacré","École des artisans","Foyer de forge","Enclos habité"},
   {"Domus","Marché couvert","Atelier d'artisan","Jardin public","Bibliothèque","Roue hydraulique","Insula"},
   {"Chaumière","Halle marchande","Forge","Jardin du cloître","Scriptorium","Moulin à vent","Maison à colombages"},
   {"Maison de ville","Maison de commerce","Manufacture","Jardin botanique","Académie","Moulin hydraulique","Immeuble marchand"},
   {"Maison ouvrière","Grand magasin","Usine","Parc urbain","Université","Centrale thermique","Immeuble de briques"},
   {"Maison contemporaine","Pôle commercial","Atelier technologique","Parc paysager","Centre de recherche","Parc solaire","Résidence"}
  };
 }
 public class Economy {
  public double BaseHappiness;public int Capacity, Jobs, PowerDemand, Buildings; public double Power, Coverage, Employment, Happiness, Pollution, Revenue, Upkeep, Net, Science, Growth;
  public double FoodNeed,FoodSupply;public double[] Production=new double[4];
 }
 public class BuildingEffects {
  public int Capacity,Jobs,Demand;public double Power,Revenue,Science,Pollution,Comfort;
  public double[] Output=new double[4];public double Potential;public double Staffing,Energy;
 }
 public partial class World {
  public SaveData Data;
  public bool AwaitingFoundation {get{return Data.FoundingState==1||Data.FoundingState==3;}}
  public const string FoundationRequired="Place le bâtiment principal pour commencer la partie.";
  public World() { Data=new SaveData(){FoundingState=1};Data.Buildings.Add(new Building(0,11,11){Era=0});Data.Buildings.Add(new Building(5,12,11){Era=0}); }
  public World(SaveData data) { Validate(data); Data=data;foreach(Building b in data.Buildings)if(b.Era<0)b.Era=data.Age;EnsureLogistics(); }
  public static void Validate(SaveData d) {
   if(d==null||d.Version!=1||d.Age<0||d.Age>=Rules.Ages.Length||!Finite(d.Money)||d.Money<0||!Finite(d.Knowledge)||d.Knowledge<0||!Finite(d.Population)||d.Population<0||!Finite(d.Seconds)||d.Seconds<0||d.Research==null||d.Research.Length!=16||d.Buildings==null||d.Buildings.Count>Rules.MapSize*Rules.MapSize)throw new InvalidDataException("Sauvegarde invalide.");
   HashSet<int> cells=new HashSet<int>();int capacity=0;
   if(d.Resources==null||d.Resources.Length!=4)throw new InvalidDataException("Stocks invalides.");foreach(double r in d.Resources)if(!Finite(r)||r<0)throw new InvalidDataException("Stock invalide.");
   RiverRules.Validate(d);
   ValidateLogistics(d);ValidateRoads(d);
   foreach(Building b in d.Buildings) { if(b==null||b.Kind<0||b.Kind>=Rules.Types.Length||b.Level<1||b.Level>3||b.Era< -1||b.Era>d.Age||b.X<0||b.X>=Rules.MapSize||b.Y<0||b.Y>=Rules.MapSize||Water(b.X,b.Y)||!cells.Add(b.X*Rules.MapSize+b.Y)||Rules.Types[b.Kind].Unlock>d.Age)throw new InvalidDataException("Construction invalide."); if(b.Kind==10&&!RiverRules.RiverBank(b.X,b.Y)||b.Kind==11&&!RiverRules.Shore(b.X,b.Y))throw new InvalidDataException("Batiment fluvial hors berge.");if(!Finite(b.ConstructionTotal)||!Finite(b.ConstructionRemaining)||b.ConstructionRemaining<0||b.ConstructionRemaining>b.ConstructionTotal||(b.ConstructionTotal!=0&&b.ConstructionTotal!=ConstructionDuration(b.Kind)))throw new InvalidDataException("Chantier invalide.");if(!b.UnderConstruction)capacity+=Rules.Types[b.Kind].Capacity*b.Level; }
   if(d.Population>capacity)throw new InvalidDataException("Population invalide.");
   int mainCount=d.Buildings.FindAll(delegate(Building b){return b.Kind==Rules.MainBuilding;}).Count;
   if(d.FoundingState<0||d.FoundingState>3||mainCount!=(d.FoundingState>=2?1:0))throw new InvalidDataException("Fondation invalide.");
   if((d.FoundingState==1||d.FoundingState==3)&&(d.Age!=0||d.Seconds!=0||d.Convoy!=null||d.ConvoyCount!=0||d.Buildings.Count!=(d.FoundingState==3?3:2)))throw new InvalidDataException("Partie non fondée invalide.");
   foreach(Building b in d.Buildings)if(b.Kind==Rules.MainBuilding&&(b.Level!=1||b.Era!=d.Age||b.UnderConstruction!=(d.FoundingState==3)))throw new InvalidDataException("Bâtiment principal invalide.");
   for(int i=0;i<16;i++)if(d.Research[i]&&i/2>d.Age)throw new InvalidDataException("Recherche invalide.");
   for(int a=0;a<d.Age;a++)if(!d.Research[a*2]||!d.Research[a*2+1])throw new InvalidDataException("Progression invalide.");
  }
  static bool Finite(double n) { return !double.IsNaN(n)&&!double.IsInfinity(n); }
  public static bool Water(int x,int y) { return Landscape.IsWater(x,y); }
  public Building At(int x,int y) { foreach(Building building in Data.Buildings)if(building.X==x&&building.Y==y)return building;return null; }
  public int Count(int kind) { int count=0;foreach(Building building in Data.Buildings)if(building.Kind==kind)count++;return count; }
  public double Price(int kind) { return kind==Rules.Warehouse?80:Math.Ceiling(Rules.Types[kind].Price*Math.Pow(1.14,Count(kind))*(1+Data.Age*.3)); }
  public int BuildingEra(Building b){return b.Era<0?Data.Age:b.Era;}
  public double BuildingBoost(Building b){return (1+(b.Level-1)*.5)*(1+Math.Max(0,b.Era<0?Data.Age:b.Era)*.15);}
  public double ProductionResearchBonus {get{int n=0;for(int i=0;i<16;i+=2)if(Data.Research[i])n++;return 1+n*.08;}}
  public BuildingEffects Describe(Building b){
   if(b.UnderConstruction)return new BuildingEffects();Economy e=Calculate();BuildingType t=Rules.Types[b.Kind];double boost=BuildingBoost(b);int energyResearch=0;for(int i=1;i<16;i+=2)if(Data.Research[i])energyResearch++;
   BuildingEffects f=new BuildingEffects();f.Capacity=t.Capacity*b.Level;f.Jobs=t.Jobs;f.Demand=t.Demand;f.Staffing=e.Employment;f.Energy=e.Coverage;
   f.Power=t.Power*boost*(1+Data.Age*.2+energyResearch*.12);f.Pollution=t.Pollution*(b.Kind==3?boost:1)*(Data.Age<3?.35:Data.Age<6?.65:Data.Age==6?1:.45);f.Comfort=t.Comfort*boost;
   f.Revenue=t.Revenue*boost*e.Employment*(.25+.75*e.Coverage)*(.5+e.Happiness/100)*(1+Data.Age*.45)*ProductionResearchBonus*60;
   f.Science=t.Science*boost*e.Employment*(.3+.7*e.Coverage)*(1+Data.Age*.15)*60;
   double rate=boost*ProductionResearchBonus*60;
   int resource=ResourceIndex(b.Kind);if(resource>=0){double site=b.X>=0&&b.Y>=0?SiteBonus(b.Kind,b.X,b.Y):1;f.Potential=rate*site*ResourceYield(b.Kind);f.Output[resource]=LogisticsEnabled&&b.LocalStock[resource]>=30?0:f.Potential*e.Employment;}
   if(b.Kind==2){f.Potential=rate*.25;double tools=(LogisticsEnabled?b.LocalStock[0]>0&&b.LocalStock[1]>0&&b.LocalStock[3]<30:Data.Resources[0]>0&&Data.Resources[1]>0)?f.Potential*e.Employment*e.Coverage:0;f.Output[3]=tools;f.Output[0]=f.Output[1]=-tools;}
   return f;
  }
  public int[] BuildCost(int kind){if(kind==Rules.Warehouse)return new int[]{20,10,0,0};if(kind==Rules.MainBuilding)return new int[4];if(kind==10)return new int[]{25,10,0,4};if(kind==11)return new int[]{12,3,0,0};return new int[]{kind>=7?5:kind==6?20:10,kind>=7?0:kind==6?15:5,0,kind==6?4:0};}
  public static int ResourceIndex(int kind){return kind==7?0:kind==8?1:kind==9||kind==11?2:-1;}
  public static double ResourceYield(int kind){return kind==9?1.2:kind==11?.95:.65;}
  public string CostText(int[] cost){List<string> parts=new List<string>();for(int i=0;i<4;i++)if(cost[i]>0)parts.Add(cost[i]+" "+Rules.ResourceNames[i].ToLowerInvariant());return string.Join(" · ",parts.ToArray());}
  string Missing(int[] cost){for(int i=0;i<4;i++)if(Data.Resources[i]<cost[i])return "Il manque "+Math.Ceiling(cost[i]-Data.Resources[i])+" "+Rules.ResourceNames[i].ToLowerInvariant()+".";return null;}
  void Spend(int[] cost){for(int i=0;i<4;i++)ChangeResource(i,-cost[i]);}
  public bool IsForest(int x,int y){return Landscape.Forest(x,y);}
  public bool IsDeposit(int x,int y){return !Water(x,y)&&(x<24&&y<24?(x*13+y*7)%19==0:Landscape.Seed(x+137,y+83)<.045f);}
  public double SiteBonus(int kind,int x,int y){if(kind==9)return Landscape.Fertile(x,y)?1.5:1;if(kind==8)return IsDeposit(x,y)?1.75:1;if(kind==7){for(int a=Math.Max(0,x-1);a<=Math.Min(Rules.MapSize-1,x+1);a++)for(int c=Math.Max(0,y-1);c<=Math.Min(Rules.MapSize-1,y+1);c++)if(At(a,c)==null&&IsForest(a,c))return 1.5;}return 1;}
  public int[] UpgradeCost(Building b){int n=BuildingEra(b)<Data.Age?2:b.Level+1;return new int[]{12*n,8*n,5*n,3*n};}
  public int UpgradedHomes {get{int n=0;foreach(Building b in Data.Buildings)if(!b.UnderConstruction&&(b.Kind==0||b.Kind==6)&&b.Level>=2)n++;return n;}}
  public int AdvancedHomes {get{int n=0;foreach(Building b in Data.Buildings)if(!b.UnderConstruction&&(b.Kind==0||b.Kind==6)&&b.Level==3)n++;return n;}}
  public string CanUpgrade(Building b){
   if(AwaitingFoundation)return FoundationRequired;
   if(b!=null&&b.UnderConstruction)return "Construction en cours.";
   if(b!=null&&b.Kind==Rules.Warehouse)return "Capacité fixe : 200 par ressource, deux porteurs.";if(b!=null&&b.Kind==Rules.MainBuilding)return "Évolution automatique lors du passage à un nouvel âge.";
   if(b==null||!Data.Buildings.Contains(b))return "Sélectionne un bâtiment.";
   if(b.Level==3&&BuildingEra(b)==Data.Age)return "Niveau maximal pour cette époque.";
   if(b.Kind==0||b.Kind==6){Economy e=Calculate();if(e.FoodSupply<.99)return "Assure l'approvisionnement en nourriture.";if(!HasMarket(b))return LocalMarkets?"Aucun marché à proximité":"Construis un marché pour les habitants.";if(HomeHappiness(b,e)<60)return LocalNature?"Ce logement demande 60 % de bien-être local.":"Les habitants demandent 60 % de bien-être.";if(NeedsKnowledgeService(b)&&!HasKnowledgeService(b))return LocalKnowledge?"Aucun lieu de savoir à proximité":"Construis un lieu de savoir pour le niveau 3.";}
   if(Data.Money<UpgradePrice(b))return "Il manque de l'argent pour améliorer.";
   return Missing(UpgradeCost(b));
  }
  public double UpgradePrice(Building b){return Math.Ceiling(Rules.Types[b.Kind].Price*.6*(b.Level+1)*(1+Data.Age*.2));}
  public string Upgrade(Building b){string error=CanUpgrade(b);if(error!=null)return error;Data.Money-=UpgradePrice(b);Spend(UpgradeCost(b));if(BuildingEra(b)<Data.Age)b.Era=Data.Age;else b.Level++;return null;}
  public void Harvest(int resource){if(AwaitingFoundation||resource<0||resource>2)return;ChangeResource(resource,resource==2?4:3);}
  public string CanBuild(int kind,int x,int y) {
   if(AwaitingFoundation&&kind!=Rules.MainBuilding)return FoundationRequired;
   if(kind==Rules.MainBuilding&&!NeedsFoundationPlacement)return "Le bâtiment principal se place uniquement à la fondation.";
   if(kind<0||kind>=Rules.Types.Length)return "Construction inconnue.";
   if(Rules.Types[kind].Unlock>Data.Age)return "Disponible aux âges des métaux.";
   if(x<0||y<0||x>=Rules.MapSize||y>=Rules.MapSize)return "Choisis une parcelle sur la carte.";
   if(Water(x,y))return "Cette parcelle est dans la rivière.";
   if(kind==10&&!RiverRules.RiverBank(x,y))return "Le port doit toucher une berge de la rivière navigable.";
   if(kind==11&&!RiverRules.Shore(x,y))return "La pêche doit toucher une berge de rivière ou de lac.";
   if(Landscape.Slope(x,y)>.5f)return "Terrain trop pentu : choisis une pente douce ou la vallée.";
   if(LogisticsEnabled&&Data.Porters.Exists(delegate(Porter p){return (int)p.X==x&&(int)p.Y==y;}))return "Un porteur occupe cette parcelle.";if(kind==Rules.Warehouse&&!LogisticsEnabled)return "Entrepôt disponible dans les communautés fondées.";if(HasRoad(x,y))return "Retire le chemin avant de construire ici.";if(At(x,y)!=null)return "Cette parcelle est déjà occupée.";
   if(Data.Money<Price(kind))return "Il manque de l'argent pour cette construction.";
   return Missing(BuildCost(kind));
  }
  public string Build(int kind,int x,int y) { string error=CanBuild(kind,x,y); if(error!=null)return error;Data.Money-=Price(kind);Spend(BuildCost(kind));Data.Buildings.Add(new Building(kind,x,y){Era=Data.Age,ConstructionTotal=ConstructionDuration(kind),ConstructionRemaining=ConstructionDuration(kind)});if(kind==Rules.MainBuilding)Data.FoundingState=3;return null; }
  public Economy Calculate() {
   Economy e=new Economy(); double income=0,science=0,pollution=0,comfort=0;int productionResearch=0,energyResearch=0;
   for(int i=0;i<16;i++)if(Data.Research[i]){if(i%2==0)productionResearch++;else energyResearch++;}
   foreach(Building b in Data.Buildings) { if(b.UnderConstruction)continue;BuildingType t=Rules.Types[b.Kind];double boost=BuildingBoost(b);e.Capacity+=t.Capacity*b.Level;e.Jobs+=t.Jobs;e.Power+=t.Power*boost;e.PowerDemand+=t.Demand;income+=t.Revenue*boost;science+=t.Science*boost;pollution+=t.Pollution*(b.Kind==3?boost:1);if(!LocalNature||b.Kind!=3)comfort+=t.Comfort*boost; }
   e.Buildings=Data.Buildings.FindAll(delegate(Building b){return !b.UnderConstruction;}).Count;
   // L'energie reste disponible meme en sous-emploi pour eviter un blocage circulaire.
   e.Power*=1+Data.Age*.2+energyResearch*.12;
   e.Coverage=e.PowerDemand==0?1:Math.Min(1,e.Power/e.PowerDemand);
   e.Employment=e.Jobs==0?1:Math.Min(1,Data.Population*.65/e.Jobs);
   foreach(Building b in Data.Buildings){if(b.UnderConstruction)continue;double rate=BuildingBoost(b)*e.Employment*(1+productionResearch*.08);int resource=ResourceIndex(b.Kind);if(resource>=0)e.Production[resource]+=rate*SiteBonus(b.Kind,b.X,b.Y)*ResourceYield(b.Kind);if(b.Kind==2&&Data.Resources[0]>0&&Data.Resources[1]>0){double tools=rate*.25*e.Coverage;e.Production[3]+=tools;e.Production[0]-=tools;e.Production[1]-=tools;}}
   e.FoodNeed=Data.Population*.025;e.FoodSupply=e.FoodNeed<=0?1:Math.Min(1,Data.Resources[2]>0?1:LogisticsEnabled?0:e.Production[2]/e.FoodNeed);e.Production[2]-=e.FoodNeed;
   double pollutionFactor=Data.Age<3?.35:Data.Age<6?.65:Data.Age==6?1:.45;
   e.Pollution=Math.Max(0,pollution*pollutionFactor);
   e.BaseHappiness=72+comfort-e.Pollution*.65-(1-e.Coverage)*35-(1-e.FoodSupply)*35;e.Happiness=Math.Max(10,Math.Min(100,e.BaseHappiness+(LocalNature?AverageNatureBonus():0)));
   double multiplier=(1+Data.Age*.45)*(1+productionResearch*.08);
   e.Revenue=income*e.Employment*(.25+.75*e.Coverage)*(.5+e.Happiness/100)*multiplier;
   e.Upkeep=(e.Buildings-CompletedCount(Rules.MainBuilding)-CompletedCount(Rules.Warehouse)-2)*.07*(1+Data.Age*.15); e.Upkeep=Math.Max(0,e.Upkeep);e.Net=e.Revenue-e.Upkeep;
   e.Science=(.06+Data.Population*.003+science*e.Employment)*(.3+.7*e.Coverage)*(1+Data.Age*.15);
   e.Growth=Data.Population<e.Capacity&&e.Happiness>35?(.09+e.Capacity*.001)*e.Happiness/100*e.Coverage*e.FoodSupply:0;
   if(AwaitingFoundation){Array.Clear(e.Production,0,e.Production.Length);e.Net=e.Revenue=e.Upkeep=e.Science=e.Growth=0;}return e;
  }
  void TickEconomy(double dt) { EnsureLogistics();Economy e=Calculate();if(LogisticsEnabled)TickLogistics(dt,e);else {double toolAmount=Math.Min(e.Production[3]*dt,Math.Min(Data.Resources[0],Data.Resources[1]));for(int i=0;i<4;i++){double change=e.Production[i]*dt;if(i<2)change+=e.Production[3]*dt-toolAmount;if(i==3)change=toolAmount;Data.Resources[i]=Math.Max(0,Data.Resources[i]+change);}}Data.Money=Math.Max(0,Data.Money+e.Net*dt);Data.Knowledge+=e.Science*dt;Data.Population=Math.Min(e.Capacity,Data.Population+e.Growth*dt);Data.Seconds+=dt; }
  public double ClickValue { get { return (3+Math.Floor(Data.Population/25))*(1+Data.Age*.65); } }
  public void Gather() { if(!AwaitingFoundation)Data.Money+=ClickValue; }
  public double ResearchScience(int slot) { return Rules.Ages[Data.Age].Science*(slot==0?.65:.85)+5; }
  public double ResearchMoney(int slot) { return Math.Ceiling(Rules.Ages[Data.Age].Money*(slot==0?.25:.35)+60); }
  public string CanResearch(int slot) { if(AwaitingFoundation)return FoundationRequired;
   if(slot<0||slot>1)return "Recherche inconnue.";
   if(Data.Research[Data.Age*2+slot])return "Cette technologie est déjà acquise.";
   if(Data.Knowledge<ResearchScience(slot)||Data.Money<ResearchMoney(slot))return "Il manque de l'argent ou des points de savoir.";
   return null;
  }
  public string Research(int slot) { string error=CanResearch(slot);if(error!=null)return error;Data.Knowledge-=ResearchScience(slot);Data.Money-=ResearchMoney(slot);Data.Research[Data.Age*2+slot]=true;return null; }
  public string CanAdvance() { if(AwaitingFoundation)return FoundationRequired;
   if(Data.Age==Rules.Ages.Length-1)return "Dernière époque atteinte. Continue à développer ta métropole.";
   AgeInfo a=Rules.Ages[Data.Age];
   if(!Data.Research[Data.Age*2]||!Data.Research[Data.Age*2+1])return "Découvre les deux technologies de cette époque.";
   if(Data.Population<a.Population)return "La population doit atteindre "+a.Population+" habitants.";
   if(UpgradedHomes<2+Data.Age/2)return "Améliore "+(2+Data.Age/2)+" habitats au niveau 2 ("+UpgradedHomes+" prêts).";
   if(AdvancedHomes<Data.Age/2)return "Développe "+(Data.Age/2)+" habitats de niveau 3 ("+AdvancedHomes+" prêts).";
   if(CompletedCount(7)==0||CompletedCount(8)==0||(CompletedCount(9)==0&&CompletedCount(11)==0)||CompletedCount(2)==0)return "Établis les filières bois, pierre, nourriture et outils.";
   if(Calculate().FoodSupply<.99||Calculate().Happiness<60)return "Assure nourriture et 60 % de bien-être.";
   if(Data.Resources[3]<10+Data.Age*5)return "Conserve "+(10+Data.Age*5)+" outils pour la nouvelle époque.";
   if(Data.Money<a.Money)return "Il manque de l'argent pour changer d'époque.";
   return null;
  }
  public string Advance() { string error=CanAdvance();if(error!=null)return error;Data.Money-=Rules.Ages[Data.Age].Money;ChangeResource(3,-(10+Data.Age*5));Data.Age++;foreach(Building b in Data.Buildings)if(b.Kind==Rules.MainBuilding)b.Era=Data.Age;return null; }
 }
 public static class SaveStore {
  public static string DefaultPath { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Verdelia3D","civilisation-3d.xml"); } }
  public static void Save(World world,string path) {
   World.Validate(world.Data);Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));string temp=path+".tmp";
   using(FileStream stream=File.Create(temp))new XmlSerializer(typeof(SaveData)).Serialize(stream,world.Data);
   if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);
  }
  public static World Load(string path,out string message) {
   message=null;if(!File.Exists(path))return new World();
   try { return Read(path); } catch(Exception ex) {
    try { World backup=Read(path+".bak");File.Copy(path,path+".illisible-"+DateTime.UtcNow.Ticks,false);message="Sauvegarde précédente restaurée. Une copie du fichier illisible est conservée.";return backup; }
    catch(Exception) { throw new InvalidDataException("Les sauvegardes sont illisibles. Elles ont été conservées dans "+Path.GetDirectoryName(path)+".",ex); }
   }
  }
  static World Read(string path) { using(FileStream stream=File.OpenRead(path))return new World((SaveData)new XmlSerializer(typeof(SaveData)).Deserialize(stream)); }
 }
}
