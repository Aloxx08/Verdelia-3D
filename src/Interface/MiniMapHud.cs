using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Verdelia;
namespace Verdelia3D {
 public partial class PrototypeWindow {
  void DrawMiniMap(Graphics g){
   DrawPanel(g,miniMap.ClientRectangle);DrawText(g,"VALLÉE · "+Rules.MapSize+" × "+Rules.MapSize,10,7,10,Gold,true);
   float size=Math.Min(miniMap.Width-24,miniMap.Height-44);RectangleF map=new RectangleF((miniMap.Width-size)/2,29,size,size);
   if(mapImage==null){mapImage=new Bitmap(128,128);for(int x=0;x<128;x++)for(int y=0;y<128;y++){float wx=(x+.5f)*Rules.MapSize/128f,wy=(y+.5f)*Rules.MapSize/128f,h=Landscape.Height(wx,wy);Color color;if(h<Landscape.WaterLevel)color=Color.FromArgb(61,117,135);else if(h>6)color=Color.FromArgb(151,145,124);else if(Landscape.WaterDistance(wx,wy)<1.2f)color=Color.FromArgb(164,150,113);else color=Color.FromArgb((int)(78+h*7),(int)(111+h*4),(int)(65+h*6));float shade=.88f+(Landscape.Height(wx-.3f,wy-.3f)-Landscape.Height(wx+.3f,wy+.3f))*.3f;mapImage.SetPixel(x,y,Color.FromArgb(Math.Max(0,Math.Min(255,(int)(color.R*shade))),Math.Max(0,Math.Min(255,(int)(color.G*shade))),Math.Max(0,Math.Min(255,(int)(color.B*shade)))));}}
   g.DrawImage(mapImage,map);float scale=map.Width/Rules.MapSize;
   foreach(Building b in World.Data.Buildings)Fill(g,Ink,new RectangleF(map.X+(b.X+.2f)*scale,map.Y+(b.Y+.2f)*scale,Math.Max(2,scale*.6f),Math.Max(2,scale*.6f)));
   if(World.Data.Convoy!=null&&World.ConvoyY>=0&&World.ConvoyY<Rules.MapSize)Fill(g,Gold,new RectangleF(map.X+World.ConvoyX*scale-2,map.Y+World.ConvoyY*scale-2,4,4));
   using(Pen pen=new Pen(Gold,1.5f)){float x=map.X+Camera.X*scale,y=map.Y+Camera.Y*scale;g.DrawEllipse(pen,x-4,y-4,8,8);g.DrawLine(pen,x-7,y,x+7,y);g.DrawLine(pen,x,y-7,x,y+7);}
   GraphicsState clip=g.Save();g.SetClip(map);
   PointF[] corners=new PointF[4];bool visible=true;int[] sx={0,Scene.Width,Scene.Width,0},sy={0,0,Scene.Height,Scene.Height};
   for(int i=0;i<4;i++){V3 hit;if(Camera.Ground(sx[i],sy[i],Scene.Width,Scene.Height,out hit))corners[i]=new PointF(map.X+hit.X*scale,map.Y+hit.Y*scale);else visible=false;}
   if(visible)using(Pen view=new Pen(Color.FromArgb(170,237,222,180),1))g.DrawPolygon(view,corners);g.Restore(clip);
   FitText(g,"Cliquer pour naviguer",new RectangleF(12,miniMap.Height-18,miniMap.Width-24,14),9,Muted,false);
   miniMap.Buttons.Add(new HudButton(map,delegate{Point pointer=miniMap.Pointer;Camera.X=Math.Max(0,Math.Min(Rules.MapSize-1,(pointer.X-map.X)/scale));Camera.Y=Math.Max(0,Math.Min(Rules.MapSize-1,(pointer.Y-map.Y)/scale));if(Camera.Distance>55)Camera.Distance=35;InvalidateHud();},"Cliquer pour déplacer la caméra. M : vue d'ensemble. Début : village."));
  }
 }
}

