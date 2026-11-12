using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  RectangleF CommandArea {get{return new RectangleF(16,51,Math.Max(1,sidebar.Width-346),sidebar.Height-66);}}

  void LayoutHud() {
   if(header==null)return;
   const int top=86,bottom=222,status=24,gap=8;
   header.Bounds=new Rectangle(0,0,ClientSize.Width,top);
   footer.Bounds=new Rectangle(0,ClientSize.Height-status,ClientSize.Width,status);
   int dockY=ClientSize.Height-status-bottom;
   Scene.Bounds=new Rectangle(0,top,Math.Max(1,ClientSize.Width),Math.Max(1,dockY-top-gap));
   sidebar.Bounds=new Rectangle(8,dockY,Math.Max(1,ClientSize.Width-230),bottom);
   miniMap.Bounds=new Rectangle(ClientSize.Width-214,dockY,206,bottom);
   buildingCard.Bounds=new Rectangle(Math.Max(12,Scene.Right-400),Scene.Top+12,386,Math.Min(660,Math.Max(220,Scene.Height-24)));
   LayoutRiverHud();
  }

  void DrawHeader(Graphics g) {
   DrawPanel(g,header.ClientRectangle);Economy economy=World.Calculate();
   float cell=(header.Width-222)/6f;
   string[] names={"BOIS","PIERRE","NOURRITURE","OUTILS","TRÉSOR","POPULATION"};
   for(int i=0;i<6;i++) {
    float x=8+i*cell;DrawResourceIcon(g,i,new RectangleF(x+7,13,27,27));
    double amount=i<4?World.Data.Resources[i]:i==4?World.Data.Money:Math.Floor(World.Data.Population);
    string value=N(amount)+(i==5?" / "+economy.Capacity:"");
    FitText(g,names[i]+(i<4&&World.LogisticsEnabled?" · DÉPÔTS":""),new RectangleF(x+42,6,cell-47,13),9,Muted,true);
    FitText(g,value,new RectangleF(x+40,20,cell-45,24),18,i==4?Gold:Ink,true);
    if(i<5){double rate=i<4?(World.LogisticsEnabled?World.DepotRates[i]:economy.Production[i])*60:economy.Net;FitText(g,Signed(rate)+(i==4?" / s":" / min"),new RectangleF(x+42,43,cell-47,13),9.5f,rate>=0?Green:Gold,false);}
    else FitText(g,Signed(economy.Growth*60)+" / min",new RectangleF(x+42,43,cell-47,13),9.5f,Green,false);
    Stroke(g,Line,x+cell-1,9,x+cell-1,54);
   }
   float brand=header.Width-206;
   Title(g,"VERDÉLIA",new RectangleF(brand,8,188,21),19,Ink);
   FitText(g,Rules.Ages[World.Data.Age].Name,new RectangleF(brand,32,188,19),13,Gold,true);
   FitText(g,"Jour "+(1+(int)(World.Data.Seconds/120))+" · "+Rules.Ages[World.Data.Age].Society,new RectangleF(brand,51,188,13),10,Muted,false);
   Stroke(g,Line,8,62,header.Width-8,62);
   string[] metrics={"Savoir  "+N(World.Data.Knowledge)+"  ("+Signed(economy.Science)+"/s)","Énergie  "+N(economy.Power)+" / "+economy.PowerDemand,"Bien-être  "+N(economy.Happiness)+" %","Pollution  "+N(economy.Pollution),"Nourriture  "+N(economy.FoodSupply*100)+" %","Emplois pourvus  "+N(economy.Employment*100)+" %"};
   for(int i=0;i<metrics.Length;i++){bool warning=i==1&&economy.Coverage<.99||i==2&&economy.Happiness<60||i==4&&economy.FoodSupply<.99;FitText(g,metrics[i],new RectangleF(16+i*(header.Width-24)/6f,66,(header.Width-32)/6f,14),10.5f,warning?Gold:Muted,false);}
  }

  void SelectConstruction(int kind) {
   RoadMode=false;if(World.AwaitingFoundation)kind=Rules.MainBuilding;Selected=kind;Inspected=null;Status="Choisis une parcelle pour : "+Rules.Name(World.Data.Age,kind)+".";
   overlayKey=null;CloseBuildingDetails();InvalidateHud();Scene.Focus();
  }

  void DrawSidebar(Graphics g) {
   DrawPanel(g,sidebar.ClientRectangle);if(World.AwaitingFoundation){DrawFoundationCommands(g);return;}
   string[] tabs={"Bâtiments","Évolution","Produire","Fleuve","Chemins"};
   for(int i=0;i<5;i++){int tab=i;Button(g,sidebar,tabs[i],new RectangleF(16+i*100*0.98f,10,92,28),delegate{Tab=tab;RoadMode=false;Selected=-1;Inspected=null;CloseBuildingDetails();overlayKey=null;InvalidateHud();Scene.Focus();},Tab==i);}
   float actions=sidebar.Width-350;
   Button(g,sidebar,"Mobiliser +"+N(World.ClickValue),new RectangleF(actions,10,144,28),delegate{World.Gather();InvalidateHud();},true);
   Button(g,sidebar,"Sauvegarder",new RectangleF(actions+152,10,96,28),delegate{Save();InvalidateHud();},false);
   Button(g,sidebar,Shadows?"Ombres : oui":"Ombres : non",new RectangleF(actions+256,10,78,28),delegate{Shadows=!Shadows;InvalidateHud();},false);
   Stroke(g,Line,16,44,sidebar.Width-16,44);Stroke(g,Line,sidebar.Width-314,52,sidebar.Width-314,sidebar.Height-16);
   // Translate the context panel and its hit areas together.
   float contextOffset=sidebar.Width-330;int firstContextButton=sidebar.Buttons.Count;
   GraphicsState contextState=g.Save();g.TranslateTransform(contextOffset,0);
   Point oldPointer=sidebar.Pointer;sidebar.Pointer=new Point(oldPointer.X-(int)contextOffset,oldPointer.Y);
   DrawContext(g);sidebar.Pointer=oldPointer;g.Restore(contextState);
   for(int i=firstContextButton;i<sidebar.Buttons.Count;i++){RectangleF hit=sidebar.Buttons[i].Rect;hit.Offset(contextOffset,0);sidebar.Buttons[i].Rect=hit;}
   if(Tab==4)DrawRoadCommands(g);else if(Inspected!=null&&Selected<0)DrawSelectionCommands(g);
   else if(Tab==0)DrawConstructionGrid(g,World.LogisticsEnabled?new int[]{0,1,2,3,4,5,6,Rules.Warehouse}:new int[]{0,1,2,3,4,5,6});
   else if(Tab==2)DrawProductionCommands(g);
   else if(Tab==3)DrawRiverSidebar(g,0);
   else DrawResearchCommands(g);
  }

  void DrawContext(Graphics g) {
   if(Tab==1&&Inspected==null&&Selected<0){DrawEvolutionRequirements(g);return;}
   Building building=Inspected;
   int kind=Selected>=0?Selected:building!=null?building.Kind:0;
   int era=building!=null&&building.Era>=0?building.Era:World.Data.Age;
   DrawPortrait(g,kind,era,building==null?1:building.Level,new RectangleF(16,53,78,78));
   string name=building!=null||Selected>=0?Rules.Name(era,kind):"Votre communauté";
   Title(g,name,new RectangleF(106,53,192,39),15,Ink);
   FitText(g,building!=null&&building.UnderConstruction?"CHANTIER EN COURS":building!=null&&kind==Rules.MainBuilding?"CŒUR DE LA COMMUNAUTÉ":building!=null?"NIVEAU "+building.Level+" / 3":Selected>=0?"PROJET DE CONSTRUCTION":"CONSEIL DU VILLAGE",new RectangleF(106,96,194,16),9.5f,Gold,true);
   FitText(g,building!=null?(building.UnderConstruction?ConstructionLabel(building):Rules.Ages[era].Name):Selected>=0?N(World.Price(kind))+" p. · "+World.CostText(World.BuildCost(kind)):World.Data.Buildings.Count+" bâtiments · "+N(Math.Floor(World.Data.Population))+" habitants",new RectangleF(106,115,192,17),10.5f,Muted,false);
   if(building!=null||Selected>=0) {
    Wrap(g,building!=null&&World.LogisticsEnabled&&(World.ResourceIndex(kind)>=0||kind==2)?World.LogisticsStatus(building):kind==1?MarketRole:kind==4?KnowledgeRole:kind==3?NatureRole:building!=null&&(kind==0||kind==6)?World.MarketStatus(building)+" · "+World.KnowledgeStatus(building):BuildingRoles[kind],new RectangleF(16,140,282,Selected>=0?28:37),11,Ink);
    if(Selected>=0) {
     string error=HoverX>=0?World.CanBuild(kind,HoverX,HoverY):null;
     string placement=error??(kind>=7&&kind<=9&&HoverX>=0?"Rendement ici : "+N(World.SiteBonus(kind,HoverX,HoverY)*100)+" %":kind==10?"Berge de rivière navigable requise":kind==11?"Berge de rivière ou de lac requise":HoverX>=0?"Emplacement valide · clic pour construire":"Choisis une parcelle sur la carte");
     FitText(g,placement,new RectangleF(16,168,282,15),10,error==null?Green:Gold,false);
    }
    Button(g,sidebar,"Détails",new RectangleF(16,184,86,25),delegate{ShowBuildingDetails(kind,building);},false);
    if(Selected>=0){Button(g,sidebar,"Annuler",new RectangleF(110,184,87,25),delegate{Selected=-1;CloseBuildingDetails();overlayKey=null;InvalidateHud();},false);FitText(g,"Échap",new RectangleF(207,190,80,15),10,Muted,false);}
    else if(kind==10&&World.Data.Convoy!=null)Button(g,sidebar,"Voir le convoi",new RectangleF(110,184,184,25),FollowConvoy,false);
   } else {
    string hint=Tab==1?World.CanAdvance()??"Prêt pour la prochaine époque.":Tab==3?World.ConvoyPhase+" · "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s. Les échanges se font pendant l'escale.":"Choisis un bâtiment, puis son emplacement. Clique sur un bâtiment pour le gérer.";
    Wrap(g,hint,new RectangleF(16,141,282,47),11,Ink);
    if(Tab==3&&World.Data.Convoy!=null)Button(g,sidebar,"Voir le convoi",new RectangleF(16,184,282,25),FollowConvoy,false);
    else FitText(g,Tab==2?"Un bon emplacement améliore les récoltes.":"Chaque décision construit votre civilisation.",new RectangleF(16,192,282,16),10,Muted,false);
   }
  }

  void DrawConstructionGrid(Graphics g,int[] kinds) {
   RectangleF area=CommandArea;float cell=Math.Min(112,(area.Width-6*(kinds.Length-1))/kinds.Length);
   float size=Math.Min(88,cell),top=area.Y+4;
   for(int i=0;i<kinds.Length;i++) {
    int kind=kinds[i];float x=area.X+i*(cell+6);
    RectangleF icon=new RectangleF(x,top,size,size);
    bool unlocked=World.Data.Age>=Rules.Types[kind].Unlock;
    bool affordable=unlocked&&World.Data.Money>=World.Price(kind);int[] cost=World.BuildCost(kind);
    for(int r=0;r<4;r++)affordable&=World.Data.Resources[r]>=cost[r];
    bool hover=icon.Contains(sidebar.Pointer);
    DrawPortrait(g,kind,World.Data.Age,1,icon);
    if(!unlocked)Fill(g,Color.FromArgb(165,10,14,17),icon);
    using(Pen frame=new Pen(Selected==kind?Gold:hover?Ink:Line,Selected==kind||hover?2:1))g.DrawRectangle(frame,icon.X,icon.Y,icon.Width,icon.Height);
    if(!unlocked){using(Pen pen=new Pen(Ink,2)){g.DrawArc(pen,x+size/2-6,top+size/2-9,12,14,180,180);g.DrawRectangle(pen,x+size/2-8,top+size/2-2,16,13);}}
    string hint=BuildingHint(kind)+"\nCoût : "+N(World.Price(kind))+" pièces · "+World.CostText(cost)+(unlocked?(affordable?"":"\nRessources insuffisantes"):("\nDébloqué : "+Rules.Ages[Rules.Types[kind].Unlock].Name));
    sidebar.Buttons.Add(new HudButton(icon,unlocked?(Action)delegate{SelectConstruction(kind);}:null,hint){Label=Rules.Name(World.Data.Age,kind)});
    Wrap(g,Rules.Name(World.Data.Age,kind),new RectangleF(x,top+size+5,cell,32),11,unlocked?Ink:Muted);
    FitText(g,(affordable?"":"! ")+N(World.Price(kind))+" p.",new RectangleF(x,area.Bottom-23,cell-24,20),11,affordable?Gold:Color.FromArgb(224,151,121),true);
    Button(g,sidebar,"i",new RectangleF(x+cell-21,area.Bottom-24,21,23),delegate{ShowBuildingDetails(kind,null);},false);
   }
  }
  void DrawSelectionCommands(Graphics g) {
   RectangleF area=CommandArea;Building building=Inspected;
   if(building.UnderConstruction){DrawConstructionProgress(g,building,area);return;}
   if(World.LogisticsEnabled&&(building.Kind==Rules.MainBuilding||building.Kind==Rules.Warehouse)){DrawLogisticsCommands(g,building);return;}if(building.Kind==Rules.MainBuilding){DrawMainBuildingCommands(g);return;}
   bool maximum=building.Level==3&&World.BuildingEra(building)==World.Data.Age;
   string error=World.CanUpgrade(building);BuildingEffects effects=World.Describe(building);
   Title(g,"Gestion du bâtiment",new RectangleF(area.X,area.Y,area.Width,24),17,Gold);
   string stats="Emplois : "+effects.Jobs+"   ·   Énergie : "+N(effects.Demand);
   if(effects.Capacity>0){stats+="   ·   Capacité : "+effects.Capacity;if(World.LocalNature)stats+="   ·   Bien-être local : "+N(World.HomeHappiness(building,World.Calculate()))+" %";}
   FitText(g,stats,new RectangleF(area.X,area.Y+30,area.Width,18),12,Ink,false);
   FitText(g,maximum?"Niveau maximal pour cette époque.":"Coût : "+N(World.UpgradePrice(building))+" pièces · "+World.CostText(World.UpgradeCost(building)),new RectangleF(area.X,area.Y+58,area.Width,19),11,Gold,false);
   FitText(g,error??"Les conditions sont réunies pour cette amélioration.",new RectangleF(area.X,area.Y+83,area.Width,20),11,error==null?Green:Muted,false);
   float buttonWidth=Math.Min(264,area.Width-150);
   Button(g,sidebar,maximum?"Niveau maximal":World.BuildingEra(building)<World.Data.Age?"Moderniser le bâtiment":"Améliorer au niveau "+(building.Level+1),new RectangleF(area.X,area.Bottom-36,buttonWidth,32),error==null?(Action)delegate{Status=World.Upgrade(building)??"Bâtiment amélioré.";Save();InvalidateHud();}:null,true);
   if(building.Kind==10)Button(g,sidebar,"Commerce fluvial",new RectangleF(area.X+buttonWidth+8,area.Bottom-36,140,32),OpenRiverCommerce,false);
  }

  void DrawProductionCommands(Graphics g) {
   RectangleF area=CommandArea;float width=(area.Width-14)/3;
   for(int i=0;i<3;i++) {
    int kind=i+7,resource=i;float x=area.X+i*(width+7);
    DrawPortrait(g,kind,World.Data.Age,1,new RectangleF(x,area.Y,48,48));
    FitText(g,Rules.Types[kind].Name,new RectangleF(x+55,area.Y+3,width-55,20),12,Ink,true);
    FitText(g,N(World.Price(kind))+" pièces",new RectangleF(x+55,area.Y+25,width-55,17),11,Gold,false);
    Button(g,sidebar,"Construire",new RectangleF(x,area.Y+58,width-32,29),delegate{SelectConstruction(kind);},false);
    Button(g,sidebar,"i",new RectangleF(x+width-26,area.Y+58,26,29),delegate{ShowBuildingDetails(kind,null);},false);
    Button(g,sidebar,i==2?"Cueillir +4":"Récolter +3",new RectangleF(x,area.Y+95,width,28),delegate{World.Harvest(resource);InvalidateHud();},false);
   }
   FitText(g,"Atelier : 1 bois + 1 pierre → 1 outil. Les sites influencent les récoltes.",new RectangleF(area.X,area.Bottom-19,area.Width,18),10.5f,Muted,false);
  }

  void DrawResearchCommands(Graphics g) {
   RectangleF area=CommandArea;float width=(area.Width-14)/2;AgeInfo age=Rules.Ages[World.Data.Age];
   for(int i=0;i<2;i++) {
    int slot=i;float x=area.X+i*(width+14);bool done=World.Data.Research[World.Data.Age*2+i];
    FitText(g,(done?"✓ ":"")+(i==0?age.Discovery:age.Engineering),new RectangleF(x,area.Y,width,20),13,done?Green:Ink,true);
    FitText(g,N(World.ResearchMoney(i))+" pièces · "+N(World.ResearchScience(i))+" savoir",new RectangleF(x,area.Y+24,width,18),11,Muted,false);
    Button(g,sidebar,done?"Technologie acquise":"Développer",new RectangleF(x,area.Y+48,width,28),World.CanResearch(i)==null?(Action)delegate{Status=World.Research(slot)??"Découverte acquise.";Save();InvalidateHud();}:null,!done);
   }
   Stroke(g,Line,area.X,area.Y+87,area.Right,area.Y+87);
   FitText(g,World.Data.Age==7?"Dernière époque":Rules.Ages[World.Data.Age+1].Name,new RectangleF(area.X,area.Y+96,area.Width-170,23),15,Gold,true);
   if(World.Data.Age<Rules.Ages.Length-1){
    Requirement(g,"Population",World.Data.Population,age.Population,new RectangleF(area.X,area.Y+120,area.Width-170,16));
    Requirement(g,"Pièces",World.Data.Money,age.Money,new RectangleF(area.X,area.Y+136,area.Width-170,16));
    Requirement(g,"Outils",World.Data.Resources[3],10+World.Data.Age*5,new RectangleF(area.X,area.Y+152,area.Width-170,16));
   }
   Button(g,sidebar,"Changer d'époque",new RectangleF(area.Right-160,area.Y+101,160,38),World.CanAdvance()==null?(Action)delegate{Status=World.Advance()??"Nouvelle époque : modernise tes bâtiments à ton rythme.";Save();InvalidateHud();}:null,true);
  }

  void Requirement(Graphics g,string label,double current,double required,RectangleF rect) {
   bool met=current>=required;
   FitText(g,(met?"✓ ":"✗ ")+label+" : "+N(Math.Floor(current))+" / "+N(required),rect,11,met?Green:Gold,false);
  }

  void DrawEvolutionRequirements(Graphics g) {
   FitText(g,"PRÉREQUIS · ✓ atteint / ✗ manquant",new RectangleF(16,53,282,18),11,Ink,true);
   if(World.Data.Age==Rules.Ages.Length-1){Wrap(g,"Dernière époque atteinte. Aucun autre passage d'âge requis.",new RectangleF(16,80,282,60),12,Green);return;}
   Economy e=World.Calculate();int age=World.Data.Age;
   string[] labels={"Habitats niveau 2 ou 3","Habitats niveau 3","Bûcherons terminés","Carrières terminées","Fermes ou pêcheries terminées","Ateliers terminés","Nourriture assurée (%)","Bien-être (%)"};
   double[] current={World.UpgradedHomes,World.AdvancedHomes,World.CompletedCount(7),World.CompletedCount(8),World.CompletedCount(9)+World.CompletedCount(11),World.CompletedCount(2),e.FoodSupply*100,e.Happiness};
   double[] required={2+age/2,age/2,1,1,1,1,99,60};
   for(int i=0;i<labels.Length;i++)Requirement(g,labels[i],current[i],required[i],new RectangleF(16,74+i*16,282,16));
   FitText(g,"Pièces et outils consommés au passage.",new RectangleF(16,204,282,15),10,Muted,false);
  }

  void DrawFooter(Graphics g) {
   Fill(g,Back,footer.ClientRectangle);
   FitText(g,SaveStatus,new RectangleF(12,5,270,16),10,Muted,false);
   string hint=Status+(World.AwaitingFoundation?"  ·  Simulation en attente":Selected>=0?"  ·  Échap : annuler":"  ·  Clic droit : déplacer  ·  Molette : zoom  ·  M : carte");
   FitText(g,hint,new RectangleF(300,5,footer.Width-312,16),10,Muted,false);
  }
 }
}

