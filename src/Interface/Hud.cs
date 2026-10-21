using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public sealed class HudButton {public RectangleF Rect;public Action Action;public string Hint;public HudButton(RectangleF r,Action a,string hint=null){Rect=r;Action=a;Hint=hint;}}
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
  static readonly Color Back=Color.FromArgb(17,25,29),Panel=Color.FromArgb(24,33,37),Line=Color.FromArgb(52,64,66),Ink=Color.FromArgb(225,229,219),Muted=Color.FromArgb(149,165,161),Gold=Color.FromArgb(203,177,120),Green=Color.FromArgb(142,186,153);
  Font F(float size,bool bold){string key=size+"/"+bold;Font font;if(!fonts.TryGetValue(key,out font)){font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);fonts.Add(key,font);}return font;}
  void DrawText(Graphics g,string text,float x,float y,float size,Color color,bool bold){using(Brush b=new SolidBrush(color))g.DrawString(text,F(size,bold),b,x,y);}
  void Wrap(Graphics g,string text,RectangleF r,float size,Color color){using(Brush b=new SolidBrush(color))g.DrawString(text,F(size,false),b,r);}
  static void Fill(Graphics g,Color color,RectangleF rect){using(Brush b=new SolidBrush(color))g.FillRectangle(b,rect);}
  static void Stroke(Graphics g,Color color,float x,float y,float xx,float yy){using(Pen p=new Pen(color))g.DrawLine(p,x,y,xx,yy);}
  static string N(double value){return value.ToString(value>=10000?"N0":value==Math.Floor(value)?"0":"0.0",System.Globalization.CultureInfo.GetCultureInfo("fr-FR"));}
  void Button(Graphics g,HudPane pane,string text,RectangleF rect,Action action,bool primary){bool hover=rect.Contains(pane.Pointer)&&action!=null;Fill(g,hover?Color.FromArgb(62,65,53):primary?Color.FromArgb(49,48,38):Panel,rect);using(Pen p=new Pen(action==null?Line:primary?Gold:Color.FromArgb(81,96,94)))g.DrawRectangle(p,rect.X+.5f,rect.Y+.5f,rect.Width-1,rect.Height-1);using(Brush b=new SolidBrush(action==null?Muted:primary?Gold:Ink))using(StringFormat sf=new StringFormat()){sf.Alignment=StringAlignment.Center;sf.LineAlignment=StringAlignment.Center;g.DrawString(text,F(12,true),b,rect,sf);}pane.Buttons.Add(new HudButton(rect,action));}
  void CreateHud(){header=new HudPane();sidebar=new HudPane();footer=new HudPane();header.Draw=DrawHeader;sidebar.Draw=DrawSidebar;footer.Draw=DrawFooter;Controls.Add(header);Controls.Add(sidebar);Controls.Add(footer);header.BringToFront();sidebar.BringToFront();footer.BringToFront();buildingCard=new HudPane();buildingCard.Visible=false;buildingCard.Draw=DrawBuildingCard;buildingCard.Scroll=delegate(int delta){detailScroll=Math.Max(0,Math.Min(detailMaxScroll,detailScroll-delta/120*45));buildingCard.Invalidate();};Controls.Add(buildingCard);miniMap=new HudPane();miniMap.Draw=DrawMiniMap;Controls.Add(miniMap);CreateRiverHud();}
  void LayoutHud(){if(header==null)return;header.Bounds=new Rectangle(0,0,ClientSize.Width,146);footer.Bounds=new Rectangle(0,ClientSize.Height-32,ClientSize.Width,32);sidebar.Bounds=new Rectangle(ClientSize.Width-326,146,326,Math.Max(1,ClientSize.Height-178));Scene.Bounds=new Rectangle(0,146,Math.Max(1,ClientSize.Width-326),Math.Max(1,ClientSize.Height-178));if(buildingCard!=null)buildingCard.Bounds=new Rectangle(Math.Max(12,Scene.Right-398),Scene.Top+12,386,Math.Min(660,Math.Max(1,Scene.Height-24)));if(miniMap!=null)miniMap.Bounds=new Rectangle(14,Scene.Bottom-206,174,192);LayoutRiverHud();}
  void InvalidateHud(){if(header!=null){header.Invalidate();sidebar.Invalidate();footer.Invalidate();if(buildingCard!=null&&detailsOpen)buildingCard.Invalidate();if(miniMap!=null)miniMap.Invalidate();if(riverNotice!=null){riverNotice.Visible=World.Data.Convoy!=null;riverNotice.Invalidate();}}}
  void DisposeHud(){if(mapImage!=null){mapImage.Dispose();mapImage=null;}foreach(Font font in fonts.Values)font.Dispose();fonts.Clear();}
  void DrawHeader(Graphics g){Fill(g,Back,header.ClientRectangle);DrawText(g,"V E R D É L I A",22,15,19,Ink,true);DrawText(g,"3D  /  PROTOTYPE AUTONOME",23,44,10,Gold,true);DrawText(g,Rules.Ages[World.Data.Age].Name,22,67,17,Gold,false);DrawText(g,Rules.Ages[World.Data.Age].Society+" · "+World.Data.Buildings.Count+" constructions",23,91,10,Muted,false);Economy e=World.Calculate();float cell=(header.Width-244)/6f;
   string[] titles={"TRÉSOR","POPULATION","SAVOIR","ÉNERGIE","POLLUTION","BIEN-ÊTRE"},values={N(World.Data.Money),N(Math.Floor(World.Data.Population))+" / "+e.Capacity,N(World.Data.Knowledge),N(e.Power)+" / "+e.PowerDemand,N(e.Pollution),N(e.Happiness)+" %"},details={(e.Net>=0?"+":"")+N(e.Net)+" pièces/s","+"+N(e.Growth*60)+" habitants/min","+"+N(e.Science)+" points/s",N(e.Coverage*100)+" % couverts",e.Pollution<20?"Milieu préservé":"Les jardins réduisent l'impact",N(e.Employment*100)+" % emplois pourvus"};
   for(int i=0;i<6;i++){float x=244+i*cell;Stroke(g,Line,x,20,x,91);DrawText(g,titles[i],x+15,22,10,Muted,true);DrawText(g,values[i],x+14,43,cell<155?18:22,i==0?Gold:i>=3?Green:Ink,false);Wrap(g,details[i],new RectangleF(x+15,77,cell-20,24),10,Muted);}Stroke(g,Line,0,109,header.Width,109);DrawStocks(g);
  }
  void DrawMiniMap(Graphics g){
   Fill(g,Back,miniMap.ClientRectangle);DrawText(g,"VALLÉE · "+Rules.MapSize+" × "+Rules.MapSize,10,7,10,Gold,true);
   RectangleF map=new RectangleF(9,27,156,156);
   if(mapImage==null){mapImage=new Bitmap(128,128);for(int x=0;x<128;x++)for(int y=0;y<128;y++){float wx=(x+.5f)*Rules.MapSize/128f,wy=(y+.5f)*Rules.MapSize/128f,h=Landscape.Height(wx,wy);Color color;if(h<Landscape.WaterLevel)color=Color.FromArgb(61,117,135);else if(h>6)color=Color.FromArgb(151,145,124);else if(Landscape.WaterDistance(wx,wy)<1.2f)color=Color.FromArgb(164,150,113);else color=Color.FromArgb((int)(78+h*7),(int)(111+h*4),(int)(65+h*6));float shade=.88f+(Landscape.Height(wx-.3f,wy-.3f)-Landscape.Height(wx+.3f,wy+.3f))*.3f;mapImage.SetPixel(x,y,Color.FromArgb(Math.Max(0,Math.Min(255,(int)(color.R*shade))),Math.Max(0,Math.Min(255,(int)(color.G*shade))),Math.Max(0,Math.Min(255,(int)(color.B*shade)))));}}
   g.DrawImage(mapImage,map);float scale=map.Width/Rules.MapSize;
   foreach(Building b in World.Data.Buildings)Fill(g,Ink,new RectangleF(map.X+(b.X+.2f)*scale,map.Y+(b.Y+.2f)*scale,Math.Max(2,scale*.6f),Math.Max(2,scale*.6f)));
   if(World.Data.Convoy!=null&&World.ConvoyY>=0&&World.ConvoyY<Rules.MapSize)Fill(g,Gold,new RectangleF(map.X+World.ConvoyX*scale-2,map.Y+World.ConvoyY*scale-2,4,4));
   using(Pen pen=new Pen(Gold,1.5f)){float x=map.X+Camera.X*scale,y=map.Y+Camera.Y*scale;g.DrawEllipse(pen,x-4,y-4,8,8);g.DrawLine(pen,x-7,y,x+7,y);g.DrawLine(pen,x,y-7,x,y+7);}
   miniMap.Buttons.Add(new HudButton(map,delegate{Point pointer=miniMap.Pointer;Camera.X=Math.Max(0,Math.Min(Rules.MapSize-1,(pointer.X-map.X)/scale));Camera.Y=Math.Max(0,Math.Min(Rules.MapSize-1,(pointer.Y-map.Y)/scale));if(Camera.Distance>55)Camera.Distance=35;InvalidateHud();},"Cliquer pour déplacer la caméra. M : vue d'ensemble. Début : village."));
  }
  void DrawStocks(Graphics g){Economy e=World.Calculate();for(int i=0;i<4;i++){float x=23+i*195;double rate=e.Production[i]*60;DrawText(g,Rules.ResourceNames[i].ToUpperInvariant(),x,113,9,Muted,true);DrawText(g,N(World.Data.Resources[i]),x,126,12,Ink,true);DrawText(g,(rate>=0?"+":"")+N(rate)+"/min",x+99,128,10,rate>=0?Green:Gold,false);}DrawText(g,"Nourriture : "+N(e.FoodSupply*100)+" % des besoins",Math.Max(820,header.Width-280),120,11,e.FoodSupply>=.99?Green:Gold,false);}
  void SelectConstruction(int kind){Selected=kind;Inspected=null;Status="Choisis une parcelle pour : "+Rules.Name(World.Data.Age,kind)+".";overlayKey=null;ShowBuildingDetails(kind,null);InvalidateHud();}
  void DrawSidebar(Graphics g){
   Fill(g,Panel,sidebar.ClientRectangle);Stroke(g,Line,0,0,0,sidebar.Height);DrawText(g,"Aménagement",22,20,24,Ink,false);DrawText(g,"PRODUIRE · SATISFAIRE · AMÉLIORER",23,53,10,Gold,true);
   string[] tabs={"Bâtiments","Évolution","Produire","Fleuve"};for(int i=0;i<4;i++){int tab=i;Button(g,sidebar,tabs[i],new RectangleF(20+i*72,79,68,30),delegate{Tab=tab;Selected=-1;Inspected=null;CloseBuildingDetails();overlayKey=null;InvalidateHud();},Tab==i);}
   float footerY=sidebar.Height-145;
   if(Inspected!=null&&Selected<0){
    Building b=Inspected;int era=b.Era<0?World.Data.Age:b.Era;DrawText(g,Rules.Name(era,b.Kind),22,124,18,Ink,true);DrawText(g,"Niveau "+b.Level+" / 3 · "+Rules.Ages[era].Name,23,151,11,Gold,false);
    Wrap(g,Rules.Types[b.Kind].Description,new RectangleF(23,177,280,47),12,Muted);
    string benefit=b.Kind==0||b.Kind==6?"Capacité : "+Rules.Types[b.Kind].Capacity*b.Level+" habitants":b.Kind==10?World.ConvoyPhase:World.ResourceIndex(b.Kind)>=0?"Rendement du site : "+N(World.SiteBonus(b.Kind,b.X,b.Y)*100)+" %":"Production : "+N((1+(b.Level-1)*.5)*100)+" %";
    DrawText(g,benefit,23,230,12,Green,true);
    string error=World.CanUpgrade(b);bool max=b.Level==3&&era==World.Data.Age;
    Wrap(g,max?"Ce bâtiment a atteint son niveau maximal.":"Coût : "+N(World.UpgradePrice(b))+" pièces\n"+World.CostText(World.UpgradeCost(b)),new RectangleF(23,256,280,47),11,Gold);
    Button(g,sidebar,max?"Niveau maximal":era<World.Data.Age?"Moderniser à l'époque actuelle":"Améliorer au niveau "+(b.Level+1),new RectangleF(23,310,280,32),error==null?(Action)delegate{Status=World.Upgrade(b)??"Bâtiment amélioré.";Save();InvalidateHud();}:null,true);
    Wrap(g,error??"Prêt : l'amélioration est manuelle.",new RectangleF(23,350,280,25),11,Muted);
    Button(g,sidebar,"Détails et fonctionnement",new RectangleF(23,footerY-36,280,28),delegate{ShowBuildingDetails(b.Kind,b);},false);
   }else if(Tab==0){
    float rowHeight=Math.Min(64,(footerY-133)/7f);
    for(int i=0;i<7;i++){int kind=i;float y=123+i*rowHeight;RectangleF row=new RectangleF(17,y,292,rowHeight-2);bool unlocked=World.Data.Age>=Rules.Types[i].Unlock;bool can=unlocked&&World.Data.Money>=World.Price(i);int[] cost=World.BuildCost(i);for(int r=0;r<4;r++)can&=World.Data.Resources[r]>=cost[r];
     if(Selected==i||row.Contains(sidebar.Pointer))Fill(g,Selected==i?Color.FromArgb(47,48,39):Color.FromArgb(32,43,46),row);
     DrawBuildingIcon(g,i,new RectangleF(25,y+(rowHeight-34)/2,30,30),unlocked,can);DrawText(g,Rules.Name(World.Data.Age,i),66,y+1,12,unlocked?Ink:Muted,true);DrawText(g,N(World.Price(i))+" p. · "+World.CostText(cost),66,y+18,8.5f,can?Gold:Muted,false);
     sidebar.Buttons.Add(new HudButton(new RectangleF(row.X,row.Y,251,row.Height),unlocked?(Action)delegate{SelectConstruction(kind);}:null,BuildingHint(kind)));Button(g,sidebar,"i",new RectangleF(275,y+3,27,27),delegate{Selected=-1;Inspected=null;ShowBuildingDetails(kind,null);},false);
    }
   }else if(Tab==2){
    float stride=Math.Min(92,(footerY-200)/3);for(int i=0;i<3;i++){int kind=i+7;float y=123+i*stride;DrawBuildingIcon(g,kind,new RectangleF(25,y,30,30),true,true);DrawText(g,Rules.Types[kind].Name,66,y,14,Ink,true);sidebar.Buttons.Add(new HudButton(new RectangleF(23,y,246,39),null,BuildingHint(kind)));Button(g,sidebar,"i",new RectangleF(275,y,27,27),delegate{Selected=-1;Inspected=null;ShowBuildingDetails(kind,null);},false);DrawText(g,N(World.Price(kind))+" pièces · "+World.CostText(World.BuildCost(kind)),66,y+22,10,Gold,false);Button(g,sidebar,"Construire",new RectangleF(23,y+43,132,27),delegate{SelectConstruction(kind);},false);int resource=i;Button(g,sidebar,i==2?"Cueillir +4":"Récolter +3",new RectangleF(166,y+43,137,27),delegate{World.Harvest(resource);InvalidateHud();},false);}
    Wrap(g,"Atelier : 1 bois + 1 pierre → 1 outil.\nSites : bois près des arbres, carrière sur les rochers, ferme sur les berges fertiles.",new RectangleF(23,123+3*stride+5,280,57),11,Muted);
   }else if(Tab==3){DrawRiverSidebar(g,footerY);}else{
    float stride=Math.Min(114,(footerY-283)/2);float y=123;AgeInfo age=Rules.Ages[World.Data.Age];
    for(int i=0;i<2;i++){int slot=i;bool done=World.Data.Research[World.Data.Age*2+i];DrawText(g,(done?"✓ ":"")+(i==0?age.Discovery:age.Engineering),22,y,14,done?Green:Ink,true);DrawText(g,N(World.ResearchMoney(i))+" pièces · "+N(World.ResearchScience(i))+" savoir",23,y+20,11,Muted,false);Button(g,sidebar,done?"Technologie acquise":"Développer",new RectangleF(23,y+36,280,24),World.CanResearch(i)==null?(Action)delegate{Status=World.Research(slot)??"Découverte acquise.";Save();InvalidateHud();}:null,!done);y+=stride;}
    DrawText(g,World.Data.Age==7?"Dernière époque":Rules.Ages[World.Data.Age+1].Name,22,y+2,17,Gold,true);
    Wrap(g,"Objectifs : 2 recherches · "+age.Population+" habitants · "+N(age.Money)+" pièces\n"+(2+World.Data.Age/2)+" habitats II · "+(World.Data.Age/2)+" III · 4 filières · "+(10+World.Data.Age*5)+" outils",new RectangleF(23,y+29,280,46),11,Muted);
    Wrap(g,World.CanAdvance()??"Tous les besoins sont satisfaits.",new RectangleF(23,y+80,280,37),11,Green);
    Button(g,sidebar,"Changer d'époque",new RectangleF(23,y+122,280,28),World.CanAdvance()==null?(Action)delegate{Status=World.Advance()??"Nouvelle époque : modernise tes bâtiments à ton rythme.";Save();InvalidateHud();}:null,true);
   }
   Stroke(g,Line,22,footerY-8,304,footerY-8);
   string hint=Selected>=0?"CONSTRUCTION · "+Rules.Name(World.Data.Age,Selected)+"\n"+World.CostText(World.BuildCost(Selected))+" · Échap : annuler":Inspected!=null?Status:"Survole un nom ou clique sur i pour les détails.\n"+Status;
   Wrap(g,hint,new RectangleF(23,footerY,280,48),11,Muted);
   if(Selected>=7&&Selected<=9){string bonus=HoverX>=0?"Rendement ici : "+N(World.SiteBonus(Selected,HoverX,HoverY)*100)+" %":"Choisis un site de production.";DrawText(g,bonus,23,footerY+34,10,Green,true);}
   if(Selected==10||Selected==11)DrawText(g,Selected==10?"Berge de rivière navigable requise":"Berge de rivière ou de lac requise",23,footerY+34,10,Green,true);
   Button(g,sidebar,"Mobiliser  +"+N(World.ClickValue)+" pièces",new RectangleF(23,footerY+53,280,33),delegate{World.Gather();InvalidateHud();},true);
   Button(g,sidebar,"Sauvegarder",new RectangleF(23,footerY+97,135,28),delegate{Save();InvalidateHud();},false);Button(g,sidebar,Shadows?"Ombres : oui":"Ombres : non",new RectangleF(166,footerY+97,137,28),delegate{Shadows=!Shadows;InvalidateHud();},false);
  }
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
   "Les pêcheurs approvisionnent la ville en nourriture. Construis sur une berge de la rivière ou du lac. Les niveaux et la modernisation augmentent la production."
  };
  public void ShowBuildingDetails(int kind,Building building){if(kind<0||kind>=Rules.Types.Length)return;detailKind=kind;detailBuilding=building;detailsOpen=true;detailScroll=0;buildingCard.Visible=true;buildingCard.BringToFront();buildingCard.Invalidate();}
  void CloseBuildingDetails(){detailsOpen=false;detailKind=-1;detailBuilding=null;detailScroll=0;if(buildingCard!=null)buildingCard.Visible=false;}
  string BuildingHint(int kind){BuildingType t=Rules.Types[kind];return Rules.Name(World.Data.Age,kind)+" — "+t.Name+"\n"+BuildingRoles[kind]+"\nEmplois : "+t.Jobs+" · Énergie requise : "+t.Demand+"\nBouton i : chiffres, coûts et améliorations.";}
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
   Fill(g,Back,buildingCard.ClientRectangle);using(Pen p=new Pen(Line))g.DrawRectangle(p,.5f,.5f,buildingCard.Width-1,buildingCard.Height-1);
   bool placed=detailBuilding!=null;BuildingType type=Rules.Types[detailKind];bool site=Selected==detailKind&&HoverX>=0&&HoverX<Rules.MapSize&&HoverY>=0&&HoverY<Rules.MapSize&&!World.Water(HoverX,HoverY);
   Building b=detailBuilding??new Building(detailKind,site?HoverX:-1,site?HoverY:-1){Era=World.Data.Age};int era=b.Era<0?World.Data.Age:b.Era;BuildingEffects f=World.Describe(b);
   DrawBuildingIcon(g,detailKind,new RectangleF(17,17,30,30),true,true);DrawText(g,Rules.Name(era,detailKind),56,15,17,Ink,true);DrawText(g,type.Name+" · Niveau "+b.Level+" · "+(placed?"En service":"Avant construction"),56,43,11,Gold,false);
   float bodyBottom=buildingCard.Height-112;RectangleF viewport=new RectangleF(12,73,buildingCard.Width-24,bodyBottom-73);GraphicsState saved=g.Save();g.SetClip(viewport);g.TranslateTransform(0,-detailScroll);float y=76;
   CardText(g,BuildingRoles[detailKind],ref y,12,Ink,false);
   CardSection(g,placed?"EFFETS ACTUELS DE CE BÂTIMENT":"EFFETS ESTIMÉS AVEC LA VILLE ACTUELLE",ref y);
   if(f.Capacity>0)CardText(g,"Capacité : "+f.Capacity+" habitants",ref y,12,Green,true);
   if(World.ResourceIndex(detailKind)>=0||detailKind==2){int r=detailKind==2?3:World.ResourceIndex(detailKind);CardText(g,"Produit : "+N(f.Output[r])+" "+Rules.ResourceNames[r].ToLowerInvariant()+" / min",ref y,12,Green,true);CardText(g,"À plein rendement : "+N(f.Potential)+" / min",ref y,11,Muted,false);}
   if(detailKind==2)CardText(g,"Consomme : "+N(-f.Output[0])+" bois et "+N(-f.Output[1])+" pierre / min",ref y,12,Gold,false);
   if(type.Revenue>0)CardText(g,"Revenus bruts : "+N(f.Revenue)+" pièces / min",ref y,12,Green,true);
   if(type.Science>0)CardText(g,"Savoir : "+N(f.Science)+" points / min",ref y,12,Green,true);
   if(f.Power>0)CardText(g,"Énergie fournie : "+N(f.Power),ref y,12,Green,true);
   CardText(g,"Emplois : "+f.Jobs+" · Besoin en énergie : "+f.Demand,ref y,11,Ink,false);
   if(f.Pollution!=0)CardText(g,"Pollution : "+Signed(f.Pollution)+" points",ref y,11,f.Pollution<0?Green:Gold,false);
   if(f.Comfort!=0)CardText(g,"Bien-être : "+Signed(f.Comfort)+" points (avant plafonnement)",ref y,11,f.Comfort>0?Green:Gold,false);
   if(type.Jobs>0)CardText(g,"Main-d'œuvre pourvue dans la ville : "+N(f.Staffing*100)+" %",ref y,11,Muted,false);
   if(f.Demand>0)CardText(g,"Couverture énergétique de la ville : "+N(f.Energy*100)+" %",ref y,11,Muted,false);
   if(World.ResourceIndex(detailKind)>=0)CardText(g,b.X>=0?"Bonus de cet emplacement : "+Signed((World.SiteBonus(detailKind,b.X,b.Y)-1)*100)+" %":"Rendement ci-dessus sans bonus d'emplacement.",ref y,11,Muted,false);
   if(detailKind==2&&(World.Data.Resources[0]<=0||World.Data.Resources[1]<=0))CardText(g,"Fabrication arrêtée : il manque du bois ou de la pierre.",ref y,11,Gold,true);
   if(!placed)CardText(g,"Les rendements seront recalculés après construction selon les emplois et l'énergie disponibles.",ref y,11,Muted,false);
   if(detailKind==10){CardSection(g,"ESCALES ET COMMERCE",ref y);CardText(g,World.ConvoyPhase+" · "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s. Offres : onglet Fleuve. Escale : 55 s ; attente après départ : 90 s. Le meilleur port construit accueille les convois suivants.",ref y,11,Ink,false);}
   if(!placed&&(detailKind==10||detailKind==11))CardText(g,detailKind==10?"Emplacement obligatoire : terre adjacente à la rivière navigable.":"Emplacement obligatoire : terre adjacente à la rivière ou au lac.",ref y,11,Gold,true);
   CardSection(g,placed?"AMÉLIORATION MANUELLE":"COÛT DE CONSTRUCTION",ref y);
   bool maximum=placed&&b.Level==3&&era==World.Data.Age;string error=placed?World.CanUpgrade(b):null;
   if(maximum)CardText(g,"Niveau maximal pour cette époque.",ref y,12,Ink,false);
   else{CardText(g,N(placed?World.UpgradePrice(b):World.Price(detailKind))+" pièces · "+World.CostText(placed?World.UpgradeCost(b):World.BuildCost(detailKind)),ref y,12,Gold,true);if(!placed)CardSection(g,"PROCHAINE AMÉLIORATION",ref y);CardText(g,UpgradeBenefit(b),ref y,11,Ink,false);}
   if(placed&&error!=null&&!maximum)CardText(g,error,ref y,11,Gold,false);
   if(!placed&&World.Data.Age<type.Unlock)CardText(g,"Débloqué à l'époque : "+Rules.Ages[type.Unlock].Name,ref y,11,Gold,true);
   if(detailKind==0||detailKind==6){CardSection(g,"BESOINS POUR AMÉLIORER LE LOGEMENT",ref y);CardText(g,"Niveau 2 : marché construit, nourriture assurée et bien-être d'au moins 60 %.\nNiveau 3 : mêmes besoins + lieu de savoir.\nChaque habitant consomme 1,5 nourriture / min.",ref y,11,Ink,false);}
   CardSection(g,"À SAVOIR",ref y);CardText(g,"Les stocks et les services sont communs à la ville. Les emplois sont répartis globalement. Les revenus affichés sont bruts ; l'entretien est déduit dans le trésor de la ville.",ref y,11,Muted,false);
   detailMaxScroll=Math.Max(0,(int)Math.Ceiling(y-bodyBottom+5));g.Restore(saved);detailScroll=Math.Min(detailScroll,detailMaxScroll);
   if(detailMaxScroll>0){float rail=viewport.Height;Fill(g,Line,new RectangleF(buildingCard.Width-10,viewport.Top,3,rail));float thumb=Math.Max(28,rail*rail/(rail+detailMaxScroll));Fill(g,Gold,new RectangleF(buildingCard.Width-10,viewport.Top+(rail-thumb)*detailScroll/detailMaxScroll,3,thumb));}
   Stroke(g,Line,16,bodyBottom+6,buildingCard.Width-16,bodyBottom+6);DrawText(g,detailMaxScroll>0?"Molette dans la fiche pour tout lire":"Effets calculés pour le niveau et l'époque indiqués",20,bodyBottom+10,10,Muted,false);
   Action action=placed?(error==null?(Action)delegate{Status=World.Upgrade(b)??"Bâtiment amélioré.";Save();InvalidateHud();}:null):World.Data.Age>=type.Unlock?(Action)delegate{SelectConstruction(detailKind);}:null;
   Button(g,buildingCard,placed?(maximum?"Niveau maximal":era<World.Data.Age?"Moderniser ce bâtiment":"Améliorer ce bâtiment"):"Choisir un emplacement",new RectangleF(18,buildingCard.Height-76,placed&&detailKind==10?(buildingCard.Width-44)/2:buildingCard.Width-36,29),action,true);if(placed&&detailKind==10)Button(g,buildingCard,"Commerce",new RectangleF(buildingCard.Width/2+4,buildingCard.Height-76,(buildingCard.Width-44)/2,29),OpenRiverCommerce,false);
   Button(g,buildingCard,"Fermer les détails",new RectangleF(18,buildingCard.Height-38,buildingCard.Width-36,27),delegate{CloseBuildingDetails();Scene.Focus();},false);
  }
  // Vector pictograms: one recognizable silhouette per construction category.
  void DrawBuildingIcon(Graphics g,int kind,RectangleF rect,bool unlocked,bool affordable){
   GraphicsState state=g.Save();
   try{
    g.TranslateTransform(rect.X,rect.Y);g.ScaleTransform(rect.Width/32,rect.Height/32);
    Color accent=unlocked?(affordable?Gold:Color.FromArgb(166,153,122)):Color.FromArgb(105,119,119);
    using(Pen p=new Pen(accent,1.7f))using(Brush b=new SolidBrush(accent))using(Brush leaf=new SolidBrush(unlocked?Green:accent)){
     p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
     switch(kind){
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
  void DrawFooter(Graphics g){Fill(g,Back,footer.ClientRectangle);Stroke(g,Line,0,0,footer.Width,0);DrawText(g,SaveStatus,17,8,10,Muted,false);DrawText(g,"Clic droit : déplacer   ·   Clic molette : orienter   ·   Molette : zoom   ·   Début : village   ·   M : carte entière   ·   Espace : mobiliser",320,8,10,Muted,false);}
 }
}
