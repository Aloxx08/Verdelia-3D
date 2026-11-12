using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public sealed class HudButton {public RectangleF Rect;public Action Action;public string Hint,Label;public HudButton(RectangleF r,Action a,string hint=null){Rect=r;Action=a;Hint=hint;}}
 public sealed class HudPane:Control {
  public Action<Graphics> Draw;public readonly List<HudButton> Buttons=new List<HudButton>();public Point Pointer=new Point(-1,-1);
  public Action<int> Scroll;readonly ToolTip hints=new ToolTip(){InitialDelay=400,ReshowDelay=100,AutoPopDelay=20000,ShowAlways=true};string shownHint;
  public HudPane(){DoubleBuffered=true;SetStyle(ControlStyles.ResizeRedraw,true);TabStop=false;}
  protected override void OnPaint(PaintEventArgs e){e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.TextRenderingHint=TextRenderingHint.ClearTypeGridFit;Buttons.Clear();if(Draw!=null)Draw(e.Graphics);}
  protected override void OnMouseMove(MouseEventArgs e){Pointer=e.Location;bool active=false;string hint=null;foreach(HudButton b in Buttons)if(b.Rect.Contains(e.Location)){active=b.Action!=null;hint=b.Hint;}if(hint!=shownHint){shownHint=hint;hints.SetToolTip(this,hint);}Cursor=active?Cursors.Hand:Cursors.Default;Invalidate();}
  protected override void OnMouseLeave(EventArgs e){Pointer=new Point(-1,-1);shownHint=null;hints.SetToolTip(this,null);Invalidate();}
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);if(Scroll!=null)Focus();}
  protected override void OnMouseWheel(MouseEventArgs e){if(Scroll!=null)Scroll(e.Delta);else base.OnMouseWheel(e);}
  protected override void Dispose(bool disposing){if(disposing)hints.Dispose();base.Dispose(disposing);}
  protected override void OnMouseDown(MouseEventArgs e){if(e.Button!=MouseButtons.Left)return;for(int i=Buttons.Count-1;i>=0;i--)if(Buttons[i].Rect.Contains(e.Location)){Action action=Buttons[i].Action;if(action!=null)action();return;}}
 }
 public partial class PrototypeWindow {
  HudPane header,sidebar,footer,buildingCard,miniMap;Bitmap mapImage;readonly Dictionary<string,Font> fonts=new Dictionary<string,Font>();
  bool detailsOpen;int detailKind=-1,detailScroll,detailMaxScroll;Building detailBuilding;
  static readonly Color Back=Color.FromArgb(29,28,24),Panel=Color.FromArgb(43,40,33),Line=Color.FromArgb(88,77,56),Ink=Color.FromArgb(237,228,208),Muted=Color.FromArgb(176,168,148),Gold=Color.FromArgb(210,178,112),Green=Color.FromArgb(158,188,132);
  Font F(float size,bool bold){string key=size+"/"+bold;Font font;if(!fonts.TryGetValue(key,out font)){font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);fonts.Add(key,font);}return font;}
  void DrawText(Graphics g,string text,float x,float y,float size,Color color,bool bold){using(Brush b=new SolidBrush(color))g.DrawString(text,F(size,bold),b,x,y);}
  void Wrap(Graphics g,string text,RectangleF r,float size,Color color){using(Brush b=new SolidBrush(color))using(StringFormat format=new StringFormat(){FormatFlags=StringFormatFlags.LineLimit,Trimming=StringTrimming.EllipsisWord})g.DrawString(text,F(size,false),b,r,format);}
  static void Fill(Graphics g,Color color,RectangleF rect){using(Brush b=new SolidBrush(color))g.FillRectangle(b,rect);}
  static void Stroke(Graphics g,Color color,float x,float y,float xx,float yy){using(Pen p=new Pen(color))g.DrawLine(p,x,y,xx,yy);}
  static string N(double value){return value.ToString(value>=10000?"N0":value==Math.Floor(value)?"0":"0.0",System.Globalization.CultureInfo.GetCultureInfo("fr-FR"));}
  void CreateHud(){header=new HudPane(){Name="Resources"};sidebar=new HudPane(){Name="Commands"};footer=new HudPane(){Name="Status"};header.Draw=DrawHeader;sidebar.Draw=DrawSidebar;footer.Draw=DrawFooter;Controls.Add(header);Controls.Add(sidebar);Controls.Add(footer);header.BringToFront();sidebar.BringToFront();footer.BringToFront();buildingCard=new HudPane(){Name="BuildingDetails"};buildingCard.Visible=false;buildingCard.Draw=DrawBuildingCard;buildingCard.Scroll=delegate(int delta){detailScroll=Math.Max(0,Math.Min(detailMaxScroll,detailScroll-delta/120*45));buildingCard.Invalidate();};Controls.Add(buildingCard);miniMap=new HudPane(){Name="MiniMap"};miniMap.Draw=DrawMiniMap;Controls.Add(miniMap);CreateRiverHud();}
  void InvalidateHud(){if(header!=null){header.Invalidate();sidebar.Invalidate();footer.Invalidate();if(buildingCard!=null&&detailsOpen)buildingCard.Invalidate();if(miniMap!=null)miniMap.Invalidate();if(riverNotice!=null){riverNotice.Visible=World.Data.Convoy!=null;riverNotice.Invalidate();}}}
  void DisposeHud(){DisposePanelImages();DisposePortraits();if(mapImage!=null){mapImage.Dispose();mapImage=null;}foreach(Font font in fonts.Values)font.Dispose();fonts.Clear();}
  static readonly string[] BuildingRoles={
   "Loge la population et fournit la main-d'œuvre de la ville. Les nouveaux habitants arrivent si nourriture, énergie et bien-être le permettent.",
   "Rapporte des pièces et satisfait le besoin de marché des logements. Un seul marché dessert toute la ville et permet d'améliorer les habitats.",
   "Fabrique les outils nécessaires aux améliorations : 1 bois + 1 pierre donnent 1 outil. L'atelier rapporte aussi des pièces, mais pollue.",
   "Réduit la pollution et augmente le bien-être dans toute la ville. L'effet est global : aucun rayon de proximité n'est nécessaire.",
   "Produit du savoir pour les recherches et le passage d'époque. Un lieu de savoir permet aussi d'améliorer les logements au niveau 3.",
   "Fournit l'énergie utilisée par les logements et les activités. L'énergie est une puissance disponible, pas une ressource stockée. Elle reste produite en sous-emploi.",
   "Loge davantage d'habitants sur une seule parcelle. Il consomme plus d'énergie et demande des outils à la construction.",
   "Récolte du bois pour construire, améliorer et alimenter les ateliers. Rendement augmenté de 50 % près d'arbres naturels sur des parcelles libres.",
   "Extrait la pierre utilisée pour construire, améliorer et fabriquer des outils. Rendement augmenté de 75 % sur un gisement de rochers.",
   "Produit la nourriture consommée par les habitants. Chacun consomme 1,5 nourriture par minute. Rendement augmenté de 50 % près des rives sur les terrains fertiles.",
   "Accueille les convois marchands sur la rivière navigable. Pendant une escale, échange des pièces contre des ressources ou vends les surplus de la ville. Les cargaisons et demandes sont limitées.",
   "Les pêcheurs approvisionnent la ville en nourriture. Construis sur une berge de la rivière ou du lac. Les niveaux et la modernisation augmentent la production.",
   "Fonde la communauté. Son apparence évolue automatiquement avec les huit âges, sans coût. Dépôt de départ : 200 unités par ressource et deux porteurs.",
   "Dépôt : 200 unités par ressource, deux porteurs et portée de 12 parcelles. Les marchandises sont utilisables après livraison."
  };
  public void ShowBuildingDetails(int kind,Building building){if(World.AwaitingFoundation)return;if(kind<0||kind>=Rules.Types.Length)return;if(building==null){Selected=-1;Inspected=null;overlayKey=null;}detailKind=kind;detailBuilding=building;detailsOpen=true;detailScroll=0;buildingCard.Visible=true;buildingCard.BringToFront();InvalidateHud();}
  void CloseBuildingDetails(){detailsOpen=false;detailKind=-1;detailBuilding=null;detailScroll=0;if(buildingCard!=null)buildingCard.Visible=false;}
  string BuildingHint(int kind){BuildingType t=Rules.Types[kind];return Rules.Name(World.Data.Age,kind)+" — "+t.Name+"\n"+(kind==1?MarketRole:kind==4?KnowledgeRole:kind==3?NatureRole:BuildingRoles[kind])+"\nEmplois : "+t.Jobs+" · Énergie requise : "+t.Demand+"\nBouton i : chiffres, coûts et améliorations.";}
  void CardText(Graphics g,string text,ref float y,float size,Color color,bool bold){float width=buildingCard.Width-48;float height=(float)Math.Ceiling(g.MeasureString(text,F(size,bold),(int)width).Height)+3;using(Brush brush=new SolidBrush(color))g.DrawString(text,F(size,bold),brush,new RectangleF(20,y,width,height));y+=height;}
  void CardSection(Graphics g,string title,ref float y){y+=9;CardText(g,title,ref y,10,Gold,true);}
  static string Signed(double n){return (n>=0?"+":"")+N(n);}
  string UpgradeBenefit(Building b){
   int era=b.Era<0?World.Data.Age:b.Era;bool modernize=era<World.Data.Age;int nextLevel=modernize?b.Level:Math.Min(3,b.Level+1);int nextEra=modernize?World.Data.Age:era;
   Building next=new Building(b.Kind,b.X,b.Y){Era=nextEra,Level=nextLevel};double gain=Math.Round((World.BuildingBoost(next)/World.BuildingBoost(b)-1)*100,1);BuildingType t=Rules.Types[b.Kind];
   if(t.Capacity>0)return nextLevel>b.Level?"Capacité : "+(t.Capacity*b.Level)+" → "+(t.Capacity*nextLevel)+" habitants. Coûts d'énergie inchangés.":"Apparence de la nouvelle époque ; capacité inchangée. Effets de bien-être : +"+N(gain)+" % en valeur absolue.";
   if(b.Kind==3)return "Réduction de pollution et bonus de bien-être : +"+N(gain)+" %.";
   if(b.Kind==10)return modernize?"La modernisation actualise le port. Les marchands suivent la nouvelle époque dès leur prochain passage.":"Capacité des prochains convois : +5 unités disponibles et demandées par ressource.";
   if(b.Kind==5)return "Puissance fournie : +"+N(gain)+" %.";
   return "Production "+(b.Kind==1?"de pièces":b.Kind==4?"de savoir":b.Kind==2?"d'outils et de pièces":"de ressources")+" : +"+N(gain)+" %, à conditions identiques.";
  }
  void DrawBuildingCard(Graphics g){
   if(!detailsOpen||detailKind<0)return;
   DrawPanel(g,buildingCard.ClientRectangle);if(detailBuilding!=null&&detailBuilding.UnderConstruction){DrawConstructionCard(g,detailBuilding);return;}if(World.LogisticsEnabled&&(detailKind==Rules.MainBuilding||detailKind==Rules.Warehouse)){DrawLogisticsCard(g);return;}if(detailKind==Rules.MainBuilding){DrawMainBuildingCard(g);return;}
   bool placed=detailBuilding!=null;BuildingType type=Rules.Types[detailKind];bool site=Selected==detailKind&&HoverX>=0&&HoverX<Rules.MapSize&&HoverY>=0&&HoverY<Rules.MapSize&&!World.Water(HoverX,HoverY);
   Building b=detailBuilding??new Building(detailKind,site?HoverX:-1,site?HoverY:-1){Era=World.Data.Age};int era=b.Era<0?World.Data.Age:b.Era;BuildingEffects f=World.Describe(b);
   DrawBuildingIcon(g,detailKind,new RectangleF(17,17,30,30),true,true);DrawText(g,Rules.Name(era,detailKind),56,15,17,Ink,true);DrawText(g,type.Name+" · Niveau "+b.Level+" · "+(placed?"En service":"Avant construction"),56,43,11,Gold,false);
   float bodyBottom=buildingCard.Height-112;RectangleF viewport=new RectangleF(12,73,buildingCard.Width-24,bodyBottom-73);GraphicsState saved=g.Save();g.SetClip(viewport);g.TranslateTransform(0,-detailScroll);float y=76;
   CardText(g,detailKind==1?MarketRole:detailKind==4?KnowledgeRole:detailKind==3?NatureRole:BuildingRoles[detailKind],ref y,12,Ink,false);if(placed&&(detailKind==0||detailKind==6)){if(World.LocalNature){CardSection(g,"BIEN-ÊTRE LOCAL",ref y);double happiness=World.HomeHappiness(b,World.Calculate());CardText(g,N(happiness)+" % / 60 % requis · Nature : +"+N(World.NatureBonus(b)),ref y,12,happiness>=60?Green:Gold,true);}CardSection(g,"SERVICE DE MARCHÉ",ref y);CardText(g,World.MarketStatus(b),ref y,12,World.HasMarket(b)?Green:Gold,true);CardSection(g,"SERVICE DE SAVOIR",ref y);CardText(g,World.KnowledgeStatus(b),ref y,12,World.HasKnowledgeService(b)?Green:Gold,true);}if(placed&&World.LogisticsEnabled&&(World.ResourceIndex(b.Kind)>=0||b.Kind==2)){CardSection(g,"LOGISTIQUE",ref y);CardText(g,LogisticsDetails(b),ref y,11,Ink,false);}
   CardSection(g,placed?"EFFETS ACTUELS DE CE BÂTIMENT":"EFFETS ESTIMÉS AVEC LA VILLE ACTUELLE",ref y);
   if(f.Capacity>0)CardText(g,"Capacité : "+f.Capacity+" habitants",ref y,12,Green,true);
   if(World.ResourceIndex(detailKind)>=0||detailKind==2){int r=detailKind==2?3:World.ResourceIndex(detailKind);CardText(g,"Produit : "+N(f.Output[r])+" "+Rules.ResourceNames[r].ToLowerInvariant()+" / min",ref y,12,Green,true);CardText(g,"À plein rendement : "+N(f.Potential)+" / min",ref y,11,Muted,false);}
   if(detailKind==2)CardText(g,"Consomme : "+N(-f.Output[0])+" bois et "+N(-f.Output[1])+" pierre / min",ref y,12,Gold,false);
   if(type.Revenue>0)CardText(g,"Revenus bruts : "+N(f.Revenue)+" pièces / min",ref y,12,Green,true);
   if(type.Science>0)CardText(g,"Savoir : "+N(f.Science)+" points / min",ref y,12,Green,true);
   if(f.Power>0)CardText(g,"Énergie fournie : "+N(f.Power),ref y,12,Green,true);
   CardText(g,"Emplois : "+f.Jobs+" · Besoin en énergie : "+f.Demand,ref y,11,Ink,false);
   if(f.Pollution!=0)CardText(g,"Pollution : "+Signed(f.Pollution)+" points",ref y,11,f.Pollution<0?Green:Gold,false);
   if(f.Comfort!=0)CardText(g,(detailKind==3&&World.LocalNature?"Bonus local maximal : ":"Bien-être : ")+Signed(f.Comfort)+" points (avant plafonnement)",ref y,11,f.Comfort>0?Green:Gold,false);
   if(type.Jobs>0)CardText(g,"Main-d'œuvre pourvue dans la ville : "+N(f.Staffing*100)+" %",ref y,11,Muted,false);
   if(f.Demand>0)CardText(g,"Couverture énergétique de la ville : "+N(f.Energy*100)+" %",ref y,11,Muted,false);
   if(World.ResourceIndex(detailKind)>=0)CardText(g,b.X>=0?"Bonus de cet emplacement : "+Signed((World.SiteBonus(detailKind,b.X,b.Y)-1)*100)+" %":"Rendement ci-dessus sans bonus d'emplacement.",ref y,11,Muted,false);
   if(detailKind==2&&(World.LogisticsEnabled?b.LocalStock[0]<=0||b.LocalStock[1]<=0:World.Data.Resources[0]<=0||World.Data.Resources[1]<=0))CardText(g,"Fabrication arrêtée : il manque du bois ou de la pierre.",ref y,11,Gold,true);
   if(!placed)CardText(g,"Les rendements seront recalculés après construction selon les emplois et l'énergie disponibles.",ref y,11,Muted,false);
   if(detailKind==10){CardSection(g,"ESCALES ET COMMERCE",ref y);CardText(g,World.ConvoyPhase+" · "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s. Offres : onglet Fleuve. Escale : 55 s ; attente après départ : 90 s. Le meilleur port construit accueille les convois suivants.",ref y,11,Ink,false);}
   if(!placed&&(detailKind==10||detailKind==11))CardText(g,detailKind==10?"Emplacement obligatoire : terre adjacente à la rivière navigable.":"Emplacement obligatoire : terre adjacente à la rivière ou au lac.",ref y,11,Gold,true);
   CardSection(g,placed?"AMÉLIORATION MANUELLE":"COÛT DE CONSTRUCTION",ref y);
   bool maximum=placed&&b.Level==3&&era==World.Data.Age;string error=placed?World.CanUpgrade(b):null;
   if(maximum)CardText(g,"Niveau maximal pour cette époque.",ref y,12,Ink,false);
   else{CardText(g,N(placed?World.UpgradePrice(b):World.Price(detailKind))+" pièces · "+World.CostText(placed?World.UpgradeCost(b):World.BuildCost(detailKind)),ref y,12,Gold,true);if(!placed)CardSection(g,"PROCHAINE AMÉLIORATION",ref y);CardText(g,UpgradeBenefit(b),ref y,11,Ink,false);}
   if(placed&&error!=null&&!maximum)CardText(g,error,ref y,11,Gold,false);
   if(!placed&&World.Data.Age<type.Unlock)CardText(g,"Débloqué à l'époque : "+Rules.Ages[type.Unlock].Name,ref y,11,Gold,true);
   if(detailKind==0||detailKind==6){CardSection(g,"BESOINS POUR AMÉLIORER LE LOGEMENT",ref y);CardText(g,(World.LocalMarkets?"Marché terminé à 10 parcelles maximum. Savoir terminé à 12 parcelles pour accéder au niveau 3 ou moderniser ce niveau. ":"")+"Niveau 2 : marché construit, nourriture assurée et bien-être d'au moins 60 %.\nNiveau 3 : mêmes besoins + lieu de savoir.\nChaque habitant consomme 1,5 nourriture / min.",ref y,11,Ink,false);}
   CardSection(g,"À SAVOIR",ref y);CardText(g,(World.LocalNature?"Marché, savoir et nature desservent les logements à proximité. Le seuil de 60 % utilise le bien-être local. Le bonus de nature de la ville est pondéré par la capacité des logements terminés. ":"Les services sont communs à la ville. ")+"Les stocks disponibles des dépôts et les emplois restent globaux. Les revenus sont bruts ; l'entretien est déduit du trésor.",ref y,11,Muted,false);
   detailMaxScroll=Math.Max(0,(int)Math.Ceiling(y-bodyBottom+5));g.Restore(saved);detailScroll=Math.Min(detailScroll,detailMaxScroll);
   if(detailMaxScroll>0){float rail=viewport.Height;Fill(g,Line,new RectangleF(buildingCard.Width-10,viewport.Top,3,rail));float thumb=Math.Max(28,rail*rail/(rail+detailMaxScroll));Fill(g,Gold,new RectangleF(buildingCard.Width-10,viewport.Top+(rail-thumb)*detailScroll/detailMaxScroll,3,thumb));}
   Stroke(g,Line,16,bodyBottom+6,buildingCard.Width-16,bodyBottom+6);DrawText(g,detailMaxScroll>0?"Molette dans la fiche pour tout lire":"Effets calculés pour le niveau et l'époque indiqués",20,bodyBottom+10,10,Muted,false);
   Action action=placed?(error==null?(Action)delegate{Status=World.Upgrade(b)??"Bâtiment amélioré.";Save();InvalidateHud();}:null):World.Data.Age>=type.Unlock?(Action)delegate{SelectConstruction(detailKind);}:null;
   Button(g,buildingCard,placed?(maximum?"Niveau maximal":era<World.Data.Age?"Moderniser ce bâtiment":"Améliorer ce bâtiment"):"Choisir un emplacement",new RectangleF(18,buildingCard.Height-76,placed&&detailKind==10?(buildingCard.Width-44)/2:buildingCard.Width-36,29),action,true);if(placed&&detailKind==10)Button(g,buildingCard,"Commerce",new RectangleF(buildingCard.Width/2+4,buildingCard.Height-76,(buildingCard.Width-44)/2,29),OpenRiverCommerce,false);
   Button(g,buildingCard,"Fermer les détails",new RectangleF(18,buildingCard.Height-38,buildingCard.Width-36,27),delegate{CloseBuildingDetails();Scene.Focus();},false);
  }
  // Vector pictograms: one recognizable silhouette per construction category.
  static void DrawBuildingIcon(Graphics g,int kind,RectangleF rect,bool unlocked,bool affordable){
   GraphicsState state=g.Save();
   try{
    g.TranslateTransform(rect.X,rect.Y);g.ScaleTransform(rect.Width/32,rect.Height/32);
    Color accent=unlocked?(affordable?Gold:Color.FromArgb(166,153,122)):Color.FromArgb(105,119,119);
    using(Pen p=new Pen(accent,1.7f))using(Brush b=new SolidBrush(accent))using(Brush leaf=new SolidBrush(unlocked?Green:accent)){
     p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
     switch(kind){
      case 13: g.DrawRectangle(p,3,12,26,17);g.DrawLines(p,new PointF[]{new PointF(2,12),new PointF(16,3),new PointF(30,12)});g.DrawRectangle(p,7,19,7,9);g.DrawRectangle(p,18,19,7,9);break;
      case 12:
       g.DrawPolygon(p,new PointF[]{new PointF(3,13),new PointF(16,4),new PointF(29,13)});g.DrawLine(p,3,28,29,28);for(int i=0;i<3;i++)g.DrawRectangle(p,6+i*8,14,4,12);g.DrawLine(p,16,4,16,0);g.DrawLine(p,16,0,24,2);break;
      case 10:
       g.DrawEllipse(p,13,2,6,6);g.DrawLine(p,16,8,16,28);g.DrawLine(p,9,12,23,12);g.DrawArc(p,4,9,24,20,0,180);g.DrawLines(p,new PointF[]{new PointF(3,19),new PointF(4,25),new PointF(9,22)});g.DrawLines(p,new PointF[]{new PointF(23,22),new PointF(28,25),new PointF(29,19)});break;
      case 11:
       g.DrawEllipse(p,7,10,21,12);g.DrawPolygon(p,new PointF[]{new PointF(7,16),new PointF(2,10),new PointF(2,22)});g.FillEllipse(b,22,13,2,2);g.DrawLine(p,16,1,16,7);g.DrawArc(p,12,3,8,8,0,180);break;
      case 7:
       g.DrawLine(p,4,28,25,7);g.FillPolygon(b,new PointF[]{new PointF(13,7),new PointF(21,2),new PointF(29,11),new PointF(22,17)});g.DrawLine(p,6,23,11,28);break;
      case 8:
       g.DrawPolygon(p,new PointF[]{new PointF(2,26),new PointF(5,15),new PointF(13,10),new PointF(20,17),new PointF(21,27)});g.DrawPolygon(p,new PointF[]{new PointF(17,12),new PointF(23,5),new PointF(29,11),new PointF(30,24),new PointF(22,27)});g.DrawLine(p,6,17,12,20);break;
      case 9:
       g.DrawLine(p,16,30,16,3);for(int i=0;i<4;i++){int y=6+i*5;g.DrawLine(p,16,y+5,10,y);g.DrawLine(p,16,y+5,22,y);}g.DrawLine(p,5,29,27,29);break;
      case 0:
       g.DrawLines(p,new PointF[]{new PointF(2,14),new PointF(16,3),new PointF(30,14)});g.DrawRectangle(p,6,13,20,15);g.DrawRectangle(p,14,20,5,8);g.FillRectangle(b,9,17,3,4);g.FillRectangle(b,21,17,3,4);break;
      case 1:
       g.DrawRectangle(p,5,15,22,13);g.DrawPolygon(p,new PointF[]{new PointF(3,14),new PointF(7,5),new PointF(25,5),new PointF(29,14)});
       for(int x=6;x<28;x+=6){g.DrawLine(p,x,14,x,18);g.DrawArc(p,x-3,15,6,5,0,180);}g.DrawLine(p,5,23,27,23);g.DrawLine(p,19,19,19,28);break;
      case 2:
       g.FillPolygon(b,new PointF[]{new PointF(3,19),new PointF(29,19),new PointF(25,24),new PointF(20,24),new PointF(20,28),new PointF(10,28),new PointF(10,24),new PointF(6,23)});
       g.DrawLine(p,14,17,23,6);g.FillPolygon(b,new PointF[]{new PointF(12,6),new PointF(16,2),new PointF(26,10),new PointF(22,14)});break;
      case 3:
       g.FillEllipse(leaf,8,2,16,15);g.FillEllipse(leaf,3,10,17,13);g.FillEllipse(leaf,15,10,14,13);g.DrawLine(p,16,17,16,29);g.DrawLine(p,16,24,11,20);g.DrawLine(p,10,29,23,29);break;
      case 4:
       g.DrawPolygon(p,new PointF[]{new PointF(16,8),new PointF(10,5),new PointF(3,5),new PointF(3,25),new PointF(10,25),new PointF(16,28),new PointF(22,25),new PointF(29,25),new PointF(29,5),new PointF(22,5)});
       g.DrawLine(p,16,8,16,28);for(int y=11;y<=20;y+=5){g.DrawLine(p,7,y,12,y+1);g.DrawLine(p,20,y+1,25,y);}break;
      case 5:
       g.DrawBezier(p,16,2,19,11,30,14,25,23);g.DrawBezier(p,25,23,20,33,4,28,7,19);g.DrawBezier(p,7,19,8,14,13,10,16,2);g.FillPolygon(b,new PointF[]{new PointF(16,15),new PointF(12,24),new PointF(16,28),new PointF(21,24)});break;
      case 6:
       g.DrawRectangle(p,4,15,10,14);g.DrawLines(p,new PointF[]{new PointF(2,15),new PointF(9,8),new PointF(16,15)});g.DrawRectangle(p,17,8,11,21);g.DrawLines(p,new PointF[]{new PointF(15,8),new PointF(22,2),new PointF(30,8)});
       for(int y=12;y<25;y+=6){g.FillRectangle(b,20,y,2,3);g.FillRectangle(b,24,y,2,3);}g.DrawRectangle(p,8,23,3,6);break;
     }
    }
   }finally{g.Restore(state);}
  }

 }
}



