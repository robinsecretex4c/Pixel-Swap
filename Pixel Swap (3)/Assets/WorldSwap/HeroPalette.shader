Shader "Pixel Swap/Hero Palette"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float3 positionOS : POSITION; float3 normalOS : NORMAL; half4 palette : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; half3 normalWS : TEXCOORD0; half3 palette : COLOR; };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.palette = input.palette.rgb;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half top = saturate(dot(normalize(input.normalWS), normalize(half3(-0.54, 0.90, 0.27))));
                return half4(input.palette * (0.50 + top * 0.65) + half3(0.025, 0.04, 0.04), 1.0);
            }
            ENDHLSL
        }
    }
}
