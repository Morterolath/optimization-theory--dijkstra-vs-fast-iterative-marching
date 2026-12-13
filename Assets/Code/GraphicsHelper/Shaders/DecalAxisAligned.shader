 Shader "Custom/DecalAxisAlignedShader"
{
    //Shader assumes the mesh is a unit axis aligned box (verticies ranging from -0.5 to 0.5). Mesh can not be rotated. Can be translated and scaled.
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "RenderMode" = "Fade" }
        
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        
        //If it does not work properly when camera is within the volume, solution is likely disabling ztest and culling. Still, does not seem to be required.
        //ZTest Off
        //Cull Off

        Pass
        {
            Name "Regular"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInput.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 screenUV : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_DecalReceiver);
            SAMPLER(sampler_DecalReceiver);

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 screenUV = IN.positionHCS.xy / _ScaledScreenParams.xy;

                bool isReceiver = SAMPLE_TEXTURE2D(_DecalReceiver,sampler_DecalReceiver,screenUV).r == 1;

                float rawDepth = SampleSceneDepth(screenUV);

                float3 worldPos = ComputeWorldSpacePosition(screenUV,rawDepth,UNITY_MATRIX_I_VP);

                float3 decalSpacePos = mul(unity_WorldToObject, float4(worldPos, 1)).xyz;

                float2 uv = decalSpacePos.xz + 0.5;

                bool outOfVolume = any(abs(decalSpacePos) > 0.5);
                
                half4 color = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv);

                //alpha cut-off because apparently texture aplha becomes non zero after importing to unity
                color.a = color.a < 0.02 ? 0 : color.a;
            
                color = outOfVolume | !isReceiver ? half4(0,0,0,0) : color;
                
                return color;
            }

            ENDHLSL


        }

        Pass
        {
            Name "SDFPass"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInput.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 screenUV : TEXCOORD0;
            };

            half4 _SDFColor;
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_DecalReceiver);
            SAMPLER(sampler_DecalReceiver);

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 screenUV = IN.positionHCS.xy / _ScaledScreenParams.xy;

                bool isReceiver = SAMPLE_TEXTURE2D(_DecalReceiver,sampler_DecalReceiver,screenUV).r == 1;

                float rawDepth = SampleSceneDepth(screenUV);

                float3 worldPos = ComputeWorldSpacePosition(screenUV,rawDepth,UNITY_MATRIX_I_VP);

                float3 decalSpacePos = mul(unity_WorldToObject, float4(worldPos, 1)).xyz;

                float2 uv = decalSpacePos.xz + 0.5;

                bool outOfVolume = any(abs(decalSpacePos) > 0.5);
                                
                float sdf = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap, uv).a;
                float w = fwidth(sdf);
                float alpha = smoothstep(0.5 - w, 0.5 + w, sdf);
                alpha = min(alpha, _SDFColor.a);

                half4 color = _SDFColor;
                color.a = alpha;

                color = outOfVolume | !isReceiver ? half4(0,0,0,0) : color;
                
                return color;
            }

            ENDHLSL


        }
    }
}
