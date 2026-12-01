using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Atlas.Outlines
{
	[Serializable]
	public struct OutlineLayerMaterialMapping
	{
		public LayerMask applyToLayers;
	}

	public class PrepareOutlineTextureFeature : ScriptableRendererFeature
	{
		[Serializable]
		private struct FilterMaterialPair
		{
			public FilteringSettings filter;
		}

		private class PrepareOutlineTexturePass : ScriptableRenderPass
		{
			private const string PASS_NAME = "Outline Prepare Texture";

			private FilterMaterialPair[] _outlineableFilters;
			private float _renderScale;
			private bool _depthFix;
			private readonly ProfilingSampler _profilingSampler;
			private readonly List<ShaderTagId> _shaderTagIdList;
			private readonly List<ShaderTagId> _shaderTagIdListScale;
			private RenderStateBlock _renderStateBlock;
			private RenderStateBlock _renderStateBlockScale;
			private RenderTexture _renderColorTexture;
			private RenderTargetIdentifier _depthRTID;
			private ScriptableRenderer _renderer;
			private bool _encodeDepth;

			public PrepareOutlineTexturePass(OutlineLayerMaterialMapping[] layerMaterialMappings, float renderScale, bool depthFix)
			{
				_profilingSampler = new ProfilingSampler(PASS_NAME);
				OutlineLayerMaterialMapping[] mappings = layerMaterialMappings ?? Array.Empty<OutlineLayerMaterialMapping>();
				_outlineableFilters = mappings.Select(lmm => new FilterMaterialPair
				{
					filter = new FilteringSettings(RenderQueueRange.opaque, lmm.applyToLayers)
				}).ToArray();

				_shaderTagIdList = new List<ShaderTagId>();
				_shaderTagIdList.Add(new ShaderTagId("OutlineData"));

				_shaderTagIdListScale = new List<ShaderTagId>();
				_shaderTagIdListScale.Add(new ShaderTagId("OutlineDataScale"));

				_renderStateBlock = new RenderStateBlock(RenderStateMask.Depth);
				_renderStateBlock.depthState = new DepthState(false, CompareFunction.Equal);

				_renderStateBlockScale = new RenderStateBlock(RenderStateMask.Depth);
				_renderStateBlockScale.depthState = new DepthState(true, CompareFunction.LessEqual);

				_renderScale = renderScale;
				_depthFix = depthFix;
				renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
			}

			public void SetRenderTexture(RenderTexture renderTexture, RenderTargetIdentifier depthRTID, ScriptableRenderer renderer, bool encodeDepth)
			{
				_renderColorTexture = renderTexture;
				_depthRTID = depthRTID;
				_renderer = renderer;
				_encodeDepth = encodeDepth;
			}

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
				if (_renderColorTexture == null || _renderer == null)
				{
					return;
				}

				if (_renderScale == 1f && !_depthFix)
				{
					ConfigureTarget(_renderColorTexture, _renderer.cameraDepthTarget);
					ConfigureClear(ClearFlag.Color, new Color(0f, 0f, 0f, _encodeDepth ? 0f : 1f));
				}
				else
				{
					ConfigureTarget(_renderColorTexture, _depthRTID);
					ConfigureClear(ClearFlag.All, new Color(0f, 0f, 0f, _encodeDepth ? 0f : 1f));
				}
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (_outlineableFilters == null || _outlineableFilters.Length == 0)
				{
					return;
				}

				CommandBuffer cmd = CommandBufferPool.Get(PASS_NAME);
				using (new ProfilingScope(cmd, _profilingSampler))
				{
					SortingCriteria sortingCriteria = renderingData.cameraData.defaultOpaqueSortFlags;
					for (int i = 0; i < _outlineableFilters.Length; i++)
					{
						FilterMaterialPair pair = _outlineableFilters[i];
						if (_renderScale == 1f && !_depthFix)
						{
							DrawingSettings drawingSettings = CreateDrawingSettings(_shaderTagIdList, ref renderingData, sortingCriteria);
							context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref pair.filter, ref _renderStateBlock);
						}
						else
						{
							DrawingSettings drawingSettings = CreateDrawingSettings(_shaderTagIdListScale, ref renderingData, sortingCriteria);
							context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref pair.filter, ref _renderStateBlockScale);
						}
					}
				}

				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();
				CommandBufferPool.Release(cmd);
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
			}
		}

		[Header("Layer Settings")]
		public OutlineLayerMaterialMapping[] layerOutlineMappings;
		public UniversalRenderPipelineAsset renderPipeline;
		public float renderScale = 1f;
		public bool depthFixInEditor;
		public bool encodeDepth;

		private PrepareOutlineTexturePass _renderObjectsPass;
		private static readonly int OUTLINE_COLOR_TEXTURE_ID = Shader.PropertyToID("_OutlineColorTexture");

		private RenderTexture _outlineColourTexture;
		private RenderTexture _outlineDepthTexture;

		public RenderTexture OutlineColourTexture => _outlineColourTexture;
		public RenderTexture OutlineDepthTexture => _outlineDepthTexture;

		public override void Create()
		{
			_renderObjectsPass = new PrepareOutlineTexturePass(layerOutlineMappings, renderScale, depthFixInEditor);
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			AddRenderPassesDevice(renderer, renderingData);
		}

		private void AddRenderPassesDevice(ScriptableRenderer renderer, RenderingData renderingData)
		{
			if (_renderObjectsPass == null)
			{
				Create();
			}

			RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
			double effectiveScale = Math.Max(0.1, (double)renderScale);
			int width = Mathf.Max(1, (int)(effectiveScale * descriptor.width));
			int height = Mathf.Max(1, (int)(effectiveScale * descriptor.height));

			if (_outlineColourTexture == null || _outlineColourTexture.width != width || _outlineColourTexture.height != height)
			{
				if (_outlineColourTexture != null)
				{
					_outlineColourTexture.Release();
				}

				if (_outlineDepthTexture != null)
				{
					_outlineDepthTexture.Release();
				}

				_outlineColourTexture = RecreateColorTexture(width, height);
				_outlineDepthTexture = RecreateDepthTexture(width, height);
				Shader.SetGlobalTexture(OUTLINE_COLOR_TEXTURE_ID, _outlineColourTexture);
			}

			RenderTargetIdentifier depthRTID = (renderScale == 1f && !depthFixInEditor)
				? new RenderTargetIdentifier(BuiltinRenderTextureType.None)
				: new RenderTargetIdentifier(_outlineDepthTexture);

			_renderObjectsPass.SetRenderTexture(_outlineColourTexture, depthRTID, renderer, encodeDepth);
			renderer.EnqueuePass(_renderObjectsPass);
		}

		private RenderTexture RecreateColorTexture(int width, int height)
		{
			GraphicsFormat format = SystemInfo.IsFormatSupported(GraphicsFormat.R8G8B8A8_SNorm, FormatUsage.Render)
				? GraphicsFormat.R8G8B8A8_SNorm
				: GraphicsFormat.R8G8B8A8_UNorm;
			RenderTexture rt = new RenderTexture(width, height, 0, format);
			rt.name = "Outline Color Texture";
			rt.filterMode = FilterMode.Bilinear;
			return rt;
		}

		private RenderTexture RecreateDepthTexture(int width, int height)
		{
			if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_SNorm, FormatUsage.Render))
			{
				RenderTexture rt = new RenderTexture(width, height, 16, GraphicsFormat.R16_SNorm);
				rt.name = "Outline Depth Texture";
				return rt;
			}

			RenderTexture fallback = new RenderTexture(width, height, 16, RenderTextureFormat.Depth);
			fallback.name = "Outline Depth Texture";
			return fallback;
		}
	}
}
