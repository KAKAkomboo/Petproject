Shader "Custom/PS1_FogSurface"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1,1,1,1)
        _VertexSnap ("PS1 Vertex Jitter (0 = вимкнено)", Range(0, 1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                float lightVal : TEXCOORD2;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _VertexSnap;

            v2f vert (appdata v)
            {
                v2f o;
                float4 clipPos = UnityObjectToClipPos(v.vertex);

                // Легке тремтіння вершин у стилі PS1 (якщо _VertexSnap > 0)
                if (_VertexSnap > 0.001)
                {
                    float2 resolution = lerp(float2(640, 480), float2(160, 120), _VertexSnap);
                    clipPos.xyz = floor(clipPos.xyz * resolution.xyx) / resolution.xyx;
                }

                o.vertex = clipPos;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);

                // Просте вершинне освітлення, щоб об'єкти не були плоскими
                float3 worldNormal = UnityObjectToWorldNormal(v.normal);
                float nl = max(0.35, dot(worldNormal, _WorldSpaceLightPos0.xyz));
                o.lightVal = nl;

                UNITY_TRANSFER_FOG(o, o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;
                col.rgb *= i.lightVal;
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
