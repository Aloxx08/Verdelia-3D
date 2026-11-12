using UnityEngine;
using Verdelia3D;
public static partial class PrototypeTests {
 static void ActorBufferChecks(){
  var root=new GameObject("Buffer validation");var camera=root.AddComponent<UnityEngine.Camera>();var sun=root.AddComponent<Light>();
  var renderer=new Verdelia3D.Renderer(root.transform,camera,sun);renderer.LegacyActorBuffers=false;
  try {
   var source=new Verdelia3D.Mesh();int[] sizes={10,3,0,5,30,2};int[] retained=null;
   foreach(int size in sizes){
    source.Clear();for(int i=0;i<size;i++)source.Box(i+10,2,3,1,2,3,System.Drawing.Color.Brown);
    renderer.Upload(renderer.Objects,source,true);renderer.Upload(renderer.Actors,source,true);
    var actual=renderer.Actors;var expected=renderer.Objects;
    Check(actual.Count==source.Count,"Buffers : nombre actif "+size);
    if(size==0){Check(actual.mesh.GetIndexCount(0)==0,"Buffers : disparition sans triangles résiduels");continue;}
    var indices=actual.mesh.GetIndices(0);var reference=expected.mesh.GetIndices(0);bool equal=indices.Length==reference.Length;
    for(int i=0;i<indices.Length&&equal;i++)equal=indices[i]==reference[i];
    var av=actual.mesh.vertices;var ev=expected.mesh.vertices;var an=actual.mesh.normals;var en=expected.mesh.normals;var ac=actual.mesh.colors;var ec=expected.mesh.colors;
    for(int i=0;i<source.Count&&equal;i++)equal=av[i]==ev[i]&&an[i]==en[i]&&ac[i]==ec[i];
    Check(equal,"Buffers : triangles positions normales couleurs identiques "+size);
    Check((actual.mesh.bounds.center-expected.mesh.bounds.center).sqrMagnitude<.000001f&&(actual.mesh.bounds.size-expected.mesh.bounds.size).sqrMagnitude<.000001f,"Buffers : limites actives identiques "+size);
    if(size==10)retained=actual.indices;
    if(size==3||size==5)Check(object.ReferenceEquals(retained,actual.indices),"Buffers : capacité réutilisée "+size);
   }
  } finally {renderer.Dispose();Object.DestroyImmediate(root);}
 }
}


