// Step 2 of 3 for a hole in the ground. Pushes the depth back to the far distance inside the mark,
// so the walls below the ground can be drawn there.
Shader "Vibey/Hole Open"
{
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+461" }
 Pass {
   Cull Off
   ZWrite On
   ZTest Always
   ColorMask 0
   Stencil { Ref 1 Comp Equal }
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 vert(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
   half4 frag(out float depth:SV_Depth):SV_Target
   {
       depth=UNITY_RAW_FAR_CLIP_VALUE;
       return 0;
   }
   ENDHLSL
 }
 }
}
