using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 public sealed partial class Renderer {
  sealed class QuarryWorker {internal PorterRig Rig;internal float Clock;internal bool Active;internal GameObject[] Chips;}
  readonly Dictionary<Building,QuarryWorker> quarryWorkers=new Dictionary<Building,QuarryWorker>();
  readonly List<Building> removedQuarryWorkers=new List<Building>();
  UnityEngine.Mesh quarryBody,quarryTool;Material chipMaterial;
  double lastQuarryTime=-1;
  internal int ActiveQuarryWorkers {get{int count=0;foreach(var w in quarryWorkers.Values)if(w.Active)count++;return count;}}
  internal float QuarryWorkerClock {get{float clock=0;foreach(var w in quarryWorkers.Values)clock+=w.Clock;return clock;}}
  internal int QuarryChipsVisible {get{int count=0;foreach(var w in quarryWorkers.Values)foreach(var chip in w.Chips)if(chip.activeSelf)count++;return count;}}
  void RemoveQuarryWorker(QuarryWorker worker){worker.Rig.Dispose();foreach(var chip in worker.Chips)Object.Destroy(chip);}
  void SyncQuarryWorkers(World world,float remainder){
   double now=world.Data.Seconds+remainder;float dt=lastQuarryTime<0?0:Mathf.Clamp((float)(now-lastQuarryTime),0,.2f);lastQuarryTime=now;
   removedQuarryWorkers.Clear();foreach(var pair in quarryWorkers)if(!world.Data.Buildings.Contains(pair.Key)||pair.Key.UnderConstruction||!TentPilotAssets.Matches(pair.Key,world.Data.Age))removedQuarryWorkers.Add(pair.Key);
   foreach(var b in removedQuarryWorkers){RemoveQuarryWorker(quarryWorkers[b]);quarryWorkers.Remove(b);}
   foreach(var b in world.Data.Buildings){
    if(b.Kind!=8||b.UnderConstruction||!TentPilotAssets.Matches(b,world.Data.Age))continue;
    if(!quarryWorkers.TryGetValue(b,out var worker)){
     if(!quarryBody)quarryBody=PorterRig.BuilderBody(0,4);
     if(!quarryTool)quarryTool=PorterRig.StoneAxe();
     if(!chipMaterial){chipMaterial=new Material(Shader.Find("Verdelia/TentSurface"));chipMaterial.SetTexture("_BaseMap",Texture2D.whiteTexture);chipMaterial.SetColor("_BaseColor",new Color(.38f,.38f,.33f));chipMaterial.SetFloat("_BuildHeight",10000);}
     worker=new QuarryWorker{Rig=new PorterRig(root,solid,quarryBody,emptyCargo),Chips=new GameObject[5]};
     worker.Rig.EquipBuilder(quarryTool,solid,CharacterWardrobe.Skin(4));
     for(int i=0;i<worker.Chips.Length;i++){
      var chip=GameObject.CreatePrimitive(PrimitiveType.Cube);chip.name="Eclat de taille";chip.transform.SetParent(root,false);chip.transform.localScale=new Vector3(.015f,.009f,.013f);chip.GetComponent<MeshRenderer>().sharedMaterial=chipMaterial;Object.Destroy(chip.GetComponent<Collider>());chip.SetActive(false);worker.Chips[i]=chip;
     }
     quarryWorkers.Add(b,worker);
     if(tents.TryGetValue(b,out var view))foreach(string name in new[]{"Manche du percuteur","Percuteur de pierre"}){var spare=view.Root.transform.Find(name);if(spare)spare.gameObject.SetActive(false);}
    }
    worker.Active=world.Describe(b).Output[1]>0;if(worker.Active)worker.Clock+=dt;
    worker.Rig.Chop(b,worker.Clock,worker.Active,true);
    float phase=Mathf.Repeat(worker.Clock*.8f,1),age=(phase-.87f)/.8f;
    for(int i=0;i<worker.Chips.Length;i++){
     var chip=worker.Chips[i];bool visible=worker.Active&&phase>=.87f;chip.SetActive(visible);if(!visible)continue;
     float angle=i*2.4f;var origin=new Vector3(b.X+.27f,Landscape.BuildingBase(b.X,b.Y)+.305f,b.Y+.46f);
     chip.transform.position=origin+new Vector3(Mathf.Cos(angle)*.55f*age,.6f*age-2*age*age,Mathf.Sin(angle)*.55f*age);
     chip.transform.rotation=Quaternion.Euler(i*43+age*400,age*320,i*37);
    }
   }
  }
  void ClearQuarryWorkers(){foreach(var w in quarryWorkers.Values)RemoveQuarryWorker(w);quarryWorkers.Clear();if(quarryBody)Object.Destroy(quarryBody);if(quarryTool)Object.Destroy(quarryTool);if(chipMaterial)Object.Destroy(chipMaterial);lastQuarryTime=-1;}
 }
}
