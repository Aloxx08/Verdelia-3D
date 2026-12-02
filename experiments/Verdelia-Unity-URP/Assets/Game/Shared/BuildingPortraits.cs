using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  readonly Dictionary<int,Bitmap> portraits=new Dictionary<int,Bitmap>();
  sealed class PortraitTriangle {
   public PointF A,B,C;public float Depth;public Color Color;
  }

  void DrawPortrait(Graphics g,int kind,int era,int level,RectangleF rect) {
   if(atlasArt!=null&&level==1){DrawAtlasBuilding(g,kind,era,rect);return;}
   int key=era*1000+kind*10+level;Bitmap portrait;
   if(!portraits.TryGetValue(key,out portrait)) {
    portrait=CreatePortrait(kind,era,level);
    if(portraits.Count>=64) {
     int oldest=0;foreach(int entry in portraits.Keys){oldest=entry;break;}
     portraits[oldest].Dispose();portraits.Remove(oldest);
    }
    portraits.Add(key,portrait);
   }
   float scale=Math.Min(rect.Width/portrait.Width,rect.Height/portrait.Height);
   g.DrawImage(portrait,new RectangleF(rect.X+(rect.Width-portrait.Width*scale)/2,rect.Y+(rect.Height-portrait.Height*scale)/2,portrait.Width*scale,portrait.Height*scale));
  }

  static readonly Color[] PortraitColors={
   Color.FromArgb(106,126,137),Color.FromArgb(151,119,64),Color.FromArgb(146,84,59),
   Color.FromArgb(81,125,80),Color.FromArgb(105,99,149),Color.FromArgb(162,118,56),
   Color.FromArgb(101,121,150),Color.FromArgb(94,122,76),Color.FromArgb(125,131,140),
   Color.FromArgb(154,139,66),Color.FromArgb(67,120,140),Color.FromArgb(69,140,137),
   Color.FromArgb(162,133,76),Color.FromArgb(116,142,156)
  };

  static Bitmap CreatePortrait(int kind,int era,int level) {
   Mesh mesh=new Mesh();Models.Building(mesh,new Building(kind,11,11){Era=era,Level=level},era);
   float[] data=mesh.Data();List<PortraitTriangle> triangles=new List<PortraitTriangle>(data.Length/33);
   float minX=float.MaxValue,minY=float.MaxValue,maxX=float.MinValue,maxY=float.MinValue;
   V3 light=new V3(-.3f,-.45f,.85f).Unit;
   for(int i=0;i<data.Length;i+=33) {
    PointF[] points=new PointF[3];float depth=0;
    for(int vertex=0;vertex<3;vertex++) {
     int index=i+vertex*11;float x=data[index]-11.5f,y=data[index+1]-11.5f,z=data[index+2];
     points[vertex]=new PointF((x-y)*.86f,(x+y)*.43f-z);
     minX=Math.Min(minX,points[vertex].X);maxX=Math.Max(maxX,points[vertex].X);
     minY=Math.Min(minY,points[vertex].Y);maxY=Math.Max(maxY,points[vertex].Y);
     depth+=x+y+z*.8f;
    }
    float shade=.74f+.26f*Math.Max(0,data[i+3]*light.X+data[i+4]*light.Y+data[i+5]*light.Z);
    Color color=Color.FromArgb((int)(data[i+6]*255*shade),(int)(data[i+7]*255*shade),(int)(data[i+8]*255*shade));
    triangles.Add(new PortraitTriangle(){A=points[0],B=points[1],C=points[2],Depth=depth,Color=color});
   }
   triangles.Sort(delegate(PortraitTriangle a,PortraitTriangle b){return a.Depth.CompareTo(b.Depth);});
   Bitmap image=new Bitmap(224,224);
   using(Graphics g=Graphics.FromImage(image)) {
    g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
    using(Brush sky=new LinearGradientBrush(new Rectangle(0,0,112,112),PortraitColors[kind],Color.FromArgb(24,29,33),90))g.FillRectangle(sky,0,0,112,112);
    using(Brush shadow=new SolidBrush(Color.FromArgb(100,8,9,7)))g.FillEllipse(shadow,13,84,86,17);
    float scale=Math.Min(100/Math.Max(.1f,maxX-minX),95/Math.Max(.1f,maxY-minY));
    float ox=(112-(maxX-minX)*scale)*.5f,oy=(108-(maxY-minY)*scale)*.5f;
    PointF[] polygon=new PointF[3];
    foreach(PortraitTriangle triangle in triangles) {
     polygon[0]=new PointF(ox+(triangle.A.X-minX)*scale,oy+(triangle.A.Y-minY)*scale);
     polygon[1]=new PointF(ox+(triangle.B.X-minX)*scale,oy+(triangle.B.Y-minY)*scale);
     polygon[2]=new PointF(ox+(triangle.C.X-minX)*scale,oy+(triangle.C.Y-minY)*scale);
     using(Brush brush=new SolidBrush(triangle.Color))g.FillPolygon(brush,polygon);
    }
    // A distinct profession seal keeps related building silhouettes identifiable.
    using(Brush seal=new SolidBrush(Color.FromArgb(235,22,26,29)))g.FillEllipse(seal,73,73,36,36);
    using(Pen ring=new Pen(PortraitColors[kind],2))g.DrawEllipse(ring,73,73,36,36);
    DrawBuildingIcon(g,kind,new RectangleF(78,78,26,26),true,true);
    using(Pen highlight=new Pen(Color.FromArgb(100,255,239,193)))g.DrawRectangle(highlight,3,3,105,105);
    using(Pen border=new Pen(Color.FromArgb(151,126,78)))g.DrawRectangle(border,.5f,.5f,111,111);
   }
   return image;
  }

  void DisposePortraits(){foreach(Bitmap image in portraits.Values)image.Dispose();portraits.Clear();}
 }
}
