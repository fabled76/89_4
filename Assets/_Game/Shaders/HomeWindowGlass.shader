Shader "DeadAir/Home/WindowGlass"
{
    Properties
    {
        _Tint ("Glass tint (alpha = opacity)", Color) = (0.30,0.39,0.43,0.09)
        _ReflectionColor ("Reflection (alpha = strength)", Color) = (0.70,0.76,0.75,0.14)
        _ReflectionWidth ("Reflection width", Range(0.02,0.5)) = 0.16
        _ReflectionPosition ("Reflection position", Range(-0.5,1.5)) = 0.55
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint, _ReflectionColor;
                float _ReflectionWidth, _ReflectionPosition;
            CBUFFER_END
            struct Attributes { float3 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS);
                output.uv=input.uv;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                float diagonal=input.uv.x + input.uv.y*0.34;
                float reflection=1-smoothstep(0, max(.001,_ReflectionWidth), abs(diagonal-_ReflectionPosition));
                float edge=1-smoothstep(0,.035,min(min(input.uv.x,1-input.uv.x),min(input.uv.y,1-input.uv.y)));
                float highlight=saturate((reflection+edge*.25)*_ReflectionColor.a);
                float alpha=saturate(_Tint.a+highlight*(1-_Tint.a));
                float3 color=(_Tint.rgb*_Tint.a + _ReflectionColor.rgb*highlight*(1-_Tint.a))/max(.0001,alpha);
                return half4(color,alpha);
            }
            ENDHLSL
        }
    }
}
