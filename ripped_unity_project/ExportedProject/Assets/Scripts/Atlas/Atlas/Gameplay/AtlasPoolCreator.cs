using Core.Assets;
using Core.Containers;
using UnityEngine;

namespace Atlas.Gameplay
{
	public class AtlasPoolCreator
	{
		private PoolManager _poolManager;
		private AssetManager _assetManager;

		public const string RicochetHitVFX = "RicochetHitVFX";
		public const string SheldonHitVFX = "SheldonHitVFX";
		public const string GoldenTurdHitVFX = "GoldenTurdHitVFX";
		public const string ShieldHitVFX = "ShieldHitVFX";
		public const string CulturePodExplosionVFX = "CulturePodExplosionVFX";

		public PoolManager PoolManager => _poolManager;

		public void Init(PoolManager poolManager, AssetManager assetManager)
		{
			_poolManager = poolManager;
			_assetManager = assetManager;
		}

		public void DeInit()
		{
			_poolManager = null;
			_assetManager = null;
		}

		public void CreateAndAddGameObjectPool<TComponent>(string prefabPath, string bucketName, int capacity, Transform parentTransform, string poolName) where TComponent : Component
		{
		}

		public void CreateAndAddActorPool<TActor>(int capacity, string poolName) where TActor : class, new()
		{
		}

		public void CreateAndAddActorPool<TActor>(int capacity, ObjectPool.Callbacks<TActor> callbacks, string poolName) where TActor : class
		{
		}
	}
}
