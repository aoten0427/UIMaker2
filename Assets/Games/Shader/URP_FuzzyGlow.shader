Shader "UI/URP_FuzzyGlow"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _GlowColor("Glow Color", Color) = (1,1,1,1)
        _GlowDistanceX("Glow Distance X", Range(0.0, 50.0)) = 10
        _GlowDistanceY("Glow Distance Y", Range(0.0, 50.0)) = 10
        _GlowPower("Glow Power", Range(0.0, 5.0)) = 2
        
        [Header(Mask Settings)]
        _MaskTex ("Mask Texture", 2D) = "white" {}
        _MaskIntensity("Mask Intensity", Range(0.0, 1.0)) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_MaskTex);
            SAMPLER(sampler_MaskTex);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _MaskTex_ST;
                float4 _Color;
                float4 _GlowColor;
                float _GlowDistanceX;
                float _GlowDistanceY;
                float _GlowPower;
                float _MaskIntensity;
            CBUFFER_END
            
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }
            
            half4 frag(Varyings i) : SV_Target
            {
                // マスクテクスチャをサンプリング
                half maskValue = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, i.uv).r;
                maskValue = lerp(1.0, maskValue, _MaskIntensity);
                
                // 元のテクスチャ
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.color;
                
                // マスク値が0に近い場合は、グロー処理をスキップ
                if (maskValue < 0.01)
                {
                    return col;
                }
                
                // ピクセルサイズ計算
                float2 pixelSize = float2(_GlowDistanceX / _ScreenParams.x, _GlowDistanceY / _ScreenParams.y);
                
                // より多方向のサンプリング（24方向に拡張）
                float2 dirs[24] = {
                    // 基本8方向
                    float2(1,0), float2(-1,0), float2(0,1), float2(0,-1),
                    float2(0.707,0.707), float2(-0.707,-0.707), float2(0.707,-0.707), float2(-0.707,0.707),
                    // 追加16方向（より細かい角度）
                    float2(0.924,0.383), float2(-0.924,0.383), float2(0.924,-0.383), float2(-0.924,-0.383),
                    float2(0.383,0.924), float2(-0.383,0.924), float2(0.383,-0.924), float2(-0.383,-0.924),
                    float2(0.966,0.259), float2(-0.966,0.259), float2(0.966,-0.259), float2(-0.966,-0.259),
                    float2(0.259,0.966), float2(-0.259,0.966), float2(0.259,-0.966), float2(-0.259,-0.966)
                };
                
                half4 glow = half4(0,0,0,0);
                
                // より多段階の距離でサンプリング（5段階でガウス風の減衰）
                float weights[5] = {1.0, 0.8, 0.5, 0.25, 0.1};
                float distances[5] = {0.5, 1.0, 1.5, 2.0, 2.5};
                
                float totalWeight = 0.0;
                
                for (int d = 0; d < 24; d++)
                {
                    for (int s = 0; s < 5; s++)
                    {
                        float2 offset = dirs[d] * pixelSize * distances[s];
                        float weight = weights[s];
                        
                        // 距離による減衰をさらに滑らかに
                        float distanceFalloff = 1.0 - (distances[s] / 3.0);
                        distanceFalloff = distanceFalloff * distanceFalloff; // 二乗で滑らかに
                        
                        weight *= distanceFalloff;
                        totalWeight += weight;
                        
                        glow += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + offset) * weight;
                    }
                }
                
                // 正規化
                glow /= totalWeight;
                
                // マスク値を適用
                glow *= maskValue;
                
                // より自然なグロー合成（加算ではなくソフトライト風）
                half4 result = col;
                half3 glowContribution = glow.rgb * _GlowColor.rgb * _GlowPower;
                
                // ソフトライト合成で柔らかく
                result.rgb = lerp(result.rgb, result.rgb + glowContribution, glow.a);
                
                // アルファは滑らかに加算
                result.a = saturate(col.a + glow.a * _GlowPower * maskValue * 0.5);
                
                return result;
            }
            ENDHLSL
        }
    }
}