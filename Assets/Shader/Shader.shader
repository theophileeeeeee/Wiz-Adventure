Shader "Universal Render Pipeline/IrisMaskURP"
{
    Properties
    {
        _Radius ("Radius", Range(0, 2)) = 0.5
        _Softness ("Softness", Range(0, 0.5)) = 0.02
        _Center ("Center (UV)", Vector) = (0.5, 0.5, 0, 0)
        _Color ("Outside Color", Color) = (0,0,0,1)
        _Aspect ("Aspect (width/height)", Float) = 1.7778
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS: POSITION; float2 uv: TEXCOORD0; };
            struct Varyings { float4 positionHCS: SV_POSITION; float2 uv: TEXCOORD0; };

            float _Radius, _Softness, _Aspect;
            float4 _Center, _Color;

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float2 uv = i.uv;
                float2 c = _Center.xy;
                float2 d = uv - c;
                d.x *= _Aspect;
                float dist = length(d);
                float edge = smoothstep(_Radius, _Radius + _Softness, dist);
                float alpha = edge;
                return half4(_Color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
