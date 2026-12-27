using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

// The walker owns this pass. Editor views and other cameras retain their usual renderer.
[System.Serializable]
public sealed class Handheld
{
    public bool enabled = true;
    public enum Lines { Fine = 360, Classic = 270, Chunky = 192 }
    public Lines lines = Lines.Classic;
    [Range(0,1)] public float colour = .78f;

    public bool campStudy = true;
    public bool sceneryMotion = true;
    [Range(0,1)] public float shimmer = .56f;

    const string CampStudyId = "_CampStudy";
    Camera eyes;
    Material material;
    PicturePass pass;

    public void Attach(Camera camera)
    {
        eyes = camera;
        material = CoreUtils.CreateEngineMaterial(Resources.Load<Shader>("ForestHandheld"));
        pass = new PicturePass(material);
        RenderPipelineManager.beginCameraRendering += Enqueue;
        RenderPipelineManager.endCameraRendering += ClearStudy;
    }

    public void Detach()
    {
        RenderPipelineManager.beginCameraRendering -= Enqueue;
        RenderPipelineManager.endCameraRendering -= ClearStudy;
        Shader.SetGlobalVector(CampStudyId,Vector4.zero);
        CoreUtils.Destroy(material);
    }

    void Enqueue(ScriptableRenderContext context, Camera camera)
    {
        if (camera != eyes) return;
        float gridHeight = Mathf.Max(1,Mathf.Min(camera.pixelHeight,(int)lines));
        Shader.SetGlobalVector(CampStudyId,new Vector4(campStudy?1:0,
            enabled?shimmer:0,sceneryMotion?1:0,gridHeight));
        if (!enabled) return;
        pass.lines = (int)lines;
        material.SetFloat("_Colour",colour);
        material.SetFloat("_Shimmer",shimmer);
        camera.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(pass);
    }

    void ClearStudy(ScriptableRenderContext context, Camera camera)
    {
        if(camera==eyes) Shader.SetGlobalVector(CampStudyId,Vector4.zero);
    }

    sealed class PicturePass : ScriptableRenderPass
    {
        readonly Material material;
        public int lines;
        public PicturePass(Material material)
        {
            this.material = material;
            requiresIntermediateTexture = true;
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
        }

        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
        {
            var resources = frame.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer) return;
            var scene = resources.activeColorTexture;
            var desc = graph.GetTextureDesc(scene);
            int height = Mathf.Min(lines,desc.height);
            desc.width = Mathf.Max(1,Mathf.RoundToInt(desc.width * (float)height / desc.height));
            desc.height = height;
            desc.name = "Forest handheld picture";
            desc.clearBuffer = false;
            desc.msaaSamples = MSAASamples.None;
            desc.filterMode = FilterMode.Point;
            var picture = graph.CreateTexture(desc);
            graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(scene,picture,material,0),
                "Forest colour and pixel grid");
            graph.AddBlitPass(picture,scene,Vector2.one,Vector2.zero,
                filterMode:RenderGraphUtils.BlitFilterMode.ClampNearest,passName:"Forest nearest upscale");
        }
    }
}


