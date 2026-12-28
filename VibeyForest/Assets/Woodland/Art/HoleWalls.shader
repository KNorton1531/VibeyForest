// Step 3 of 3 for a hole in the ground. The walls, lit from deep inside instead of by the sun.
// Red holds half the shade of each face. Alpha holds how much light reaches it.
Shader "Vibey/Hole Walls"
{
 Properties {
   _Glow("Glow", Float) = 1
 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+462" }
 Pass {
   Cull Off
   Stencil { Ref 1 Comp Equal }
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 _ForestTime; // daylight, twilight, season, clock active
   CBUFFER_START(UnityPerMaterial)
   float _Glow;
   CBUFFER_END
   struct V {
     float4 pos:SV_POSITION;
     float4 c:COLOR;
     float phase:TEXCOORD0;
   };
   V vert(float4 p:POSITION,float4 c:COLOR)
   {
       V o;
       o.pos=TransformObjectToHClip(p.xyz);
       o.c=c;
       // Every crack breathes at its own moment.
       o.phase=UNITY_MATRIX_M._m03*1.7+UNITY_MATRIX_M._m23;
       return o;
   }
   half4 frag(V i):SV_Target
   {
       float pulse=1+.1*sin(_Time.y*1.6+i.phase);
       float heat=i.c.a*_Glow*pulse;
       // Dark earth, then burnt orange, then gold, then nearly white.
       float3 rgb=float3(.050,.024,.012);
       rgb=lerp(rgb,float3(.42,.105,.012),smoothstep(.06,.36,heat));
       rgb=lerp(rgb,float3(1,.47,.055),smoothstep(.28,.66,heat));
       rgb=lerp(rgb,float3(1.25,.98,.5),smoothstep(.62,1.05,heat));
       float day=_ForestTime.w>0?_ForestTime.x:1;
       return half4(rgb*i.c.r*2*lerp(.85,1.1,day),1);
   }
   ENDHLSL
 }
 }
}
