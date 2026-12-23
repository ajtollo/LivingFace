Shader "LivingFace/LivingFace"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Fx.cginc"
            void Lay(inout half4 d, half3 c, float a) { d.rgb = lerp(d.rgb, c, d.a > 0 ? a : 1); d.a = max(d.a, a); }
            float Segment(float2 p, float2 a, float2 b) { float2 pa = p - a, ba = b - a; return length(pa - ba * saturate(dot(pa, ba) / dot(ba, ba))); }
            // a: lids open, look x, look y, smile.  b: mouth open, brows, trembling.  c: eyelid colour, blush.  uv.z: cheek colour and mouth switch, uv.w: style.
            half4 frag(V i) : SV_Target
            {
                float t = _FxTime, k0 = round(i.uv.z), mouth = step(262144, k0); k0 -= mouth * 262144; half3 cheek = half3(fmod(k0, 64), fmod(floor(k0 / 64), 64), floor(k0 / 4096)) / 63;
                float open = i.a.x, smile = i.a.w, talk = i.b.x, worry = i.b.y, shake = i.b.z; float2 p = i.uv.xy * 2 - 1; p += shake * 0.012 * float2(sin(t * 47), cos(t * 39));
                half4 o = 0; half3 ink = half3(0.03, 0.02, 0.06); float eyeY = mouth > 0.5 ? 0.22 : -0.08;
                float style = round(i.uv.w); half3 led = i.c.rgb; int from = style == 2 ? 0 : -1, to = style == 2 ? 0 : 1;
                for (int k = from; k <= to; k += 2)
                {
                    float2 q = p - float2(k * 0.38, eyeY); Lay(o, cheek, Edge(0.11 - length((q + float2(-k * 0.20, 0.42)) * float2(0.8, 1.2))) * i.c.w * 0.75 * mouth * (style == 3 ? 0 : 1));
                    if (style == 1)                                           // simple dots that squash shut
                    {
                        float2 e1 = q - i.a.yz * 0.10; float tall = 0.13 * clamp(open, 0.12, 1.25); Lay(o, ink, Edge((1 - length(e1 / float2(0.10, tall))) * 0.09)); Lay(o, 1, Edge(0.032 - length(e1 - float2(-0.03, 0.05))) * step(0.5, open));
                        Lay(o, ink, Edge(0.026 - Segment(p - float2(k * 0.38, eyeY + 0.27), float2(-k * 0.11, worry * 0.08), float2(k * 0.11, -worry * 0.08))) * step(0.3, abs(worry))); continue;
                    }
                    if (style == 3)                                           // glowing blocks on a dark screen
                    {
                        if (k < 0) { float2 s2 = abs(p) - float2(0.86, 0.66); Lay(o, half3(0.02, 0.03, 0.05), Edge(0.16 - length(max(s2, 0)))); }
                        float2 e3 = q - float2(i.a.y * 0.14, i.a.z * 0.10 - 0.05); float cut = e3.y - lerp(-0.2, 0.24, open) + worry * k * e3.x * 1.1; float2 b3 = abs(e3) - float2(0.17, 0.20);
                        Lay(o, led * (0.8 + 0.2 * step(0.35, frac(p.y * 26))), Edge(min(-max(b3.x, b3.y), -cut))); Lay(o, led, Edge(0.022 - max(abs(e3.x) - 0.17, abs(e3.y + 0.19))) * step(open, 0.2)); continue;
                    }
                    float r = style == 2 ? 0.44 : 0.31, white = r - length(q), lid = q.y - lerp(-r * 1.05, r * 1.1, open) + worry * k * q.x * 0.9 * step(open, 1.05);
                    Lay(o, ink, Edge(white + 0.045)); Lay(o, half3(1, 0.97, 0.9), Edge(min(white, -lid))); Lay(o, i.c.rgb, Edge(min(white, lid))); Lay(o, ink, Edge(min(white, 0.022 - abs(lid))));
                    float2 e = q - i.a.yz * 0.13; float pupil = style == 4 ? (0.20 - length(e * float2(2.6, 1))) : style == 2 ? 0.22 - length(e) : 0.155 - length(e); if (style == 4) Lay(o, half3(0.95, 0.78, 0.20), Edge(min(min(white, -lid), 0.26 - length(e)))); Lay(o, ink, Edge(min(min(white, -lid), pupil))); Lay(o, 1, Edge(min(min(white, -lid), 0.052 - length(e - float2(-0.05, 0.06)))));
                    float tilt = worry * 0.10; Lay(o, ink, Edge(0.038 - Segment(p - float2(k * 0.38, eyeY + (style == 2 ? 0.56 : 0.43) - max(0, -worry) * 0.05), float2(-k * 0.17, tilt), float2(k * 0.17, -tilt))));
                }
                if (mouth > 0.5 && style == 3) { float xx = p.x / 0.34, cy = (floor(xx * 4.5) / 4.5 * floor(xx * 4.5) / 4.5 - 0.4) * 0.13 * smile, gp = 0.026 + talk * 0.07 * Hash(float2(floor(xx * 6), floor(t * 12))); Lay(o, led, Edge(min(gp - abs(p.y + 0.46 - cy), 0.34 - abs(p.x)))); }
                else if (mouth > 0.5 && style == 4)
                {
                    float2 n4 = p - float2(0, -0.22); Lay(o, half3(0.9, 0.42, 0.45), Edge(min(0.05 - n4.y, n4.y + 0.09 - abs(n4.x) * 1.1))); float2 m4 = p - float2(0, -0.40); m4.x = abs(m4.x) - 0.12; float curl = smile < 0 ? min(smile, -0.6) : max(smile, 0.6); float arc4 = abs(length(float2(m4.x, m4.y * curl)) - 0.12); Lay(o, ink, Edge(min(0.024 - arc4, 0.02 - m4.y * (smile > 0 ? 1 : -1))));
                    Lay(o, half3(0.85, 0.28, 0.30), Edge(0.10 * talk - length((p - float2(0, -0.52)) * float2(1, 0.8)))); for (int w4 = -1; w4 <= 1; w4++) Lay(o, ink, Edge(0.013 - Segment(float2(abs(p.x), p.y), float2(0.52, -0.30 + w4 * 0.05), float2(0.92, -0.27 + w4 * 0.13))));
                }
                else if (mouth > 0.5)
                {
                    float2 m = p - float2(0, -0.46); float w = lerp(0.24, 0.34, saturate(smile)) * lerp(1, 0.62, saturate(talk * (1 - abs(smile)))), x = m.x / w, wob = shake * 0.022 * sin(m.x * 34 + t * 9);
                    float curve = (x * x - 0.5) * 0.17 * smile + wob, round2 = talk * (1 - abs(smile)), gape = talk * 0.22 * sqrt(saturate(1 - x * x)), inside = min(min(curve + gape * 0.5 * round2 + 0.01 - m.y, m.y - (curve - gape)), (1 - abs(x)) * w);
                    Lay(o, ink, Edge(min(0.032 + inside, (1.06 - abs(x)) * w))); Lay(o, half3(0.85, 0.28, 0.30), Edge(min(inside - 0.012, curve - gape * 0.55 - m.y)));
                }
                return Finish(o.rgb * i.color.rgb, o.a, i);
            }
            ENDCG
        }
    }
}
