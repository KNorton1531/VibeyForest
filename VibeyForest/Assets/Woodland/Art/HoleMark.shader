// Step 1 of 3 for a hole in the ground. Marks where the opening can be seen, and draws nothing.
// Trees, rocks and grass in front of it stay unmarked, so they still cover the hole.
Shader "Vibey/Hole Mark"
{
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+460" }
 Pass {
   Cull Off
   ZWrite Off
   ColorMask 0
   Stencil { Ref 1 Comp Always Pass Replace }
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 vert(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
   half4 frag():SV_Target { return 0; }
   ENDHLSL
 }
 }
}
