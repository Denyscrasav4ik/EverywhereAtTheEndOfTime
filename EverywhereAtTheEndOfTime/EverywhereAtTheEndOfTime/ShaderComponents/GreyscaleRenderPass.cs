using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EverywhereAtTheEndOfTime.ShaderComponents
{
    internal class GreyscaleRenderPass : ScriptableRenderPass
    {
        private RenderTargetHandle tempTexture;
        private Material? greyscaleMaterial;

        public GreyscaleRenderPass()
        {
            renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
            tempTexture.Init("_TempGreyscaleTex");
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (EatEoTPlugin.disableGreyscale) return;

            if (greyscaleMaterial == null && EatEoTPlugin.greyscaleShader != null)
            {
                greyscaleMaterial = CoreUtils.CreateEngineMaterial(EatEoTPlugin.greyscaleShader);
            }

            if (greyscaleMaterial == null) return;

            CommandBuffer cmd = CommandBufferPool.Get("EatEoT Greyscale Pass");
            var source = renderingData.cameraData.renderer.cameraColorTarget;

            RenderTextureDescriptor cameraDesc = renderingData.cameraData.cameraTargetDescriptor;
            cameraDesc.depthBufferBits = 0;
            cameraDesc.msaaSamples = 1;

            cmd.GetTemporaryRT(tempTexture.id, cameraDesc, FilterMode.Point);

            Blit(cmd, source, tempTexture.Identifier(), greyscaleMaterial, 0);
            Blit(cmd, tempTexture.Identifier(), source);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void FrameCleanup(CommandBuffer cmd)
        {
            cmd.ReleaseTemporaryRT(tempTexture.id);
        }
    }
}
