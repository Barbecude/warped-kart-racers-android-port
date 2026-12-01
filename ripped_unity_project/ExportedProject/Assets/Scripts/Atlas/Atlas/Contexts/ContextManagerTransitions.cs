using Atlas.Definitions;
using Atlas.Maths;
using Atlas.UI;
using Core.Assets;
using Core.Contexts;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Atlas.Contexts
{
	public class ContextManagerTransitions
	{
		private enum LoadingState
		{
			Unloaded = 0,
			Loading = 1,
			Loaded = 2,
		}

		private const int FrameDelayBeforeFinishing = 3;
		private const int InvalidFrameDelay = -1;

		private ContextManager _contextManager;
		private TransitionManager _transitionManager;
		private MetagameDefinition _metagameDefinition;
		private AssetManager _assetManager;
		private int _requestFinishedDelayFrameCount;
		private NiceRandomSelection _random;
		private AssetManagerHandle _loadingKeyArt;
		private LoadingState _keyArtLoadingState;
		private TransitionManager.WipeStyle _lastUsedWipe;
		private Sprite _lastUsedSprite;

		public void Init(ContextManager contextManager, TransitionManager transitionManager, AtlasDefinitions definitions, AssetManager assetManager)
		{
			_contextManager = contextManager;
			_transitionManager = transitionManager;
			_assetManager = assetManager;
			_requestFinishedDelayFrameCount = InvalidFrameDelay;
		}

		public void DeInit()
		{
			_contextManager = null;
			_transitionManager = null;
			_metagameDefinition = null;
			_assetManager = null;
			_lastUsedSprite = null;
		}

		public void Update()
		{
		}

		private bool CanDeInitContext()
		{
			return true;
		}

		private void InitFinished()
		{
		}

		private void RequestKeyArt(AssetReference spriteReference)
		{
		}
	}
}
