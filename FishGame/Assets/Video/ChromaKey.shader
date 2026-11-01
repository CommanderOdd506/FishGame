Shader "UI/ChromaKey"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _KeyColor ("Key Color", Color) = (0,1,0,1)
        _Threshold ("Threshold", Range(0,1)) = 0.15
        _Smoothness ("Edge Smoothness", Range(0,0.5)) = 0.08
        _Spill ("Spill Removal", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _KeyColor;
            float _Threshold, _Smoothness, _Spill;

            // compare in chroma space so lighting/brightness changes don't matter as much
            float2 RGBToCbCr(float3 c)
            {
                float y = dot(c, float3(0.299, 0.587, 0.114));
                return float2((c.b - y) * 0.565, (c.r - y) * 0.713);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);

                float d = distance(RGBToCbCr(col.rgb), RGBToCbCr(_KeyColor.rgb));
                float alpha = smoothstep(_Threshold, _Threshold + _Smoothness, d);

                // pull green fringe off the edges
                float spill = saturate(col.g - max(col.r, col.b));
                col.g -= spill * _Spill * (1 - alpha * 0.5);

                col.a = alpha;
                return col * i.color;
            }
            ENDCG
        }
    }
}