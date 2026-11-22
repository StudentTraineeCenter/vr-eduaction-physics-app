Shader "SciFiLab/PanelMask"
{
    Properties
    {
        _BaseMap        ("Albedo (baseColor)", 2D) = "white" {}
        _BaseColor      ("Tint", Color) = (1, 1, 1, 1)
        [Normal] _BumpMap ("Normal map", 2D) = "bump" {}
        _BumpScale      ("Normal strength", Range(0, 2)) = 1
        _MaskMap        ("Mask (G = roughness mix, B = metalness)", 2D) = "black" {}
        _RoughLow       ("Roughness where G = 0", Range(0, 1)) = 0.037
        _RoughHigh      ("Roughness where G = 1", Range(0, 1)) = 0.694
        _MetalStrength  ("Metalness from B", Range(0, 1)) = 1
        [HDR] _EmissionColor ("Emission color (from B)", Color) = (0, 0.784, 1, 1)  // RGB(0,200,255)
        _EmissionIntensity ("Emission from B (0 = off)", Range(0, 8)) = 0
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

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_MaskMap); SAMPLER(sampler_MaskMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                half4  _EmissionColor;
                half   _BumpScale;
                half   _RoughLow;
                half   _RoughHigh;
                half   _MetalStrength;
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

                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;

                float3x3 TBN = float3x3(normalize(i.tangentWS), normalize(i.bitangentWS), normalize(i.normalWS));
                half3 nTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _BumpScale);
                float3 N = normalize(mul(nTS, TBN));

                // Rozbalení mask mapy (podle přiloženého MaterialX): G = mix drsnosti, B = metalness
                half3 mask   = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, i.uv).rgb;
                half rough   = lerp(_RoughLow, _RoughHigh, mask.g);
                half smooth  = 1.0 - rough;
                half metal   = mask.b * _MetalStrength;
                half3 emission = _EmissionColor.rgb * mask.b * _EmissionIntensity;

                half3 diffuseCol = albedo * (1.0 - metal);
                half3 specCol    = lerp(half3(0.04, 0.04, 0.04), albedo, metal);

                float3 V = normalize(GetCameraPositionWS() - i.positionWS);
                Light  L = GetMainLight();
                float  ndl = saturate(dot(N, L.direction));
                half3  amb = SampleSH(N);

                float3 H = normalize(L.direction + V);
                half3 specDirect = L.color * specCol * pow(saturate(dot(N, H)), exp2(10.0 * smooth + 1.0)) * ndl * smooth;
                half3 envRefl    = SampleSH(reflect(-V, N)) * specCol * smooth;   // falešný odraz prostředí

                half3 color = diffuseCol * (L.color * ndl + amb) + specDirect + envRefl + emission;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
