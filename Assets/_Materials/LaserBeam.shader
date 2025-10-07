Shader "SpaceSHMUP/LaserBeam"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BeamColor ("Beam Color", Color) = (0, 1, 1, 1)
        _CoreColor ("Core Color", Color) = (1, 1, 1, 1)
        _Intensity ("Intensity", Range(0, 10)) = 3
        _CoreWidth ("Core Width", Range(0, 1)) = 0.3
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 2
        _GlowIntensity ("Glow Intensity", Range(0, 5)) = 2
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Blend SrcAlpha One // Additive blending for glow effect
        Cull Off
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _BeamColor;
            float4 _CoreColor;
            float _Intensity;
            float _CoreWidth;
            float _PulseSpeed;
            float _GlowIntensity;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Calculate distance from center (horizontal)
                float distFromCenter = abs(i.uv.x - 0.5) * 2;

                // Pulsing effect
                float pulse = sin(_Time.y * _PulseSpeed) * 0.5 + 0.5;
                float intensityMod = lerp(1.0, 1.5, pulse);

                // Core beam (bright center)
                float coreMask = 1.0 - smoothstep(0, _CoreWidth, distFromCenter);
                fixed4 core = _CoreColor * coreMask * _Intensity * intensityMod;

                // Outer glow
                float glowMask = 1.0 - smoothstep(_CoreWidth, 1.0, distFromCenter);
                fixed4 glow = _BeamColor * glowMask * _GlowIntensity * intensityMod;

                // Combine core and glow
                fixed4 col = core + glow;

                // Apply texture for noise/variation
                fixed4 tex = tex2D(_MainTex, float2(i.uv.x, i.uv.y + _Time.y));
                col *= tex;

                // Apply vertex color
                col *= i.color;

                // Fade at edges
                col.a *= glowMask;

                return col;
            }
            ENDCG
        }
    }
}
