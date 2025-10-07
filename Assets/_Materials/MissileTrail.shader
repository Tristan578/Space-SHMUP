Shader "SpaceSHMUP/MissileTrail"
{
    Properties
    {
        _MainTex ("Particle Texture", 2D) = "white" {}
        _TintColor ("Tint Color", Color) = (1, 0.5, 0, 1)
        _SecondaryColor ("Secondary Color", Color) = (1, 0.2, 0, 0.5)
        _Intensity ("Intensity", Range(0, 5)) = 2
        _FlameSpeed ("Flame Speed", Range(0, 10)) = 5
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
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
            float4 _TintColor;
            float4 _SecondaryColor;
            float _Intensity;
            float _FlameSpeed;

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
                // Animated flame effect
                float2 uv = i.uv;
                float time = _Time.y * _FlameSpeed;

                // Create turbulent flame motion
                float noise = sin(uv.y * 10 + time) * 0.1;
                uv.x += noise;

                // Sample texture
                fixed4 tex = tex2D(_MainTex, uv);

                // Mix colors based on UV.y (gradient from tail to tip)
                fixed4 col = lerp(_SecondaryColor, _TintColor, uv.y);

                // Apply texture and intensity
                col *= tex * _Intensity;
                col *= i.color;

                // Fade based on vertical position
                col.a *= uv.y;

                return col;
            }
            ENDCG
        }
    }
}
