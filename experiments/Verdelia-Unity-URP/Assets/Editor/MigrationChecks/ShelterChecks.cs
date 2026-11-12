using Verdelia;
using Verdelia3D;
using UnityEngine;
public static partial class PrototypeTests {
 static void ShelterChecks() {
  try {
   foreach(var target in new[]{new Building(0,7,7){Era=0},new Building(0,7,7){Era=1},new Building(6,7,7){Era=0},new Building(1,7,7){Era=0}}) {
    var mesh=new Verdelia3D.Mesh();
    ShelterMaterials.Enabled=false;Models.Building(mesh,target,4);var original=mesh.Data();
    mesh.Clear();ShelterMaterials.Enabled=true;Models.Building(mesh,target,4);var changed=mesh.Data();
    bool equal=changed.Length==original.Length;int hide=0,wood=0;
    for(int i=0;equal&&i<original.Length;i++){
     if(i%11==10&&changed[i]==13){hide++;equal=original[i]==7;}
     else if(i%11==10&&changed[i]==14){wood++;equal=original[i]==3;}
     else equal=original[i]==changed[i];
    }
    bool intended=target.Kind==0&&target.Era==0;
    Check(equal&&(intended?hide>0&&wood>0:hide==0&&wood==0),"Abri : géométrie et portée des matières "+target.Kind+"/"+target.Era);
   }
   var material=new Material(Shader.Find("Verdelia/GameSurface"));
   ShelterMaterials.Apply(material);
   Check(material.GetTexture("_ShelterHide")!=null&&material.GetTexture("_ShelterPoles")!=null,"Abri : peau et bois chargés");
   Object.DestroyImmediate(material);
  } finally {ShelterMaterials.Enabled=true;}
 }
}
