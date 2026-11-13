// UI shader for Star fish: scrolls/swings a gradient over the sprite, Balatro-foil style,
// driven by time instead of the cursor. Based on UI/Default so masks, RectMask2D and alpha clip still work.
// Pair with StarFoilEffect.cs on the Image (provides per-fish rect UVs + random phase via TEXCOORD1).
Shader "UI/StarFoil"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Foil)]
        _FoilTex ("Foil Gradient (Wrap = Repeat)", 2D) = "white" {}
        _FoilStrength ("Strength", Range(0, 1)) = 0.6
        _FoilTiling ("Tiling", Float) = 1
        _FoilAngle ("Sweep Angle (deg)", Float) = 45
        _SwingSpeed ("Swing Speed", Float) = 1.2
        _SwingAmount ("Swing Amount", Float) = 0.5
        _ScrollSpeed ("Constant Scroll Speed", Float) = 0.05

        // Standard UI stencil/mask properties
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex    : POSITION;
                float4 color     : COLOR;
                float2 texcoord  : TEXCOORD0;
                float4 texcoord1 : TEXCOORD1; // xy = rect-space uv (aspect corrected), z = phase
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                fixed4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                float3 foil          : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            sampler2D _FoilTex;
            float _FoilStrength;
            float _FoilTiling;
            float _FoilAngle;
            float _SwingSpeed;
            float _SwingAmount;
            float _ScrollSpeed;

            v2f vert (appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                o.foil = v.texcoord1.xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                half4 col = (tex2D(_MainTex, i.texcoord) + _TextureSampleAdd) * i.color;

                // Time replaces the cursor: sin() swings the sheen back and forth like a tilted card,
                // plus an optional slow constant drift. Phase desyncs each fish.
                float t = _Time.y + i.foil.z;
                float a = radians(_FoilAngle);
                float2 dir = float2(cos(a), sin(a));
                float offset = sin(t * _SwingSpeed) * _SwingAmount + t * _ScrollSpeed;

                float2 foilUV = (i.foil.xy - 0.5) * _FoilTiling + dir * offset;
                half3 foil = tex2D(_FoilTex, foilUV).rgb;

                // Screen blend: brightens without blowing out to white like pure additive.
                half3 screen = 1 - (1 - col.rgb) * (1 - foil);
                col.rgb = lerp(col.rgb, screen, _FoilStrength);
                // Alpha untouched -> foil only appears inside the fish silhouette.

                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif

                return col;
            }
            ENDCG
        }
    }
}
