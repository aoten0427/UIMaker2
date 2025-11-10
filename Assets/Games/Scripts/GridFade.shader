Shader "Custom/GridFade"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Fade ("Fade", Range(0,1)) = 0
        _GridSize ("Grid Size", Float) = 20
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Fade;
            float _GridSize;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            // 疑似ランダム関数
            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898,78.233))) * 43758.5453);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 gridPos = floor(i.uv * _GridSize);
                float randomVal = rand(gridPos);

                // ランダム値とフェード値を比較し、単純な閾値フェードに変更
                float visible = step(_Fade, randomVal);

                fixed4 col = tex2D(_MainTex, i.uv);
                col.a *= visible;

                return col;
            }
            ENDCG
        }
    }
}
