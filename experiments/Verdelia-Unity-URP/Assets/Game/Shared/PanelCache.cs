using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace Verdelia3D {
 public partial class PrototypeWindow {
  readonly Dictionary<string,Bitmap> panelImages=new Dictionary<string,Bitmap>();
  internal bool UncachedPanels=false;
  void DisposePanelImages(){foreach(Bitmap image in panelImages.Values)image.Dispose();panelImages.Clear();}
  void DrawPanel(Graphics g,RectangleF rect){
   // All normal HUD panels are integral rectangles at the local origin.
   if(UncachedPanels||rect.X!=0||rect.Y!=0||rect.Width!=(int)rect.Width||rect.Height!=(int)rect.Height||rect.Width<1||rect.Height<1){DrawPanelOriginal(g,rect);return;}
   string key=rect.Width+"/"+rect.Height+"/"+(int)g.SmoothingMode+"/"+(int)g.PixelOffsetMode;
   Bitmap image;
   if(!panelImages.TryGetValue(key,out image)){
    if(panelImages.Count>=12)DisposePanelImages();
    image=new Bitmap((int)rect.Width,(int)rect.Height,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
    using(Graphics buffer=Graphics.FromImage(image)){buffer.SmoothingMode=g.SmoothingMode;buffer.PixelOffsetMode=g.PixelOffsetMode;DrawPanelOriginal(buffer,rect);}
    panelImages.Add(key,image);
   }
   g.DrawImageUnscaled(image,0,0);
  }
 }
}
