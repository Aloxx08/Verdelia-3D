using UnityEngine;

namespace Verdelia3D {
 public static class ShelterMaterials {
  public static bool Enabled = true;

  public static void Apply(Material target) {
   target.SetTexture("_ShelterHide", Resources.Load<Texture2D>("Shelter/Leather001_1K-JPG_Color"));
   target.SetTexture("_ShelterPoles", Resources.Load<Texture2D>("Shelter/Bark001_1K-JPG_Color"));
  }
 }
}
