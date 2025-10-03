Shader "Custom/ControlableOutline" {
    Properties {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (1, 1, 1, 1)
        _OutlineWidth ("Outline Width", Float) = 0.1
        _ViewRange("View Range", Float) = 10
        _ViewPos("View Position", Vector) = (0, 0, 0, 0)
        _MainTex_TexelSize("Edge Threshold", Vector) = (3,3,3,3)
        _On("On",Float) = 0
    }

    SubShader {
        Tags{
            "Queue" = "Transparent"
        }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        LOD 200

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ PIXELSNAP_ON
            #pragma multi_compile _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float3 posWS  : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _OutlineColor;
            float _OutlineWidth;
            float _ViewRange;
            float _On;
            float4 _ViewPos;
            float4 _EdgeThreshold;
            float4 _MainTex_TexelSize;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                o.posWS =  mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                float4 col = tex2D(_MainTex,i.uv);
                float4 c = tex2D(_MainTex, i.uv) * i.color;
                float distance = length(i.posWS.xy - _ViewPos.xy);
                // // 采样周围4个点
                // float2 up_uv = i.uv + float2(0,1) * _OutlineWidth * _MainTex_TexelSize.xy;
                // float2 down_uv = i.uv + float2(0,-1) * _OutlineWidth * _MainTex_TexelSize.xy;
                // float2 left_uv = i.uv + float2(-1,0) * _OutlineWidth * _MainTex_TexelSize.xy;
                // float2 right_uv = i.uv + float2(1,0) * _OutlineWidth * _MainTex_TexelSize.xy;
                // // 如果有一个点透明度为0 说明是边缘
                // float w = tex2D(_MainTex,up_uv).a * tex2D(_MainTex,down_uv).a * tex2D(_MainTex,left_uv).a * tex2D(_MainTex,right_uv).a;

                // if(w == 0){
                    if(distance < _ViewRange || _On == 1) {
                        c.rgb = _OutlineColor.rgb;
                    // }
                }
                else {
                        c.rgb = float3(0, 0, 0);
                }
                return c;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
