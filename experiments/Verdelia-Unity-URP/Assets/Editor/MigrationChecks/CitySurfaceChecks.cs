using UnityEngine;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static void CitySurfaceChecks() {
  var mesh=new Verdelia3D.Mesh();
  try {
   for(int era=0;era<8;era++){
    bool consistent=true;
    for(int kind=0;kind<14;kind++)for(int level=1;level<=3;level++){
     var b=new Building(kind,9,11){Era=era,Level=level};
     CitySurfaces.Enabled=false;mesh.Clear();Models.Building(mesh,b,7);var old=mesh.Data();
     CitySurfaces.Enabled=true;mesh.Clear();Models.Building(mesh,b,7);var textured=mesh.Data();
     consistent &= old.Length==textured.Length;
     bool tagged=false;
     for(int i=0;consistent&&i<old.Length;i++){
      float v=textured[i];
      if(i%11==10&&v>=20){tagged=true;v-=v>=40?40:20;}
      consistent &= old[i]==v;
     }
     consistent &= era==0&&kind==0?!tagged:tagged;
    }
    Check(consistent,"Ville : géométrie et matières des 14 familles aux trois niveaux, époque "+era);
   }
   var a=new AmbientActor{Id=9,X=11,Y=9,Phase=.2,ConstructionWalking=true};
   mesh.Clear();Models.Resident(mesh,a,4,true);int n=mesh.Count;
   var rest=(Vector3[])mesh.GetCharacterUV(n).Clone();bool skin=false,cloth=false;
   a.X+=2;a.DirectionX=0;a.DirectionY=1;a.Phase+=2;
   mesh.Clear();Models.Resident(mesh,a,4,true);var moving=mesh.GetCharacterUV(n);
   bool stable=mesh.Count==n;
   for(int i=0;i<n&&stable;i++){stable &= rest[i]==moving[i];skin |= moving[i].z==11;cloth |= moving[i].z==5;}
   Check(stable&&skin&&cloth,"PNJ : peau et vêtements fixés durant marche, rotation et déplacement");
   mesh.Clear();Check(mesh.GetCharacterUV(n)[n-1]==Vector3.zero,"PNJ : retrait des coordonnées après disparition");
  } finally {CitySurfaces.Enabled=true;}
 }
}
