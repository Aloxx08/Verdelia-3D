using System;
using System.IO;
using UnityEngine;
using Verdelia;
using Verdelia3D;
public sealed partial class VerdeliaGame {
 bool mainMenu;
 float menuSince,transitionSince=-1;
 Action menuAction;
 readonly float[] buttonHover=new float[5];
 Font menuFont,menuTitleFont;
 bool Reviewing=>Array.IndexOf(Environment.GetCommandLineArgs(),"-verdeliaReview")>=0;
 void BeginMenu(){
  Open(VisualWorld(0,12),true);mainMenu=true;menuSince=Time.unscaledTime;
  Game.Camera.X=10;Game.Camera.Y=11;Game.Camera.Distance=15;Game.Camera.Pitch=.87f;Game.AllowInput=false;
 }
 void AnimateMenu(){
  if(!mainMenu)return;
  float t=Time.unscaledTime-menuSince;
  Game.Camera.Yaw=.72f+Mathf.Sin(t*.045f)*.22f;Game.Camera.Distance=15+Mathf.Sin(t*.07f)*.65f;
  if(menuAction!=null&&Time.unscaledTime-transitionSince>.24f){var action=menuAction;menuAction=null;transitionSince=-1;Try(action);}
 }
 void MenuTransition(Action action){if(menuAction!=null)return;menuAction=action;transitionSince=Time.unscaledTime;}
 GUIStyle MenuStyle(int size,Color color,bool title=false){
  if(!menuFont)menuFont=Font.CreateDynamicFontFromOSFont("Segoe UI",18);
  if(!menuTitleFont)menuTitleFont=Font.CreateDynamicFontFromOSFont("Georgia",48);
  return new GUIStyle(GUI.skin.label){font=title?menuTitleFont:menuFont,fontSize=size,normal={textColor=color},wordWrap=true};
 }
 static void MenuFill(Rect r,Color color){Color before=GUI.color;color.a*=before.a;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=before;}
 void MenuButton(int index,Rect r,string label,string hint,bool enabled,Action action){
  bool hovered=enabled&&r.Contains(Event.current.mousePosition);
  if(Event.current.type==EventType.Repaint)buttonHover[index]=Mathf.MoveTowards(buttonHover[index],hovered?1:0,Time.unscaledDeltaTime*7);
  float hover=buttonHover[index];var paper=new Color(.96f,.91f,.81f);var copper=new Color(.78f,.54f,.31f);
  MenuFill(r,Color.Lerp(new Color(.12f,.14f,.12f,.88f),new Color(.25f,.28f,.22f,.97f),hover));
  MenuFill(new Rect(r.x,r.y,3,r.height),enabled?Color.Lerp(copper,paper,hover):new Color(.34f,.35f,.31f));
  GUI.Label(new Rect(r.x+20+hover*4,r.y+9,r.width-56,30),label,MenuStyle(21,enabled?paper:new Color(.52f,.54f,.48f)));
  GUI.Label(new Rect(r.x+21+hover*4,r.y+39,r.width-48,24),hint,MenuStyle(12,enabled?new Color(.71f,.74f,.65f):new Color(.45f,.47f,.42f)));
  GUI.Label(new Rect(r.xMax-31,r.y+21,23,30),"›",MenuStyle(24,enabled?paper:Color.gray));
  GUI.enabled=enabled&&menuAction==null;
  if(GUI.Button(r,GUIContent.none,GUIStyle.none))action();GUI.enabled=true;
 }
 void DrawMainMenu(){
  float scale=Math.Min(Screen.width/1120f,Screen.height/740f);
  GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
  float w=Screen.width/scale,h=Screen.height/scale;
  MenuFill(new Rect(0,0,w,h),new Color(.035f,.055f,.045f,.24f));
  float entrance=Mathf.SmoothStep(0,1,(Time.unscaledTime-menuSince)/.7f),x=56-(1-entrance)*20,y=Math.Max(34,(h-650)/2);
  Color previous=GUI.color;GUI.color=new Color(1,1,1,entrance);
  MenuFill(new Rect(x-24,y-10,443,650),new Color(.065f,.085f,.073f,.92f));
  var paper=new Color(.97f,.92f,.82f);var muted=new Color(.72f,.75f,.65f);
  GUI.Label(new Rect(x,y+18,390,24),"À TRAVERS LES ÂGES",MenuStyle(13,new Color(.83f,.64f,.39f)));
  GUI.Label(new Rect(x-3,y+47,405,81),"Verdélia",MenuStyle(59,paper,true));
  MenuFill(new Rect(x+2,y+135,58,2),new Color(.78f,.54f,.31f));
  GUI.Label(new Rect(x,y+158,365,57),"Une vallée à habiter.\nUne civilisation à faire grandir.",MenuStyle(19,paper));
  bool exists=!Reviewing&&File.Exists(SavePath);
  MenuButton(0,new Rect(x,y+243,392,70),"Continuer",exists?"Retrouver ton village":"Aucune partie enregistrée",exists,()=>MenuTransition(()=>{string message;Open(SaveStore.Load(SavePath,out message));if(message!=null)Game.Status=message;}));
  MenuButton(1,new Rect(x,y+325,392,70),confirmNew?"Confirmer la nouvelle partie":"Nouvelle partie",confirmNew?"La partie actuelle sera remplacée":"Fonder une communauté au Paléolithique",true,()=>{
   if(exists&&!confirmNew){confirmNew=true;return;}
   MenuTransition(()=>{Open(new World());Game.Save();confirmNew=false;});
  });
  bool import=!Reviewing&&!exists&&File.Exists(SaveStore.DefaultPath);
  MenuButton(2,new Rect(x,y+407,392,70),"Importer une partie 3D",import?"Reprendre une copie de ton ancien village":"Disponible avant ta première partie",import,()=>MenuTransition(()=>Open(UnitySaveImport.Copy(SaveStore.DefaultPath,SavePath))));
  MenuButton(3,new Rect(x,y+489,392,70),"Quitter","À bientôt dans la vallée",true,()=>MenuTransition(()=>Application.Quit()));
  GUI.Label(new Rect(x,y+592,390,30),"CONSTRUIRE · RELIER · FAIRE PROSPÉRER",MenuStyle(11,muted));
  GUI.Label(new Rect(w-365,h-58,320,27),"Le village s’éveille.",MenuStyle(21,paper,true));
  GUI.color=previous;
  if(menuAction!=null)MenuFill(new Rect(0,0,w,h),new Color(.045f,.06f,.05f,Mathf.Clamp01((Time.unscaledTime-transitionSince)/.24f)));
  if(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Escape){confirmNew=false;Event.current.Use();}
  GUI.matrix=Matrix4x4.identity;
 }
}
