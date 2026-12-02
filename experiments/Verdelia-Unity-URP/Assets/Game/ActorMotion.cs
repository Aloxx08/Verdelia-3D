using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 public sealed partial class Renderer {
  readonly Dictionary<Porter,Vector2> previousPositions=new Dictionary<Porter,Vector2>();
  internal void CaptureMotion(World world){
   previousPositions.Clear();foreach(var p in world.Data.Porters)previousPositions[p]=new Vector2((float)p.X,(float)p.Y);
  }
  internal Vector2 DisplayPosition(Porter p,float alpha){
   Vector2 previous;var current=new Vector2((float)p.X,(float)p.Y);
   return previousPositions.TryGetValue(p,out previous)?Vector2.Lerp(previous,current,Mathf.Clamp01(alpha)):current;
  }
 }
}
