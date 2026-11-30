Shader "Pixel Swap/Rift Surface"
{
    Properties
    {
        _StoneDark ("Stone shadows", Color) = (0.06, 0.037, 0.106, 1)
        _StoneLight ("Stone highlights", Color) = (0.26, 0.18, 0.38, 1)
        _FogColor ("Distance haze", Color) = (0.24, 0.075, 0.21, 1)
        [Toggle] _Molten ("Lava", Float) = 0
        _CellSize ("Stone block size", Float) = 1.5
        _Heat ("Heat on stone", Range(0, 2)) = 1
        _FlowSpeed ("Lava flow speed", Range(0, 3)) = 1
        _Brightness ("Lava intensity", Range(0, 4)) = 1.6
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "Rift Surface"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _StoneDark;
                half4 _StoneLight;
                half4 _FogColor;
                half _Molten;
                float _CellSize;
                half _Heat;
                half _FlowSpeed;
                half _Brightness;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float Hash(float2 point)
            {
                return frac(sin(dot(point, float2(37.71, 97.17))) * 15341.37);
            }

            float2 FaceCoordinates(float3 point, float3 normal)
            {
                if (abs(normal.y) > 0.5)
                    return point.xz;
                return abs(normal.x) > 0.5 ? point.zy : point.xy;
            }

            half3 Basalt(float3 point, float3 normal)
            {
                float2 grid = FaceCoordinates(point, normal) / max(0.1, _CellSize);
                float2 cell = floor(grid);
                float2 pixel = floor(grid * 12.0);
                float2 inset = frac(grid);
                float2 seam = min(inset, 1.0 - inset);
                float variation = 0.28 + 0.43 * Hash(cell) + 0.19 * Hash(floor(pixel / 3.0));
                variation += 0.09 * step(0.88, Hash(pixel));
                half3 stone = lerp(_StoneDark.rgb, _StoneLight.rgb, saturate(variation));

                half key = saturate(dot(normal, normalize(float3(-0.65, 0.89, -0.36))));
                stone *= 0.66 + 0.66 * key;
                stone *= lerp(0.61, 1.0, smoothstep(0.025, 0.074, min(seam.x, seam.y)));
                stone += _StoneLight.rgb * 0.22 * step(0.91, max(inset.x, inset.y)) * key;

                // The river lights the undersides along the bottom of the canyon.
                half warm = saturate(1.0 - (point.y + 2.45) / 6.0) * _Heat;
                return stone + half3(0.21, 0.018, 0.007) * warm * (1.0 - 0.44 * abs(normal.y));
            }

            half3 Lava(float3 point, float3 normal)
            {
                float2 surface = floor(FaceCoordinates(point, normal) * 6.0) / 6.0;
                bool river = abs(normal.y) > 0.5;
                float travel = _Time.y * _FlowSpeed * (river ? -0.65 : 2.3);
                float2 flow = float2(surface.x, surface.y + travel);
                float bend = 0.85 * sin(flow.y * 0.43) + 0.22 * sin(flow.y * 1.8 + surface.x);
                float streak = sin(flow.x * 2.1 + bend + sin(flow.y * 0.92) * 0.87);
                float eddies = sin(flow.x * 0.81 - flow.y * 1.34);
                float heat = 0.53 + 0.26 * streak + 0.14 * eddies + 0.11 * Hash(floor(surface * 6.0));
                half3 crust = half3(0.32, 0.015, 0.029);
                half3 red = half3(0.91, 0.048, 0.008);
                half3 gold = half3(1.0, 0.48, 0.035);
                half3 core = half3(1.0, 0.81, 0.26);
                half3 color = lerp(crust, red, smoothstep(0.33, 0.62, heat));
                color = lerp(color, gold, smoothstep(0.61, 0.80, heat));
                return lerp(color, core, smoothstep(0.84, 0.97, heat)) * _Brightness;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.normalWS);
                half3 color = _Molten > 0.5 ? Lava(input.positionWS, normal) : Basalt(input.positionWS, normal);
                half distanceHaze = smoothstep(23.0, 108.0, distance(_WorldSpaceCameraPos, input.positionWS));
                return half4(lerp(color, _FogColor.rgb, distanceHaze * 0.82), 1.0);
            }
            ENDHLSL
        }
    }
}
