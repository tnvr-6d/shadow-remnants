Shader "ShadowRemnants/ShadowRealm"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _DistortionTex ("Distortion Noise", 2D) = "bump" {}
        _Intensity ("Distortion Intensity", Range(0, 1)) = 0.1
        _ColorShift ("Color Shift", Color) = (0.2, 0.1, 0.3, 1)
        _Speed ("Animation Speed", Float) = 1.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 pos : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_DistortionTex); SAMPLER(sampler_DistortionTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float _Intensity;
                float4 _ColorShift;
                float _Speed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.pos = TransformObjectToHClip(IN.pos.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 noiseUV = IN.uv + float2(_Time.y * _Speed, _Time.y * _Speed * 0.5);
                float2 noise = SAMPLE_TEXTURE2D(_DistortionTex, sampler_DistortionTex, noiseUV).rg * 2.0 - 1.0;
                
                float2 distortedUV = IN.uv + noise * _Intensity;
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, distortedUV);
                
                // Mix in the shadow realm color shift
                col.rgb = lerp(col.rgb, _ColorShift.rgb, 0.4);
                
                return col;
            }
            ENDHLSL
        }
    }
}
