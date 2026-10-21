using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public static partial class Models {
  static readonly Color Stone=Color.FromArgb(151,148,128),Timber=Color.FromArgb(100,70,44),Cream=Color.FromArgb(217,198,158),Brick=Color.FromArgb(163,95,65),Slate=Color.FromArgb(69,87,100),Red=Color.FromArgb(168,76,49),Straw=Color.FromArgb(176,148,83),Glass=Color.FromArgb(77,128,147);
  static V3 GroundNormal(float x,float y){return new V3((Landscape.Height(x-.25f,y)-Landscape.Height(x+.25f,y))*2,(Landscape.Height(x,y-.25f)-Landscape.Height(x,y+.25f))*2,1).Unit;}
  static V3 GroundPoint(float x,float y){return new V3(x,y,Landscape.Height(x,y));}
  static Color GroundColor(float x,float y){float shore=Landscape.WaterDistance(x,y),h=Landscape.Height(x,y),t=Math.Max(0,Math.Min(1,shore/2));Color grass=h>6?Color.FromArgb(126,131,110):Color.FromArgb(103,128,79);return Color.FromArgb((int)(162+(grass.R-162)*t),(int)(148+(grass.G-148)*t),(int)(113+(grass.B-113)*t));}
  public static void Terrain(Mesh m){
   m.Material=1;m.Angle=0;m.Ox=m.Oy=m.Oz=0;
   for(float x=-7;x<Rules.MapSize+7;x+=.5f)for(float y=-7;y<Rules.MapSize+7;y+=.5f){V3 a=GroundPoint(x,y),b=GroundPoint(x+.5f,y),c=GroundPoint(x+.5f,y+.5f),d=GroundPoint(x,y+.5f);V3 na=GroundNormal(a.X,a.Y),nb=GroundNormal(b.X,b.Y),nc=GroundNormal(c.X,c.Y),nd=GroundNormal(d.X,d.Y);Color ca=GroundColor(a.X,a.Y),cb=GroundColor(b.X,b.Y),cc=GroundColor(c.X,c.Y),cd=GroundColor(d.X,d.Y);m.SmoothTriColors(a,na,ca,b,nb,cb,c,nc,cc);m.SmoothTriColors(a,na,ca,c,nc,cc,d,nd,cd);}m.Material=0;
  }
  static V3 WaterEdge(V3 a,V3 b){float t=(Landscape.WaterLevel-a.Z)/(b.Z-a.Z);return new V3(a.X+(b.X-a.X)*t,a.Y+(b.Y-a.Y)*t,Landscape.WaterLevel);}
  static void WaterTriangle(Mesh m,V3 a,V3 b,V3 c){if(a.Z>=Landscape.WaterLevel&&b.Z>=Landscape.WaterLevel&&c.Z>=Landscape.WaterLevel)return;V3[] input={a,b,c},output=new V3[5];int count=0;V3 previous=c;bool previousWet=c.Z<Landscape.WaterLevel;for(int i=0;i<3;i++){V3 current=input[i];bool wet=current.Z<Landscape.WaterLevel;if(wet!=previousWet)output[count++]=WaterEdge(previous,current);if(wet)output[count++]=new V3(current.X,current.Y,Landscape.WaterLevel);previous=current;previousWet=wet;}for(int i=1;i<count-1;i++)m.Tri(output[0],output[i],output[i+1],Color.FromArgb(63,116,126));}
  public static void Water(Mesh m){m.Material=0;m.Ox=m.Oy=m.Oz=m.Angle=0;for(float x=-7;x<Rules.MapSize+7;x+=.5f)for(float y=-7;y<Rules.MapSize+7;y+=.5f){V3 a=GroundPoint(x,y),b=GroundPoint(x+.5f,y),c=GroundPoint(x+.5f,y+.5f),d=GroundPoint(x,y+.5f);WaterTriangle(m,a,b,c);WaterTriangle(m,a,c,d);}}
  public static void GroundDetails(Mesh m,int x,int y){
   if(World.Water(x,y))return;float px=x+.23f,py=y+.7f,h=Landscape.Height(px,py),shore=Landscape.WaterDistance(px,py);m.Ox=px;m.Oy=py;m.Oz=h;m.Angle=0;
   if(shore>0&&shore<1.5f){m.Material=2;for(int i=0;i<3;i++)m.LowSphere(.06f*i,.03f*i,.015f,.035f,.026f,.022f,Tint(Stone,.8f+i*.1f));}
   else if((x*11+y*7)%4==0){m.Material=6;for(int i=0;i<5;i++){float a=i*1.4f,size=.08f+Noise(x+i,y)*.08f;m.Tri(new V3(i*.023f,0,0),new V3(i*.023f+.014f,0,0),new V3(i*.023f+(float)Math.Cos(a)*.04f,(float)Math.Sin(a)*.04f,size),Color.FromArgb(105,126,68));}if((x+y)%9==0){m.Material=7;m.LowSphere(.03f,0,.1f,.017f,.017f,.01f,Color.FromArgb(203,183,110));}}
   m.Material=0;
  }
  static float Noise(float x,float y){double v=Math.Sin(x*127.1+y*311.7)*43758.5453;return (float)(v-Math.Floor(v));}
  public static void Path(Mesh m,int x,int y,bool[,] paths){
   m.Ox=x;m.Oy=y;m.Oz=0;m.Angle=0;m.Material=10;m.FollowTerrain=true;
   float l=x>0&&paths[x-1,y]?0:.16f,r=x<Rules.MapSize-1&&paths[x+1,y]?1:.84f,t=y>0&&paths[x,y-1]?0:.19f,b=y<Rules.MapSize-1&&paths[x,y+1]?1:.81f;
   PointF[] edge={new PointF(l+.08f,t),new PointF(r-.08f,t),new PointF(r,t+.08f),new PointF(r,b-.08f),new PointF(r-.08f,b),new PointF(l+.08f,b),new PointF(l,b-.08f),new PointF(l,t+.08f)};
   for(int i=0;i<8;i++){PointF p=edge[i],q=edge[(i+1)%8];m.Tri(new V3(.5f,.5f,.012f),new V3(p.X,p.Y,.012f),new V3(q.X,q.Y,.012f),Color.FromArgb(157,141,109));V3 pp=new V3(.5f+(p.X-.5f)*1.09f,.5f+(p.Y-.5f)*1.09f,.006f),qq=new V3(.5f+(q.X-.5f)*1.09f,.5f+(q.Y-.5f)*1.09f,.006f);m.Quad(new V3(p.X,p.Y,.012f),pp,qq,new V3(q.X,q.Y,.012f),Color.FromArgb(132,126,91));}m.Material=0;m.FollowTerrain=false;
  }
  static Color Tint(Color c,float factor){return Color.FromArgb(Math.Min(255,(int)(c.R*factor)),Math.Min(255,(int)(c.G*factor)),Math.Min(255,(int)(c.B*factor)));}
  public static void Tree(Mesh m,float x,float y,float h,bool broadleaf){
   m.Ox=x;m.Oy=y;m.Oz=Landscape.Height(x,y);m.Angle=0;float seed=Noise(x,y),lean=(seed-.5f)*.19f;bool deciduous=broadleaf||seed>.46f;
   m.Material=3;m.Taper(new V3(0,0,0),new V3(lean,.025f,h*.78f),.055f,.016f,Timber,9);
   for(int i=0;i<4;i++){float a=i*1.8f+seed*5;V3 root=new V3((float)Math.Cos(a)*.17f,(float)Math.Sin(a)*.17f,.01f);m.Taper(root,new V3(lean*.2f,0,.22f),.016f,.032f,Timber,6);}
   if(deciduous){
    for(int i=0;i<7;i++){float a=i*2.4f+seed*7,r=i==6?.02f:h*(.15f+Noise(i,seed)*.08f),z=h*(.58f+Noise(seed,i)*.3f),xx=lean+(float)Math.Cos(a)*r,yy=(float)Math.Sin(a)*r;
     m.Material=3;m.Taper(new V3(lean*.5f,0,h*.4f),new V3(xx,yy,z),.025f,.008f,Timber,6);
     m.Material=6;float size=h*(.21f+Noise(i+5,seed)*.045f);Color leaves=Color.FromArgb(69+(int)(seed*22),101+(i%3)*8,48+(int)(seed*18));m.MediumSphere(xx,yy,z,size,size*.83f,size*.9f,leaves);
    }
   }else{
    for(int i=0;i<8;i++){float a=i*2.4f+seed*4,z=h*(.31f+i*.075f),r=h*(.25f-i*.023f);V3 tip=new V3(lean+(float)Math.Cos(a)*r*.65f,(float)Math.Sin(a)*r*.65f,z);
     m.Material=3;m.Taper(new V3(lean*.6f,0,z+.08f),tip,.017f,.004f,Timber,6);
     m.Material=6;m.MediumSphere(tip.X,tip.Y,z+.09f,r,r*.78f,h*.18f,Color.FromArgb(40+i*2,77+i*3,49+i));
    }m.Material=6;m.MediumSphere(lean,0,h*.91f,h*.075f,h*.075f,h*.19f,Color.FromArgb(57,95,59));
   }m.Material=0;
  }
  static void GroundPatch(Mesh m,float x,float y,int seed){m.Material=10;for(int i=0;i<16;i++){float a=i*(float)Math.PI/8,b=(i+1)*(float)Math.PI/8,ra=.44f+Noise(seed,i)*.05f,rb=.44f+Noise(seed,i+1)*.05f;m.Tri(new V3(x,y,.009f),new V3(x+(float)Math.Cos(a)*ra,y+(float)Math.Sin(a)*ra,.009f),new V3(x+(float)Math.Cos(b)*rb,y+(float)Math.Sin(b)*rb,.009f),Color.FromArgb(135,120,89));}m.Material=0;}
  static void Barrel(Mesh m,float x,float y,float z,float radius,float height){m.Material=3;m.Taper(new V3(x,y,z),new V3(x,y,z+height*.5f),radius*.83f,radius,Timber,12);m.Taper(new V3(x,y,z+height*.5f),new V3(x,y,z+height),radius,radius*.83f,Timber,12);m.Material=2;for(int i=0;i<2;i++)m.Cylinder(x,y,z+height*(.2f+i*.6f),radius*.94f,.012f,Slate,12);m.Material=0;}
  static void Windows(Mesh m,float h,int age,int floors){Color pane=age==7?Glass:Color.FromArgb(52,67,68);for(int f=0;f<floors;f++)for(int i=0;i<2;i++){float z=.22f+f*(h-.15f)/floors,x=.21f+i*.38f,y=.22f+i*.29f;m.Box(x,.792f,z,.16f,.025f,.19f,pane);m.Box(.793f,y,z,.025f,.16f,.19f,pane);m.Box(x-.025f,.81f,z-.022f,.21f,.045f,.025f,Cream);m.Box(.81f,y-.025f,z-.022f,.045f,.21f,.025f,Cream);m.Box(x+.073f,.82f,z,.014f,.009f,.19f,Timber);m.Box(.82f,y+.073f,z,.009f,.014f,.19f,Timber);}}
  public static void Building(Mesh m,Building b,int age){age=b.Era<0?age:b.Era;m.Material=0;m.Ox=b.X;m.Oy=b.Y;m.Oz=Landscape.BuildingBase(b.X,b.Y);m.Angle=0;int kind=b.Kind,variant=(b.X*7+b.Y*11)%3;if(kind==10||kind==11){HarborBuilding(m,b,age);return;}
   float foundation=Landscape.BuildingBase(b.X,b.Y)-Landscape.CellLow(b.X,b.Y);if(foundation>.045f)m.Box(.05f,.05f,-foundation,.9f,.9f,foundation+.025f,Stone);GroundPatch(m,.5f,.5f,b.X*17+b.Y);
   if(b.Level>1){m.Box(.07f,.07f,.05f,.86f,.06f,.12f,Stone);m.Box(.07f,.07f,.05f,.06f,.86f,.12f,Stone);m.Cylinder(.9f,.87f,.05f,.022f,.65f,Timber,6);for(int i=0;i<b.Level;i++)m.Box(.74f,.87f,.4f+i*.09f,.16f,.015f,.055f,Color.FromArgb(203,177,120));}
   if(kind==7){m.Box(.12f,.1f,.05f,.4f,.42f,.46f,Timber);m.Roof(.08f,.06f,.51f,.48f,.5f,.27f,Straw);for(int i=0;i<3+b.Level;i++){float x=.62f+(i%2)*.15f,z=.09f+(i/2)*.11f;m.Taper(new V3(x,.19f,z),new V3(x,.71f,z),.052f,.047f,Timber,12);m.Taper(new V3(x,.711f,z),new V3(x,.715f,z),.04f,.04f,Color.FromArgb(173,141,97),12);}m.Box(.2f,.53f,.06f,.17f,.17f,.23f,Timber);return;}
   if(kind==8){for(int i=0;i<5;i++)m.LowSphere(.25f+(i%3)*.2f,.3f+(i/3)*.3f,.12f,.16f,.15f,.16f,Stone);m.Box(.74f,.2f,.07f,.04f,.5f,.66f,Timber);m.Beam(new V3(.75f,.2f,.7f),new V3(.3f,.45f,.7f),.04f,Timber);m.Beam(new V3(.3f,.45f,.7f),new V3(.3f,.45f,.3f),.012f,Slate);return;}
   if(kind==9){m.Box(.1f,.08f,.05f,.8f,.5f,.025f,Color.FromArgb(109,79,43));for(int row=0;row<4;row++)for(int col=0;col<5;col++){float x=.16f+col*.15f,y=.13f+row*.12f;m.Cylinder(x,y,.075f,.018f,.14f+b.Level*.025f,Straw,5);m.Cone(x,y,.23f,.035f,.08f,Color.FromArgb(193,164,79),5);}m.Box(.15f,.65f,.05f,.55f,.23f,.35f,Cream);m.Roof(.12f,.62f,.4f,.61f,.29f,.22f,Straw);return;}
   if(kind==3){Tree(m,b.X+.25f,b.Y+.3f,1.05f,true);Tree(m,b.X+.74f,b.Y+.64f,1.35f,true);m.Ox=b.X;m.Oy=b.Y;m.Oz=Landscape.BuildingBase(b.X,b.Y);m.Cylinder(.52f,.45f,.05f,.17f,.13f,Stone,12);m.Cylinder(.52f,.45f,.18f,.13f,.015f,Glass,12);m.Box(.12f,.77f,.2f,.35f,.1f,.04f,Timber);return;}
   if(kind==5&&age==0){m.Cylinder(.5f,.5f,.03f,.3f,.06f,Stone,12);m.Beam(new V3(.27f,.37f,.12f),new V3(.72f,.64f,.12f),.05f,Timber);m.Cone(.5f,.5f,.15f,.11f,.4f,Color.FromArgb(244,155,50),7);m.Cone(.5f,.5f,.15f,.07f,.26f,Color.FromArgb(255,213,107),7);for(int i=0;i<3;i++){double a=i*Math.PI*2/3;m.Beam(new V3(.5f+(float)Math.Cos(a)*.39f,.5f+(float)Math.Sin(a)*.39f,.02f),new V3(.5f,.5f,.85f),.022f,Timber);}return;}
   if(kind==5&&age==7){for(int row=0;row<2;row++)for(int col=0;col<2;col++){float x=.12f+col*.4f,y=.12f+row*.4f;m.Box(x+.14f,y+.12f,.05f,.025f,.025f,.26f,Stone);m.Quad(new V3(x,y,.35f),new V3(x+.32f,y,.35f),new V3(x+.32f,y+.3f,.16f),new V3(x,y+.3f,.16f),Color.FromArgb(36,69,104));for(int i=1;i<4;i++)m.Beam(new V3(x+i*.08f,y,.352f),new V3(x+i*.08f,y+.3f,.162f),.004f,Color.FromArgb(139,176,187));}return;}
   if(age==0&&kind!=0&&kind!=6){for(int i=0;i<4;i++)m.Box(i%2==0?.12f:.82f,i<2?.14f:.8f,.04f,.035f,.035f,.65f,Timber);m.Quad(new V3(.08f,.1f,.85f),new V3(.9f,.1f,.85f),new V3(.9f,.86f,.65f),new V3(.08f,.86f,.65f),Straw);m.Box(.2f,.57f,.05f,.6f,.18f,.21f,Timber);m.Cylinder(.37f,.65f,.26f,.075f,.09f,Brick,8);return;}
   if(age==0){
    Color hide=variant==0?Color.FromArgb(155,130,100):Color.FromArgb(134,116,91);m.Material=7;m.Sphere(.5f,.46f,.1f,.38f,.36f,.69f,hide);
    m.Material=3;for(int i=0;i<9;i++){float a=i*(float)Math.PI*2/9;V3 last=new V3(.5f+(float)Math.Cos(a)*.385f,.46f+(float)Math.Sin(a)*.365f,.045f);for(int j=1;j<=6;j++){float t=j*(float)Math.PI/13;V3 next=new V3(.5f+(float)Math.Cos(a)*.385f*(float)Math.Cos(t),.46f+(float)Math.Sin(a)*.365f*(float)Math.Cos(t),.1f+.695f*(float)Math.Sin(t));m.Taper(last,next,.007f,.006f,Timber,5);last=next;}}
    m.Material=7;m.Sphere(.5f,.797f,.24f,.115f,.014f,.195f,Color.FromArgb(42,36,29));m.Material=3;m.Taper(new V3(.37f,.79f,.05f),new V3(.42f,.795f,.4f),.014f,.012f,Timber,7);m.Taper(new V3(.63f,.79f,.05f),new V3(.58f,.795f,.4f),.014f,.012f,Timber,7);m.Beam(new V3(.42f,.795f,.4f),new V3(.58f,.795f,.4f),.013f,Timber);
    m.Material=2;for(int i=0;i<9;i++){float a=i*(float)Math.PI*2/9;m.LowSphere(.5f+.39f*(float)Math.Cos(a),.46f+.37f*(float)Math.Sin(a),.035f,.05f,.04f,.03f,Tint(Stone,.9f+Noise(i,b.X)*.2f));}
    m.Material=0;Barrel(m,.84f,.7f,.02f,.055f,.12f);return;
   }
   if(age==1){m.Material=4;m.Taper(new V3(.46f,.46f,.05f),new V3(.46f,.46f,.58f),.34f,.31f,Cream,24);m.Material=12;m.Taper(new V3(.46f,.46f,.58f),new V3(.46f,.46f,1.08f),.43f,.018f,Straw,24);m.Material=0;m.Box(.365f,.779f,.055f,.19f,.017f,.35f,Color.FromArgb(67,51,36));for(int i=0;i<14;i++){float a=i*(float)Math.PI/7;m.Beam(new V3(.46f+(float)Math.Cos(a)*.43f,.46f+(float)Math.Sin(a)*.43f,.58f),new V3(.46f+(float)Math.Cos(a)*.03f,.46f+(float)Math.Sin(a)*.03f,1.06f),.005f,Tint(Straw,.85f));}Barrel(m,.82f,.68f,.02f,.055f,.15f);return;}
   if(kind==5&&age==4){m.Cylinder(.49f,.46f,.05f,.29f,1.45f,Cream,14);m.Cone(.49f,.46f,1.5f,.35f,.48f,Slate,14);m.Box(.42f,.735f,.06f,.16f,.02f,.31f,Timber);return;}
   float height=kind==6?(age>=6?2.15f:1.18f):kind==4?1.05f:kind==2&&age==6?1.05f:.87f;height+=(b.Level-1)*.22f;int floors=kind==6?(age>=6?5:2):kind==4?2:1;
   Color wall=age==6?Brick:age==7?Color.FromArgb(192,200,191):Cream,roof=age==2?Straw:age==3?Red:age==4?(variant==0?Red:Slate):Slate;
   m.Box(.11f,.1f,.045f,.74f,.75f,.1f,Stone);m.Box(.15f,.14f,.145f,.65f,.65f,height,wall);Windows(m,height+.145f,age,floors);m.Box(.39f,.795f,.15f,.18f,.028f,.36f,Timber);m.Box(.405f,.827f,.17f,.14f,.025f,.31f,Color.FromArgb(74,58,44));
   if(age==4){for(int i=0;i<4;i++){float x=.15f+i*.217f;m.Box(x,.799f,.145f,.023f,.021f,height,Timber);m.Box(.799f,.14f+i*.217f,.145f,.021f,.023f,height,Timber);}m.Box(.145f,.8f,.17f,.68f,.025f,.035f,Timber);if(floors>1)m.Box(.145f,.8f,.74f,.68f,.025f,.035f,Timber);m.Beam(new V3(.18f,.825f,.2f),new V3(.45f,.825f,.145f+height-.03f),.014f,Timber);m.Beam(new V3(.49f,.825f,.145f+height-.03f),new V3(.77f,.825f,.2f),.014f,Timber);}
   if(age==6){for(float z=.24f;z<height+.1f;z+=.12f){m.Box(.15f,.802f,z,.65f,.008f,.008f,Color.FromArgb(118,91,75));m.Box(.802f,.14f,z,.008f,.65f,.008f,Color.FromArgb(118,91,75));}}
   if(age==7){m.Box(.1f,.09f,height+.145f,.75f,.75f,.08f,Color.FromArgb(204,210,198));m.Box(.28f,.26f,height+.225f,.3f,.24f,.19f,Slate);for(int f=1;f<floors;f++)m.Box(.11f,.81f,.15f+f*height/floors,.7f,.12f,.035f,wall);}
   else if(age==3||age==5&&variant==1)m.HipRoof(.1f,.09f,height+.145f,.75f,.75f,age==3?.28f:.4f,roof);else m.Roof(.13f,.12f,height+.145f,.7f,.7f,age==2?.48f:.4f,roof);
   if((age>=4&&age<7)||kind==2){float z=height+.3f;m.Box(.57f,.24f,z,.14f,.16f,.47f,age>=4?Brick:Stone);m.Box(.55f,.22f,z+.45f,.18f,.2f,.04f,Stone);m.Box(.59f,.26f,z+.49f,.1f,.12f,.004f,Color.FromArgb(37,41,38));}
   if(kind==1){for(int i=0;i<6;i++){float x=.13f+i*.12f;m.Quad(new V3(x,.62f,.69f),new V3(x+.12f,.62f,.69f),new V3(x+.12f,.97f,.53f),new V3(x,.97f,.53f),i%2==0?Color.FromArgb(94,127,109):Cream);}m.Box(.15f,.88f,.1f,.62f,.15f,.23f,Timber);m.Box(.14f,.94f,.1f,.025f,.025f,.44f,Timber);m.Box(.82f,.94f,.1f,.025f,.025f,.44f,Timber);}
   if(kind==4&&age!=7){m.Box(.4f,.33f,height+.3f,.22f,.24f,.6f,wall);m.Roof(.4f,.33f,height+.9f,.22f,.24f,.23f,roof);}
   if(age==3&&kind==4)for(int i=0;i<4;i++)m.Cylinder(.21f+i*.17f,.93f,.15f,.028f,.62f,Cream,8);
   ArchitectureDetails(m,b,age,height,wall,roof);Barrel(m,.88f,.68f,.025f,.063f,.17f);
  }
  static void ArchitectureDetails(Mesh m,Building b,int age,float height,Color wall,Color roof){
   // Uneven masonry, deep window reveals, porches and roof furniture give scale.
   for(int i=0;i<6;i++){float x=.13f+i*.117f;m.Box(x,.807f,.045f,.105f,.025f,.075f,Tint(Stone,.85f+Noise(i,b.Y)*.25f));m.Box(.807f,x,.045f,.025f,.105f,.075f,Tint(Stone,.9f+Noise(b.X,i)*.2f));}
   if(age<7){
    for(int i=0;i<2;i++){float x=.21f+i*.38f;m.Box(x-.014f,.827f,.21f,.018f,.018f,.22f,Timber);m.Box(x+.16f,.827f,.21f,.018f,.018f,.22f,Timber);m.Box(x-.025f,.816f,.43f,.21f,.05f,.028f,Stone);
     if(age==4||age==5){m.Box(x-.075f,.82f,.22f,.055f,.018f,.19f,Tint(Timber,1.2f));m.Box(x+.18f,.82f,.22f,.055f,.018f,.19f,Tint(Timber,1.15f));for(int j=0;j<3;j++)m.Box(x-.075f,.844f,.25f+j*.047f,.055f,.007f,.007f,Timber);}
    }
    if(b.Kind==0||b.Kind==6){
     m.Box(.35f,.825f,.025f,.29f,.13f,.045f,Stone);m.Box(.38f,.845f,.07f,.23f,.09f,.032f,Stone);
     if(age>=4){m.Taper(new V3(.34f,.93f,.04f),new V3(.34f,.93f,.57f),.014f,.013f,Timber,8);m.Taper(new V3(.65f,.93f,.04f),new V3(.65f,.93f,.57f),.014f,.013f,Timber,8);m.Quad(new V3(.3f,.79f,.65f),new V3(.69f,.79f,.65f),new V3(.69f,.98f,.55f),new V3(.3f,.98f,.55f),roof);}
    }
    if(age>=4&&b.Kind!=2){float x=b.Kind==6?.25f:.53f;m.Box(x,.23f,height+.32f,.105f,.12f,.29f,Brick);m.Box(x-.012f,.218f,height+.6f,.13f,.144f,.025f,Stone);m.Box(x+.016f,.249f,height+.626f,.07f,.075f,.003f,Color.FromArgb(38,35,31));}
    if(age>=4&&b.Level>=2){float z=height+.27f;m.Box(.28f,.62f,z,.18f,.17f,.16f,wall);m.Box(.314f,.799f,z+.025f,.1f,.012f,.1f,Glass);m.Roof(.265f,.605f,z+.16f,.21f,.2f,.12f,roof);}
    if(age==3){for(int i=0;i<2;i++)m.Taper(new V3(.33f+i*.32f,.91f,.05f),new V3(.33f+i*.32f,.91f,.59f),.024f,.019f,Cream,12);m.Box(.28f,.85f,.59f,.43f,.1f,.04f,Cream);}
   }else{
    for(float z=.65f;z<height;z+=.5f){m.Box(.14f,.81f,z,.66f,.11f,.023f,Cream);m.Beam(new V3(.16f,.91f,z+.03f),new V3(.78f,.91f,z+.03f),.008f,Slate);m.Beam(new V3(.16f,.91f,z+.18f),new V3(.78f,.91f,z+.18f),.006f,Slate);for(int i=0;i<5;i++)m.Beam(new V3(.17f+i*.15f,.91f,z+.02f),new V3(.17f+i*.15f,.91f,z+.18f),.004f,Slate);}
    m.Box(.67f,.19f,height+.23f,.11f,.21f,.1f,Slate);for(int i=0;i<5;i++)m.Box(.675f,.2f+i*.036f,height+.335f,.1f,.012f,.004f,Color.FromArgb(139,147,144));
   }
   m.Material=0;
  }
  static readonly float[] TorsoZ={.255f,.29f,.335f,.395f,.425f,.445f};
  static readonly float[] TorsoW={.052f,.059f,.049f,.073f,.072f,.024f};
  static readonly float[] TorsoD={.033f,.036f,.031f,.042f,.036f,.022f};
  static readonly Color[] SkinTones={Color.FromArgb(204,162,126),Color.FromArgb(156,109,78),Color.FromArgb(224,186,151),Color.FromArgb(111,77,58)};
  static readonly Color[] Garments={Color.FromArgb(105,121,97),Color.FromArgb(124,77,62),Color.FromArgb(91,111,129),Color.FromArgb(158,140,108),Color.FromArgb(95,87,108)};
  static void PersonRound(Mesh m,bool detailed,float x,float y,float z,float rx,float ry,float rz,Color c){if(detailed)m.Sphere(x,y,z,rx,ry,rz,c);else m.LowSphere(x,y,z,rx,ry,rz,c);}
  public static void Resident(Mesh m,AmbientActor a,int age,bool detailed=false){
   bool moving=a.Pause<=0&&a.RouteIndex<a.Route.Count;float gait=moving?(float)Math.Sin(a.Phase):0,bob=moving?(float)Math.Abs(Math.Sin(a.Phase))*.005f:0;
   m.Ox=a.X;m.Oy=a.Y;m.Oz=Landscape.Height(a.X,a.Y)+bob;m.Angle=(float)Math.Atan2(a.DirectionY,a.DirectionX)-1.57f;
   Color skin=SkinTones[a.Id%SkinTones.Length],hair=a.Id%3==0?Color.FromArgb(66,43,30):a.Id%3==1?Color.FromArgb(93,70,46):Color.FromArgb(43,38,33),cloth=age<2?Color.FromArgb(146,121,87):age==3?Cream:Garments[a.Id%Garments.Length],pants=age<2?Color.FromArgb(119,94,69):age==6?Color.FromArgb(65,72,77):Color.FromArgb(89,85,72);
   m.Material=7;m.Body(TorsoZ,TorsoW,TorsoD,cloth);
   // A shaped pelvis, fitted waist and broad shoulders replace the thin tube torso.
   PersonRound(m,detailed,0,0,.267f,.059f,.035f,.037f,pants);m.Body(new float[]{.307f,.319f},new float[]{.052f,.051f},new float[]{.034f,.033f},Color.FromArgb(75,56,39));
   if(age<=5&&a.Id%3==0){m.Body(new float[]{.2f,.26f,.31f},new float[]{.074f,.06f,.053f},new float[]{.045f,.04f,.034f},Tint(cloth,.86f));}
   if(a.Id%4==1&&age<7){m.Box(-.043f,.038f,.24f,.086f,.006f,.12f,Color.FromArgb(155,137,103));m.Beam(new V3(-.04f,.044f,.39f),new V3(-.035f,.044f,.31f),.005f,Timber);}
   for(int i=0;i<2;i++){
    float side=i==0?-1:1,swing=side*gait;
    V3 hip=new V3(side*.034f,0,.268f),knee=new V3(side*.037f,swing*.035f,.151f+Math.Max(0,swing)*.013f),ankle=new V3(side*.039f,swing*.069f,.042f+Math.Max(0,swing)*.015f);
    m.Material=7;m.Taper(hip,knee,.03f,.024f,pants,8);PersonRound(m,detailed,knee.X,knee.Y,knee.Z,.024f,.024f,.025f,pants);m.Taper(knee,ankle,.022f,.015f,pants,8);
    m.Material=age<2?8:3;PersonRound(m,detailed,ankle.X,ankle.Y+.017f,ankle.Z-.019f,.022f,.041f,.018f,age<2?skin:Color.FromArgb(70,53,41));
    V3 shoulder=new V3(side*.075f,0,.408f),elbow=new V3(side*.091f,-swing*.038f,.339f),wrist=new V3(side*.09f,-swing*.063f,.275f);
    m.Material=7;PersonRound(m,detailed,shoulder.X,shoulder.Y,shoulder.Z,.028f,.031f,.036f,cloth);m.Taper(shoulder,elbow,.026f,.02f,cloth,8);
    m.Material=age<6?8:7;m.Taper(elbow,wrist,.02f,.014f,age<6?skin:cloth,8);m.Material=8;PersonRound(m,detailed,wrist.X,wrist.Y+.003f,wrist.Z-.012f,.016f,.018f,.022f,skin);
   }
   m.Material=8;m.Taper(new V3(0,0,.438f),new V3(0,0,.469f),.021f,.022f,skin,10);if(detailed)m.Sphere(0,.002f,.492f,.036f,.033f,.046f,skin);else PersonRound(m,detailed,0,.002f,.492f,.036f,.033f,.046f,skin);
   if(detailed){PersonRound(m,detailed,-.036f,0,.49f,.006f,.009f,.011f,skin);PersonRound(m,detailed,.036f,0,.49f,.006f,.009f,.011f,skin);PersonRound(m,detailed,0,.034f,.491f,.007f,.012f,.01f,skin);}
   m.Material=7;PersonRound(m,detailed,0,-.007f,.521f,.037f,.032f,.021f,hair);if(a.Id%3==1)PersonRound(m,detailed,0,-.026f,.489f,.03f,.014f,.036f,hair);
   if(detailed){Color eyes=Color.FromArgb(48,43,37);PersonRound(m,detailed,-.014f,.031f,.503f,.003f,.003f,.003f,eyes);PersonRound(m,detailed,.014f,.031f,.503f,.003f,.003f,.003f,eyes);}
   if(age==4&&a.Id%2==0){PersonRound(m,detailed,0,-.003f,.529f,.041f,.039f,.017f,cloth);m.Taper(new V3(0,-.003f,.531f),new V3(.01f,-.009f,.563f),.035f,.012f,cloth,10);}
   if(age==5&&a.Id%2==0){m.Cylinder(0,0,.528f,.057f,.006f,Timber,16);m.Taper(new V3(0,0,.53f),new V3(0,0,.565f),.034f,.031f,Timber,12);}
   if(age==6&&a.Id%2==0){PersonRound(m,detailed,0,0,.535f,.041f,.039f,.017f,Slate);PersonRound(m,detailed,0,.032f,.53f,.035f,.025f,.004f,Slate);}
   if(age==3)m.Beam(new V3(-.055f,.043f,.4f),new V3(.047f,.04f,.275f),.007f,Red);
   if(age==7&&a.Id%3==1){PersonRound(m,detailed,0,-.055f,.355f,.045f,.025f,.062f,Color.FromArgb(64,75,85));m.Beam(new V3(-.055f,0,.42f),new V3(-.035f,.04f,.32f),.004f,Slate);}
   m.Material=0;m.Oz=0;
  }
  public static void Animal(Mesh m,AmbientActor a){
   m.Ox=a.X;m.Oy=a.Y;m.Oz=Landscape.Height(a.X,a.Y);m.Angle=(float)Math.Atan2(a.DirectionY,a.DirectionX)-1.57f;m.Material=7;
   bool duck=a.Kind==AmbientKind.Duck,rabbit=a.Kind==AmbientKind.Rabbit,deer=a.Kind==AmbientKind.Deer,goat=a.Kind==AmbientKind.Goat;Color fur=duck?Color.FromArgb(143,130,99):goat?Color.FromArgb(192,185,161):rabbit?Color.FromArgb(139,125,105):Color.FromArgb(144,102,67);
   float body=duck?.065f:rabbit?.09f:.23f;
   if(duck){m.Oz=Landscape.WaterLevel;m.LowSphere(0,0,.06f,.075f,.135f,.065f,fur);m.Taper(new V3(0,.08f,.09f),new V3(0,.13f,.19f),.03f,.025f,Color.FromArgb(69,94,64),8);m.LowSphere(0,.14f,.19f,.035f,.039f,.034f,Color.FromArgb(54,85,58));m.LowSphere(0,.184f,.18f,.02f,.03f,.008f,Straw);m.LowSphere(-.045f,-.015f,.09f,.035f,.08f,.025f,Color.FromArgb(117,108,88));}
   else{
    m.LowSphere(0,0,body,rabbit?.07f:.077f,rabbit?.12f:.175f,rabbit?.075f:.087f,fur);
    V3 neck=new V3(0,.17f,body+(rabbit?.04f:.14f));m.Taper(new V3(0,.1f,body+.01f),neck,rabbit?.035f:.043f,.028f,fur,8);m.LowSphere(0,neck.Y+.018f,neck.Z,.037f,.06f,.044f,fur);m.LowSphere(0,neck.Y+.063f,neck.Z-.014f,.028f,.033f,.022f,Tint(fur,.82f));m.LowSphere(0,neck.Y+.085f,neck.Z-.013f,.018f,.008f,.012f,Color.FromArgb(55,47,40));
    for(int i=0;i<4;i++){float x=i%2==0?-.048f:.048f,y=i<2?-.11f:.1f;bool moving=a.Pause<=0;float swing=moving?(float)Math.Sin(a.Phase+(i%2)*Math.PI)*.035f:0;V3 knee=new V3(x,y+swing*.4f,body*.45f),foot=new V3(x,y+swing,.018f);m.Taper(new V3(x,y,body),knee,.019f,.012f,fur,7);m.Taper(knee,foot,.011f,.007f,fur,6);m.LowSphere(foot.X,foot.Y+.008f,.015f,.012f,.019f,.012f,Color.FromArgb(64,54,44));}
    for(int side=-1;side<=1;side+=2){m.LowSphere(side*.032f,neck.Y-.006f,neck.Z+.048f,rabbit?.012f:.016f,rabbit?.015f:.025f,rabbit?.073f:.028f,fur);m.LowSphere(side*.033f,neck.Y+.043f,neck.Z+.013f,.005f,.006f,.006f,Color.FromArgb(37,33,28));if(goat||deer){V3 root=new V3(side*.022f,neck.Y-.018f,neck.Z+.032f),tip=new V3(side*.038f,neck.Y-.045f,neck.Z+(deer?.14f:.095f));m.Taper(root,tip,.009f,.002f,goat?Stone:Timber,6);if(deer)m.Taper(root+(tip-root)*.5f,new V3(side*.07f,neck.Y-.01f,neck.Z+.13f),.005f,.001f,Timber,5);}}
    m.Taper(new V3(0,-.14f,body+.025f),new V3(0,-.2f,body+(rabbit?.03f:.08f)),.017f,.009f,fur,7);
   }m.Oz=0;m.Material=0;
  }
 }
}
