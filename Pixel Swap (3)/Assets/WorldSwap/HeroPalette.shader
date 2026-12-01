Shader "Pixel Swap/Hero Palette"
{
    Properties
    {
        [PerRendererData] _DamageFlash ("Damage Flash", Range(0, 1)) = 0
    }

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

            CBUFFER_START(UnityPerMaterial)
                half _DamageFlash;
            CBUFFER_END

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
                half3 baseColor = input.palette * (0.50 + top * 0.65) + half3(0.025, 0.04, 0.04);
                half3 impactColor = half3(1.0, 0.12 + top * 0.32, 0.045 + top * 0.12);
                return half4(lerp(baseColor, impactColor, saturate(_DamageFlash)), 1.0);
            }
            ENDHLSL
        }
    }
}
