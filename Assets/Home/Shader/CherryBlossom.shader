Shader "Custom/CherryBlossom"
{
    Properties
    {
        [MainTexture] _MainTex("Texture", 2D) = "white" {}
        _Color("Color Tint", Color) = (1, 1, 1, 1)

        [Header(Sway Setting)]
        _SwaySpeed("横揺れの速度", Float) = 2.0
        _SwayAmount("横揺れの幅", Float) = 0.15

        [Header(Rotation Setting)]
        _RotateSpeed("回転揺れの速度", Float) = 1.5
        _RotateAmount("回転揺れの角度(ラジアン)", Float) = 0.2
        _PhaseOffset("個別の位相ずれ", Float) = 0.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "Unlit"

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
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float _SwaySpeed;
                float _SwayAmount;
                float _RotateSpeed;
                float _RotateAmount;
                float _PhaseOffset;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                
                // メッシュ本来のローカル頂点位置を取得
                float3 pos = input.positionOS.xyz;

                // アニメーション計算用の時間
                float time = _Time.y + _PhaseOffset;

                // Z軸まわりの回転（2D平面上でのゆらゆら揺れ）
                // sin関数で回転角度を算出し、2D回転行列を適用
                float angle = sin(time * _RotateSpeed) * _RotateAmount;
                float cosA = cos(angle);
                float sinA = sin(angle);

                // Z軸回転の計算
                float xRot = pos.x * cosA - pos.y * sinA;
                float yRot = pos.x * sinA + pos.y * cosA;
                pos.x = xRot;
                pos.y = yRot;

                // 左右への位置スライド（横揺れ）
                float sway = sin(time * _SwaySpeed) * _SwayAmount;
                pos.x += sway;

                // クリップ空間へ変換
                output.positionCS = TransformObjectToHClip(pos);

                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color;

                return output;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * _Color * IN.color;
                return col;
            }
            ENDHLSL
        }
    }
}