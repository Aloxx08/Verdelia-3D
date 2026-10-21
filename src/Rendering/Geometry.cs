using System;
using System.Collections.Generic;
using System.Drawing;

namespace Verdelia3D {
 public struct V3 {
  public float X,Y,Z;public V3(float x,float y,float z){X=x;Y=y;Z=z;}
  public static V3 operator +(V3 a,V3 b){return new V3(a.X+b.X,a.Y+b.Y,a.Z+b.Z);}public static V3 operator -(V3 a,V3 b){return new V3(a.X-b.X,a.Y-b.Y,a.Z-b.Z);}public static V3 operator *(V3 a,float b){return new V3(a.X*b,a.Y*b,a.Z*b);}
  public float Length {get{return (float)Math.Sqrt(X*X+Y*Y+Z*Z);}}public V3 Unit {get{float n=Length;return n<.00001f?new V3(0,0,1):this*(1/n);}}
  public static float Dot(V3 a,V3 b){return a.X*b.X+a.Y*b.Y+a.Z*b.Z;}public static V3 Cross(V3 a,V3 b){return new V3(a.Y*b.Z-a.Z*b.Y,a.Z*b.X-a.X*b.Z,a.X*b.Y-a.Y*b.X);}
 }
 public static class M4 {
  public static float[] Identity(){return new float[]{1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1};}
  public static float[] Multiply(float[] a,float[] b){float[] r=new float[16];for(int c=0;c<4;c++)for(int y=0;y<4;y++)for(int k=0;k<4;k++)r[c*4+y]+=a[k*4+y]*b[c*4+k];return r;}
  public static float[] Look(V3 eye,V3 target){V3 f=(target-eye).Unit,s=V3.Cross(f,new V3(0,0,1)).Unit,u=V3.Cross(s,f);return new float[]{s.X,u.X,-f.X,0,s.Y,u.Y,-f.Y,0,s.Z,u.Z,-f.Z,0,-V3.Dot(s,eye),-V3.Dot(u,eye),V3.Dot(f,eye),1};}
  public static float[] Perspective(float aspect){float f=1/(float)Math.Tan(Math.PI/8),n=.25f,z=320;return new float[]{f/aspect,0,0,0,0,f,0,0,0,0,(z+n)/(n-z),-1,0,0,2*z*n/(n-z),0};}
  public static float[] Ortho(float size){float n=1,f=220;return new float[]{1/size,0,0,0,0,1/size,0,0,0,0,-2/(f-n),0,0,0,-(f+n)/(f-n),1};}
 }
 public sealed class Camera {
  public float X=11.5f,Y=11.5f,Yaw=.79f,Pitch=.85f,Distance=22;
  public V3 Target {get{return new V3(X,Y,Verdelia.Landscape.Surface(X,Y)+.15f);}}
  public V3 Eye {get{float horizontal=Distance*(float)Math.Cos(Pitch);return Target+new V3((float)Math.Cos(Yaw)*horizontal,(float)Math.Sin(Yaw)*horizontal,Distance*(float)Math.Sin(Pitch));}}
  public float[] Matrix(float aspect){return M4.Multiply(M4.Perspective(aspect),M4.Look(Eye,Target));}
  public V3 Ray(float screenX,float screenY,int width,int height){V3 f=(Target-Eye).Unit,right=V3.Cross(f,new V3(0,0,1)).Unit,up=V3.Cross(right,f);float tangent=(float)Math.Tan(Math.PI/8);return (f+right*((2*screenX/width-1)*tangent*width/height)+up*((1-2*screenY/height)*tangent)).Unit;}
  public bool Ground(float screenX,float screenY,int width,int height,out V3 point){
   V3 ray=Ray(screenX,screenY,width,height),eye=Eye;float last=0;point=new V3();
   for(float t=.2f;t<300;t+=.25f){V3 p=eye+ray*t;if(p.Z<=Verdelia.Landscape.Surface(p.X,p.Y)){float lo=last,hi=t;for(int i=0;i<13;i++){float mid=(lo+hi)*.5f;V3 q=eye+ray*mid;if(q.Z>Verdelia.Landscape.Surface(q.X,q.Y))lo=mid;else hi=mid;}point=eye+ray*((lo+hi)*.5f);return true;}last=t;}
   return false;
  }
  public PointF Project(V3 point,int width,int height){float[] m=Matrix(width/(float)height);float x=m[0]*point.X+m[4]*point.Y+m[8]*point.Z+m[12],y=m[1]*point.X+m[5]*point.Y+m[9]*point.Z+m[13],w=m[3]*point.X+m[7]*point.Y+m[11]*point.Z+m[15];return new PointF((x/w+1)*width/2,(1-y/w)*height/2);}
  public void Pan(float dx,float dy){float k=Distance*.0014f;X+=(-dx*(float)Math.Sin(Yaw)+dy*(float)Math.Cos(Yaw))*k;Y+=(dx*(float)Math.Cos(Yaw)+dy*(float)Math.Sin(Yaw))*k;X=Math.Max(-3,Math.Min(Verdelia.Rules.MapSize+2,X));Y=Math.Max(-3,Math.Min(Verdelia.Rules.MapSize+2,Y));}
 }
 public sealed partial class Mesh {
  readonly List<float> vertices=new List<float>(12000);public float Ox,Oy,Oz;float angle,cosine=1,sine;public float Angle{get{return angle;}set{if(angle==value)return;angle=value;cosine=(float)Math.Cos(value);sine=(float)Math.Sin(value);}}
  public bool FollowTerrain;public int Material;public int Count {get{return vertices.Count/11;}}public float[] Data(){return vertices.ToArray();}public void Clear(){vertices.Clear();Material=0;FollowTerrain=false;}
  public int CopyData(ref float[] destination){if(destination==null||destination.Length<vertices.Count)destination=new float[Math.Max(vertices.Count,vertices.Count*3/2)];vertices.CopyTo(destination);return vertices.Count;}
  V3 Transform(V3 p){float x=Ox+cosine*p.X-sine*p.Y,y=Oy+sine*p.X+cosine*p.Y;return new V3(x,y,Oz+p.Z+(FollowTerrain?Verdelia.Landscape.Height(x,y):0));}
  void Vertex(V3 p,V3 normal,Color color){vertices.Add(p.X);vertices.Add(p.Y);vertices.Add(p.Z);vertices.Add(normal.X);vertices.Add(normal.Y);vertices.Add(normal.Z);vertices.Add(color.R/255f);vertices.Add(color.G/255f);vertices.Add(color.B/255f);vertices.Add(color.A/255f);vertices.Add(Material==0?Surface(color):Material);}
  static int Surface(Color c){if(c.G>c.R*1.04&&c.G>c.B*1.12)return 6;if(c.B>c.R*1.1&&c.G>c.R)return 9;if(c.R>150&&c.G>130&&c.B<c.G*.77)return 12;if(c.R>190&&c.G>175)return 4;if(c.R>c.G*1.35&&c.R>130)return 11;if(c.R>c.B*1.3&&c.R<150)return 3;return 2;}
  // Curved surfaces carry analytic normals instead of one normal per triangle.
  void SmoothVertex(V3 p,V3 n,Color color){Vertex(Transform(p),new V3(cosine*n.X-sine*n.Y,sine*n.X+cosine*n.Y,n.Z),color);}
  public void SmoothTri(V3 a,V3 na,V3 b,V3 nb,V3 c,V3 nc,Color color){SmoothVertex(a,na,color);SmoothVertex(b,nb,color);SmoothVertex(c,nc,color);}
  public void SmoothTriColors(V3 a,V3 na,Color ca,V3 b,V3 nb,Color cb,V3 c,V3 nc,Color cc){SmoothVertex(a,na,ca);SmoothVertex(b,nb,cb);SmoothVertex(c,nc,cc);}
  public void Taper(V3 a,V3 b,float bottom,float top,Color color,int sides){
   V3 axis=(b-a).Unit,u=V3.Cross(axis,Math.Abs(axis.Z)>.9f?new V3(1,0,0):new V3(0,0,1)).Unit,v=V3.Cross(axis,u);float slope=(bottom-top)/Math.Max(.001f,(b-a).Length);
   for(int i=0;i<sides;i++){double aa=i*Math.PI*2/sides,bb=(i+1)*Math.PI*2/sides;V3 p=u*(float)Math.Cos(aa)+v*(float)Math.Sin(aa),q=u*(float)Math.Cos(bb)+v*(float)Math.Sin(bb),np=(p+axis*slope).Unit,nq=(q+axis*slope).Unit;SmoothTri(a+p*bottom,np,a+q*bottom,nq,b+q*top,nq,color);SmoothTri(a+p*bottom,np,b+q*top,nq,b+p*top,np,color);SmoothTri(b,axis,b+p*top,axis,b+q*top,axis,color);}
  }
  public void Body(float[] heights,float[] widths,float[] depths,Color color,int sides=10){
   for(int r=0;r<heights.Length-1;r++)for(int i=0;i<sides;i++){double a=i*Math.PI*2/sides,b=(i+1)*Math.PI*2/sides;float ca=(float)Math.Cos(a),sa=(float)Math.Sin(a),cb=(float)Math.Cos(b),sb=(float)Math.Sin(b);V3 p=new V3(widths[r]*ca,depths[r]*sa,heights[r]),q=new V3(widths[r]*cb,depths[r]*sb,heights[r]),pp=new V3(widths[r+1]*ca,depths[r+1]*sa,heights[r+1]),qq=new V3(widths[r+1]*cb,depths[r+1]*sb,heights[r+1]);float dz=heights[r+1]-heights[r];V3 na=new V3(ca/Math.Max(.001f,widths[r]),sa/Math.Max(.001f,depths[r]),((widths[r]-widths[r+1])*ca*ca/widths[r]+(depths[r]-depths[r+1])*sa*sa/depths[r])/dz).Unit,nb=new V3(cb/widths[r],sb/depths[r],((widths[r]-widths[r+1])*cb*cb/widths[r]+(depths[r]-depths[r+1])*sb*sb/depths[r])/dz).Unit;SmoothTri(p,na,q,nb,qq,nb,color);SmoothTri(p,na,qq,nb,pp,na,color);}
  }
  public void Tri(V3 a,V3 b,V3 c,Color color){a=Transform(a);b=Transform(b);c=Transform(c);V3 n=V3.Cross(b-a,c-a).Unit;Vertex(a,n,color);Vertex(b,n,color);Vertex(c,n,color);}
  public void Quad(V3 a,V3 b,V3 c,V3 d,Color color){Tri(a,b,c,color);Tri(a,c,d,color);}
  public void Box(float x,float y,float z,float w,float d,float h,Color color){V3 a=new V3(x,y,z),b=new V3(x+w,y,z),c=new V3(x+w,y+d,z),e=new V3(x,y+d,z),aa=new V3(x,y,z+h),bb=new V3(x+w,y,z+h),cc=new V3(x+w,y+d,z+h),ee=new V3(x,y+d,z+h);Quad(a,e,c,b,color);Quad(a,b,bb,aa,color);Quad(b,c,cc,bb,color);Quad(c,e,ee,cc,color);Quad(e,a,aa,ee,color);Quad(aa,bb,cc,ee,color);}
  public void Roof(float x,float y,float z,float w,float d,float rise,Color color){
   int previous=Material;Material=color.R>150&&color.G>130&&color.B<color.G*.77?12:5;
   float edge=.055f,mid=y+d/2;V3 a=new V3(x-edge,y-edge,z),b=new V3(x+w+edge,y-edge,z),c=new V3(x+w+edge,y+d+edge,z),e=new V3(x-edge,y+d+edge,z),p=new V3(x-edge,mid,z+rise),q=new V3(x+w+edge,mid,z+rise);
   Quad(a,b,q,p,color);Quad(p,q,c,e,color);RoofCourses(a,b,p,q,color,Material==12);RoofCourses(e,c,p,q,color,Material==12);Material=previous;Tri(a,p,e,Color.FromArgb(173,158,130));Tri(b,c,q,Color.FromArgb(173,158,130));
   Box(x-edge,y+d+edge-.018f,z-.025f,w+edge*2,.018f,.03f,Color.FromArgb(92,66,48));Box(x-edge,y-edge,z-.025f,w+edge*2,.018f,.03f,Color.FromArgb(92,66,48));
   Taper(p+new V3(0,0,.007f),q+new V3(0,0,.007f),.018f,.018f,color,8);
   if(rise>.2f){for(int side=0;side<2;side++){float yy=side==0?y-edge:y+d+edge;Beam(new V3(x-edge,yy,z-.018f),p,.012f,Color.FromArgb(99,77,52));Beam(new V3(x+w+edge,yy,z-.018f),q,.012f,Color.FromArgb(99,77,52));}}
   Material=previous;
  }
  public void HipRoof(float x,float y,float z,float w,float d,float rise,Color color){int previous=Material;Material=5;V3 a=new V3(x,y,z),b=new V3(x+w,y,z),c=new V3(x+w,y+d,z),e=new V3(x,y+d,z),p=new V3(x+w*.25f,y+d*.5f,z+rise),q=new V3(x+w*.75f,y+d*.5f,z+rise);Quad(a,b,q,p,color);Quad(p,q,c,e,color);Tri(a,p,e,color);Tri(b,c,q,color);RoofCourses(a,b,p,q,color,false);RoofCourses(e,c,p,q,color,false);Taper(p,q,.015f,.015f,color,8);Material=previous;}
  public void Cylinder(float x,float y,float z,float radius,float h,Color color,int sides){for(int i=0;i<sides;i++){double a=i*Math.PI*2/sides,b=(i+1)*Math.PI*2/sides;V3 p=new V3(x+(float)Math.Cos(a)*radius,y+(float)Math.Sin(a)*radius,z),q=new V3(x+(float)Math.Cos(b)*radius,y+(float)Math.Sin(b)*radius,z),pp=p+new V3(0,0,h),qq=q+new V3(0,0,h);Quad(p,q,qq,pp,color);Tri(new V3(x,y,z+h),pp,qq,color);}}
  public void Cone(float x,float y,float z,float radius,float h,Color color,int sides){for(int i=0;i<sides;i++){double a=i*Math.PI*2/sides,b=(i+1)*Math.PI*2/sides;Tri(new V3(x+(float)Math.Cos(a)*radius,y+(float)Math.Sin(a)*radius,z),new V3(x+(float)Math.Cos(b)*radius,y+(float)Math.Sin(b)*radius,z),new V3(x,y,z+h),color);}}
  public void Sphere(float x,float y,float z,float rx,float ry,float rz,Color color){RoundSurface(x,y,z,rx,ry,rz,color,10,16);}
  public void MediumSphere(float x,float y,float z,float rx,float ry,float rz,Color color){RoundSurface(x,y,z,rx,ry,rz,color,5,10);}
  public void LowSphere(float x,float y,float z,float rx,float ry,float rz,Color color){RoundSurface(x,y,z,rx,ry,rz,color,3,6);}
  void RoundSurface(float x,float y,float z,float rx,float ry,float rz,Color color,int rings,int sides){V3 center=new V3(x,y,z);for(int r=0;r<rings;r++)for(int s=0;s<sides;s++){double a=r*Math.PI/rings-Math.PI/2,b=(r+1)*Math.PI/rings-Math.PI/2,c=s*Math.PI*2/sides,d=(s+1)*Math.PI*2/sides;V3 p=Ellipsoid(x,y,z,rx,ry,rz,a,c),q=Ellipsoid(x,y,z,rx,ry,rz,a,d),pp=Ellipsoid(x,y,z,rx,ry,rz,b,c),qq=Ellipsoid(x,y,z,rx,ry,rz,b,d);V3 np=EllipsoidNormal(p-center,rx,ry,rz),nq=EllipsoidNormal(q-center,rx,ry,rz),npp=EllipsoidNormal(pp-center,rx,ry,rz),nqq=EllipsoidNormal(qq-center,rx,ry,rz);SmoothTri(p,np,q,nq,qq,nqq,color);SmoothTri(p,np,qq,nqq,pp,npp,color);}}
  static V3 EllipsoidNormal(V3 p,float rx,float ry,float rz){return new V3(p.X/(rx*rx),p.Y/(ry*ry),p.Z/(rz*rz)).Unit;}
  static V3 Ellipsoid(float x,float y,float z,float rx,float ry,float rz,double a,double b){return new V3(x+rx*(float)(Math.Cos(a)*Math.Cos(b)),y+ry*(float)(Math.Cos(a)*Math.Sin(b)),z+rz*(float)Math.Sin(a));}
  public void Beam(V3 a,V3 b,float radius,Color color){V3 dir=(b-a).Unit,u=V3.Cross(dir,Math.Abs(dir.Z)>.9f?new V3(1,0,0):new V3(0,0,1)).Unit*radius,v=V3.Cross(dir,u).Unit*radius;for(int i=0;i<6;i++){double aa=i*Math.PI/3,bb=(i+1)*Math.PI/3;V3 p=u*(float)Math.Cos(aa)+v*(float)Math.Sin(aa),q=u*(float)Math.Cos(bb)+v*(float)Math.Sin(bb);Quad(a+p,a+q,b+q,b+p,color);}}
 }
}

