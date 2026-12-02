Shader "Verdelia/ArchitectureSurface" {
 Properties {_BaseMap("Texture",2D)="white" {} _BaseColor("Tint",Color)=(1,1,1,1) _BuildHeight("Construction height",Float)=10000}
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  HLSLINCLUDE
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
  CBUFFER_START(UnityPerMaterial)
  float4 _BaseColor;float4 _BaseMap_ST;float _BuildHeight;
  CBUFFER_END
  struct A {float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
  struct V {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
  V Vert(A a){V v;v.w=TransformObjectToWorld(a.p.xyz);v.p=TransformWorldToHClip(v.w);v.n=TransformObjectToWorldNormal(a.n);v.uv=a.uv*_BaseMap_ST.xy+_BaseMap_ST.zw;return v;}
  ENDHLSL
  Pass {
   Tags {"LightMode"="UniversalForward"} Cull Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   half4 Frag(V v,bool front:SV_IsFrontFace):SV_Target {
    clip(_BuildHeight-v.w.y);
    float3 texel=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,v.uv).rgb;
    float luminance=dot(texel,float3(.2126,.7152,.0722));
    float3 base=lerp(texel,luminance.xxx,.10)*_BaseColor.rgb;
    float3 n=normalize(v.n)*(front?1:-1);Light sun=GetMainLight(TransformWorldToShadowCoord(v.w));
    return half4(base*(SampleSH(n)+sun.color*saturate(dot(n,sun.direction))*sun.shadowAttenuation),1);
   }
   ENDHLSL
  }
  Pass {
   Tags {"LightMode"="ShadowCaster"} Cull Off ZWrite On ColorMask 0
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Shadow
   half4 Shadow(V v):SV_Target {clip(_BuildHeight-v.w.y);return 0;}
   ENDHLSL
  }
 }
}
