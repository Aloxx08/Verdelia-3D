using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Verdelia;
using U=UnityEngine;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  static readonly Color AtlasInk=Color.FromArgb(238,30,35,33),Paper=Color.FromArgb(245,237,219),Copper=Color.FromArgb(220,179,91);
  static readonly string[] AtlasTabs={"Bâtiments","Évolution","Production","Fleuve","Chemins"};
  HudPane atlasBrand,atlasDock,atlasCard,atlasFacts,atlasPlacement;
  Bitmap atlasArt,atlasTerrain,atlasPortraits;
  bool atlasDrawer,atlasCatalog,atlasStats;
  int atlasKind;
  internal void EnableAtlas(){
   var asset=U.Resources.Load<U.TextAsset>("AtlasHud/art");
   using(var stream=new MemoryStream(asset.bytes))using(var source=new Bitmap(stream))atlasArt=new Bitmap(source);
   var portraits=U.Resources.Load<U.TextAsset>("AtlasHud/portraits");
   using(var stream=new MemoryStream(portraits.bytes))using(var source=new Bitmap(stream))atlasPortraits=new Bitmap(source);
   atlasBrand=AtlasPane("AtlasMarque",Brand);atlasDock=AtlasPane("AtlasCommandes",Dock);
   atlasCard=AtlasPane("AtlasConstruction",Construction);atlasFacts=AtlasPane("AtlasIndicateurs",Facts);
   atlasPlacement=AtlasPane("AtlasPlacement",PlacementNotice);
   header.Draw=Ledger;miniMap.Draw=Chart;
   LayoutAtlas();SyncAtlas();
  }
  HudPane AtlasPane(string name,Action<Graphics> draw){
   var p=new HudPane{Name=name,Draw=draw,Owner=Controls};Controls.Add(p);return p;
  }
  void LayoutAtlas(){
   if(atlasBrand==null)return;
   int w=ClientSize.Width,h=ClientSize.Height;
   Scene.Bounds=new Rectangle(0,0,w,h);
   atlasBrand.Bounds=new Rectangle(18,15,262,64);
   header.Bounds=new Rectangle(296,15,w-312,77);
   atlasDock.Bounds=new Rectangle((w-586)/2,h-59,586,45);
   atlasCard.Bounds=new Rectangle(w-271,108,257,350);
   miniMap.Bounds=new Rectangle(18,h-178,173,158);
   sidebar.Bounds=new Rectangle(12,h-291,w-24,222);
   atlasFacts.Bounds=new Rectangle(12,101,w-24,86);
   atlasPlacement.Bounds=new Rectangle(Math.Max(285,(w-560)/2),108,Math.Min(560,w-304),184);
   footer.Bounds=new Rectangle(207,h-88,Math.Min(560,w-410),24);
   buildingCard.Bounds=new Rectangle(w-400,86,386,Math.Min(610,h-172));
   riverNotice.Bounds=new Rectangle(w-362,atlasPlacement.Visible?304:101,346,54);
   buildingCard.BringToFront();
  }
  void SyncAtlas(){
   if(atlasBrand==null)return;
   UpdateVillageGuidance();
   bool inspecting=Inspected!=null;bool commands=atlasDrawer||World.AwaitingFoundation;
   sidebar.Visible=commands&&!inspecting;
   atlasCard.Visible=!commands&&!inspecting&&(atlasCatalog||Selected>=0);
   miniMap.Visible=!commands||inspecting;atlasFacts.Visible=atlasStats;
   atlasPlacement.Visible=Selected>=0||RoadMode;
   if(atlasPlacement.Visible)atlasFacts.Visible=false;
   riverNotice.Bounds=new Rectangle(ClientSize.Width-362,atlasPlacement.Visible?304:101,346,54);
   SyncModernInspection();
   footer.Visible=!commands&&!inspecting&&!atlasCard.Visible&&Status!="Une tribu, une vallée. Une nouvelle dimension.";
  }
  void AtlasTab(int i){
   bool wasOpen=Tab==i&&(atlasDrawer||atlasCatalog);
   Key(U.KeyCode.Escape,false);Tab=i;atlasKind=0;
   atlasCatalog=i==0&&!wasOpen;atlasDrawer=i!=0&&!wasOpen;
   SyncAtlas();atlasDock.Invalidate();atlasCard.Invalidate();sidebar.Invalidate();
  }
  void DrawAsset(Graphics g,Rectangle src,Rectangle dest){g.DrawImage(atlasArt,dest,src,GraphicsUnit.Pixel);}
  static void Round(Graphics g,HudPane p,Color fill,Color border){
   int w=p.Width-2,h=p.Height-2,r=14;
   using(var path=new GraphicsPath())using(var brush=new SolidBrush(fill))using(var pen=new Pen(border)){
    path.AddArc(1,1,r,r,180,90);path.AddArc(w-r,1,r,r,270,90);path.AddArc(w-r,h-r,r,r,0,90);path.AddArc(1,h-r,r,r,90,90);
    path.CloseFigure();g.FillPath(brush,path);g.DrawPath(pen,path);
   }
  }
  static void Serif(Graphics g,string s,int x,int y,int size,Color color){
   using(var font=new Font("Segoe UI",size,FontStyle.Regular,GraphicsUnit.Pixel))using(var br=new SolidBrush(color))g.DrawString(s,font,br,x,y);
  }
  void Facts(Graphics g){
   Round(g,atlasFacts,AtlasInk,Muted);var e=World.Calculate();
   string[] info={"Savoir   "+N(World.Data.Knowledge),"Énergie   "+N(e.Power)+" / "+N(e.PowerDemand),"Bien-être   "+N(e.Happiness)+" %","Pollution   "+N(e.Pollution),"Nourriture   "+N(e.FoodSupply*100)+" %","Emplois   "+N(e.Employment*100)+" %"};
   for(int i=0;i<6;i++){
    int x=12+i*(atlasFacts.Width-24)/6;
    DrawText(g,info[i],x,9,14,Paper,true);
    double rate=i<4?(World.LogisticsEnabled?World.DepotRates[i]:e.Production[i])*60:i==4?e.Net:e.Growth*60;
    DrawText(g,(i<4?Rules.ResourceNames[i]:i==4?"Trésor":"Population")+"   "+Signed(rate)+(i==4?" / s":" / min"),x,34,12,Paper,false);
   }
   FitText(g,SaveStatus+"    ·    "+Status,new RectangleF(12,57,atlasFacts.Width-24,22),12,Paper,false);
  }
  void Brand(Graphics g){
   Round(g,atlasBrand,AtlasInk,Line);
   DrawAsset(g,new Rectangle(250,220,99,72),new Rectangle(9,13,52,38));
   Serif(g,"Verdélia",70,2,31,Paper);DrawText(g,Rules.Ages[World.Data.Age].Name.ToUpperInvariant(),74,41,12,Paper,true);
   atlasBrand.Buttons.Add(new HudButton(atlasBrand.ClientRectangle,()=>{atlasStats=!atlasStats;SyncAtlas();atlasFacts.Invalidate();},"Afficher ou masquer les indicateurs de la ville"));
  }
  void Ledger(Graphics g){
   Round(g,header,AtlasInk,Line);var economy=World.Calculate();
   int[] order={4,0,1,2,3,5};string[] labels={"BOIS","PIERRE","NOURRITURE","OUTILS","OR","POPULATION"};
   float cell=(header.Width-12)/6f;
   for(int i=0;i<6;i++){
    int r=order[i],x=7+(int)(i*cell);
    DrawResourceIcon(g,r,new RectangleF(x+5,26,25,25));
    FitText(g,labels[r],new RectangleF(x+7,7,cell-12,15),11,r==4?Color.FromArgb(237,199,116):Paper,true);
    string val=r<4?N(Math.Floor(World.Data.Resources[r])):r==4?N(Math.Floor(World.Data.Money)):N(Math.Floor(World.Data.Population))+" / "+economy.Capacity;
    FitText(g,val,new RectangleF(x+35,24,cell-40,27),19,Paper,true);
    double rate=r<4?(World.LogisticsEnabled?World.DepotRates[r]:economy.Production[r])*60:r==4?economy.Net*60:economy.Growth*60;
    FitText(g,Signed(rate)+" / min",new RectangleF(x+7,54,cell-13,16),11,rate<0?Color.FromArgb(243,168,134):Color.FromArgb(169,207,169),false);
    if(i>0)Stroke(g,Line,x-2,12,x-2,64);
    header.Buttons.Add(new HudButton(new RectangleF(x,2,cell-3,72),()=>{atlasStats=!atlasStats;SyncAtlas();atlasFacts.Invalidate();},labels[r]+(r<4?" disponible dans les dépôts":"")+" · cliquer pour les indicateurs"));
   }
  }
  void Dock(Graphics g){
   Round(g,atlasDock,AtlasInk,Line);
   int[] order={0,2,4,1,3};int[] widths={127,122,113,99,119};int x=3;
   for(int i=0;i<5;i++){
    int index=order[i],w=widths[i];
    DrawAsset(g,new Rectangle(index*40,265,36,34),new Rectangle(x+9,9,26,25));
    DrawText(g,AtlasTabs[index],x+39,12,14,Paper,false);
    if(index==Tab&&(atlasCatalog||atlasDrawer||Selected>=0))Fill(g,Copper,new Rectangle(x+10,39,w-18,3));
    if(i>0)Stroke(g,Line,x,10,x,34);
    atlasDock.Buttons.Add(new HudButton(new Rectangle(x,1,w,43),()=>AtlasTab(index),AtlasTabs[index]){Label=AtlasTabs[index]});x+=w;
   }
  }
  readonly Bitmap[] buildingSheets=new Bitmap[Rules.Ages.Length];
  readonly System.Collections.Generic.Dictionary<int,Rectangle> portraitCrops=new System.Collections.Generic.Dictionary<int,Rectangle>();
  Rectangle PortraitCrop(Bitmap source,Rectangle cell,int key){
   Rectangle crop;if(portraitCrops.TryGetValue(key,out crop))return crop;
   int left=cell.Right,top=cell.Bottom,right=cell.Left,bottom=cell.Top;
   // Measure the illustrated subject against the light paper, once per portrait.
   // Scaling uses one common factor, even in square production thumbnails.
   for(int y=cell.Top+2;y<cell.Bottom-2;y+=2)for(int x=cell.Left+2;x<cell.Right-2;x+=2){
    Color c=source.GetPixel(x,y);if(c.A<32||c.R+c.G+c.B>620)continue;
    left=Math.Min(left,x);right=Math.Max(right,x);top=Math.Min(top,y);bottom=Math.Max(bottom,y);
   }
   if(right<=left||bottom<=top)crop=cell;
   else{int pad=Math.Max(6,(int)(Math.Max(right-left,bottom-top)*.045f));crop=Rectangle.Intersect(cell,Rectangle.FromLTRB(left-pad,top-pad,right+pad+1,bottom+pad+1));}
   portraitCrops[key]=crop;return crop;
  }
  void DrawAtlasBuilding(Graphics g,int kind,int era,RectangleF bounds){
   Bitmap source;
   Rectangle crop;
   if(era==0&&kind==0){source=atlasArt;crop=new Rectangle(0,0,333,213);}
   else if(era==0&&(kind==1||kind==2||kind==5)){
    source=atlasPortraits;int h=source.Height/3;
    crop=new Rectangle(0,(kind==5?2:kind-1)*h,source.Width,h);
   }else{
    source=buildingSheets[era];
    if(source==null){
     var asset=U.Resources.Load<U.TextAsset>("AtlasHud/Buildings/age-"+era);
     if(asset==null)throw new InvalidDataException("Planche de constructions absente : "+era);
     using(var stream=new MemoryStream(asset.bytes))using(var decoded=new Bitmap(stream))source=new Bitmap(decoded);
     buildingSheets[era]=source;
     U.Resources.UnloadAsset(asset);
    }
    int w=source.Width/4,h=source.Height/4;
    crop=new Rectangle(kind%4*w,kind/4*h,w,h);
   }
   crop=PortraitCrop(source,crop,era*100+kind);
   float scale=Math.Min((bounds.Width-6)/crop.Width,(bounds.Height-6)/crop.Height);
   float width=crop.Width*scale,height=crop.Height*scale;
   var interpolation=g.InterpolationMode;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   g.DrawImage(source,new RectangleF(bounds.X+(bounds.Width-width)/2,bounds.Y+(bounds.Height-height)/2,width,height),crop,GraphicsUnit.Pixel);
   g.InterpolationMode=interpolation;
  }
  internal void ExportAtlasProofs(string directory){
   for(int age=0;age<Rules.Ages.Length;age++){
    using(var page=new Bitmap(960,780))using(var g=Graphics.FromImage(page)){
     g.Clear(Paper);Serif(g,Rules.Ages[age].Name,15,5,27,AtlasInk);
     for(int kind=0;kind<Rules.Types.Length;kind++){
      int x=kind%4*240,y=42+kind/4*184;
      DrawAtlasBuilding(g,kind,age,new RectangleF(x+4,y,232,148));
      Serif(g,Rules.Name(age,kind),x+8,y+150,16,AtlasInk);
     }
     page.Save(Path.Combine(directory,"atlas-"+age+".png"),System.Drawing.Imaging.ImageFormat.Png);
    }
   }
  }
  void Construction(Graphics g){
   int kind=Selected>=0?Selected:atlasKind,age=World.Data.Age;
   Round(g,atlasCard,AtlasInk,Line);
   Serif(g,Rules.Name(age,kind),14,12,22,Paper);Fill(g,Copper,new Rectangle(17,45,46,3));
   DrawAtlasBuilding(g,kind,age,new RectangleF(8,55,241,154));
   int count=World.LogisticsEnabled?8:7;
   for(int s=-1;s<=1;s+=2){
    int step=s;var r=new Rectangle(s<0?9:222,209,27,26);
    DrawText(g,s<0?"‹":"›",r.X+5,r.Y-3,22,Paper,true);
    atlasCard.Buttons.Add(new HudButton(r,()=>{int k=kind==Rules.Warehouse?7:kind;k=(k+step+count)%count;atlasKind=k==7?Rules.Warehouse:k;Selected=-1;atlasCatalog=true;overlayKey=null;atlasCard.Invalidate();},"Parcourir les bâtiments"));
   }
   FitText(g,"CATALOGUE   /   "+(kind==Rules.Warehouse?8:kind+1)+" · "+count,new RectangleF(63,208,145,27),10,Paper,true);
   Stroke(g,Muted,17,239,240,239);
   FitText(g,N(World.Price(kind))+" pièces",new RectangleF(17,243,220,20),14,Paper,true);
   FitText(g,World.CostText(World.BuildCost(kind)),new RectangleF(17,265,226,20),13,Paper,false);
   var action=new Rectangle(15,302,227,34);Fill(g,AtlasInk,action);
   bool unlocked=age>=Rules.Types[kind].Unlock;
   string label=!unlocked?"Époque requise":Selected==kind?"Choisir une parcelle":"Construire";
   FitText(g,label,new RectangleF(33,305,210,25),15,Paper,true);
   atlasCard.Buttons.Add(new HudButton(action,unlocked?(Action)(()=>{SelectConstruction(kind);atlasCard.Invalidate();}):null,label){Label=label});
   if(Selected>=0)FitText(g,"Aperçu sur la carte · Échap : annuler",new RectangleF(16,282,225,19),11,Copper,true);
  }
  void PlacementNotice(Graphics g){
   Round(g,atlasPlacement,Color.FromArgb(246,36,38,31),Color.FromArgb(174,158,123));
   if(RoadMode){
    int count;string error=World.ValidateRoadPlan(RoadStroke,RemoveRoad,out count);
    Serif(g,RemoveRoad?"Retirer un chemin":"Tracer un chemin",17,10,23,Paper);
    Wrap(g,RoadStroke.Count==0?"Clique et glisse sur la carte pour préparer le tracé.":error??(count+" parcelles · "+(RemoveRoad?"aucun remboursement":count+" or au total")),new RectangleF(18,49,atlasPlacement.Width-36,55),17,error==null?Color.FromArgb(163,216,164):Paper);
    FitText(g,"Porteurs +50 % sur les chemins · Échap : annuler",new RectangleF(18,104,atlasPlacement.Width-36,23),13,Paper,false);
    Button(g,atlasPlacement,"Confirmer le tracé",new RectangleF(17,139,205,32),RoadStroke.Count>0&&error==null&&!DrawingRoad?(Action)(()=>ConfirmRoadStroke()):null,true);
    Button(g,atlasPlacement,"Effacer le tracé",new RectangleF(233,139,190,32),()=>CancelRoadStroke(),false);return;
   }
   if(Selected<0)return;
   string[] missing=World.BudgetShortages(World.Price(Selected),World.BuildCost(Selected));
   bool valid=HoverX>=0&&World.CanBuild(Selected,HoverX,HoverY)==null;
   string title=missing.Length>0?"Ressources manquantes":valid?"Emplacement disponible":"Choisir un emplacement";
   Serif(g,title,17,11,23,missing.Length>0?Color.FromArgb(255,176,143):Paper);
   if(missing.Length>0){
    for(int i=0;i<missing.Length;i++)DrawText(g,"− "+missing[i],20+(i%2)*(atlasPlacement.Width-38)/2,51+(i/2)*28,18,Color.FromArgb(255,194,163),true);
   }else{
    string price=Selected==Rules.MainBuilding?"Fondation gratuite":N(World.Price(Selected))+" or · "+World.CostText(World.BuildCost(Selected));
    Wrap(g,price,new RectangleF(18,50,atlasPlacement.Width-36,54),16,Paper);
   }
   string reason=HoverX<0?"Déplace la souris sur le terrain.":World.CanBuild(Selected,HoverX,HoverY);
   if(reason!=null&&reason.StartsWith("Il manque"))reason="Rassemble les ressources indiquées ci-dessus.";
   Wrap(g,reason??(Selected==Rules.MainBuilding?"Clic gauche : fonder la communauté ici":"Clic gauche : construire ici · Échap : annuler"),new RectangleF(18,139,atlasPlacement.Width-36,36),14,valid?Color.FromArgb(163,216,164):Paper);
  }
  static void AtlasCorners(Mesh m,int x,int y,bool blocked){
   Color c=blocked?Color.FromArgb(239,97,70):Color.FromArgb(124,235,149);
   for(int i=0;i<2;i++)for(int j=0;j<2;j++){
    float xx=x+(i==0?.014f:.963f),yy=y+(j==0?.014f:.963f);
    m.Box(i==0?xx:xx-.20f,yy,.048f,.224f,.024f,.012f,c);
    m.Box(xx,j==0?yy:yy-.20f,.048f,.024f,.224f,.012f,c);
   }
  }
  void Chart(Graphics g){
   Round(g,miniMap,AtlasInk,Line);
   if(atlasTerrain==null){
    atlasTerrain=new Bitmap(192,192);
    for(int y=0;y<192;y++)for(int x=0;x<192;x++){
     float a=(x+.5f)*Rules.MapSize/192,b=(y+.5f)*Rules.MapSize/192,h=Landscape.Height(a,b);
     bool contour=(int)Math.Floor(h*3)!=(int)Math.Floor(Landscape.Height(a+.30f,b+.30f)*3);
     atlasTerrain.SetPixel(x,y,h<Landscape.WaterLevel?Color.FromArgb(131,166,166):contour?Color.FromArgb(178,161,128):Color.FromArgb(228,215,185));
    }
   }
   var r=new Rectangle(6,6,161,146);g.DrawImage(atlasTerrain,r);
   float dx=r.Width/(float)Rules.MapSize,dy=r.Height/(float)Rules.MapSize;
   foreach(Building b in World.Data.Buildings)Fill(g,AtlasInk,new RectangleF(r.X+b.X*dx,r.Y+b.Y*dy,2.5f,2.5f));
   if(World.Data.Convoy!=null)Fill(g,Copper,new RectangleF(r.X+World.ConvoyX*dx,r.Y+World.ConvoyY*dy,4,4));
   using(var pen=new Pen(Copper,2)){g.DrawEllipse(pen,r.X+Camera.X*dx-4,r.Y+Camera.Y*dy-4,8,8);}
   var corners=new PointF[4];bool all=true;
   int[] sx={0,Scene.Width,Scene.Width,0},sy={0,0,Scene.Height,Scene.Height};
   for(int i=0;i<4;i++){
    V3 p;if(!Camera.Ground(sx[i],sy[i],Scene.Width,Scene.Height,out p)){all=false;break;}
    corners[i]=new PointF(r.X+p.X*dx,r.Y+p.Y*dy);
   }
   if(all){var saved=g.Save();g.SetClip(r);using(var pen=new Pen(Color.FromArgb(155,99,68,43),1))g.DrawPolygon(pen,corners);g.Restore(saved);}
   DrawText(g,"N",144,8,13,AtlasInk,true);
   miniMap.Buttons.Add(new HudButton(r,()=>{Camera.X=Math.Max(0,Math.Min(Rules.MapSize-1,(miniMap.Pointer.X-r.X)/dx));Camera.Y=Math.Max(0,Math.Min(Rules.MapSize-1,(miniMap.Pointer.Y-r.Y)/dy));miniMap.Invalidate();},"Déplacer la caméra"));
  }
 }
}
