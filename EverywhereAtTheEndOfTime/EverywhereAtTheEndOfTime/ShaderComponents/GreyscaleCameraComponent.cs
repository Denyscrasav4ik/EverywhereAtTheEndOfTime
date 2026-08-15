using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EverywhereAtTheEndOfTime.ShaderComponents
{
    public class EatEoTCameraComponent : MonoBehaviour
    {
        private Camera? targetCamera;
        private GreyscaleRenderPass? colorPass;

        private void OnEnable()
        {
            targetCamera = GetComponent<Camera>();
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (camera != targetCamera) return;

            if (colorPass == null)
            {
                colorPass = new GreyscaleRenderPass();
            }

            var cameraData = camera.GetUniversalAdditionalCameraData();
            if (cameraData != null && cameraData.scriptableRenderer != null)
            {
                cameraData.scriptableRenderer.EnqueuePass(colorPass);
            }
        }
    }
}
