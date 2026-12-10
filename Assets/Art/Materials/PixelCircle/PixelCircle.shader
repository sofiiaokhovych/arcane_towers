Shader "Custom/PixelCircle"
{
    Properties
    {
        _FillColor ("Fill Color", Color) = (0.55, 0.15, 0.08, 0.28)
        _RimColor ("Rim Color", Color) = (0.85, 0.3, 0.12, 0.95)
        _Radius ("Radius", Float) = 3
        _RimWidth ("Rim Width", Float) = 0.25
        _Pixels ("Pixels Per Meter", Float) = 8
        _Fade ("Fade", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _FillColor;
            fixed4 _RimColor;
            float _Radius;
            float _RimWidth;
            float _Pixels;
            float _Fade;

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
                float2 center = float2(unity_ObjectToWorld._m03, unity_ObjectToWorld._m23);
                center = floor(center * _Pixels) / _Pixels + 0.5 / _Pixels;

                float2 p = floor(i.worldPos.xz * _Pixels) / _Pixels + 0.5 / _Pixels;
                float d = length(p - center);

                clip(_Radius - d);

                float rim = step(_Radius - _RimWidth, d);
                fixed4 col = lerp(_FillColor, _RimColor, rim);
                col.a *= _Fade;

                return col;
            }
            ENDCG
        }
    }
}
