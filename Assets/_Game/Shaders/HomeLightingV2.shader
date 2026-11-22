Shader "89.4/Home/LightingV2"
{
    Properties
    {
        [PerRendererData] _MainTex("Base RGB / unchanged alpha", 2D) = "white" {}
        _Tint("Pigment tint", Color) = (1,1,1,1)
        _IsSprite("Sprite renderer", Float) = 0
        _Curvature("Authored sprite curvature (not measured normals)", Range(0,2)) = 0
        _ShapeUv("Occupied UV minU/maxU/minV/maxV", Vector) = (0,1,0,1)
        _UvTransform("UV scale XY / offset ZW", Vector) = (1,1,0,0)
        _ZWrite("Depth write", Float) = 1
        _ZTest("Depth test", Float) = 4
        [HideInInspector] _RendererColor("Renderer color", Color) = (1,1,1,1)
        _LightSaturation("Light Saturation", Range(0, 4)) = 1.0
        _LightContrast("Light Contrast", Range(0, 3)) = 1.0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            Cull Off
            ZWrite [_ZWrite]
            ZTest [_ZTest]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _UvTransform, _Tint, _ShapeUv;
                float _IsSprite, _Curvature;
                float _LightSaturation, _LightContrast;
            CBUFFER_END
            // Per-renderer data: no global field, old Warm/Neon contribution or screen-space mask.
            float4 _HomeAmbient;
            float _HomeLightCount, _HomeBlockerCount, _HomeUnlit, _HomeFloor, _HomeReceiverIndex;
            float _HomeShadowMask;
            float4 _HomeShadowFoot, _HomeShadowGround, _HomeShadowUp;
            float4 _HomePositions[8], _HomeColors[8], _HomeDirections[8], _HomeRights[8], _HomeUps[8], _HomeSettings[8];
            #define HOME_MAX_BLOCKERS 32
            float4x4 _HomeOcclusionWorldToUnit[HOME_MAX_BLOCKERS];
            float4 _HomeOcclusionMetadata[HOME_MAX_BLOCKERS];
            float4 _HomeOcclusionLimits[HOME_MAX_BLOCKERS];
            float4 _HomeOcclusionSelfSurface[HOME_MAX_BLOCKERS];
            float4 _HomeOcclusionCategories[HOME_MAX_BLOCKERS];
            float4 _LabSpriteFlip;
            struct A { float3 positionOS:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 positionCS:SV_POSITION; float3 world:TEXCOORD0; float2 uv:TEXCOORD1; float3 normal:TEXCOORD2; float3 right:TEXCOORD3; float3 up:TEXCOORD4; half4 tint:COLOR; };
            V Vert(A input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float2 flip = float2(1,1);
                half4 tint = _Tint;
                if (_IsSprite > .5) { flip = _LabSpriteFlip.xy; input.positionOS.xy *= flip; }
                V o;
                o.world = TransformObjectToWorld(input.positionOS);
                o.positionCS = TransformWorldToHClip(o.world);
                o.uv = input.uv * _UvTransform.xy + _UvTransform.zw;
                o.normal = TransformObjectToWorldNormal(_IsSprite > .5 ? float3(0,0,-1) : input.normal);
                o.right = normalize(TransformObjectToWorldDir(float3(flip.x,0,0)));
                o.up = normalize(TransformObjectToWorldDir(float3(0,flip.y,0)));
                o.tint = tint;
                return o;
            }
            float Visibility(float3 source, float3 receiver, int lightIndex)
            {
                float visibility = 1;
                [loop] for (int j = 0; j < (int)_HomeBlockerCount; j++)
                {
                    if (((int)_HomeShadowMask & (int)_HomeOcclusionCategories[j].x) == 0) continue;
                    if (_HomeOcclusionMetadata[j].w > 0 && abs(_HomeOcclusionMetadata[j].w - _HomeReceiverIndex) < .1)
                        if (dot(receiver,_HomeOcclusionSelfSurface[j].xyz) >= _HomeOcclusionSelfSurface[j].w) continue;
                    if (_HomeOcclusionMetadata[j].x > .5 && _HomeFloor < .5) continue;
                    if (_HomeOcclusionMetadata[j].y >= 0 && abs(_HomeOcclusionMetadata[j].y - lightIndex) > .1) continue;
                    float3 origin = mul(_HomeOcclusionWorldToUnit[j], float4(source, 1)).xyz;
                    float3 endpoint = mul(_HomeOcclusionWorldToUnit[j], float4(receiver, 1)).xyz;
                    float3 delta = endpoint - origin;
                    if (_HomeOcclusionMetadata[j].z > .5)
                    {
                        float a = dot(delta,delta), b = dot(origin,delta), c = dot(origin,origin) - .25;
                        float discriminant = b*b - a*c;
                        if (discriminant < 0 || a < .000001) continue;
                        float root = sqrt(discriminant);
                        float enter = (-b-root)/a, exit = (-b+root)/a;
                        if (exit <= max(enter,.0001) || enter >= .998 || exit <= .0001) continue;
                    }
                    else
                    {
                        // Parallel rays outside a slab cannot intersect it. Finite safe divisor avoids 0*INF.
                        if (any((abs(delta) < .000001) & (abs(origin) > .5))) continue;
                        float3 safeDelta = float3(delta.x >= 0 ? max(delta.x,.000001) : min(delta.x,-.000001),
                            delta.y >= 0 ? max(delta.y,.000001) : min(delta.y,-.000001),
                            delta.z >= 0 ? max(delta.z,.000001) : min(delta.z,-.000001));
                        float3 first = (-.5 - origin) / safeDelta, last = (.5 - origin) / safeDelta;
                        float3 lo = min(first,last), hi = max(first,last);
                        float enter = max(lo.x, max(lo.y,lo.z)), exit = min(hi.x,min(hi.y,hi.z));
                        // Bias only near the receiver; the receiver's own boundary must not shadow itself.
                        if (!(exit > max(enter,.0001) && enter < .998 && exit > .0001)) continue;
                    }
                    float amount = _HomeOcclusionLimits[j].w;
                    if (_HomeOcclusionMetadata[j].x > .5 && _HomeOcclusionLimits[j].z > 0)
                    {
                        float reach = _HomeOcclusionLimits[j].z;
                        amount *= 1 - smoothstep(reach*.75,reach,distance(receiver.xz,_HomeOcclusionLimits[j].xy));
                    }
                    visibility *= 1 - amount;
                    if (visibility < .001) return 0;
                }
                return visibility;
            }
            float3 LocalLight(float3 p, float3 n, int i)
            {
                float3 centreDelta = p - _HomePositions[i].xyz;
                float distance = length(centreDelta);
                float t = saturate(1 - distance / _HomePositions[i].w);
                if (t <= 0) return 0;
                float shape = _HomeDirections[i].w, cone = 1;
                float3 emission = centreDelta / max(distance,.0001);
                if (shape > .5 && shape < 1.5)
                    cone = smoothstep(_HomeSettings[i].y, _HomeSettings[i].x, dot(_HomeDirections[i].xyz, emission));
                if (shape > 1.5) cone = smoothstep(0,.2,dot(_HomeDirections[i].xyz,emission));
                if (cone <= 0) return 0;
                float3 result = 0;
                int samples = (int)_HomeSettings[i].w;
                [loop] for (int sample = 0; sample < samples; sample++)
                {
                    float2 offset = samples == 1 ? 0 : float2((sample & 1) ? 1 : -1, (sample & 2) ? 1 : -1);
                    float3 position = _HomePositions[i].xyz + _HomeRights[i].xyz * offset.x + _HomeUps[i].xyz * offset.y;
                    float3 delta = position - p;
                    float lengthDelta = length(delta);
                    float falloff = saturate(1 - lengthDelta / _HomePositions[i].w);
                    falloff = falloff * falloff * (3 - 2 * falloff);
                    // Double-sided billboard/architectural facing approximation, not a reconstructed human volume.
                    float facing = .3 + .7 * abs(dot(n, delta / max(lengthDelta,.0001)));
                    float visible = _HomeSettings[i].z > .5 ? Visibility(position,p,i) : 1;
                    result += _HomeColors[i].rgb * _HomeColors[i].w * falloff * facing * visible;
                }
                return result * cone / samples;
            }
            half4 Frag(V input):SV_Target
            {
                half4 pigment = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.tint;
                float3 n = normalize(input.normal);
                if (_Curvature > 0)
                {
                    float u = saturate((input.uv.x-_ShapeUv.x)/max(.001,_ShapeUv.y-_ShapeUv.x))*2-1;
                    float v = saturate((input.uv.y-_ShapeUv.z)/max(.001,_ShapeUv.w-_ShapeUv.z))*2-1;
                    n = normalize(n + input.right*u*_Curvature + input.up*v*.15*_Curvature);
                }
                float3 lightingPosition = input.world;
                if (_HomeShadowFoot.w > .5)
                    lightingPosition = _HomeShadowGround.xyz + float3(input.world.x-_HomeShadowFoot.x,
                        dot(input.world-_HomeShadowFoot.xyz,_HomeShadowUp.xyz),0);
                float3 illumination = _HomeUnlit > .5 ? 1 : _HomeAmbient.rgb;
                [loop] for (int i = 0; i < (int)_HomeLightCount; i++) illumination += LocalLight(lightingPosition,n,i);

                // Apply only to sprites
                if (_IsSprite > 0.5)
                {
                    float lum = dot(
                        illumination,
                        float3(0.2126, 0.7152, 0.0722)
                    );

                    illumination = lerp(
                        lum.xxx,
                        illumination,
                        _LightSaturation
                    );

                    illumination = pow(
                        max(illumination, 0.0),
                        _LightContrast
                    );
                }

                return half4(pigment.rgb * illumination, pigment.a);
            }
            ENDHLSL
        }
    }
}
