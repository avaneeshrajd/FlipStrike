Shader "FlipStrike/Water"
{
    Properties
    {
        _DeepColor ("Deep colour", Color) = (0.01, 0.25, 0.58, 1)
        _LightColor ("Light colour", Color) = (0.02, 0.56, 0.84, 1)
        _FoamColor ("Light lines colour", Color) = (0.62, 0.95, 1, 1)
        _Scale ("Wave size", Float) = 0.55
        _Speed ("Wave speed", Float) = 0.7
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Background" }
        Pass
        {
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            #define MAX_RIPPLES 12

            fixed4 _DeepColor, _LightColor, _FoamColor;
            float _Scale, _Speed;
            float4 _Ripples[MAX_RIPPLES];

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 world : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xy;
                return o;
            }

            float2 random2(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.xx + p.yx) * p.xy);
            }

            float cells(float2 p, float time)
            {
                float2 cell = floor(p);
                float2 local = frac(p);
                float nearest = 1.0;
                for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    float2 offset = float2(x, y);
                    float2 pt = 0.5 + 0.45 * sin(time + 6.2831 * random2(cell + offset + 50.0));
                    float2 d = offset + pt - local;
                    nearest = min(nearest, dot(d, d));
                }
                return nearest;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float time = _Time.y * _Speed;
                float2 p = i.world;

                float ripple = 0;
                float2 push = 0;
                for (int n = 0; n < MAX_RIPPLES; n++)
                {
                    float4 r = _Ripples[n];
                    float2 away = p - r.xy;
                    float dist = length(away);
                    float ring = dist - r.z * 3.2;
                    float wave = sin(ring * 7.0) * exp(-ring * ring * 2.5) * exp(-r.z * 1.6) * r.w;
                    ripple += wave;
                    push += away / max(dist, 0.01) * wave;
                }

                p += 0.25 * float2(sin(p.y * 0.9 + time), cos(p.x * 0.7 + time * 0.8));
                p += push * 0.25;

                float big = cells(p * _Scale + time * 0.12, time);
                float small = cells(p * _Scale * 2.1 - time * 0.1, time * 1.3);
                float light = pow(big, 2.2) * 0.75 + pow(small, 3.0) * 0.35;

                float swell = 0.5 + 0.5 * sin(p.x * 0.45 + p.y * 0.6 + time * 0.9);
                fixed3 col = lerp(_DeepColor.rgb, _LightColor.rgb, 0.35 + 0.45 * swell);
                col = lerp(col, _FoamColor.rgb, saturate(light) * 0.6);
                col += ripple * 0.45 * _FoamColor.rgb;

                float edge = length(i.world / float2(9.6, 5.4));
                col *= 1.0 - 0.3 * smoothstep(0.75, 1.4, edge);
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
