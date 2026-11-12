using System;
namespace Verdelia3D {
 public sealed partial class Mesh {
  // Immutable samples use the same expression and rounding as the original loops.
  static readonly float[][] circleSamples=CreateCircleSamples();
  static float[][] CreateCircleSamples(){float[][] samples=new float[65][];for(int sides=1;sides<samples.Length;sides++)samples[sides]=CreateCircle(sides);return samples;}
  static float[] CreateCircle(int sides){float[] result=new float[(sides+1)*2];for(int i=0;i<=sides;i++){double angle=i*Math.PI*2/sides;result[i*2]=(float)Math.Cos(angle);result[i*2+1]=(float)Math.Sin(angle);}return result;}
  static float[] CircleSamples(int sides){return sides>0&&sides<circleSamples.Length?circleSamples[sides]:CreateCircle(sides);}
 }
}
