using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public static partial class Models {
  public static void Tree(Mesh m,float x,float y,float h,bool broadleaf) {
   m.Ox=x;m.Oy=y;m.Oz=Landscape.Height(x,y);m.Angle=0;
   float seed=Noise(x,y),lean=(seed-.5f)*.17f;
   bool deciduous=broadleaf||seed>.46f;
   Color bark=Tint(Timber,.73f+seed*.24f);
   m.Material=3;
   V3 fork=new V3(lean*.6f,.015f,h*.48f),tip=new V3(lean,.025f,h*.94f);
   m.Taper(new V3(0,0,0),fork,.06f,.027f,bark,10);
   m.Taper(fork,tip,.027f,.006f,bark,8);
   for(int i=0;i<5;i++) {
    float a=i*2.4f+seed;
    m.Taper(new V3((float)Math.Cos(a)*.14f,(float)Math.Sin(a)*.14f,.012f),
     new V3(0,0,h*.13f),.013f,.035f,bark,6);
   }
   if(deciduous) {
    // Separate branch tips leave gaps through the crown rather than one solid ball.
    for(int branch=0;branch<7;branch++) {
     float angle=branch*2.39996f+seed*6,radius=h*(.14f+Noise(branch,seed)*.12f);
     float z=h*(.57f+Noise(seed,branch)*.34f);
     V3 end=new V3(lean+(float)Math.Cos(angle)*radius,(float)Math.Sin(angle)*radius,z);
     V3 elbow=fork+(end-fork)*.55f+new V3(0,0,h*.06f);
     m.Material=3;m.Taper(fork,elbow,.018f,.011f,bark,7);m.Taper(elbow,end,.011f,.003f,bark,6);
     Color leaves=Color.FromArgb(67+(int)(seed*16),89+branch%3*8,48+(int)(seed*12));
     for(int twig=0;twig<2;twig++) {
      float a=angle+twig*1.9f;
      V3 crown=end+new V3((float)Math.Cos(a)*h*.045f,(float)Math.Sin(a)*h*.045f,twig*h*.055f);
      m.Material=6;m.LeafCluster(crown,h*.145f,h*.13f,h*.15f,leaves,seed*9+branch*3+twig);
     }
    }
   } else {
    // Tapering whorls and flat sprays replace stacked green ellipsoids.
    for(int whorl=0;whorl<8;whorl++) {
     float z=h*(.25f+whorl*.085f),radius=h*(.26f-whorl*.028f);
     for(int branch=0;branch<5;branch++) {
      float angle=branch*(float)Math.PI*.4f+whorl*.73f+seed*6;
      V3 direction=new V3((float)Math.Cos(angle),(float)Math.Sin(angle),0);
      V3 side=new V3(-direction.Y,direction.X,0);
      V3 root=new V3(lean*z/h,0,z),end=root+direction*radius+new V3(0,0,-h*.045f);
      m.Material=3;m.Taper(root,end,.012f,.002f,bark,5);
      m.Material=6;
      Color needles=Color.FromArgb(49+whorl*2,76+whorl*2,53+whorl);
      for(int spray=0;spray<3;spray++) {
       V3 center=root+(end-root)*(.3f+spray*.24f);
       float spread=radius*(.38f-spray*.08f);
       V3 point=center+direction*(radius*.35f)+new V3(0,0,h*.035f);
       m.Tri(center-side*spread,point,center+side*spread,needles);
       m.Tri(center-side*spread+new V3(0,0,.022f),point,center+side*spread-new V3(0,0,.022f),Tint(needles,1.12f));
      }
     }
    }
    m.Material=6;m.LeafCluster(tip,h*.035f,h*.035f,h*.11f,Color.FromArgb(66,90,58),seed);
   }
   m.Material=0;
  }
 }
}
