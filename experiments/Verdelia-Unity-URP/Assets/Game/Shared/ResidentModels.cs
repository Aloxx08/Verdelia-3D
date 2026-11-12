using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public static partial class Models {
  static readonly float[] TorsoZ={.258f,.282f,.31f,.348f,.384f,.413f,.429f,.443f};
  static readonly float[] TorsoW={.051f,.056f,.049f,.053f,.067f,.07f,.056f,.022f};
  static readonly float[] TorsoD={.032f,.034f,.03f,.033f,.039f,.037f,.029f,.019f};
  static readonly float[] HeadZ={.455f,.465f,.478f,.494f,.51f,.524f,.533f,.537f};
  static readonly float[] HeadW={.012f,.021f,.029f,.031f,.03f,.026f,.017f,.001f};
  static readonly float[] HeadD={.015f,.021f,.025f,.028f,.029f,.025f,.017f,.001f};
  static readonly float[] BeltZ={.303f,.314f},BeltW={.053f,.052f},BeltD={.035f,.034f};
  static readonly float[] SkirtZ={.204f,.257f,.31f},SkirtW={.067f,.059f,.051f},SkirtD={.043f,.038f,.032f};
  static readonly Color[] SkinTones={Color.FromArgb(202,160,124),Color.FromArgb(157,112,82),Color.FromArgb(221,181,146),Color.FromArgb(113,79,61)};
  static readonly Color[] Garments={Color.FromArgb(112,120,101),Color.FromArgb(127,91,77),Color.FromArgb(91,109,121),Color.FromArgb(158,143,119),Color.FromArgb(108,100,113)};

  static void PersonRound(Mesh m,bool detailed,float x,float y,float z,float rx,float ry,float rz,Color color) {
   if(detailed)m.MediumSphere(x,y,z,rx,ry,rz,color);
   else m.LowSphere(x,y,z,rx,ry,rz,color);
  }

  internal static void ResidentUncached(Mesh m,AmbientActor actor,int age,bool detailed=false,PorterPose porter=null) {
   bool moving=actor.ConstructionWalking||(actor.Pause<=0&&actor.RouteIndex<actor.Route.Count);
   float gait=moving?(float)Math.Sin(actor.Phase):0;
   if(porter!=null)gait*=porter.Motion;
   float bob=moving?(float)Math.Abs(Math.Sin(actor.Phase))*.004f:0;
   m.Ox=actor.X;m.Oy=actor.Y;m.Oz=Landscape.Height(actor.X,actor.Y)+bob*(porter==null?1:porter.Motion);
   m.Angle=(float)Math.Atan2(actor.DirectionY,actor.DirectionX)-1.57f;
   Color skin=SkinTones[actor.Id%SkinTones.Length];
   Color hair=actor.Id%3==0?Color.FromArgb(63,46,33):actor.Id%3==1?Color.FromArgb(88,69,49):Color.FromArgb(44,40,36);
   Color cloth=age<2?Color.FromArgb(151,132,104):age==3?Cream:Garments[actor.Id%Garments.Length];
   Color pants=age<2?Color.FromArgb(121,105,85):age==6?Color.FromArgb(71,76,78):Color.FromArgb(90,88,77);
   int sides=detailed?12:8;
   m.Material=7;m.Body(TorsoZ,TorsoW,TorsoD,cloth,detailed?16:10);
   PersonRound(m,detailed,0,0,.265f,.054f,.033f,.03f,pants);
   m.Body(BeltZ,BeltW,BeltD,Color.FromArgb(77,62,47));
   if(age<=5&&actor.Id%3==0)m.Body(SkirtZ,SkirtW,SkirtD,Tint(cloth,.94f));

   for(int i=0;i<2;i++) {
    float side=i==0?-1:1,swing=side*gait;
    V3 hip=new V3(side*.03f,0,.265f);
    V3 knee=new V3(side*.033f,swing*.034f,.15f+Math.Max(0,swing)*.012f);
    V3 ankle=new V3(side*.035f,swing*.066f,.04f+Math.Max(0,swing)*.014f);
    m.Material=7;
    if(porter!=null){float lift=(float)Math.Max(0,side*Math.Cos(actor.Phase))*porter.Motion;ankle.Y=swing*(.089f-.022f*porter.Load);ankle.Z=.04f+.034f*lift;knee.Y=.016f+ankle.Y*.48f+.021f*lift;knee.Z=.147f+.018f*lift;}
    m.Taper(hip,knee,.027f,.021f,pants,sides);
    PersonRound(m,detailed,knee.X,knee.Y,knee.Z,.022f,.024f,.026f,pants);
    m.Taper(knee,ankle,.02f,.013f,pants,sides);
    m.Material=age<2?8:7;
    PersonRound(m,detailed,ankle.X,ankle.Y+.017f,ankle.Z-.019f,.021f,.037f,.018f,age<2?skin:Color.FromArgb(66,55,44));
    if(detailed&&age>=2) {
     m.Material=2;
     m.Box(ankle.X-.018f,ankle.Y+.002f,ankle.Z-.031f,.036f,.042f,.004f,Color.FromArgb(43,40,36));
    }
    V3 shoulder=new V3(side*.063f,0,.409f);
    V3 elbow=new V3(side*.083f,.009f-swing*.035f,.337f);
    V3 wrist=new V3(side*.073f,.026f-swing*.06f,.276f);
    if(porter!=null)porter.Arms(side,ref elbow,ref wrist);
    if(actor.Working){float stroke=(float)(.5+.5*Math.Sin(actor.Phase));elbow=new V3(side*.08f,.08f,.38f+stroke*.06f);wrist=new V3(side*.06f,.16f,.31f+stroke*.23f);if(i==1){m.Material=3;m.Beam(wrist,wrist+new V3(0,.07f,.06f),.009f,Timber);m.Material=2;m.Box(wrist.X-.035f,wrist.Y+.055f,wrist.Z+.045f,.07f,.035f,.035f,Stone);}}
    m.Material=7;
    PersonRound(m,detailed,shoulder.X,shoulder.Y,shoulder.Z,.022f,.027f,.028f,cloth);
    m.Taper(shoulder,elbow,.024f,.017f,cloth,sides);
    PersonRound(m,detailed,elbow.X,elbow.Y,elbow.Z,.017f,.018f,.019f,cloth);
    bool longSleeve=age>=4||actor.Id%3==1;
    m.Material=longSleeve?7:8;
    m.Taper(elbow,wrist,.017f,.011f,longSleeve?cloth:skin,sides);
    if(detailed&&longSleeve)m.Taper(wrist,wrist+(elbow-wrist)*.1f,.012f,.013f,Tint(cloth,.8f),sides);
    m.Material=8;
    PersonRound(m,detailed,wrist.X,wrist.Y+.004f,wrist.Z-.012f,.012f,.014f,.019f,skin);
    if(detailed) {
     for(int finger=0;finger<3;finger++) {
      float x=wrist.X+(finger-1)*.005f;
      m.Taper(new V3(x,wrist.Y+.01f,wrist.Z-.019f),new V3(x,wrist.Y+.013f,wrist.Z-.032f),.0032f,.0025f,skin,5);
     }
     m.Taper(wrist+new V3(-side*.009f,.009f,-.004f),wrist+new V3(-side*.016f,.018f,-.016f),.004f,.003f,skin,6);
    }
   }
   m.Material=8;
   m.Taper(new V3(0,0,.436f),new V3(0,0,.466f),.017f,.018f,skin,sides);
   m.Body(HeadZ,HeadW,HeadD,skin,detailed?18:10);
   if(detailed)FaceDetails(m,skin,hair);
   m.Material=7;
   PersonRound(m,detailed,0,-.003f,.526f,.0285f,.027f,.012f,hair);
   PersonRound(m,detailed,0,-.022f,.503f,.026f,.009f,.026f,hair);
   if(actor.Id%3==1)PersonRound(m,detailed,0,-.025f,.477f,.024f,.011f,.03f,hair);
   if(age==4&&actor.Id%2==0) {
    PersonRound(m,detailed,0,-.003f,.531f,.034f,.033f,.012f,cloth);
    m.Taper(new V3(0,-.003f,.533f),new V3(.007f,-.01f,.559f),.029f,.006f,cloth,sides);
   }
   if(age==5&&actor.Id%2==0) {
    m.Cylinder(0,0,.529f,.047f,.005f,Timber,16);
    m.Taper(new V3(0,0,.531f),new V3(0,0,.559f),.029f,.026f,Timber,12);
   }
   if(age==6&&actor.Id%2==0) {
    PersonRound(m,detailed,0,0,.533f,.033f,.032f,.012f,Slate);
    PersonRound(m,detailed,0,.027f,.529f,.027f,.018f,.003f,Slate);
   }
   if(detailed)GarmentDetails(m,actor.Id,age,cloth,hair);
   if(age==3)m.Beam(new V3(-.047f,.037f,.408f),new V3(.043f,.035f,.277f),.005f,Red);
   if(age==7&&actor.Id%3==1) {
    m.Material=7;PersonRound(m,detailed,0,-.05f,.355f,.038f,.023f,.055f,Color.FromArgb(66,76,82));
    m.Beam(new V3(-.05f,0,.42f),new V3(-.032f,.037f,.32f),.003f,Slate);
   }
   m.Material=0;m.Oz=0;
  }

  static void FaceDetails(Mesh m,Color skin,Color hair) {
   m.Material=8;
   PersonRound(m,true,-.031f,0,.49f,.0045f,.007f,.009f,skin);
   PersonRound(m,true,.031f,0,.49f,.0045f,.007f,.009f,skin);
   // Nose bridge, tip and chin follow the face instead of a sphere glued to it.
   V3 a=new V3(-.004f,.026f,.505f),b=new V3(.004f,.026f,.505f),tip=new V3(0,.039f,.484f);
   m.Tri(a,b,tip,skin);m.Tri(a,tip,new V3(-.005f,.026f,.48f),Tint(skin,.92f));
   m.Tri(b,new V3(.005f,.026f,.48f),tip,Tint(skin,.96f));
   for(int side=-1;side<=1;side+=2) {
    float x=side*.012f;
    PersonRound(m,true,x,.0265f,.5f,.005f,.002f,.0024f,Tint(skin,.74f));
    PersonRound(m,true,x,.028f,.5f,.0035f,.0014f,.0017f,Color.FromArgb(184,177,159));
    PersonRound(m,true,x,.029f,.5f,.0016f,.001f,.0016f,Color.FromArgb(53,48,40));
    m.Material=7;m.Beam(new V3(x-.005f,.027f,.507f),new V3(x+.004f,.028f,.508f),.0013f,hair);
    m.Material=8;
   }
   m.Beam(new V3(-.007f,.024f,.473f),new V3(.007f,.024f,.473f),.0015f,Tint(skin,.7f));
  }

  static void GarmentDetails(Mesh m,int id,int age,Color cloth,Color hair) {
   m.Material=7;
   Color seam=Tint(cloth,.78f);
   m.Beam(new V3(-.027f,.025f,.435f),new V3(0,.039f,.413f),.0025f,seam);
   m.Beam(new V3(.027f,.025f,.435f),new V3(0,.039f,.413f),.0025f,seam);
   for(int i=0;i<3;i++) {
    float x=-.027f+i*.026f;
    m.Beam(new V3(x,.034f,.285f),new V3(x*.85f,.033f,.301f),.0015f,seam);
   }
   if(age>=4)for(int button=0;button<4;button++) {
    float z=.338f+button*.021f;
    PersonRound(m,true,0,.04f,z,.002f,.002f,.002f,Color.FromArgb(77,70,56));
   }
   if(age<6&&id%4==1) {
    m.Box(-.041f,.037f,.239f,.082f,.006f,.09f,Color.FromArgb(161,146,120));
    m.Beam(new V3(-.04f,.04f,.41f),new V3(-.033f,.041f,.313f),.003f,Timber);
   }
   m.Material=2;m.Box(-.008f,.033f,.304f,.016f,.004f,.011f,Color.FromArgb(138,122,88));
  }
 }
}

