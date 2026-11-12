using System;
using System.Diagnostics;
using System.IO;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static void ResidentCacheChecks() {
  bool previous=Models.UseResidentCache;
  try {
   var oldMesh=new Mesh();var cached=new Mesh();float[] a=null,b=null;
   for(int age=0;age<8;age++)for(int detail=0;detail<2;detail++) {
    bool equal=true;
    for(int id=0;id<60&&equal;id++)for(int pose=0;pose<3&&equal;pose++) {
     var actor=new AmbientActor{Id=id,X=5.125f+id*.43f,Y=7.71f+id*.19f,DirectionX=(float)Math.Cos(id*.17),DirectionY=(float)Math.Sin(id*.17),Phase=id*.39+pose,Working=pose==2,ConstructionWalking=pose==1};
     oldMesh.Clear();cached.Clear();Models.UseResidentCache=false;Models.Resident(oldMesh,actor,age,detail==1);
     Models.UseResidentCache=true;Models.Resident(cached,actor,age,detail==1);
     int n=oldMesh.CopyData(ref a);equal=n==cached.CopyData(ref b);
     for(int i=0;i<n&&equal;i++)equal=a[i]==b[i];
    }
    Check(equal,"Cache personnages : égalité exacte huit attributs géométriques/couleurs/matières, âge "+age+", détail "+detail);
   }
   var times=new double[2][] {new double[5],new double[5]};
   var mesh=new Mesh();var actorBench=new AmbientActor{Id=7,X=11,Y=12,ConstructionWalking=true};
   for(int round=0;round<5;round++)for(int turn=0;turn<2;turn++) {
    int mode=(round+turn)%2;Models.UseResidentCache=mode==1;
    var watch=Stopwatch.StartNew();
    for(int i=0;i<180;i++){mesh.Clear();actorBench.Phase=i*.17;actorBench.Id=i%60;Models.Resident(mesh,actorBench,4,i%2==0);}
    watch.Stop();times[mode][round]=watch.Elapsed.TotalMilliseconds;
   }
   Array.Sort(times[0]);Array.Sort(times[1]);
   File.WriteAllText(Path.Combine(TestRoot,"resident-cache-benchmark.txt"),"180 personnages, 5 séries alternées, médiane ms\nSans cache="+times[0][2]+"\nAvec cache="+times[1][2]);
  } finally {Models.UseResidentCache=previous;}
 }
}
