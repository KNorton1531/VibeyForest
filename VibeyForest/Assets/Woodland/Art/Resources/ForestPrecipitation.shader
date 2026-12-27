Shader "Hidden/Vibey/ForestPrecipitation"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _ForestTime, _WoodlandWeather;
            float3 _ForestLamp;
            struct Attributes { float4 positionOS:POSITION; float4 colour:COLOR; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float4 colour:COLOR; float3 world:TEXCOORD0; float2 uv:TEXCOORD1; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world=TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS=TransformWorldToHClip(output.world);
                output.colour=input.colour;
                output.uv=input.uv;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                float distanceToEye=distance(input.world,_WorldSpaceCameraPos);
                float nearFade=lerp(smoothstep(1.7,3.7,distanceToEye),smoothstep(.6,1.8,distanceToEye),_WoodlandWeather.w);
                float visibility=nearFade*(1-smoothstep(16,25,distanceToEye));
                float warm=1-smoothstep(.6,4,distance(input.world,_ForestLamp));
                float3 light=lerp(float3(.20,.30,.52),float3(.83,.91,1),_ForestTime.x);
                light+=warm*(1-_ForestTime.x)*float3(.85,.32,.07);
                // Keep squared flakes and taper only the last part of each rain streak.
                float shape=lerp(smoothstep(0,.24,input.uv.x),1,_WoodlandWeather.w);
                return half4(input.colour.rgb*light,input.colour.a*visibility*shape*saturate(_WoodlandWeather.x*8));
            }
            ENDHLSL
        }
    }
}
