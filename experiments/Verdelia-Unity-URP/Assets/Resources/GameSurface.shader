Shader "Verdelia/GameSurface" {
 Properties { _NaturePilot("Nature pilot",Float)=0 _PilotGrass("Pilot grass",2D)="white" {} _PilotSoil("Pilot soil",2D)="white" {} _PilotRock("Pilot rock",2D)="white" {} _CityGrain("City surface details",2DArray)="" {} _CityTextures("City textures",Float)=1  _ShelterHide("Shelter hide",2D)="white" {} _ShelterPoles("Shelter poles",2D)="white" {}  _TerrainTextures("Terrain textures",Float)=0 _GrassColor("Grass Color",2D)="white" {} _GrassNormal("Grass Normal",2D)="white" {} _GrassRough("Grass Rough",2D)="white" {} _SoilColor("Soil Color",2D)="white" {} _SoilNormal("Soil Normal",2D)="white" {} _SoilRough("Soil Rough",2D)="white" {} _RockColor("Rock Color",2D)="white" {} _RockNormal("Rock Normal",2D)="white" {} _RockRough("Rock Rough",2D)="white" {} _ShoreColor("Shore Color",2D)="white" {} _ShoreNormal("Shore Normal",2D)="white" {} _ShoreRough("Shore Rough",2D)="white" {}  _BaseColor("Base", Color)=(1,1,1,1) _BaseMap("Base map",2D)="white" {} _Cutoff("Cutoff",Range(0,1))=0.5 _Cull("Cull",Float)=0 _Water("Water",Float)=0 _Opacity("Opacity",Float)=1 _GameTime("Time",Float)=0 _SrcBlend("Source",Float)=1 _DstBlend("Destination",Float)=0 _ZWrite("Depth",Float)=1 }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass {
   Tags { "LightMode"="UniversalForward" }
   Cull Off
   Blend [_SrcBlend] [_DstBlend]
   ZWrite [_ZWrite]
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   float _Water,_Opacity,_GameTime;
   struct Attributes {float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float m:TEXCOORD0;float3 character:TEXCOORD1;};
   struct Varyings {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float m:TEXCOORD2;float3 character:TEXCOORD3;};
   Varyings Vert(Attributes v){Varyings o;o.p=TransformObjectToHClip(v.p.xyz);o.w=TransformObjectToWorld(v.p.xyz);o.n=TransformObjectToWorldNormal(v.n);o.c=v.c;o.m=v.m;o.character=v.character;return o;}
   float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
   float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
   #include "TerrainSurface.hlsl"
   TEXTURE2D(_ShelterHide); SAMPLER(sampler_ShelterHide); TEXTURE2D(_ShelterPoles);
   TEXTURE2D_ARRAY(_CityGrain); SAMPLER(sampler_CityGrain); float _CityTextures;
   int BuildingLayer(float m,bool industrial) {
    if(m==2)return industrial?6:8;
    if(m==3)return 0;
    if(m==4)return industrial?6:2;
    if(m==5)return 5;
    if(m==7)return 4;
    if(m==9)return 3;
    if(m==11)return 1;
    return 7;
   }
   half4 Frag(Varyings i,bool front:SV_IsFrontFace):SV_Target {
    float3 vWorld=i.w.xzy;float3 n=normalize(i.n.xzy)*(front?1:-1);float3 c=pow(i.c.rgb,2.2);float m=floor(i.m+.5);
    bool building=m>=20,industrial=m>=40;
    if(building)m-=industrial?40:20;
    float2 uv=abs(n.z)>.65?vWorld.xy:abs(n.x)>abs(n.y)?vWorld.yz:vWorld.xz;
    float detail=1-smoothstep(.012,.08,length(fwidth(uv)));
    float fine=noise(uv*95),coarse=noise(uv*7),tex=.97+.06*coarse,relief=0;
    if(m==1){float patches=noise(vWorld.xy*.55)*.6+noise(vWorld.xy*3)*.4;tex=.78+.39*patches+detail*(fine-.5)*.13;float rock=saturate(smoothstep(.12,.4,1-n.z)*.8+smoothstep(5.5,10,vWorld.z)*.45);c=lerp(c,float3(.25,.245,.22),rock);c=lerp(c*float3(.86,.95,.79),c*float3(1.10,1.04,.91),patches);}
    if(m==2){tex=.87+.19*coarse+detail*(fine-.5)*.14;relief=(coarse*.0015+fine*.0006)*detail;}
    if(m==3){float grain=noise(float2(uv.x*110+sin(uv.y*12)*2,uv.y*5));tex=lerp(.95,.8+.28*grain,detail);relief=grain*.00065*detail;}
    if(m==4){tex=.92+.1*coarse+detail*(fine-.5)*.07;tex*=.9+.1*smoothstep(.08,.48,vWorld.z);relief=fine*.00045*detail;}
    if(m==5){tex=.94+.1*coarse+detail*(fine-.5)*.1;relief=fine*.0005*detail;}
    if(m==11){float2 tiled=uv*float2(11,19);tiled.x+=(floor(tiled.y)-2*floor(floor(tiled.y)/2))*.5;float2 f=frac(tiled);float edge=min(min(f.x,1-f.x),min(f.y,1-f.y));float mortar=1-smoothstep(.025,.09,edge);tex=.9+.15*hash(floor(tiled));c=lerp(c,float3(.19,.17,.135),mortar*.55*detail);relief=(1-mortar)*.0015*detail;}
    if(m==6)tex=.72+.42*noise(uv*23)+detail*(fine-.5)*.2;
    if(m==7)tex=.94+detail*(fine-.5)*.13;
    if(m==8)tex=.98;
    if(m==9)tex=.83+.3*noise(uv*3);
    if(m==10)tex=.8+.27*coarse+detail*(fine-.5)*.2;
    if(m==12)tex=lerp(.93,.82+.22*noise(float2(uv.x*130,uv.y*11)),detail);
    float groundRoughness=1;
    if(m==13) {
     float3 w=pow(abs(n),4); w/=max(dot(w,float3(1,1,1)),.0001);
     float3 p=vWorld*2.25;
     float grain=dot(w,float3(SAMPLE_TEXTURE2D(_ShelterHide,sampler_ShelterHide,p.yz).r,
                              SAMPLE_TEXTURE2D(_ShelterHide,sampler_ShelterHide,p.xz).r,
                              SAMPLE_TEXTURE2D(_ShelterHide,sampler_ShelterHide,p.xy).r));
     tex=clamp(.36+grain*15,.46,1.65);
     relief=grain*.006*detail;
    }
    if(m==14) {
     float2 poleUV=float2((vWorld.x*.81+vWorld.y*.59)*12,vWorld.z*1.7);
     float3 bark=SAMPLE_TEXTURE2D(_ShelterPoles,sampler_ShelterHide,poleUV).rgb;
     float grain=dot(bark,float3(.3,.6,.1));
     tex=clamp(.38+grain*3,.45,1.65);
     relief=grain*.0015*detail;
    }
    if(_CityTextures>.5 && (building || i.character.z>.5)){
     bool person=i.character.z>.5;
     float layer=person?floor(i.character.z+.5)-1:BuildingLayer(m,industrial);
     float2 coords=person?i.character.xy:uv*(m==11?1.4:m==5?1.6:m==12?2.5:2.1);
     float grain=SAMPLE_TEXTURE2D_ARRAY(_CityGrain,sampler_CityGrain,coords,layer).r-.502;
     float contrast=person?(layer==10?.25:.75):(m==9?.42:1.12);
     tex*=1+contrast*grain;
     relief+=max(0,grain+.5)*(person?.00018:.0012)*detail;
    }
    c*=tex;
    if(relief>0){float3 dx=ddx(vWorld),dy=ddy(vWorld),tx=cross(dy,n),ty=cross(n,dx);float determinant=dot(dx,tx);float3 gradient=ddx(relief)*tx+ddy(relief)*ty;n=normalize(abs(determinant)*n-sign(determinant)*gradient);}
    if(_TerrainTextures>.5&&(m==1||m==10))GroundTextures(vWorld,n,i.c.rgb,m,c,n,groundRoughness);
    if(_Water>.5){n=normalize(float3(.06*sin(vWorld.x*4+_GameTime*1.1),.05*cos(vWorld.y*4.5-_GameTime*.8),1));c*=.95+.1*sin(vWorld.x*7+vWorld.y*3+_GameTime)*sin(vWorld.y*5-_GameTime*.8);}
    n=n.xzy;
    Light light=GetMainLight(TransformWorldToShadowCoord(i.w));float visibility=.3+.7*light.shadowAttenuation;
    float diffuse=max(dot(n,light.direction),0);
    float3 ambient=float3(.34,.40,.47)*(.72+.28*max(n.y,0));float3 radiance=c*(ambient+float3(1.02,.95,.82)*diffuse*visibility*.95);
    float3 view=normalize(_WorldSpaceCameraPos-i.w);if(m==6)radiance+=c*.12*pow(max(dot(view,-light.direction),0),3)*visibility;
    float spec=pow(max(dot(n,normalize(light.direction+view)),0),_Water>.5?70:m==9?90:28);radiance+=float3(1,.96,.86)*spec*visibility*(_Water>.5?.33:m==9?.32:m==8?.035:.012);
    if(_TerrainTextures>.5&&(m==1||m==10))radiance-=float3(1,.96,.86)*spec*visibility*.012*groundRoughness;
    float fog=smoothstep(60,210,distance(_WorldSpaceCameraPos,i.w));radiance=lerp(max(radiance,0),pow(float3(.63,.73,.77),2.2),fog*.8);
    return half4(radiance,i.c.a*_Opacity);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}



