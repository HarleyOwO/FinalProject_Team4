Shader "Custom/Collectible Outline"
{
    Properties
    {
        [HDR] _OutlineColor ("Outline Color", Color) = (1, 0.75, 0.2, 1)
        _OutlineWidth ("Outline Width", Range(0, 0.1)) = 0.015
    }

    SubShader
    {
        Tags { "Queue" = "Geometry+10" }
        Pass
        {
            Cull Front
            ZWrite Off
            ZTest LEqual

            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            float4 _OutlineColor;
            float _OutlineWidth;

            float4 Vert(appdata_base input) : SV_POSITION
            {
                input.vertex.xyz += normalize(input.normal) * _OutlineWidth;
                return UnityObjectToClipPos(input.vertex);
            }

            float4 Frag() : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }
    }
}