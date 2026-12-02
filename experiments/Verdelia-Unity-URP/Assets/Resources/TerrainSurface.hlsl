TEXTURE2D(_GrassColor); SAMPLER(sampler_GrassColor);
TEXTURE2D(_SoilColor); TEXTURE2D(_RockColor); TEXTURE2D(_ShoreColor);
TEXTURE2D(_GrassNormal); TEXTURE2D(_SoilNormal); TEXTURE2D(_RockNormal); TEXTURE2D(_ShoreNormal);
TEXTURE2D(_GrassRough); TEXTURE2D(_SoilRough); TEXTURE2D(_RockRough); TEXTURE2D(_ShoreRough);
float _TerrainTextures;
TEXTURE2D(_PilotGrass); TEXTURE2D(_PilotSoil); TEXTURE2D(_PilotRock);
float _NaturePilot;
void GroundTextures(float3 p,float3 geometricNormal,float3 vertexColor,float material,out float3 color,out float3 normal,out float roughness) {
 float2 uv=p.xy*.65;
 float grassRed=p.z>6?126.0/255:103.0/255;
 float shore=saturate((vertexColor.r-grassRed)/(162.0/255-grassRed));
 shore=smoothstep(.12,.85,shore);
 float rock=saturate(smoothstep(.12,.4,1-geometricNormal.z)*.85+smoothstep(5.5,10,p.z)*.4);
 float soil=smoothstep(.58,.85,noise(p.xy*.32))*.32;
 float4 weights=float4((1-soil)*(1-shore)*(1-rock),soil*(1-shore)*(1-rock),rock,shore*(1-rock));
 if(material==10)weights=float4(0,1,0,0);
 float3 grass=SAMPLE_TEXTURE2D(_GrassColor,sampler_GrassColor,uv).rgb;
 float3 dirt=SAMPLE_TEXTURE2D(_SoilColor,sampler_GrassColor,uv*.8).rgb;
 float3 stone=SAMPLE_TEXTURE2D(_RockColor,sampler_GrassColor,uv*.55).rgb;
 float3 bank=SAMPLE_TEXTURE2D(_ShoreColor,sampler_GrassColor,uv*.8).rgb;
 float pilot=_NaturePilot*saturate(min(min(p.x-4,18-p.x),min(p.y-4,20-p.y)));
 grass=lerp(grass,SAMPLE_TEXTURE2D(_PilotGrass,sampler_GrassColor,uv).rgb,pilot);
 dirt=lerp(dirt,SAMPLE_TEXTURE2D(_PilotSoil,sampler_GrassColor,uv*.8).rgb,pilot);
 stone=lerp(stone,SAMPLE_TEXTURE2D(_PilotRock,sampler_GrassColor,uv*.55).rgb,pilot);
 color=grass*weights.x+dirt*weights.y+stone*weights.z+bank*weights.w;
 color*=.9+.18*noise(p.xy*.17);
 float3 tangentNormal=(SAMPLE_TEXTURE2D(_GrassNormal,sampler_GrassColor,uv).xyz*weights.x
  +SAMPLE_TEXTURE2D(_SoilNormal,sampler_GrassColor,uv*.8).xyz*weights.y
  +SAMPLE_TEXTURE2D(_RockNormal,sampler_GrassColor,uv*.55).xyz*weights.z
  +SAMPLE_TEXTURE2D(_ShoreNormal,sampler_GrassColor,uv*.8).xyz*weights.w)*2-1;
 tangentNormal.xy*=.45;
 float3 tangent=normalize(float3(geometricNormal.z,0,-geometricNormal.x));
 float3 bitangent=cross(geometricNormal,tangent);
 normal=normalize(tangent*tangentNormal.x+bitangent*tangentNormal.y+geometricNormal*tangentNormal.z);
 roughness=SAMPLE_TEXTURE2D(_GrassRough,sampler_GrassColor,uv).r*weights.x
  +SAMPLE_TEXTURE2D(_SoilRough,sampler_GrassColor,uv*.8).r*weights.y
  +SAMPLE_TEXTURE2D(_RockRough,sampler_GrassColor,uv*.55).r*weights.z
  +SAMPLE_TEXTURE2D(_ShoreRough,sampler_GrassColor,uv*.8).r*weights.w;
}
