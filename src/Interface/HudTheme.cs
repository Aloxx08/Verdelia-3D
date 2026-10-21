using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  void Title(Graphics g,string text,RectangleF rect,float size,Color color) {
   string key="title/"+size;Font font;
   if(!fonts.TryGetValue(key,out font)){font=new Font("Georgia",size,FontStyle.Bold,GraphicsUnit.Pixel);fonts.Add(key,font);}
   using(Brush brush=new SolidBrush(color))using(StringFormat format=new StringFormat(){Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})
    g.DrawString(text,font,brush,rect,format);
  }

  void FitText(Graphics g,string text,RectangleF rect,float size,Color color,bool bold) {
   using(Brush brush=new SolidBrush(color))using(StringFormat format=new StringFormat(){Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})
    g.DrawString(text,F(size,bold),brush,rect,format);
  }

  void DrawPanel(Graphics g,RectangleF rect) {
   using(Brush stone=new LinearGradientBrush(rect,Color.FromArgb(59,55,45),Back,90))g.FillRectangle(stone,rect);
   using(Pen grain=new Pen(Color.FromArgb(5,225,214,182)))
    for(float y=rect.Top+8;y<rect.Bottom-4;y+=7)g.DrawLine(grain,rect.Left+3,y,rect.Right-3,y);
   using(Pen dark=new Pen(Color.FromArgb(16,15,13),2))g.DrawRectangle(dark,rect.X+1,rect.Y+1,rect.Width-2,rect.Height-2);
   using(Pen rim=new Pen(Color.FromArgb(148,124,78)))g.DrawRectangle(rim,rect.X+2.5f,rect.Y+2.5f,rect.Width-6,rect.Height-6);
   Stroke(g,Gold,rect.Left+7,rect.Top+4,rect.Right-7,rect.Top+4);
   using(Brush rivet=new SolidBrush(Gold))foreach(PointF point in new PointF[]{new PointF(rect.Left+6,rect.Top+6),new PointF(rect.Right-8,rect.Top+6),new PointF(rect.Left+6,rect.Bottom-8),new PointF(rect.Right-8,rect.Bottom-8)})g.FillEllipse(rivet,point.X,point.Y,2,2);
  }

  void Button(Graphics g,HudPane pane,string text,RectangleF rect,Action action,bool primary) {
   bool hover=rect.Contains(pane.Pointer)&&action!=null;
   Color top=hover?Color.FromArgb(103,84,48):primary?Color.FromArgb(91,73,41):Color.FromArgb(61,57,46);
   using(Brush fill=new LinearGradientBrush(rect,top,Color.FromArgb(30,29,25),90))g.FillRectangle(fill,rect);
   using(Pen pen=new Pen(action==null?Line:primary||hover?Gold:Color.FromArgb(131,113,77)))g.DrawRectangle(pen,rect.X+.5f,rect.Y+.5f,rect.Width-1,rect.Height-1);
   Stroke(g,Color.FromArgb(83,166,148,107),rect.X+2,rect.Y+2,rect.Right-3,rect.Y+2);
   using(Brush brush=new SolidBrush(action==null?Muted:primary?Gold:Ink))using(StringFormat format=new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})
    g.DrawString(text,F(11.5f,true),brush,rect,format);
   pane.Buttons.Add(new HudButton(rect,action){Label=text});
  }

  void DrawResourceIcon(Graphics g,int resource,RectangleF rect) {
   GraphicsState state=g.Save();g.TranslateTransform(rect.X,rect.Y);g.ScaleTransform(rect.Width/28,rect.Height/28);
   using(Pen outline=new Pen(Color.FromArgb(34,29,21),1.4f)) {
    if(resource==0) {
     for(int i=0;i<3;i++){float x=2+i*5,y=15-i*5;using(Brush wood=new LinearGradientBrush(new RectangleF(x,y,17,7),Color.FromArgb(163,120,69),Color.FromArgb(88,59,35),90))g.FillRectangle(wood,x,y,17,7);using(Brush end=new SolidBrush(Color.FromArgb(187,153,102)))g.FillEllipse(end,x+13,y,7,7);g.DrawEllipse(outline,x+13,y,7,7);g.DrawLine(outline,x,y+7,x+16,y+7);}
    } else if(resource==1) {
     PointF[] rock={new PointF(2,22),new PointF(5,9),new PointF(16,4),new PointF(26,13),new PointF(23,24)};
     using(Brush stone=new LinearGradientBrush(new Rectangle(2,4,24,21),Color.FromArgb(180,178,159),Color.FromArgb(86,91,86),45))g.FillPolygon(stone,rock);
     g.DrawPolygon(outline,rock);g.DrawLines(outline,new PointF[]{new PointF(5,9),new PointF(14,15),new PointF(26,13)});g.DrawLine(outline,14,15,12,24);
    } else if(resource==2) {
     using(Brush grain=new LinearGradientBrush(new Rectangle(4,6,22,20),Color.FromArgb(213,183,114),Color.FromArgb(135,97,46),90))g.FillEllipse(grain,4,9,21,17);
     g.DrawEllipse(outline,4,9,21,17);using(Pen gold=new Pen(Color.FromArgb(241,215,151),1.6f)){g.DrawLine(gold,14,19,14,2);for(int i=0;i<3;i++){g.DrawLine(gold,14,5+i*4,9,2+i*4);g.DrawLine(gold,14,7+i*4,19,4+i*4);}}
    } else if(resource==3) {
     using(Pen wood=new Pen(Color.FromArgb(164,121,73),4)){g.DrawLine(wood,5,24,22,6);g.DrawLine(wood,23,24,7,7);}
     using(Pen metal=new Pen(Color.FromArgb(187,191,179),5)){g.DrawLine(metal,15,3,26,12);g.DrawLine(metal,3,4,12,12);}
    } else if(resource==4) {
     using(Brush gold=new LinearGradientBrush(new Rectangle(3,5,23,22),Color.FromArgb(234,201,124),Color.FromArgb(153,111,44),45)){g.FillEllipse(gold,3,12,18,12);g.FillEllipse(gold,9,5,15,15);}
     g.DrawEllipse(outline,3,12,18,12);g.DrawEllipse(outline,9,5,15,15);using(Pen shine=new Pen(Color.FromArgb(245,221,157),1))g.DrawEllipse(shine,12,8,9,9);
    } else {
     using(Brush skin=new SolidBrush(Color.FromArgb(191,155,112)))g.FillEllipse(skin,9,3,10,10);
     using(Brush cloth=new LinearGradientBrush(new Rectangle(4,13,21,13),Color.FromArgb(134,158,161),Color.FromArgb(60,80,87),90))g.FillEllipse(cloth,4,13,21,17);
    }
   }
   g.Restore(state);
  }
 }
}
