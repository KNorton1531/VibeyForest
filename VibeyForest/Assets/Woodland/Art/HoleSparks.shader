// Small square sparks that drift up out of a hole. They move here, so they cost no code each frame.
// Red and green hold the corner of the square and blue makes each spark different.
Shader "Vibey/Hole Sparks"
{
 Properties {
   _Glow("Glow", Float) = 1
 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+463" }
 Pass {
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #define HEIGHT 1.3
   float4 _ForestTime; // daylight, twilight, season, clock active
   CBUFFER_START(UnityPerMaterial)
   float _Glow;
   CBUFFER_END
   float4 vert(float4 p:POSITION,float4 c:COLOR):SV_POSITION
   {
       float climb=frac(p.y/HEIGHT+_Time.y*lerp(.09,.16,c.b));
       float3 place=float3(p.x,climb*HEIGHT-.1,p.z);
       place.x+=sin(climb*7+c.b*40)*.07;
       place.z+=cos(climb*6+c.b*70)*.07;
       float3 world=TransformObjectToWorld(place);
       // Never smaller than about two pixels of the handheld picture, so they don't blink from far away.
       float size=max(.036,distance(world,_WorldSpaceCameraPos)*.0095);
       // Grows as it leaves the hole and shrinks away at the top.
       size*=saturate(climb*6)*saturate((1-climb)*3)*saturate(_Glow);
       float3 right=UNITY_MATRIX_V[0].xyz;
       float3 up=UNITY_MATRIX_V[1].xyz;
       world+=(right*(c.r-.5)+up*(c.g-.5))*size;
       return TransformWorldToHClip(world);
   }
   half4 frag():SV_Target
   {
       // A deeper orange by day in winter, so they show against the snow.
       if(_ForestTime.w>0 && (int)_ForestTime.z==3) return lerp(half4(1.5,.85,.2,1),half4(1,.27,.02,1),_ForestTime.x);
       return half4(1.5,.85,.2,1);
   }
   ENDHLSL
 }
 }
}
