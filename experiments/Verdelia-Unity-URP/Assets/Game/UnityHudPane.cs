using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using UnityEngine;
using Graphics=System.Drawing.Graphics;

namespace Verdelia3D {
 // Original drawing functions, hosted as Unity textures; no WinForms window.
 public class HudPane : IDisposable {
  public string Name; public bool Dirty=true; bool visible=true; float openedAt;
  public bool Visible {get{return visible;}set{if(value&&!visible){openedAt=Time.unscaledTime;Dirty=true;}visible=value;}}
  public Action<Graphics> Draw; public Action<int> Scroll;
  public readonly List<HudButton> Buttons=new List<HudButton>();
  public Point Pointer=new Point(-1,-1);
  public List<HudPane> Owner;
  Rectangle bounds; Bitmap bitmap; Texture2D texture; byte[] pixels;
  public Rectangle Bounds {get{return bounds;}set{if(bounds!=value){bounds=value;Dirty=true;}}}
  public int Width {get{return bounds.Width;}} public int Height {get{return bounds.Height;}}
  public int Left {get{return bounds.Left;}} public int Top {get{return bounds.Top;}} public int Right {get{return bounds.Right;}}
  public Size ClientSize {get{return bounds.Size;}}
  public Rectangle ClientRectangle {get{return new Rectangle(0,0,Width,Height);}}
  public void Invalidate(){Dirty=true;} public void Focus(){}
  public void BringToFront(){if(Owner!=null){Owner.Remove(this);Owner.Add(this);}}
  public void Paint() {
   if(!Visible||Draw==null||Width<1||Height<1)return;
   if(bitmap==null||bitmap.Width!=Width||bitmap.Height!=Height) {
    Dispose();bitmap=new Bitmap(Width,Height,PixelFormat.Format32bppArgb);
    texture=new Texture2D(Width,Height,TextureFormat.BGRA32,false);texture.filterMode=FilterMode.Bilinear;
    pixels=new byte[Width*Height*4];Dirty=true;
   }
   if(Dirty) {
    using(var g=Graphics.FromImage(bitmap)) {
     g.Clear(System.Drawing.Color.Transparent);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
     g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;Buttons.Clear();Draw(g);
    }
    var bits=bitmap.LockBits(ClientRectangle,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
    try {Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);}finally{bitmap.UnlockBits(bits);}
    texture.LoadRawTextureData(pixels);texture.Apply(false,false);Dirty=false;
   }
   var tint=GUI.color;float fade=Mathf.Clamp01((Time.unscaledTime-openedAt)/.16f);GUI.color=new UnityEngine.Color(tint.r,tint.g,tint.b,tint.a*fade);
   GUI.DrawTextureWithTexCoords(new Rect(Left,Top,Width,Height),texture,new Rect(0,1,1,-1));GUI.color=tint;
  }
  public void Dispose(){if(bitmap!=null){bitmap.Dispose();bitmap=null;}if(texture!=null){UnityEngine.Object.Destroy(texture);texture=null;}}
 }
 public sealed class SceneControl : HudPane { public Renderer Renderer; }
}
