using System;

namespace Verdelia3D {
 // Slab intersection using value types: no temporary arrays for each building.
 internal static class RayBounds {
  public static bool TryHit(V3 origin, V3 direction, V3 minimum, V3 maximum, out float distance) {
   float near = 0, far = 1000;
   bool hit = ClipAxis(origin.X, direction.X, minimum.X, maximum.X, ref near, ref far)
    && ClipAxis(origin.Y, direction.Y, minimum.Y, maximum.Y, ref near, ref far)
    && ClipAxis(origin.Z, direction.Z, minimum.Z, maximum.Z, ref near, ref far);
   distance = near;
   return hit;
  }

  static bool ClipAxis(float origin, float direction, float minimum, float maximum,
                       ref float near, ref float far) {
   if (Math.Abs(direction) < .00001f)
    return origin >= minimum && origin <= maximum;

   float entry = (minimum - origin) / direction;
   float exit = (maximum - origin) / direction;
   near = Math.Max(near, Math.Min(entry, exit));
   far = Math.Min(far, Math.Max(entry, exit));
   return near <= far;
  }
 }
}
