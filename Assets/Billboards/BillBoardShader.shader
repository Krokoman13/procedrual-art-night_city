Shader "HDRP/UnlitBillBoardShader"
{
    Properties
    {
        _BaseMap("Base Map", 2D) = "white" {}

        _PixelCountX("Pixel Count x", int) = 1920
        _PixelCountY("Pixel Count y", int) = 1080

        _BaseColor("Emmissive Color", Color) = (1,1,1,1)
        _EmissiveBoost("Emissive Boost", Range(0,100)) = 10
    }

    HLSLINCLUDE
    #pragma target 4.5
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

    CBUFFER_START(UnityPerMaterial)
        float4 _BaseColor;
        float _EmissiveBoost;
    CBUFFER_END

    TEXTURE2D(_BaseMap);
    SAMPLER(sampler_BaseMap);
    int _PixelCountX;
    int _PixelCountY;


    struct Attributes
    {
        float3 positionOS : POSITION;
        float2 uv         : TEXCOORD0;
    };

    struct Varyings
    {
        float4 positionCS : SV_Position;
        float2 uv         : TEXCOORD0;
    };

    Varyings Vert(Attributes IN)
    {
        Varyings OUT;
        float3 posOS = IN.positionOS;
        float3 posWS = TransformObjectToWorld(posOS);
        OUT.positionCS = TransformWorldToHClip(posWS);
        OUT.uv = IN.uv;
        return OUT;
    }

    float4 Frag (Varyings i) : SV_Target 
    { 
        float2 uv = i.uv; 
        uv.x = floor(uv.x * _PixelCountX * 3) / (_PixelCountX * 3); 
        uv.y = floor(uv.y * _PixelCountY) / _PixelCountY; 

        float3 col = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).rgb;
        col *= _BaseColor.rgb * _EmissiveBoost;

        { 
            int row = (int)floor(i.uv.x * _PixelCountX * 3.0); 
            row = row % 3; 
            col.r *= (row == 0) ? 1.0 : 0.0; 
            col.g *= (row == 1) ? 1.0 : 0.0; 
            col.b *= (row == 2) ? 1.0 : 0.0; 
        } 
        
        { 
            int row = (int)floor(i.uv.y * _PixelCountY * 30.0); 
            row = row % 30; col *= (row == 0) ? 0.0 : 1.0; 
        } 
        
        { 
            int column = (int)floor(i.uv.x * _PixelCountX * 30.0); 
            column = column % 10; col *= (column == 0) ? 0.0 : 1.0; 
        } 

        return float4(col, 1.0);
    }


    // Depth-only fragment (no color written; depth comes from SV_Position)
    float4 FragDepth(Varyings IN) : SV_Target { return 0; }
    ENDHLSL

    SubShader
    {
        Tags
        {
            "RenderPipeline"="HDRenderPipeline"
            "RenderType"="Opaque"
            "Queue"="Geometry"
        }

        // --- Depth prepass so HDRP sky/fog know your object exists ---
        Pass
        {
            Name "DepthForwardOnly"
            Tags{ "LightMode"="DepthForwardOnly" }
            Cull Back
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment FragDepth
            ENDHLSL
        }

        // --- Opaque forward unlit ---
        Pass
        {
            Name "ForwardOnly"
            Tags{ "LightMode"="ForwardOnly" }
            Cull Back
            ZWrite On
            ZTest LEqual
            Blend Off

            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }

    FallBack Off
}
