using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// Isolated visual experiment. No SaveStore, economy or original save path.
public sealed class VerdeliaPreview : MonoBehaviour {
 readonly Mesh[] frames=new Mesh[16];
 readonly MeshFilter[] porters=new MeshFilter[12];
 float[] heights;
 Camera view;
 Vector3 target=new Vector3(12,0,12);
 float yaw=35,pitch=48,distance=15,elapsed,seconds;
 int count;float fps;
 bool moving=true,uncapped;
 Material surface;
 void Start() {
  QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
  surface=new Material(Shader.Find("Verdelia/VertexLit"));
  var bytes=Resources.Load<TextAsset>("Verdelia/heights").bytes;
  heights=new float[bytes.Length/4];Buffer.BlockCopy(bytes,0,heights,0,bytes.Length);
  Add("Terrain",Load("terrain"));Add("Eau",Load("water"));Add("Arbres",Load("trees"));
  for(int i=0;i<12;i++)Add("Bâtiment "+(i+1),Load("building"+i));
  for(int i=0;i<16;i++)frames[i]=Load("porter"+i);
  for(int i=0;i<porters.Length;i++)porters[i]=Add("Porteur "+(i+1),frames[0]);
  var sun=new GameObject("Soleil").AddComponent<Light>();sun.type=LightType.Directional;
  sun.transform.rotation=Quaternion.Euler(48,-35,0);sun.color=new Color(1,.94f,.82f);sun.intensity=1.5f;
  sun.shadows=LightShadows.Soft;sun.shadowBias=.03f;sun.shadowNormalBias=.1f;
  RenderSettings.ambientMode=AmbientMode.Trilight;
  RenderSettings.ambientSkyColor=new Color(.48f,.59f,.72f);
  RenderSettings.ambientEquatorColor=new Color(.36f,.4f,.33f);
  RenderSettings.ambientGroundColor=new Color(.16f,.14f,.11f);
  RenderSettings.fog=true;RenderSettings.fogColor=new Color(.65f,.74f,.78f);
  RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.006f;
  view=new GameObject("Caméra").AddComponent<Camera>();view.tag="MainCamera";
  view.backgroundColor=RenderSettings.fogColor;view.clearFlags=CameraClearFlags.SolidColor;
  view.nearClipPlane=.1f;view.farClipPlane=200;view.fieldOfView=45;view.allowHDR=true;
  UpdateCamera();
  if(Array.IndexOf(Environment.GetCommandLineArgs(),"-verdeliaBenchmark")>=0)StartCoroutine(Benchmark());
 }
 System.Collections.IEnumerator Benchmark() {
  uncapped=true;Application.targetFrameRate=-1;
  yield return new WaitForSecondsRealtime(3);
  int first=Time.frameCount;float start=Time.realtimeSinceStartup;
  yield return new WaitForSecondsRealtime(10);
  float duration=Time.realtimeSinceStartup-start;
  string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"..","Validation"));Directory.CreateDirectory(folder);
  File.WriteAllText(Path.Combine(folder,"benchmark.txt"),"Scene visuelle seule, simulation non migree\nGPU="+SystemInfo.graphicsDeviceName+"\nResolution="+Screen.width+"x"+Screen.height+"\nFrames="+(Time.frameCount-first)+"\nSeconds="+duration+"\nFPS="+((Time.frameCount-first)/duration));
  ScreenCapture.CaptureScreenshot(Path.Combine(folder,"apercu.png"));
  yield return new WaitForSecondsRealtime(2);
  Application.Quit();
 }
 Mesh Load(string name) {
  var asset=Resources.Load<TextAsset>("Verdelia/"+name);
  if(asset==null)throw new InvalidDataException("Export absent : "+name);
  using(var r=new BinaryReader(new MemoryStream(asset.bytes))) {
   if(r.ReadInt32()!=0x564D3031)throw new InvalidDataException(name);
   int n=r.ReadInt32();if(n<0||n%3!=0||asset.bytes.Length!=8+n*40)throw new InvalidDataException(name);
   var vertices=new Vector3[n];var normals=new Vector3[n];var colors=new Color[n];var triangles=new int[n];
   for(int i=0;i<n;i++) {
    vertices[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    normals[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    colors[i]=new Color(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle()).linear;
    triangles[i]=i%3==1?i+1:i%3==2?i-1:i;
   }
   var mesh=new Mesh{name=name,indexFormat=IndexFormat.UInt32};
   mesh.vertices=vertices;mesh.normals=normals;mesh.colors=colors;mesh.triangles=triangles;mesh.RecalculateBounds();
   mesh.UploadMeshData(true);return mesh;
  }
 }
 MeshFilter Add(string name,Mesh mesh) {
  var item=new GameObject(name);item.transform.SetParent(transform,false);
  var filter=item.AddComponent<MeshFilter>();filter.sharedMesh=mesh;
  var renderer=item.AddComponent<MeshRenderer>();renderer.sharedMaterial=surface;
  return filter;
 }
 float Height(float x,float z) {
  float px=Mathf.Clamp(x*2,0,127.999f),pz=Mathf.Clamp(z*2,0,127.999f);
  int ix=(int)px,iz=(int)pz;
  return Mathf.Lerp(Mathf.Lerp(heights[iz*129+ix],heights[iz*129+ix+1],px-ix),Mathf.Lerp(heights[(iz+1)*129+ix],heights[(iz+1)*129+ix+1],px-ix),pz-iz);
 }
 void Update() {
  if(view==null)return;
  seconds+=Time.unscaledDeltaTime;count++;
  if(seconds>=1){fps=count/seconds;seconds=0;count=0;}
  if(moving)elapsed+=Time.deltaTime;
  for(int i=0;i<porters.Length;i++) {
   float phase=(elapsed*.55f+i*.65f)%12;
   float x=phase<6?9+phase:21-phase,z=10.4f+(i%3)*2;
   porters[i].transform.position=new Vector3(x,Height(x,z),z);
   porters[i].transform.rotation=Quaternion.Euler(0,phase<6?90:-90,0);
   porters[i].sharedMesh=frames[(int)(elapsed*14+i*2)%16];
  }
 }
 void UpdateCamera() {
  target.y=Height(target.x,target.z);
  view.transform.position=target+Quaternion.Euler(pitch,yaw,0)*new Vector3(0,0,-distance);
  view.transform.LookAt(target);
 }
 void OnGUI() {
  if(view==null)return;
  GUI.Box(new Rect(16,16,460,142),"VERDÉLIA — ESSAI UNITY URP");
  GUI.Label(new Rect(30,44,440,24),"12 bâtiments • 12 porteurs visuels • "+fps.ToString("F0")+" FPS");
  GUI.Label(new Rect(30,68,440,24),"Clic droit : déplacer | Molette : zoom | Glisser molette : tourner");
  if(GUI.Button(new Rect(30,101,125,30),moving?"Pause porteurs":"Reprendre"))moving=!moving;
  if(GUI.Button(new Rect(165,101,135,30),uncapped?"Limiter à 60 FPS":"FPS sans limite")){uncapped=!uncapped;Application.targetFrameRate=uncapped?-1:60;}
  if(GUI.Button(new Rect(310,101,145,30),"Recentrer")){target=new Vector3(12,0,12);distance=15;yaw=35;pitch=48;UpdateCamera();}
  var e=Event.current;
  if(e.type==EventType.ScrollWheel){distance=Mathf.Clamp(distance+e.delta.y,5.5f,100);UpdateCamera();e.Use();}
  if(e.type==EventType.MouseDrag&&e.button==2){yaw+=e.delta.x*.4f;pitch=Mathf.Clamp(pitch+e.delta.y*.3f,20,80);UpdateCamera();e.Use();}
  if(e.type==EventType.MouseDrag&&e.button==1){var right=view.transform.right;var forward=Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).normalized;target+=(-right*e.delta.x+forward*e.delta.y)*distance*.0015f;target.x=Mathf.Clamp(target.x,0,64);target.z=Mathf.Clamp(target.z,0,64);UpdateCamera();e.Use();}
 }
}
