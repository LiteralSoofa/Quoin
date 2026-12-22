Shader "Custom/ScrollingBackground"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _Metallic ("Metallic", Range(0,1)) = 0
        _Smoothness ("Smoothness", Range(0,1)) = 0.5
        _ScrollSpeed ("Scroll Speed (X, Y)", Vector) = (0.1, 0, 0, 0)
        _PulseSpeed ("Pulse Speed", Float) = 1
        _ValueVariation ("HSV Value Variation (%)", Range(0, 100)) = 20
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _ScrollSpeed;
                float _Metallic;
                float _Smoothness;
                float _PulseSpeed;
                float _ValueVariation;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs positions =
                    GetVertexPositionInputs(input.positionOS.xyz);

                VertexNormalInputs normals =
                    GetVertexNormalInputs(input.normalOS);

                output.positionHCS = positions.positionCS;
                output.positionWS = positions.positionWS;
                output.normalWS = normals.normalWS;

                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);

                // Animate texture coordinates
                output.uv += _Time.y * _ScrollSpeed.xy;

                return output;
            }
            
            half4 Frag(Varyings input) : SV_Target
            {
                InputData inputData = (InputData)0;

                inputData.positionWS = input.positionWS;
                inputData.normalWS = normalize(input.normalWS);
                inputData.viewDirectionWS =
                    GetWorldSpaceNormalizeViewDir(input.positionWS);

                inputData.shadowCoord =
                    TransformWorldToShadowCoord(input.positionWS);

                inputData.bakedGI = SampleSH(inputData.normalWS);

                SurfaceData surfaceData = (SurfaceData)0;

                half4 tex = SAMPLE_TEXTURE2D(
                    _BaseMap,
                    sampler_BaseMap,
                    input.uv
                );

                // Determine whether the pixel is black or white.
                half grayscale = dot(tex.rgb, half3(0.299, 0.587, 0.114));

                // PingPong between -0.2 and +0.2.
                half variation = _ValueVariation / 100.0;

                half valueOffset =
                    (1.0 - abs(frac(_Time.y * _PulseSpeed) * 2.0 - 1.0))
                    * (variation * 2.0) - variation;

                // Get the original HSV Value.
                half baseValue = max(
                    max(_BaseColor.r, _BaseColor.g),
                    _BaseColor.b
                );

                // Animate HSV Value while preserving Hue and Saturation.
                half animatedValue = saturate(baseValue + valueOffset);

                half3 animatedColor = baseValue > 0.0001
                    ? _BaseColor.rgb * (animatedValue / baseValue)
                    : animatedValue.xxx;

                // Black = original BaseColor, White = animated BaseColor.
                surfaceData.albedo = lerp(
                    _BaseColor.rgb,
                    animatedColor,
                    grayscale
                );

                surfaceData.alpha = 1;
                surfaceData.metallic = _Metallic;
                surfaceData.smoothness = _Smoothness;
                surfaceData.normalTS = half3(0, 0, 1);
                surfaceData.occlusion = 1;

                return UniversalFragmentPBR(inputData, surfaceData);
            }

            ENDHLSL
        }
    }
}