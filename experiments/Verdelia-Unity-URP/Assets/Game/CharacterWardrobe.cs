using UnityEngine;
namespace Verdelia3D {
 internal static class CharacterWardrobe {
  static readonly Color32[] skins={new Color32(207,165,130,255),new Color32(155,111,79,255),new Color32(226,187,153,255),new Color32(115,79,58,255),new Color32(178,128,90,255),new Color32(191,148,112,255)};
  static readonly Color32[] hairs={new Color32(65,47,34,255),new Color32(38,34,31,255),new Color32(118,86,52,255),new Color32(52,39,32,255),new Color32(137,124,105,255),new Color32(84,48,32,255)};
  static readonly Color32[] early={new Color32(157,128,86,255),new Color32(114,94,69,255),new Color32(177,155,114,255),new Color32(131,110,86,255),new Color32(159,111,80,255),new Color32(123,133,101,255)};
  static readonly Color32[] later={new Color32(85,125,117,255),new Color32(154,103,73,255),new Color32(111,122,147,255),new Color32(160,146,111,255),new Color32(124,103,125,255),new Color32(100,125,88,255)};
  internal static int Variant(int x,int y,int slot)=>((x*17+y*7)*2+slot)%6;
  internal static Color Skin(int variant)=>skins[variant%6];
  internal static Color Hair(int variant)=>hairs[variant%6];
  internal static Color Cloth(int age,int variant)=>age<2?early[variant%6]:age==3?Color.Lerp(later[variant%6],new Color(.86f,.81f,.67f),.45f):later[(variant+age)%6];
  internal static System.Drawing.Color DrawingCloth(int age,int variant){Color32 c=Cloth(age,variant);return System.Drawing.Color.FromArgb(c.r,c.g,c.b);}
 }
}
