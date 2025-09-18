Shader "HDRP/NeonShader"
{
    Properties
    {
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
        float3 col = _BaseColor.rgb * _EmissiveBoost;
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
