Shader "Antigravity/LiquidShader"
{
    Properties
    {
        _Color ("Liquid Color", Color) = (1, 0, 0, 0.5)
        _FillAmount ("Fill Amount", Range(0,1)) = 0.5
        _WobbleX ("Wobble X", Range(-1,1)) = 0.0
        _WobbleZ ("Wobble Z", Range(-1,1)) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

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
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            float4 _Color;
            float _FillAmount;
            float _WobbleX;
            float _WobbleZ;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                
                // Add wobble to vertex based on world position and time
                float wobble = sin(_Time.y * 5.0 + o.worldPos.x) * _WobbleX;
                o.vertex.y += wobble;
                
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Simple top-down gradient
                float gradient = i.uv.y;
                
                // Cutoff for fill amount (if using a quad)
                // if (i.uv.y > _FillAmount) discard;

                fixed4 col = _Color;
                col.a *= 0.8; // Transparency
                
                // Foam line
                if (i.uv.y > 0.9) col += fixed4(0.2, 0.2, 0.2, 0);

                return col;
            }
            ENDCG
        }
    }
}
