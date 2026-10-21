using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
namespace Verdelia3D {
 public sealed class FramePump : IDisposable {
  [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint period);
  [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint period);
  readonly Control owner;readonly Action render;readonly Func<int> rate;readonly System.Threading.Timer alarm;readonly Stopwatch clock=new Stopwatch();
  volatile bool active,disposed;bool precise;int queued;double deadline,sampleStart;int sampleFrames;
  public long Frames {get;private set;}public double Fps {get;private set;}
  public FramePump(Control control,Action frame,Func<int> framesPerSecond){owner=control;render=frame;rate=framesPerSecond;alarm=new System.Threading.Timer(Wake,null,Timeout.Infinite,Timeout.Infinite);}
  public void SetActive(bool enabled){if(disposed||active==enabled)return;active=enabled;if(enabled){precise=timeBeginPeriod(1)==0;clock.Restart();deadline=sampleStart=0;sampleFrames=0;Frames=0;Fps=0;alarm.Change(0,Timeout.Infinite);}else{alarm.Change(Timeout.Infinite,Timeout.Infinite);if(precise){timeEndPeriod(1);precise=false;}}}
  void Wake(object state){if(!active||disposed||Interlocked.Exchange(ref queued,1)!=0)return;try{owner.BeginInvoke((Action)Dispatch);}catch(InvalidOperationException){Interlocked.Exchange(ref queued,0);}}
  void Dispatch(){try{if(!active||disposed||owner.IsDisposed)return;render();Frames++;sampleFrames++;double now=clock.Elapsed.TotalSeconds;if(now-sampleStart>=.5){Fps=sampleFrames/(now-sampleStart);sampleFrames=0;sampleStart=now;}}
   finally{Interlocked.Exchange(ref queued,0);if(active&&!disposed){double period=1.0/Math.Max(1,rate()),now=clock.Elapsed.TotalSeconds;deadline+=period;if(deadline<now-period)deadline=now;alarm.Change(Math.Max(1,(int)Math.Ceiling((deadline-now)*1000)),Timeout.Infinite);}}}
  public void Dispose(){if(disposed)return;SetActive(false);disposed=true;alarm.Dispose();}
 }

}
