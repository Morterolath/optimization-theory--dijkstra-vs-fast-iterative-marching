Shader "Unlit/OverlayProceduralShader"
{
    Properties
    {
        _Color("Color", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Overlay" "Queue"="Overlay" }
        ZTest Always
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"
            
            float4 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
            };
            
            StructuredBuffer<int> _Triangles;
            StructuredBuffer<float3> _Positions;
            float4x4 _ObjectToWorld;

            v2f vert (uint vertexID : SV_VertexID)
            {
                v2f o;
                float3 pos = _Positions[_Triangles[vertexID]];
                float4 wpos = mul(_ObjectToWorld, float4(pos, 1.0f));
                o.vertex = mul(UNITY_MATRIX_VP, wpos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return fixed4(_Color);
            }
            ENDCG
        }
    }
}