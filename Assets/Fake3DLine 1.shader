Shader "Custom/GlassTubeSegmented_X_Scaled_OverlayHighlight"
{
    Properties
    {
        [Toggle] _UseSegmentColor ("Use UV Segment Color", Float) = 1
        [Toggle] _UseVertexColor ("Use Vertex Color", Float) = 0
        _BaseColor ("Base Color", Color) = (1,1,1,1)

        _SegmentCount ("Segment Count", Range(1,8)) = 4
        _SegmentSizes0 ("Segment Sizes A", Vector) = (0.25, 0.25, 0.25, 0.25)
        _SegmentSizes1 ("Segment Sizes B", Vector) = (0, 0, 0, 0)
        _Color0 ("Color 0", Color) = (1,1,1,1)
        _Color1 ("Color 1", Color) = (1,1,1,1)
        _Color2 ("Color 2", Color) = (1,1,1,1)
        _Color3 ("Color 3", Color) = (1,1,1,1)
        _Color4 ("Color 4", Color) = (1,1,1,1)
        _Color5 ("Color 5", Color) = (1,1,1,1)
        _Color6 ("Color 6", Color) = (1,1,1,1)
        _Color7 ("Color 7", Color) = (1,1,1,1)

        _Brightness ("Brightness", Range(0.1, 5)) = 1

        _FresnelPower ("Fresnel Power", Range(0.1, 5)) = 2
        _FresnelColor ("Fresnel Color", Color) = (1,1,1,1)
        _FresnelAlpha ("Fresnel Alpha", Range(0,1)) = 0.5

        _HighlightIntensity ("Highlight Intensity", Range(0,2)) = 1
        _HighlightPosition ("Highlight Position", Range(0,1)) = 0.5
        _HighlightWidth ("Highlight Width", Range(0.01, 0.5)) = 0.1
        _HighlightAlpha ("Highlight Alpha", Range(0,1)) = 0.5

        _GlassAlpha ("Base Transparency", Range(0,1)) = 0.5
        _AlphaEdgeStrength ("Alpha Edge Strength", Range(0,1)) = 1.0

        _AmbientColor ("Ambient Light Color", Color) = (0.2,0.2,0.2,1)
        _CoreDarkness ("Core Darkness", Range(0,1)) = 0.3
        _BottomShadowStrength ("Bottom Shadow Strength", Range(0,1)) = 0.4
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _UseSegmentColor;
            float _UseVertexColor;
            float4 _BaseColor;
            float _Brightness;

            int _SegmentCount;
            float4 _SegmentSizes0;
            float4 _SegmentSizes1;
            float4 _Color0, _Color1, _Color2, _Color3, _Color4, _Color5, _Color6, _Color7;

            float _FresnelPower;
            float4 _FresnelColor;
            float _FresnelAlpha;

            float _HighlightIntensity;
            float _HighlightPosition;
            float _HighlightWidth;
            float _HighlightAlpha;

            float _GlassAlpha;
            float _AlphaEdgeStrength;

            float4 _AmbientColor;
            float _CoreDarkness;
            float _BottomShadowStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            float4 GetSegmentColor(float x)
            {
                float sizes[8];
                sizes[0] = _SegmentSizes0.x;
                sizes[1] = _SegmentSizes0.y;
                sizes[2] = _SegmentSizes0.z;
                sizes[3] = _SegmentSizes0.w;
                sizes[4] = _SegmentSizes1.x;
                sizes[5] = _SegmentSizes1.y;
                sizes[6] = _SegmentSizes1.z;
                sizes[7] = _SegmentSizes1.w;

                float total = 0;
                for (int i = 0; i < _SegmentCount; i++) total += sizes[i];
                if (total <= 0) return float4(1,1,1,1);

                float acc = 0;
                for (int i = 0; i < _SegmentCount; i++)
                {
                    float normSize = sizes[i] / total;
                    if (x <= acc + normSize)
                    {
                        if (i == 0) return _Color0;
                        if (i == 1) return _Color1;
                        if (i == 2) return _Color2;
                        if (i == 3) return _Color3;
                        if (i == 4) return _Color4;
                        if (i == 5) return _Color5;
                        if (i == 6) return _Color6;
                        if (i == 7) return _Color7;
                    }
                    acc += normSize;
                }
                return _Color7;
            }

            float3 OverlayBlend(float3 baseColor, float3 overlay)
            {
                return lerp(2.0 * baseColor * overlay,
                            1.0 - 2.0 * (1.0 - baseColor) * (1.0 - overlay),
                            step(0.5, baseColor));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // Base color
                fixed4 baseColor = _BaseColor;
                if (_UseSegmentColor > 0.5)
                    baseColor = GetSegmentColor(uv.x);
                else if (_UseVertexColor > 0.5)
                    baseColor = i.color;

                // Core darkness
                float coreMask = pow(abs(uv.y - 0.5) * 2.0, 1.5);
                baseColor.rgb *= lerp(1.0 - _CoreDarkness, 1.0, coreMask);

                // Bottom shadow
                float bottomShadow = pow(1.0 - uv.y, 2.0) * _BottomShadowStrength;
                baseColor.rgb *= 1.0 - bottomShadow;

                // Brightness
                baseColor.rgb *= _Brightness;

                // Fresnel
                float edgeMask = abs(uv.y - 0.5) * 2.0;
                float fresnel = pow(edgeMask, _FresnelPower);
                float4 fresnelColor = _FresnelColor * fresnel;

                // Highlight with overlay blend
                float highlight = exp(-pow((uv.y - _HighlightPosition) / _HighlightWidth, 2)) * _HighlightIntensity;
                float3 overlayHighlightColor = OverlayBlend(baseColor.rgb, float3(1,1,1));
                baseColor.rgb = lerp(baseColor.rgb, overlayHighlightColor, highlight);

                // Ambient light
                baseColor.rgb += _AmbientColor.rgb * 0.2;

                // Alpha
                float finalAlpha = _GlassAlpha + fresnel * _FresnelAlpha + highlight * _HighlightAlpha;
                float alphaEdge = pow(edgeMask, 1.5);
                finalAlpha *= lerp(1.0, alphaEdge, _AlphaEdgeStrength);
                finalAlpha = saturate(finalAlpha);

                float4 finalColor = baseColor + fresnelColor;
                finalColor.a = finalAlpha;
                return finalColor;
            }
            ENDCG
        }
    }
}