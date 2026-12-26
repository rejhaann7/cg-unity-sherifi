// Riri's Dream House - custom shader 2: glitter runway / fabric (HLSL, URP)
//  - lighting  : our OWN Lambert diffuse + Blinn-Phong specular, with the sun's real-time shadow
//  - normal map: a "flakes" normal map tilts every tiny glitter flake in its own direction (normal mapping)
//  - glitter   : a flake sparkles when the reflected view direction hits the light (very sharp highlight)
//  - rim light : fresnel glow at the edges, in pink
Shader "Riri/Glitter"
{
    Properties
    {
        [MainTexture] _BaseMap ("Albedo", 2D) = "white" {}
        [MainColor] _BaseColor ("Colour", Color) = (1, 0.3, 0.65, 1)
        _FlakeMap ("Flakes normal map", 2D) = "bump" {}
        _FlakeTiling ("Flake tiling", Float) = 6
        _FlakeStrength ("Flake strength", Range(0, 2)) = 1
        _Shininess ("Blinn-Phong shininess", Range(4, 256)) = 48
        _SparkleColor ("Sparkle colour", Color) = (1, 0.95, 0.85, 1)
        _SparklePower ("Sparkle sharpness", Range(50, 2000)) = 600
        _SparkleIntensity ("Sparkle intensity", Range(0, 20)) = 6
        _RimColor ("Rim colour", Color) = (1, 0.7, 0.9, 1)
        _RimPower ("Rim power", Range(0.5, 8)) = 3
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "ForwardGlitter"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_FlakeMap); SAMPLER(sampler_FlakeMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; half4 _BaseColor; float _FlakeTiling; half _FlakeStrength; half _Shininess;
                half4 _SparkleColor; half _SparklePower; half _SparkleIntensity; half4 _RimColor; half _RimPower;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT; float2 uv : TEXCOORD0; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2; float3 tangentWS : TEXCOORD3; float3 bitangentWS : TEXCOORD4;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs p = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs n = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);
                OUT.positionCS = p.positionCS; OUT.positionWS = p.positionWS; OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.normalWS = n.normalWS; OUT.tangentWS = n.tangentWS; OUT.bitangentWS = n.bitangentWS;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 Ngeo = normalize(IN.normalWS);
                // flakes: normal map in tangent space -> world space with the TBN matrix
                half3 fTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_FlakeMap, sampler_FlakeMap, IN.positionWS.xz * _FlakeTiling), _FlakeStrength);
                // tangent frame built from the normal and the world x axis (we sample the maps in world x/z, so the frame matches)
                float3 Nn = Ngeo;
                float3 T = normalize(float3(1, 0, 0) - Nn * Nn.x);
                float3 B = cross(Nn, T);
                float3x3 tbn = float3x3(T, B, Nn);
                float3 Nflake = normalize(mul(fTS, tbn));

                Light sun = GetMainLight(TransformWorldToShadowCoord(IN.positionWS));
                float3 L = normalize(sun.direction);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float3 H = normalize(L + V);
                half shadow = sun.shadowAttenuation;
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).rgb * _BaseColor.rgb;

                half NdotL = saturate(dot(Ngeo, L));                                   // Lambert diffuse
                half spec = pow(saturate(dot(Ngeo, H)), _Shininess) * NdotL;           // Blinn-Phong (smooth fabric sheen)
                half sparkle = pow(saturate(dot(Nflake, H)), _SparklePower) * NdotL;   // glitter: very sharp highlight per flake
                half rim = pow(1.0 - saturate(dot(Ngeo, V)), _RimPower);              // fresnel rim
                // flakes that face the camera also twinkle a little, even where the sun is low (sky reflection)
                sparkle += pow(saturate(dot(Nflake, V)), _SparklePower * 0.5) * 0.35;

                half3 col = SampleSH(Ngeo) * albedo
                          + albedo * sun.color * NdotL * shadow
                          + sun.color * spec * 0.35 * shadow
                          + _SparkleColor.rgb * sparkle * _SparkleIntensity * shadow
                          + _RimColor.rgb * rim * 0.4;
                // the same Lambert + Blinn-Phong + glitter for the other lights (lamps, spot lights), e.g. the indoor red carpet
                InputData inputData = (InputData)0;
                inputData.positionWS = IN.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(IN.positionCS);
                uint lightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightCount)
                    Light l = GetAdditionalLight(lightIndex, IN.positionWS);
                    float3 Ll = normalize(l.direction);
                    float3 Hl = normalize(Ll + V);
                    half att = l.distanceAttenuation * l.shadowAttenuation;
                    half nl = saturate(dot(Ngeo, Ll));
                    col += l.color * att * (albedo * nl
                         + pow(saturate(dot(Ngeo, Hl)), _Shininess) * nl * 0.35
                         + _SparkleColor.rgb * pow(saturate(dot(Nflake, Hl)), _SparklePower) * nl * _SparkleIntensity);
                LIGHT_LOOP_END
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
