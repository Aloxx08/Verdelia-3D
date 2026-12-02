using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  void Title(Graphics g,string text,RectangleF rect,float size,Color color) {
   string key="title/"+size;Font font;
   if(!fonts.TryGetValue(key,out font)){font=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel);fonts.Add(key,font);}
   using(Brush brush=new SolidBrush(color))using(StringFormat format=new StringFormat(){Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})
    g.DrawString(text,font,brush,rect,format);
  }

  void FitText(Graphics g,string text,RectangleF rect,float size,Color color,bool bold) {
   using(Brush brush=new SolidBrush(color))using(StringFormat format=new StringFormat(){Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})
    g.DrawString(text,F(size,bold),brush,rect,format);
  }

  void LegacyDrawPanelOriginal(Graphics g,RectangleF rect) {
   using(Brush stone=new LinearGradientBrush(rect,Color.FromArgb(57,61,62),Color.FromArgb(25,29,31),90))g.FillRectangle(stone,rect);
   // Deterministic stone grain and staggered joints, kept away from text contrast.
   using(Pen grain=new Pen(Color.FromArgb(10,226,224,207)))
    for(int y=(int)rect.Top+9;y<rect.Bottom-6;y+=5)for(int x=(int)rect.Left+9;x<rect.Right-5;x+=17)
     g.DrawLine(grain,x,y,x+3+(x+y)%7,y+1);
   using(Pen joint=new Pen(Color.FromArgb(28,8,12,14))) {
    for(float y=rect.Top+38;y<rect.Bottom;y+=39){g.DrawLine(joint,rect.Left+7,y,rect.Right-7,y);for(float x=rect.Left+((int)y%2==0?61:123);x<rect.Right;x+=170)g.DrawLine(joint,x,y-38,x,y);}
   }
   using(Pen shadow=new Pen(Color.FromArgb(13,15,16),6))g.DrawRectangle(shadow,rect.X+3,rect.Y+3,rect.Width-6,rect.Height-6);
   using(Pen bronze=new Pen(Color.FromArgb(136,109,67),2))g.DrawRectangle(bronze,rect.X+3,rect.Y+3,rect.Width-6,rect.Height-6);
   using(Pen inner=new Pen(Color.FromArgb(80,71,53)))g.DrawRectangle(inner,rect.X+6,rect.Y+6,rect.Width-12,rect.Height-12);
   Stroke(g,Gold,rect.Left+9,rect.Top+2,rect.Right-9,rect.Top+2);
   foreach(PointF corner in new PointF[]{new PointF(rect.Left+6,rect.Top+6),new PointF(rect.Right-7,rect.Top+6),new PointF(rect.Left+6,rect.Bottom-7),new PointF(rect.Right-7,rect.Bottom-7)}) {
    using(Brush stud=new SolidBrush(Gold))g.FillPolygon(stud,new PointF[]{new PointF(corner.X,corner.Y-3),new PointF(corner.X+3,corner.Y),new PointF(corner.X,corner.Y+3),new PointF(corner.X-3,corner.Y)});
   }
  }
  void LegacyButton(Graphics g,HudPane pane,string text,RectangleF rect,Action action,bool primary) {
   bool hover=rect.Contains(pane.Pointer)&&action!=null;
   Color top=hover?Color.FromArgb(137,108,62):primary?Color.FromArgb(106,81,45):Color.FromArgb(77,63,47);
   using(Brush fill=new LinearGradientBrush(rect,top,Color.FromArgb(29,25,22),90))g.FillRectangle(fill,rect);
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
