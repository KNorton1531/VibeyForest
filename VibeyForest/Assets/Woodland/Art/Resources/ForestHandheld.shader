Shader "Hidden/Vibey/Handheld"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Picture
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            float _Colour, _Shimmer;

            float3 ReadColour(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,uv,0).rgb;
            }

            float4 Picture(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                // A small rotated footprint keeps grass and twigs from vanishing between samples.
                float2 span = fwidth(uv);
                float2 a = span * float2(.29,.12);
                float2 b = span * float2(-.12,.29);
                float3 raw = (ReadColour(uv+a)+ReadColour(uv-a)+ReadColour(uv+b)+ReadColour(uv-b))*.25;
                // Restore a little center-sample detail so texture edges catch the pixel grid in motion.
                raw = lerp(raw,ReadColour(uv),_Shimmer*.77);
                float3 c = LinearToSRGB(saturate(raw));
                float luma = dot(c,float3(.24,.66,.10));
                float3 paint = lerp(luma.xxx,c,1.31);
                // Cool ink in the forest shade, honey highlights on sunlit ground.
                float shade = 1-smoothstep(.20,.72,luma);
                paint = (paint-.47)*1.105+.47;
                paint += lerp(float3(.036,.012,-.024),float3(.026,.014,.085),shade);
                paint += float3(-.038,.015,.043)*saturate((c.g-c.r)*3);
                // Anchor the ordered pattern to the small target, never to time or world position.
                const float bayer[16] = {0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
                uint2 cell = uint2(input.positionCS.xy) & 3u;
                float threshold = (bayer[cell.y*4+cell.x]-7.5)/16;
                float3 palette = floor(saturate(paint)*31+.5+threshold*.75)/31;
                return float4(SRGBToLinear(lerp(c,palette,_Colour)),1);
            }
            ENDHLSL
        }
    }
}


