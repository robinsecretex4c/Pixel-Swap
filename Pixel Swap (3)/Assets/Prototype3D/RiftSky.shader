Shader "Pixel Swap/Rift Sky"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "RenderType" = "Background" }

        Pass
        {
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vertex(float3 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                output.direction = positionOS;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 view = normalize(input.direction);
                float elevation = floor(saturate(view.y + 0.06) * 60.0) / 60.0;
                half3 zenith = half3(0.027, 0.011, 0.061);
                half3 lowPurple = half3(0.19, 0.044, 0.17);
                half3 color = lerp(lowPurple, zenith, smoothstep(0.03, 0.44, elevation));
                half redGlow = pow(saturate(dot(view, normalize(float3(0.28, 0.01, 1.0)))), 12.0);
                color += half3(0.41, 0.074, 0.034) * redGlow * (1.0 - smoothstep(0.02, 0.28, elevation));
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
