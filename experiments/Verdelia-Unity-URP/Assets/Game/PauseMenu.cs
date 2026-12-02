using UnityEngine;
using UnityEngine.Rendering.Universal;

public sealed partial class VerdeliaGame {
 bool paused,optionsOpen,quitConfirm,graphicsShadows=true;
 int frameLimit=60;
 float masterVolume=.85f,ambienceVolume=.8f,effectsVolume=.8f;
 string pauseMessage="";
 void LoadOptions(){
  if(Testing||Reviewing)return;
  masterVolume=PlayerPrefs.GetFloat("Audio.Master",.85f);ambienceVolume=PlayerPrefs.GetFloat("Audio.Ambience",.8f);effectsVolume=PlayerPrefs.GetFloat("Audio.Effects",.8f);
  graphicsShadows=PlayerPrefs.GetInt("Graphics.Shadows",1)!=0;frameLimit=PlayerPrefs.GetInt("Graphics.FPS",60);
  if(frameLimit!=30&&frameLimit!=60&&frameLimit!=120)frameLimit=60;
 }
 void ApplyOptions(bool persist){
  if(Game!=null)Game.Shadows=graphicsShadows;
  if(villageAudio!=null){villageAudio.MasterVolume=masterVolume;villageAudio.AmbienceVolume=ambienceVolume;villageAudio.EffectsVolume=effectsVolume;}
  if(!Testing)Application.targetFrameRate=frameLimit;
  if(persist&&!Testing&&!Reviewing){PlayerPrefs.SetFloat("Audio.Master",masterVolume);PlayerPrefs.SetFloat("Audio.Ambience",ambienceVolume);PlayerPrefs.SetFloat("Audio.Effects",effectsVolume);PlayerPrefs.SetInt("Graphics.Shadows",graphicsShadows?1:0);PlayerPrefs.SetInt("Graphics.FPS",frameLimit);PlayerPrefs.Save();}
 }
 void SetPause(bool value){
  paused=value;optionsOpen=false;quitConfirm=false;pauseMessage="";
  if(Game!=null)Game.AllowInput=!value&&!Testing;
  if(value&&Game!=null)graphicsShadows=Game.Shadows;
  if(value)villageAudio?.StopEffects();
 }
 void PauseInput(){
  var e=Event.current;
  if(Game==null||mainMenu||e.type!=EventType.KeyDown||e.keyCode!=KeyCode.Escape)return;
  if(paused&&optionsOpen){ApplyOptions(true);optionsOpen=false;}
  else if(paused&&quitConfirm)quitConfirm=false;
  else SetPause(!paused);
  e.Use();
 }
 void DrawPauseMenu(){
  var old=GUI.color;GUI.color=new Color(0,0,0,.63f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
  float scale=Mathf.Min(1,Mathf.Min(Screen.width/540f,Screen.height/620f));
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-500*scale)/2,(Screen.height-580*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
  GUI.color=new Color(.10f,.13f,.12f,.98f);GUI.DrawTexture(new Rect(0,0,500,580),Texture2D.whiteTexture);GUI.color=old;
  var label=MenuStyle(16,new Color(.92f,.94f,.88f));var button=new GUIStyle(GUI.skin.button){fontSize=16,fixedHeight=39,margin=new RectOffset(0,0,5,5)};
  GUILayout.BeginArea(new Rect(30,22,440,540));
  GUILayout.Label(optionsOpen?"OPTIONS":quitConfirm?"QUITTER LE JEU":"JEU EN PAUSE",MenuStyle(25,new Color(.91f,.77f,.48f)));
  GUILayout.Space(14);
  if(optionsOpen){
   GUILayout.Label("SON",label);
   masterVolume=VolumeSlider("Volume général",masterVolume,label);
   ambienceVolume=VolumeSlider("Ambiance : nature et oiseaux",ambienceVolume,label);
   effectsVolume=VolumeSlider("Effets : pas, travaux, livraisons",effectsVolume,label);
   GUILayout.Space(14);GUILayout.Label("GRAPHISMES",label);
   graphicsShadows=GUILayout.Toggle(graphicsShadows,"  Ombres",new GUIStyle(GUI.skin.toggle){fontSize=16,fixedHeight=28});
   GUILayout.Label("Limite d'images par seconde",label);
   int choice=frameLimit==30?0:frameLimit==120?2:1;choice=GUILayout.SelectionGrid(choice,new[]{"30 FPS","60 FPS","120 FPS"},3,button);frameLimit=choice==0?30:choice==2?120:60;
   if(GUILayout.Button(Screen.fullScreen?"Passer en fenêtre":"Passer en plein écran",button))Screen.fullScreen=!Screen.fullScreen;
   ApplyOptions(false);
   if(GUILayout.Button("Enregistrer et revenir",button)){ApplyOptions(true);optionsOpen=false;}
  }else if(quitConfirm){
   GUILayout.Label("Ta partie sera sauvegardée avant de quitter.",label);GUILayout.Space(16);
   if(GUILayout.Button("Sauvegarder et quitter",button)){if(Game.Save())Application.Quit();else pauseMessage="Sauvegarde impossible. La partie reste ouverte.";}
   if(GUILayout.Button("Annuler",button))quitConfirm=false;
  }else {
   if(GUILayout.Button("Reprendre la partie",button))SetPause(false);
   if(GUILayout.Button("Sauvegarder",button))pauseMessage=Game.Save()?"Partie sauvegardée.":"Échec de sauvegarde : "+Game.Status;
   if(GUILayout.Button("Options : son et graphismes",button))optionsOpen=true;
   if(GUILayout.Button("Annuler le placement en cours",button)){Game.Key(KeyCode.Escape,false);SetPause(false);}
   if(GUILayout.Button("Quitter le jeu…",button))quitConfirm=true;
   GUILayout.Space(18);GUILayout.Label("Échap : reprendre · F8 : couper ou réactiver le son",label);
  }
  if(pauseMessage.Length>0){GUILayout.Space(12);GUILayout.Label(pauseMessage,label);}
  GUILayout.EndArea();GUI.matrix=Matrix4x4.identity;GUI.color=old;
 }
 float VolumeSlider(string title,float value,GUIStyle style){GUILayout.Label(title+" : "+Mathf.RoundToInt(value*100)+" %",style);return GUILayout.HorizontalSlider(value,0,1,GUILayout.Height(20));}
}
