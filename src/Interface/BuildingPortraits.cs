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
   int key=era*1000+kind*10+level;Bitmap portrait;
   if(!portraits.TryGetValue(key,out portrait)) {
    portrait=CreatePortrait(kind,era,level);
    if(portraits.Count>=64) {
     int oldest=0;foreach(int entry in portraits.Keys){oldest=entry;break;}
     portraits[oldest].Dispose();portraits.Remove(oldest);
    }
    portraits.Add(key,portrait);
   }
   g.DrawImage(portrait,rect);
  }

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
    float shade=.68f+.32f*Math.Max(0,data[i+3]*light.X+data[i+4]*light.Y+data[i+5]*light.Z);
    Color color=Color.FromArgb((int)(data[i+6]*255*shade),(int)(data[i+7]*255*shade),(int)(data[i+8]*255*shade));
    triangles.Add(new PortraitTriangle(){A=points[0],B=points[1],C=points[2],Depth=depth,Color=color});
   }
   triangles.Sort(delegate(PortraitTriangle a,PortraitTriangle b){return a.Depth.CompareTo(b.Depth);});
   Bitmap image=new Bitmap(112,112);
   using(Graphics g=Graphics.FromImage(image)) {
    g.SmoothingMode=SmoothingMode.AntiAlias;
    using(Brush sky=new LinearGradientBrush(new Rectangle(0,0,112,112),Color.FromArgb(79,84,74),Color.FromArgb(29,34,29),90))g.FillRectangle(sky,0,0,112,112);
    using(Brush shadow=new SolidBrush(Color.FromArgb(100,8,9,7)))g.FillEllipse(shadow,13,84,86,17);
    float scale=Math.Min(92/Math.Max(.1f,maxX-minX),91/Math.Max(.1f,maxY-minY));
    float ox=(112-(maxX-minX)*scale)*.5f,oy=(108-(maxY-minY)*scale)*.5f;
    PointF[] polygon=new PointF[3];
    foreach(PortraitTriangle triangle in triangles) {
     polygon[0]=new PointF(ox+(triangle.A.X-minX)*scale,oy+(triangle.A.Y-minY)*scale);
     polygon[1]=new PointF(ox+(triangle.B.X-minX)*scale,oy+(triangle.B.Y-minY)*scale);
     polygon[2]=new PointF(ox+(triangle.C.X-minX)*scale,oy+(triangle.C.Y-minY)*scale);
     using(Brush brush=new SolidBrush(triangle.Color))g.FillPolygon(brush,polygon);
    }
    using(Pen border=new Pen(Color.FromArgb(151,126,78)))g.DrawRectangle(border,.5f,.5f,111,111);
   }
   return image;
  }

  void DisposePortraits(){foreach(Bitmap image in portraits.Values)image.Dispose();portraits.Clear();}
 }
}
