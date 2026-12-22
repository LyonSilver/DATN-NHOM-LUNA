Shader "Luna/UI/CardDissolve"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Dissolve ("Progress", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Dissolve;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }

            float noise(float2 p)
            {
                float3 q = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * i.color;
                // A shared screen-space pattern removes all layers together.
                float2 p = i.position.xy * (1080.0 / _ScreenParams.y);
                float grain = noise(floor(p / 8.0)) * 0.75 + noise(floor(p / 2.0)) * 0.25;
                float remaining = grain - lerp(-0.08, 1.0, _Dissolve);
                c.a *= smoothstep(0.0, 0.035, remaining);
                c.rgb = lerp(fixed3(1.0, 0.54, 0.14), c.rgb, smoothstep(0.0, 0.08, remaining));
                return c;
            }
            ENDCG
        }
    }
}
