using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Atlas.Outlines
{
	public class OutlineFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class OutlineSettings
		{
			public bool outlineAntialias = true;
			public bool outlineDebug = true;
			public Material outlineMaterial;
			public Material outlineMaterialAA;
			public bool afterTransparencyPass;
			public float mipClamp = 0.001f;
		}

		private class OutlinePass : ScriptableRenderPass
		{
			private const string PASS_NAME = "Outline Final Render Pass";

			private RenderTargetIdentifier _source;
			private RenderTargetIdentifier _destination;
			private RenderTargetHandle _temporaryColorTexture;
			private readonly Material _passMaterial;
			private readonly UniversalRenderPipelineAsset _renderPipeline;
			private readonly ProfilingSampler _profilingSampler;

			public OutlinePass(Material passMaterial, UniversalRenderPipelineAsset renderPipeline)
			{
				_passMaterial = passMaterial;
				_renderPipeline = renderPipeline;
				_profilingSampler = new ProfilingSampler(PASS_NAME);
				_temporaryColorTexture.Init("_TemporaryColorTexture");
			}

			public void Setup(RenderTargetIdentifier source, RenderTargetIdentifier destination)
			{
				_source = source;
				_destination = destination;
			}

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (_passMaterial == null)
				{
					return;
				}

				CommandBuffer cmd = CommandBufferPool.Get(PASS_NAME);
				using (new ProfilingScope(cmd, _profilingSampler))
				{
					if (_destination == RenderTargetHandle.CameraTarget.Identifier())
					{
						RenderTextureDescriptor opaqueDesc = renderingData.cameraData.cameraTargetDescriptor;
						opaqueDesc.depthBufferBits = 0;
						cmd.GetTemporaryRT(_temporaryColorTexture.id, opaqueDesc, FilterMode.Bilinear);
						Blit(cmd, _source, _temporaryColorTexture.Identifier(), _passMaterial);
						Blit(cmd, _temporaryColorTexture.Identifier(), _source);
					}
					else
					{
						Blit(cmd, _source, _destination, _passMaterial);
					}
				}

				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();
				CommandBufferPool.Release(cmd);
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
				if (_destination == RenderTargetHandle.CameraTarget.Identifier())
				{
					cmd.ReleaseTemporaryRT(_temporaryColorTexture.id);
				}
			}
		}

		private class AntialiasPass : ScriptableRenderPass
		{
			private const string PASS_NAME = "Outline Antialias Render Pass";

			private RenderTexture _source;
			private RenderTargetIdentifier _destination;
			private RenderTargetHandle _temporaryColorTexture;
			private readonly Material _passMaterial;
			private readonly UniversalRenderPipelineAsset _renderPipeline;
			private readonly ProfilingSampler _profilingSampler;

			public AntialiasPass(Material passMaterial, UniversalRenderPipelineAsset renderPipeline)
			{
				_passMaterial = passMaterial;
				_renderPipeline = renderPipeline;
				_profilingSampler = new ProfilingSampler(PASS_NAME);
				_temporaryColorTexture.Init("_TemporaryColorTexture");
			}

			public void Setup(RenderTexture source, RenderTargetIdentifier destination)
			{
				_source = source;
				_destination = destination;
			}

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
				ConfigureClear(ClearFlag.None, Color.black);
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (_source == null || _passMaterial == null)
				{
					return;
				}

				CommandBuffer cmd = CommandBufferPool.Get(PASS_NAME);
				using (new ProfilingScope(cmd, _profilingSampler))
				{
					RenderTextureDescriptor opaqueDesc = renderingData.cameraData.cameraTargetDescriptor;
					opaqueDesc.depthBufferBits = 0;
					cmd.GetTemporaryRT(_temporaryColorTexture.id, opaqueDesc, FilterMode.Bilinear);
					Blit(cmd, _source, _temporaryColorTexture.Identifier(), _passMaterial);
					Blit(cmd, _temporaryColorTexture.Identifier(), _destination);
				}

				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();
				CommandBufferPool.Release(cmd);
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
				cmd.ReleaseTemporaryRT(_temporaryColorTexture.id);
			}
		}

		public OutlineSettings settings = new OutlineSettings();
		private OutlinePass outlinePass;
		private AntialiasPass antialiasPass;
		public UniversalRenderPipelineAsset renderPipeline;

		private static readonly int OUTLINE_AA_TEXTURE_ID = Shader.PropertyToID("_AntialiasTexture");
		private static readonly int OUTLINE_MIP_CLAMP_ID = Shader.PropertyToID("_OutlineMipClamp");

		private RenderTexture _antialiasTexture;

		public RenderTexture AntialiasTexture => _antialiasTexture;

		public override void Create()
		{
			if (settings == null)
			{
				settings = new OutlineSettings();
			}

			outlinePass = new OutlinePass(settings.outlineMaterial, renderPipeline);
			antialiasPass = new AntialiasPass(settings.outlineMaterialAA, renderPipeline);
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (settings == null || settings.outlineMaterial == null)
			{
				Debug.LogWarning("Missing Outline Material");
				return;
			}

			if (outlinePass == null || antialiasPass == null)
			{
				Create();
			}

			RenderPassEvent passEvent = settings.afterTransparencyPass
				? RenderPassEvent.AfterRenderingTransparents
				: RenderPassEvent.BeforeRenderingTransparents;

			outlinePass.renderPassEvent = passEvent;
			antialiasPass.renderPassEvent = passEvent;

			RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
			int width = descriptor.width;
			int height = descriptor.height;
			if (width <= 0 || height <= 0)
			{
				return;
			}

			if (_antialiasTexture == null || _antialiasTexture.width != width || _antialiasTexture.height != height)
			{
				if (_antialiasTexture != null)
				{
					_antialiasTexture.Release();
				}

				_antialiasTexture = new RenderTexture(width, height, 0, GraphicsFormat.R8G8B8A8_UNorm);
				_antialiasTexture.filterMode = FilterMode.Bilinear;
				_antialiasTexture.name = "Outline Antialias Texture";
				Shader.SetGlobalTexture(OUTLINE_AA_TEXTURE_ID, _antialiasTexture);
			}

			if (settings.outlineDebug)
			{
				settings.outlineMaterial.EnableKeyword("OUTLINE_DEBUG");
				if (settings.outlineMaterialAA != null)
				{
					settings.outlineMaterialAA.EnableKeyword("OUTLINE_DEBUG");
				}
			}
			else
			{
				settings.outlineMaterial.DisableKeyword("OUTLINE_DEBUG");
				if (settings.outlineMaterialAA != null)
				{
					settings.outlineMaterialAA.DisableKeyword("OUTLINE_DEBUG");
				}
			}

			Shader.SetGlobalFloat(OUTLINE_MIP_CLAMP_ID, settings.mipClamp);

			float edgeThickness = settings.outlineMaterial.GetFloat("_EdgeThickness");
			settings.outlineMaterial.SetVector(
				"_UVSampleOffset",
				new Vector2(edgeThickness * 0.0005f, ((float)width / (float)height) * 0.0005f * edgeThickness));

			if (settings.outlineAntialias && settings.outlineMaterialAA != null)
			{
				settings.outlineMaterial.EnableKeyword("OUTLINE_ANTIALIAS");
				outlinePass.Setup(renderer.cameraColorTarget, _antialiasTexture);
				renderer.EnqueuePass(outlinePass);
				antialiasPass.Setup(_antialiasTexture, renderer.cameraColorTarget);
				renderer.EnqueuePass(antialiasPass);
			}
			else
			{
				settings.outlineMaterial.DisableKeyword("OUTLINE_ANTIALIAS");
				outlinePass.Setup(renderer.cameraColorTarget, RenderTargetHandle.CameraTarget.Identifier());
				renderer.EnqueuePass(outlinePass);
			}
		}
	}
}
