Shader "Custom/PixelWater"
{
    Properties
    {
        _ShallowColor ("Shallow Color", Color) = (0.25, 0.7, 0.75, 0.55)
        _DeepColor ("Deep Color", Color) = (0.05, 0.2, 0.35, 0.85)
        _FoamColor ("Foam Color", Color) = (0.95, 1, 1, 1)
        _Pixels ("Pixels Per Meter", Float) = 8
        _WaveSpeed ("Wave Speed", Float) = 0.4
        _FoamWidth ("Foam Width", Float) = 0.35
        _BankA ("Bank Z Min", Float) = -1.5
        _BankB ("Bank Z Max", Float) = 1.5
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _ShallowColor;
            fixed4 _DeepColor;
            fixed4 _FoamColor;
            float _Pixels;
            float _WaveSpeed;
            float _FoamWidth;
            float _BankA;
            float _BankB;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 p = floor(i.worldPos.xz * _Pixels) / _Pixels;
                float t = _Time.y * _WaveSpeed;

                float edge = min(p.y - _BankA, _BankB - p.y);
                float wobble = sin(p.x * 2.5 + t * 4.0) * 0.08
                             + sin(p.x * 6.0 - t * 3.0) * 0.04;

                float depthMix = saturate(edge / (_BankB - _BankA) * 2.0);
                fixed4 col = lerp(_ShallowColor, _DeepColor, depthMix);

                float foam = step(edge, _FoamWidth + wobble);
                col = lerp(col, _FoamColor, foam);

                return col;
            }
            ENDCG
        }
    }
}