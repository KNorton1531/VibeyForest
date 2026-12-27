// See-through outline that shows where a camp supply goes.
Shader "Vibey/Ghost"
{
 Properties { _Colour("Colour",Color)=(1,.86,.52,1) }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 // Writing depth stops overlapping faces from stacking up into a solid shape.
 ZWrite On
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Colour;
 CBUFFER_END
 struct V {
   float4 pos:SV_POSITION;
   float3 world:TEXCOORD0;
 };
 V vert(float4 p:POSITION)
 {
   V o;
   o.world=TransformObjectToWorld(p.xyz);
   o.pos=TransformWorldToHClip(o.world);
   return o;
 }
 half4 frag(V i):SV_Target
 {
   // Chunky checks near the camera blend to an even tint further away.
   float3 cell=floor(i.world*11+.37);
   float check=frac((cell.x+cell.y+cell.z)*.5)*2;
   float near=1-smoothstep(9,18,length(i.world-_WorldSpaceCameraPos));
   float pulse=.05*sin(floor(_Time.y*10)*.3);
   return half4(_Colour.rgb,.40+pulse+(check-.5)*.24*near);
 }
 ENDHLSL
 }
 }
}
