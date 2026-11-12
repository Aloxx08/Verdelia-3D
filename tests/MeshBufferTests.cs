using System;
using System.Drawing;
using Verdelia3D;
public static partial class PrototypeTests {
 static void MeshBufferChecks(){
  Mesh mesh=new Mesh();for(int i=0;i<600;i++)mesh.Tri(new V3(i,0,0),new V3(i+1,0,0),new V3(i,1,0),Color.FromArgb(180,90,120,150));
  float[] data=mesh.Data(),copy=null;int length=mesh.CopyData(ref copy);bool equal=length==600*33&&mesh.Count==1800&&data.Length==length;for(int i=0;i<length;i++)equal&=copy[i]==data[i];Check(equal,"Tampon 3D : agrandissement et copie exacte de tous les attributs");
  data[0]=-999;Check(mesh.Data()[0]==0,"Tampon 3D : copie indépendante du maillage");
  mesh.Clear();mesh.Material=9;mesh.Tri(new V3(0,0,0),new V3(1,0,0),new V3(0,1,0),Color.FromArgb(180,90,120,150));length=mesh.CopyData(ref copy);Check(mesh.Count==3&&length==33&&copy[10]==9&&copy[6]==90/255f&&copy[9]==180/255f,"Tampon 3D : réutilisation sans anciens sommets et changement de matériau");
  mesh.Clear();mesh.Tri(new V3(0,0,0),new V3(1,0,0),new V3(0,1,0),Color.Red);mesh.Tri(new V3(0,0,0),new V3(1,0,0),new V3(0,1,0),Color.Blue);data=mesh.Data();Check(data[6]==1&&data[8]==0&&data[39]==0&&data[41]==1,"Tampon 3D : changements de couleur préservés");
 }
}
