Shader "Custom/DepthMask"
{
    SubShader
    {
        Tags { "Queue" = "Geometry-10" "RenderType" = "Opaque" }
        Pass
        {
            ColorMask 0
            ZWrite On
        }
    }
}