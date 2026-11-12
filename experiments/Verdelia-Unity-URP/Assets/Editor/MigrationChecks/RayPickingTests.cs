using System;
using Verdelia3D;

public static partial class PrototypeTests {
 static void RayPickingChecks() {
  V3 minimum = new V3(0, 0, 0), maximum = new V3(1, 1, 1);
  float distance;
  Check(RayBounds.TryHit(new V3(-2, .5f, .5f), new V3(1, 0, 0), minimum, maximum, out distance)
   && distance == 2, "Selection : rayon parallele a deux faces et distance d'entree");
  Check(RayBounds.TryHit(new V3(3, .5f, .5f), new V3(-1, 0, 0), minimum, maximum, out distance)
   && distance == 2, "Selection : direction negative");
  Check(RayBounds.TryHit(new V3(.5f, .5f, .5f), new V3(1, 0, 0), minimum, maximum, out distance)
   && distance == 0, "Selection : camera dans le volume");
  Check(!RayBounds.TryHit(new V3(-2, 2, .5f), new V3(1, 0, 0), minimum, maximum, out distance),
   "Selection : rayon parallele hors du volume refuse");
  Check(!RayBounds.TryHit(new V3(-2, .5f, .5f), new V3(-1, 0, 0), minimum, maximum, out distance),
   "Selection : volume derriere la camera refuse");
  Check(RayBounds.TryHit(new V3(-2, 1, .5f), new V3(1, 0, 0), minimum, maximum, out distance)
   && distance == 2, "Selection : contact sur la limite du volume conserve");
 }
}
