using System;
using System.Collections.Generic;
using UnityEngine;
using Verdelia;
using Verdelia3D;

// Procedural, locally generated sounds. No downloads or external audio assets.
public sealed class VillageAudio : MonoBehaviour {
 const int Rate=22050;
 AudioSource bed;
 readonly List<AudioSource> voices=new List<AudioSource>();
 readonly List<AudioClip> clips=new List<AudioClip>();
 readonly Dictionary<Porter,Vector2> positions=new Dictionary<Porter,Vector2>();
 readonly Dictionary<Porter,bool> loads=new Dictionary<Porter,bool>();
 readonly System.Random random=new System.Random(6241);
 World previous;
 float birdAt,workAt,stepAt,natureAt;
 public float MasterVolume=.85f,AmbienceVolume=.8f,EffectsVolume=.8f;
 readonly System.Collections.Generic.Dictionary<AudioSource,float> gains=new System.Collections.Generic.Dictionary<AudioSource,float>();
 readonly System.Collections.Generic.Dictionary<AudioSource,Building> works=new System.Collections.Generic.Dictionary<AudioSource,Building>();
 internal int ConstructionEvents {get;private set;}
 static bool Ambient(AudioSource s)=>s.clip!=null&&(s.clip.name=="Oiseaux"||s.clip.name=="Oiseaux graves"||s.clip.name=="Oiseaux aigus"||s.clip.name=="Feuillage proche"||s.clip.name=="Eau proche");
 internal void StopEffects(){foreach(var s in voices)if(!Ambient(s))s.Stop();}
 bool muted;
 internal int PlayedEvents {get;private set;}
 internal bool Ready=>bed!=null&&bed.isPlaying&&bed.clip!=null&&clips.Count==11;
 void Awake(){
  if(FindFirstObjectByType<AudioListener>()==null)gameObject.AddComponent<AudioListener>();
  for(int i=0;i<11;i++)clips.Add(Make(i));
  bed=gameObject.AddComponent<AudioSource>();bed.playOnAwake=false;bed.loop=true;bed.clip=clips[0];bed.volume=.17f;bed.Play();
  for(int i=0;i<8;i++){var s=gameObject.AddComponent<AudioSource>();s.playOnAwake=false;voices.Add(s);}
 }
 internal void Tick(PrototypeWindow game,bool menu){
  if(Input.GetKeyDown(KeyCode.F8)){muted=!muted;bed.mute=muted;foreach(var v in voices)v.mute=muted;game.Status=muted?"Sons coupés — F8 pour réactiver":"Ambiance sonore active — F8 pour couper";}
  if(previous!=game.World){StopEffects();works.Clear();previous=game.World;positions.Clear();loads.Clear();}
  float now=Time.unscaledTime;
  bed.volume=(menu?.09f:.17f)*MasterVolume*AmbienceVolume;
  foreach(var s in voices){float gain;if(gains.TryGetValue(s,out gain))s.volume=gain*MasterVolume*(Ambient(s)?AmbienceVolume:EffectsVolume);}
  foreach(var pair in works)if(menu||!pair.Value.UnderConstruction)pair.Key.Stop();
  if(now>birdAt){Play(new[]{1,7,8}[random.Next(3)],.18f,(float)random.NextDouble()*1.6f-.8f);birdAt=now+5+(float)random.NextDouble()*8;}
  if(now>natureAt){Play(Landscape.WaterDistance(game.Camera.X,game.Camera.Y)<3?10:9,.12f,(float)random.NextDouble()-.5f);natureAt=now+9+(float)random.NextDouble()*12;}
  if(menu){StopEffects();return;}
  bool footsteps=false;
  foreach(var actor in game.Life.Actors)
   if(actor.Kind==AmbientKind.Villager&&actor.Pause<=0&&actor.RouteIndex<actor.Route.Count&&Vector2.Distance(new Vector2(actor.X,actor.Y),new Vector2(game.Camera.X,game.Camera.Y))<8){footsteps=true;break;}
  foreach(var p in game.World.Data.Porters){
   var at=new Vector2((float)p.X,(float)p.Y);Vector2 last;bool loaded=p.Amount>0&&(p.Phase==2||p.Phase==3),old;
   float distance=Vector2.Distance(at,new Vector2(game.Camera.X,game.Camera.Y));
   float volume=Mathf.Clamp01(1-distance/12)*Mathf.Clamp01(16/game.Camera.Distance);
   if(positions.TryGetValue(p,out last)&&Vector2.Distance(last,at)>.002f&&volume>0)footsteps=true;
   if(loads.TryGetValue(p,out old)&&old!=loaded&&volume>0)Play(p.Resource==0?6:p.Resource==3?5:4,.22f*volume,Mathf.Clamp((at.x-game.Camera.X)/8,-.8f,.8f));
   positions[p]=at;loads[p]=loaded;
  }
  if(footsteps&&now>stepAt){Play(2,.11f,0);stepAt=now+.32f+(float)random.NextDouble()*.12f;}
  if(now>workAt){
   foreach(var b in game.World.Data.Buildings){
    if(!b.UnderConstruction||b.ConstructionTotal-b.ConstructionRemaining<3)continue;
    float d=Vector2.Distance(new Vector2(b.X,b.Y),new Vector2(game.Camera.X,game.Camera.Y));
    if(d<12){Play(3,.22f*(1-d/12),Mathf.Clamp((b.X-game.Camera.X)/8,-.8f,.8f),b);break;}
   }
   workAt=now+.65f+(float)random.NextDouble()*.65f;
  }
 }
 void Play(int clip,float volume,float pan,Building site=null){
  foreach(var s in voices)if(!s.isPlaying){s.clip=clips[clip];gains[s]=volume;works.Remove(s);if(site!=null)works[s]=site;s.volume=volume*MasterVolume*((clip==1||clip>=7)?AmbienceVolume:EffectsVolume);s.panStereo=pan;s.pitch=.93f+(float)random.NextDouble()*.14f;s.mute=muted;s.Play();PlayedEvents++;if(clip==3)ConstructionEvents++;return;}
 }
 AudioClip Make(int kind){
  float length=kind==0?12:kind>=9?2.8f:kind==1||kind==7||kind==8?1.3f:kind==2?.18f:kind==5?.8f:.35f;
  var data=new float[(int)(Rate*length)];float low=0,phase=0;
  for(int i=0;i<data.Length;i++){
   float t=i/(float)Rate,n=(float)random.NextDouble()*2-1;
   low=Mathf.Lerp(low,n,kind==0?.018f:.2f);
   float v;
   if(kind==0)v=low*(.45f+.2f*Mathf.Sin(t*2*Mathf.PI/length));
   else if(kind==1||kind==7||kind==8){float pulse=Mathf.Repeat(t,.32f);phase+=2*Mathf.PI*((kind==7?1600:kind==8?3100:2200)+950*Mathf.Sin(pulse*(kind==8?15:9)))/Rate;v=Mathf.Sin(phase)*Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.Clamp01(pulse/.2f)),2)*.25f*Mathf.Clamp01((length-t)*4);}
   else if(kind>=9)v=low*(kind==10?.3f:.17f)*Mathf.Sin(t*Mathf.PI/length);
   else if(kind==6)v=low*.5f*Mathf.Exp(-t*13);
   else {float decay=Mathf.Exp(-t*(kind==5?8:kind==2?27:18));v=(low*.65f+Mathf.Sin(t*2*Mathf.PI*(kind==3?185:kind==5?1250:85))*.3f)*decay;}
   float edge=Mathf.Min(1,Mathf.Min(t*100,(length-t)*100));data[i]=Mathf.Clamp(v*edge,-.8f,.8f);
  }
  var clip=AudioClip.Create(new[]{"Vent et feuillage","Oiseaux","Pas sur terre","Bois et chantier","Dépôt de ressources","Outils","Bois déposé","Oiseaux graves","Oiseaux aigus","Feuillage proche","Eau proche"}[kind],data.Length,1,Rate,false);
  clip.SetData(data,0);return clip;
 }
 void OnDestroy(){foreach(var clip in clips)Destroy(clip);}
}

public sealed partial class VerdeliaGame {
 VillageAudio villageAudio;
 void UpdateVillageAudio(){
  if(villageAudio==null)villageAudio=gameObject.AddComponent<VillageAudio>();
  villageAudio.MasterVolume=masterVolume;villageAudio.AmbienceVolume=ambienceVolume;villageAudio.EffectsVolume=effectsVolume;
  villageAudio.Tick(Game,mainMenu||paused);
 }
}
