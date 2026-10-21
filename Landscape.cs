using System;

namespace Verdelia {
 // One deterministic height field is shared by rendering, picking and movement.
 public static class Landscape {
  public const float WaterLevel=-.12f,Step=.5f;
  const int Padding=8,Resolution=2,Size=(Rules.MapSize+Padding*2)*Resolution+1;
  static readonly float[,] heights=Generate();
  static float Smooth(float a,float b,float v){float t=Math.Max(0,Math.Min(1,(v-a)/(b-a)));return t*t*(3-2*t);}
  static float Hill(float x,float y,float cx,float cy,float radius,float h){float dx=x-cx,dy=y-cy;return h*(float)Math.Exp(-(dx*dx+dy*dy)/(radius*radius));}
  public static float RiverCenter(float y){if(y<7)return 21.5f;if(y<=24)return 20.5f;float t=y-24;return 20.5f+5*(float)Math.Sin(t*.105f)+t*.16f;}
  public static float Seed(int x,int y){unchecked{uint n=(uint)(x*374761393+y*668265263);n=(n^(n>>13))*1274126177;return (n^(n>>16))/4294967295f;}}
  public static float WaterDistance(float x,float y){float width=y<=24?1.5f:1.5f+.28f*(float)Math.Sin((y-24)*.23f),river=Math.Abs(x-RiverCenter(y))-width;float dx=(x-47)/6f,dy=(y-43)/8f,angle=(float)Math.Atan2(dy,dx);float edge=1+.065f*(float)Math.Sin(angle*5)+.05f*(float)Math.Sin(angle*3+1);float lake=((float)Math.Sqrt(dx*dx+dy*dy)-edge)*6;return Math.Min(river,lake);}
  public static bool IsWater(int x,int y){
   // Keep every water/land parcel from the original 24-square map compatible.
   if(x>=0&&x<24&&y>=0&&y<24)return x>=19+(y<7?1:0)&&x<=21+(y<7?1:0);
   return WaterDistance(x+.5f,y+.5f)<0;
  }
  static float RawHeight(float x,float y){
   float dx=x-11.5f,dy=y-11.5f,plain=Smooth(6,15,(float)Math.Sqrt(dx*dx+dy*dy));
   float wx=x+1.7f*(float)Math.Sin(y*.16f)+.8f*(float)Math.Sin(x*.27f+y*.11f),wy=y+1.4f*(float)Math.Sin(x*.19f);
   float h=.35f+Hill(wx,wy,5,40,12,4.2f)+Hill(wx,wy,53,13,10,10)+Hill(wx,wy,58,29,10,7)+Hill(wx,wy,36,59,11,6.5f)+Hill(wx,wy,5,-4,9,2.4f);
   h+=Smooth(1,6,h)*(float)(Math.Sin(x*.7+Math.Sin(y*.25))*.24+Math.Cos(x*.27-y*.4)*.2);
   h+=(float)(Math.Sin(x*.21)*Math.Cos(y*.17)*.55+Math.Sin(x*.51+y*.37)*.17);
   h=Math.Max(.02f,h)*plain;float shore=WaterDistance(x,y);
   if(shore<0)return Math.Max(-.85f,WaterLevel+shore*.45f);
   float bank=WaterLevel+shore*.3f,blend=Smooth(0,4,shore);return bank*(1-blend)+h*blend;
  }
  static float[,] Generate(){float[,] result=new float[Size,Size];for(int x=0;x<Size;x++)for(int y=0;y<Size;y++)result[x,y]=RawHeight(x*.5f-Padding,y*.5f-Padding);return result;}
  public static float Height(float x,float y){
   float gx=Math.Max(0,Math.Min(Size-1.001f,(x+Padding)*Resolution)),gy=Math.Max(0,Math.Min(Size-1.001f,(y+Padding)*Resolution));int ix=(int)gx,iy=(int)gy;float u=gx-ix,v=gy-iy;
   // Same diagonal as the terrain mesh, so mouse hits and feet match its triangles.
   float a=heights[ix,iy],b=heights[ix+1,iy],c=heights[ix+1,iy+1],d=heights[ix,iy+1];
   return u>=v?a+(b-a)*u+(c-b)*v:a+(c-d)*u+(d-a)*v;
  }
  public static float Surface(float x,float y){return Math.Max(WaterLevel,Height(x,y));}
  public static float CellLow(int x,int y){return Math.Min(Math.Min(Height(x+.08f,y+.08f),Height(x+.92f,y+.08f)),Math.Min(Height(x+.08f,y+.92f),Height(x+.92f,y+.92f)));}
  public static float BuildingBase(int x,int y){return Math.Max(Height(x+.5f,y+.5f),Math.Max(Math.Max(Height(x+.08f,y+.08f),Height(x+.92f,y+.08f)),Math.Max(Height(x+.08f,y+.92f),Height(x+.92f,y+.92f))));}
  public static float Slope(int x,int y){return BuildingBase(x,y)-CellLow(x,y);}
  public static bool Forest(int x,int y){if(x<24&&y<24)return (x*37+y*19)%13==0||x<3&&y%3==0;return Seed(x,y)<.22f&&Math.Sin(x*.27)+Math.Cos(y*.21)>-.35&&Height(x+.5f,y+.5f)<7;}
  public static bool Fertile(int x,int y){if(x<24&&y<24)return x>=16&&x<=18;float d=WaterDistance(x+.5f,y+.5f);return d>0&&d<4&&Slope(x,y)<.4f;}
 }
}
