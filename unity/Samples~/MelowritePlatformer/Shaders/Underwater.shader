Shader "Hidden/MelowritePlatformer/Underwater"
{
    Properties
    {
        _Tint ("Tint", Color) = (0.25, 0.55, 1, 1)
        _Warble ("Warble", Float) = 0.004
        _Waves ("Waves", Float) = 28
        _Speed ("Speed", Float) = 2.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "Underwater"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                uint vertexID : SV_VertexID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 texcoord : TEXCOORD0;
            };

            TEXTURE2D_X(_BlitTexture);
            SAMPLER(sampler_LinearClamp);

            float4 _Tint;
            float _Warble;
            float _Waves;
            float _Speed;
            float _Underwater;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
                output.texcoord = GetFullScreenTriangleTexCoord(input.vertexID);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float2 offset = float2(sin(uv.y * _Waves + _Time.y * _Speed), cos(uv.x * _Waves + _Time.y * _Speed * 1.3)) * _Warble * _Underwater;
                half3 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + offset).rgb;
                return half4(lerp(color, color * _Tint.rgb, _Underwater), 1);
            }
            ENDHLSL
        }
    }
}
