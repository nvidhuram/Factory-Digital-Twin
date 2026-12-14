// Frosted-glass background for UI panels (URP).
//
// How it works:
// 1. URP already copies the rendered 3D scene into a texture called _CameraOpaqueTexture
//    (turned on with "Opaque Texture" in the URP asset). It is stored at half resolution,
//    which already softens it for free.
// 2. For each pixel of the panel we read that texture at 9 points around the pixel
//    (a 3x3 grid) and average them = blur. 9 reads is very cheap, and it only runs on
//    the pixels the panels cover.
// 3. We mix the blur with the Image's colour. The Image colour's ALPHA is the tint
//    strength: 0 = pure blurred scene, 1 = solid colour.
// 4. The sprite's alpha keeps the rounded corners.
//
// The Canvas must be "Screen Space - Camera" so UI is drawn after the scene was copied.
Shader "UI/FrostedGlass"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _BlurSize ("Blur Size (pixels)", Range(0, 8)) = 3
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest Always   // UI glass is never hidden by 3D objects
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _BlurSize;

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct Varyings  { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; float4 screenPos : TEXCOORD1; };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.screenPos = ComputeScreenPos(o.positionCS);   // where this pixel is on screen
                o.uv = v.uv;
                o.color = v.color;                              // the Image's Color
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                float2 step = _CameraOpaqueTexture_TexelSize.xy * _BlurSize;

                // 3x3 box blur of the scene behind the panel.
                float3 blur = 0;
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                        blur += SampleSceneColor(screenUV + float2(x, y) * step);
                blur /= 9.0;

                half spriteAlpha = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a;
                float3 rgb = lerp(blur, i.color.rgb, i.color.a);   // tint the glass
                return half4(rgb, spriteAlpha);
            }
            ENDHLSL
        }
    }
}
