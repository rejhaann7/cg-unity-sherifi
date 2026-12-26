// Riri's Dream House - custom shader 1: pool water (HLSL, URP)
//  - vertex stage : small sine waves move the surface up and down (vertex animation)
//  - normal map   : two copies of a ripple normal map scroll in different directions (normal mapping in tangent space)
//  - lighting     : our OWN lighting model, written by hand: Lambert diffuse + Blinn-Phong specular from the sun
//  - fresnel      : water is more see-through when you look straight down, more reflective at a flat angle
Shader "Riri/PoolWater"
{
    Properties
    {
        [MainTexture] _BaseMap ("Caustics (albedo)", 2D) = "white" {}
        [MainColor] _BaseColor ("Water colour", Color) = (0.35, 0.78, 0.95, 0.6)
        _NormalMap ("Ripple normal map", 2D) = "bump" {}
        _NormalStrength ("Normal strength", Range(0, 2)) = 0.8
        _RippleScale ("Ripple tiling", Float) = 0.35
        _RippleSpeed ("Ripple speed", Float) = 0.04
        _WaveHeight ("Wave height (m)", Float) = 0.02
        _Shininess ("Blinn-Phong shininess", Range(4, 512)) = 160
        _SpecColor ("Specular colour", Color) = (1, 1, 1, 1)
        _FresnelColor ("Sky reflection colour", Color) = (0.8, 0.93, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; half4 _BaseColor; half _NormalStrength; float _RippleScale; float _RippleSpeed;
                float _WaveHeight; half _Shininess; half4 _SpecColor; half4 _FresnelColor;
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
                float3 pws = TransformObjectToWorld(IN.positionOS.xyz);
                // vertex animation: two crossing sine waves
                pws.y += _WaveHeight * (sin(pws.x * 1.7 + _Time.y * 1.3) + sin(pws.z * 2.3 + _Time.y * 1.1)) * 0.5;
                OUT.positionWS = pws;
                OUT.positionCS = TransformWorldToHClip(pws);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                VertexNormalInputs n = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);
                OUT.normalWS = n.normalWS; OUT.tangentWS = n.tangentWS; OUT.bitangentWS = n.bitangentWS;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // normal mapping: two scrolling samples of the ripple map, from tangent space to world space (TBN matrix)
                float2 w = IN.positionWS.xz * _RippleScale;
                float t = _Time.y * _RippleSpeed;
                half3 n1 = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, w + float2(t, t * 0.6)), _NormalStrength);
                half3 n2 = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, w * 1.7 - float2(t * 0.8, t)), _NormalStrength);
                half3 nTS = normalize(half3(n1.xy + n2.xy, n1.z * n2.z));
                // tangent frame built from the normal and the world x axis (we sample the maps in world x/z, so the frame matches)
                float3 Nn = normalize(IN.normalWS);
                float3 T = normalize(float3(1, 0, 0) - Nn * Nn.x);
                float3 B = cross(Nn, T);
                float3x3 tbn = float3x3(T, B, Nn);
                float3 N = normalize(mul(nTS, tbn));

                // our own lighting model
                Light sun = GetMainLight();
                float3 L = normalize(sun.direction);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float3 H = normalize(L + V);                                  // Blinn-Phong: half vector between light and view
                half NdotL = saturate(dot(N, L));                             // Lambert: brightness = cos(angle to the light)
                half spec = pow(saturate(dot(N, H)), _Shininess) * NdotL;     // Blinn-Phong highlight
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).rgb * _BaseColor.rgb;
                half3 ambient = SampleSH(N) * albedo;                         // light from the sky (spherical harmonics)
                half3 col = ambient + albedo * sun.color * NdotL + _SpecColor.rgb * sun.color * spec * 2.0;

                // fresnel (Schlick): more sky reflection and less transparency at grazing angles
                half fres = pow(1.0 - saturate(dot(N, V)), 4.0);
                col = lerp(col, _FresnelColor.rgb, fres * 0.6);
                half alpha = saturate(_BaseColor.a + fres * 0.35 + spec);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
