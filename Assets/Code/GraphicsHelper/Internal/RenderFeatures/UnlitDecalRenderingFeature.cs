using ManagedCollectionsExtended;
using NativeCollectionsExtended;
using NUnit.Framework.Internal;
using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GraphicsHelper
{
    public class UnlitDecalRenderingFeature : ScriptableRendererFeature
    {
        DecalRenderPass _decalRenderPass;
        DecalReceiverRenderPass _recieverRenderPass;

        public override void Create()
        {
            GraphicsHelperTryInitializeProcedure.Run();

            _decalRenderPass = new DecalRenderPass();
            _decalRenderPass.renderPassEvent = RenderPassEvent.AfterRenderingOpaques;

            _recieverRenderPass = new DecalReceiverRenderPass();
            _recieverRenderPass.renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            renderer.EnqueuePass(_recieverRenderPass);
            renderer.EnqueuePass(_decalRenderPass);
        }
        protected override void Dispose(bool disposing)
        {
            GraphicsHelperData.UnlitDecalRenderingData.DecalSdfData.Clear();
            GraphicsHelperData.UnlitDecalRenderingData.DecalData.Clear();
            GraphicsHelperData.UnlitDecalRenderingData.DecalReceiverData.Clear();
        }
        internal class DecalRenderPass : ScriptableRenderPass
        {
            internal DecalRenderPass()
            {
            }
            internal class PassData
            {
            }
            static void ExecutePass(PassData data, RasterGraphContext context)
            {

                Mesh decalMesh = GraphicsHelperData.UnlitDecalRenderingData.DecalData.Mesh;

                ManagedList<Material>.ReadOnlySpan mats = GraphicsHelperData.UnlitDecalRenderingData.DecalData.Materials.AsReadOnlySpan();
                ManagedList<Matrix4x4>.ReadOnlySpan trs = GraphicsHelperData.UnlitDecalRenderingData.DecalData.LocalToWorldTransforms.AsReadOnlySpan();
                
                ManagedList<Material>.ReadOnlySpan mats_sdf = GraphicsHelperData.UnlitDecalRenderingData.DecalSdfData.Materials.AsReadOnlySpan();
                ManagedList<Matrix4x4>.ReadOnlySpan trs_sdf = GraphicsHelperData.UnlitDecalRenderingData.DecalSdfData.LocalToWorldTransforms.AsReadOnlySpan();
                
                for (int i = 0; i < mats.Length; i++)
                {
                    context.cmd.DrawMesh(decalMesh, trs[i], mats[i], 0, 0);
                }
                
                for (int i = 0; i < mats_sdf.Length; i++)
                {
                    context.cmd.DrawMesh(decalMesh, trs_sdf[i], mats_sdf[i], 0, 1);
                }
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                using (var builder = renderGraph.AddRasterRenderPass<PassData>("Decal Pass", out var passData))
                {
                    UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();

                    builder.UseGlobalTexture(Shader.PropertyToID("_DecalReceiver"), AccessFlags.Read);

                    builder.SetRenderAttachment(resourceData.activeColorTexture, 0);
                    builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture);
                    builder.AllowPassCulling(false);

                    builder.SetRenderFunc((PassData data, RasterGraphContext context) => ExecutePass(data, context));
                }
            }
        }
        internal class DecalReceiverRenderPass : ScriptableRenderPass
        {
            internal DecalReceiverRenderPass()
            {
            }
            internal class PassData
            {

            }
            static void ExecutePass(PassData data, RasterGraphContext context)
            {
                Material material = GraphicsHelperData.UnlitDecalRenderingData.DecalReceiverData.Material;
                ManagedList<Mesh>.ReadOnlySpan meshes = GraphicsHelperData.UnlitDecalRenderingData.DecalReceiverData.Meshes.AsReadOnlySpan();
                ManagedList<Matrix4x4>.ReadOnlySpan transforms = GraphicsHelperData.UnlitDecalRenderingData.DecalReceiverData.LocalToWorldTransforms.AsReadOnlySpan();

                for (int i = 0; i < meshes.Length; i++)
                {
                    Mesh mesh = meshes[i];
                    int submeshCnt = mesh.subMeshCount; 
                    for (int j = 0; j < submeshCnt; j++)
                        context.cmd.DrawMesh(meshes[i], transforms[i], material, j);
                }
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                using (var builder = renderGraph.AddRasterRenderPass<PassData>("Decal Receiver Pass", out var passData))
                {
                    UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();

                    TextureDesc desc = renderGraph.GetTextureDesc(resourceData.activeColorTexture);
                    desc.name = "Decal Receiver Texture";
                    desc.clearBuffer = true;
                    desc.clearColor = Color.clear;
                    desc.format = GraphicsFormat.R8_UNorm;

                    TextureHandle decalTexture = renderGraph.CreateTexture(desc);

                    builder.SetRenderAttachment(decalTexture, 0);
                    builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Read);

                    builder.SetGlobalTextureAfterPass(decalTexture, Shader.PropertyToID("_DecalReceiver"));

                    builder.AllowPassCulling(false);

                    builder.SetRenderFunc((PassData data, RasterGraphContext context) => ExecutePass(data, context));
                }
            }
        }
    }

}