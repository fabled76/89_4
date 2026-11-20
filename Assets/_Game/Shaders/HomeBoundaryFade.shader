Shader "DeadAir/Home/BoundaryFade"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _RoomRect, _ExteriorTint;
            float3 _RoomUp;
            float _FeatherWidth;
            struct V { float4 positionCS:SV_POSITION; float3 world:TEXCOORD0; };
            V Vert(float3 positionOS:POSITION)
            {
                V o; o.world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(o.world); return o;
            }
            half4 Frag(V input):SV_Target
            {
                float h = dot(input.world, _RoomUp);
                float inside = min(min(input.world.x - _RoomRect.x, _RoomRect.y - input.world.x),
                    min(h - _RoomRect.z, _RoomRect.w - h));
                float alpha = (1 - smoothstep(0, _FeatherWidth, inside)) * _ExteriorTint.a;
                return half4(_ExteriorTint.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
