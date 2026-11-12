using System;
using System.IO;
using Verdelia;
using Verdelia3D;

// Compiled with the existing sources; never loads a save or starts the game.
public static class ExportScene {
 static string destination;
 static void Write(string name, Mesh mesh, float offsetZ=0) {
  float[] data=mesh.Data();
  using(var writer=new BinaryWriter(File.Create(Path.Combine(destination,name+".bytes")))) {
   writer.Write(0x564D3031);writer.Write(mesh.Count);
   for(int i=0;i<data.Length;i+=11) {
    writer.Write(data[i]);writer.Write(data[i+2]-offsetZ);writer.Write(data[i+1]);
    writer.Write(data[i+3]);writer.Write(data[i+5]);writer.Write(data[i+4]);
    for(int c=6;c<10;c++)writer.Write(data[i+c]);
   }
  }
  Console.WriteLine(name+": "+mesh.Count+" vertices");
 }
 public static void Main(string[] args) {
  destination=args[0];Directory.CreateDirectory(destination);
  var terrain=new Mesh();Models.Terrain(terrain);Write("terrain",terrain);
  var water=new Mesh();Models.Water(water);Write("water",water);
  int[] kinds={12,0,0,1,2,7,8,9,13,4,3,5};
  for(int i=0;i<kinds.Length;i++) {
   var mesh=new Mesh();var building=new Building(kinds[i],9+(i%4)*2,9+(i/4)*2){Era=0,Level=1};
   Models.Building(mesh,building,0);Write("building"+i,mesh);
  }
  var trees=new Mesh();for(int i=0;i<24;i++)Models.Tree(trees,6+(i%8)*2,17+(i/8)*2,1.1f+(i%4)*.2f,i%2==0);Write("trees",trees);
  for(int frame=0;frame<16;frame++) {
   var person=new Mesh();var actor=new AmbientActor{Id=1,X=0,Y=0,DirectionX=0,DirectionY=1,ConstructionWalking=true,Phase=frame*Math.PI*2/16};
   Models.Resident(person,actor,0,true);
   person.Angle=0;person.Ox=person.Oy=0;person.Oz=Landscape.Height(0,0);
   person.Box(-.09f,.07f,.26f,.18f,.15f,.15f,System.Drawing.Color.FromArgb(126,92,57));
   Write("porter"+frame,person,Landscape.Height(0,0));
  }
  using(var writer=new BinaryWriter(File.Create(Path.Combine(destination,"heights.bytes")))) {
   for(int z=0;z<=128;z++)for(int x=0;x<=128;x++)writer.Write(Landscape.Height(x*.5f,z*.5f));
  }
 }
}
