Shader "SciFiLab/PanelPBR"
{
    Properties
    {
        _BaseMap        ("Albedo", 2D) = "white" {}
        _BaseColor      ("Tint", Color) = (1, 1, 1, 1)
        [Normal] _BumpMap ("Normal map (OpenGL)", 2D) = "bump" {}
        _BumpScale      ("Normal strength", Range(0, 2)) = 1
        _MetallicMap    ("Metallic (R channel)", 2D) = "black" {}
        _Metallic       ("Metallic multiplier", Range(0, 1)) = 1
        _OcclusionMap   ("Ambient occlusion (R channel)", 2D) = "white" {}
        _OcclusionStrength ("AO strength", Range(0, 1)) = 1
        _HeightMap      ("Height (R channel)", 2D) = "gray" {}
        _Parallax       ("Parallax depth (0 = off)", Range(0, 0.05)) = 0
        _Smoothness     ("Smoothness", Range(0, 1)) = 0.5
        _EmissionMap    ("Emission (optional)", 2D) = "black" {}
        [HDR] _EmissionColor ("Emission tint", Color) = (1, 1, 1, 1)
        _EmissionIntensity ("Emission intensity (0 = off)", Range(0, 8)) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);      SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap);      SAMPLER(sampler_BumpMap);
            TEXTURE2D(_MetallicMap);  SAMPLER(sampler_MetallicMap);
            TEXTURE2D(_OcclusionMap); SAMPLER(sampler_OcclusionMap);
            TEXTURE2D(_HeightMap);    SAMPLER(sampler_HeightMap);
            TEXTURE2D(_EmissionMap);  SAMPLER(sampler_EmissionMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;      // tiling/offset sdílený všemi mapami
                half4  _BaseColor;
                half4  _EmissionColor;
                half   _BumpScale;
                half   _Metallic;
                half   _OcclusionStrength;
                half   _Parallax;
                half   _Smoothness;
                half   _EmissionIntensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float3 tangentWS  : TEXCOORD2;
                float3 bitangentWS: TEXCOORD3;
                float2 uv         : TEXCOORD4;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);

                o.normalWS    = TransformObjectToWorldNormal(v.normalOS);
                o.tangentWS   = TransformObjectToWorldDir(v.tangentOS.xyz);
                float sign    = v.tangentOS.w * GetOddNegativeScale();
                o.bitangentWS = cross(o.normalWS, o.tangentWS) * sign;

                o.uv = v.uv * _BaseMap_ST.xy + _BaseMap_ST.zw;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                float3x3 TBN = float3x3(normalize(i.tangentWS), normalize(i.bitangentWS), normalize(i.normalWS));
                float3 V = normalize(GetCameraPositionWS() - i.positionWS);

                // --- Height: jednoduchý parallax offset (1 vzorek navíc). Při _Parallax = 0 se přeskočí.
                float2 uv = i.uv;
                if (_Parallax > 0.0)
                {
                    float3 Vts = mul(TBN, V);   // pohledový vektor v tangentním prostoru
                    half h = SAMPLE_TEXTURE2D(_HeightMap, sampler_HeightMap, uv).r;
                    uv += (h * _Parallax - _Parallax * 0.5) * Vts.xy / (Vts.z + 0.42);
                }

                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).rgb * _BaseColor.rgb;

                half3 nTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale);
                float3 N = normalize(mul(nTS, TBN));

                half metal = SAMPLE_TEXTURE2D(_MetallicMap, sampler_MetallicMap, uv).r * _Metallic;
                half ao    = lerp(1.0, SAMPLE_TEXTURE2D(_OcclusionMap, sampler_OcclusionMap, uv).r, _OcclusionStrength);
                half3 emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, uv).rgb
                                 * _EmissionColor.rgb * _EmissionIntensity;

                // --- Kov: nemá difuzní složku, odlesk má barvu albeda. Nekov: odlesk ~4 %.
                half3 diffuseCol = albedo * (1.0 - metal);
                half3 specCol    = lerp(half3(0.04, 0.04, 0.04), albedo, metal);

                Light  L   = GetMainLight();
                float  ndl = saturate(dot(N, L.direction));
                half3  amb = SampleSH(N);

                float3 H = normalize(L.direction + V);
                half3  specDirect = L.color * specCol * pow(saturate(dot(N, H)), exp2(10.0 * _Smoothness + 1.0)) * ndl * _Smoothness;

                // Falešný odraz prostředí (levné): ambient ve směru odrazu, bez reflection probe.
                half3 envRefl = SampleSH(reflect(-V, N)) * specCol * _Smoothness;

                half3 color = diffuseCol * (L.color * ndl + amb * ao) + specDirect + envRefl * ao + emission;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
