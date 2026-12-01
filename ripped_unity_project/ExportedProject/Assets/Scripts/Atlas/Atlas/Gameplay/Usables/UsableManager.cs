using System;
using System.Collections.Generic;
using Atlas.Contexts;
using Atlas.Definitions;
using Atlas.Gameplay.Kart;
using Atlas.Lighting;
using Atlas.Rendering;
using Atlas.Stats;
using Core.Actors;
using Core.Containers;
using Core.Contexts;
using UnityEngine;

namespace Atlas.Gameplay.Usables
{
	public class UsableManager
	{
		private PooledActorManager _pooledActorManager;
		private PoolManager _poolManager;
		private ActorManager _actorManager;
		private AtlasPoolCreator _poolCreator;
		private IContext _activeContext;
		private AtlasDefinitions _definitions;
		private AchievementManager _achievementManager;
		private List<ActorGroup> _activeUsableGroups;
		private const int _numbOfUsableTypes = 8;
		private AtlasShaders _atlasShaders;
		private LightWorld _lightWorld;

		public event UsableManagerEvents.UsableSpawned OnUsableSpawned;
		public event UsableManagerEvents.UsableDespawned OnUsableDespawned;

		public void Init(AtlasDefinitions definitions, PooledActorManager pooledActorManager)
		{
			_definitions = definitions;
			_pooledActorManager = pooledActorManager;
			_activeUsableGroups = new List<ActorGroup>(_numbOfUsableTypes);
		}

		public void Init(PoolManager pooledManager, PooledActorManager pooledActorManager, ActorManager actorManager, AtlasPoolCreator poolCreator, AtlasDefinitions definitions, AchievementManager achievementManager)
		{
			_pooledActorManager = pooledActorManager;
			_poolManager = pooledManager;
			_actorManager = actorManager;
			_poolCreator = poolCreator;
			_definitions = definitions;
			_achievementManager = achievementManager;
			_activeUsableGroups = new List<ActorGroup>(_numbOfUsableTypes);
		}

		public void DeInit()
		{
			_poolManager = null;
			_pooledActorManager = null;
			_poolCreator = null;
			_actorManager = null;
			_achievementManager = null;
			_activeUsableGroups = null;
			_definitions = null;
		}

		public void DeSpawnAllUsablesImmediately()
		{
		}

		public void DeSpawnAllUsedUsables()
		{
		}

		public void CreateUsablePools(Transform poolsParent, IContext context, PickupLimitsDefinition limits)
		{
			_activeContext = context;
		}

		public void PostCreateUsablePools(AtlasShaders atlasShaders, LightWorld lightWorld)
		{
			_atlasShaders = atlasShaders;
			_lightWorld = lightWorld;
		}

		public void DestroyUsablePools()
		{
			_activeContext = null;
			_atlasShaders = null;
			_lightWorld = null;
		}

		public Usable SpawnAndSetUpUsable(UsableDefinition usableDefinition, KartComposite kartComposite, int groupId, int sequenceId)
		{
			Usable usable = SpawnAndSetUpUsableInternal(usableDefinition, kartComposite, groupId, sequenceId);
			if (usable != null && OnUsableSpawned != null)
			{
				OnUsableSpawned.Invoke(usable);
			}
			return usable;
		}

		public void DeSpawnAndTearDownUsable<TUsable, TBehaviour>(TUsable usable)
			where TUsable : Usable
			where TBehaviour : UsableBehaviour
		{
			if (usable == null)
			{
				return;
			}
			OnUsableDespawned?.Invoke(null, 1);
		}

		public void OnUsableDestroy(UsableDefinition usableDefinition)
		{
			if (usableDefinition != null)
			{
				OnUsableDespawned?.Invoke(usableDefinition, 1);
			}
		}

		private int GetHitVFXCount(int usableCount, int hitVFXPerc)
		{
			return Mathf.FloorToInt(hitVFXPerc * 0.01f * usableCount);
		}

		private Usable SpawnAndSetUpUsableInternal(UsableDefinition usableDefinition, KartComposite kartComposite, int groupId, int sequenceId)
		{
			return null;
		}

		public bool AreAnyUsablesLeftInPool(UsableType usableType)
		{
			return _poolManager != null;
		}

		public void GetAllUsedUsablesBelongingToKart(KartComposite kart, List<Usable> usedUsablesBelongingToKart)
		{
			if (usedUsablesBelongingToKart == null || _actorManager == null)
			{
				return;
			}
			GetUsedUsablesBelongingToKart<Usable>(kart, usedUsablesBelongingToKart);
		}

		public void GetUsedUsablesBelongingToKart<T>(KartComposite kart, List<Usable> usedUsablesBelongingToKart) where T : Usable
		{
			if (usedUsablesBelongingToKart == null || _activeUsableGroups == null)
			{
				return;
			}
			for (int i = 0; i < _activeUsableGroups.Count; i++)
			{
				GetActiveUsablesBelongingToKart<T>(kart, usedUsablesBelongingToKart, null);
			}
		}

		private void GetActiveUsablesBelongingToKart<T>(KartComposite kart, List<Usable> usedUsablesBelongingToKart, List<IActor> actors) where T : Usable
		{
			if (actors == null || usedUsablesBelongingToKart == null)
			{
				return;
			}
			for (int i = 0; i < actors.Count; i++)
			{
				if (actors[i] is T usable && usable.OwnerKart == kart)
				{
					usedUsablesBelongingToKart.Add(usable);
				}
			}
		}

		private T InitUsable<T>(IContext context) where T : Usable
		{
			return null;
		}

		private void DeInitUsable(Usable usable)
		{
			usable.DeInit();
		}

		private ObjectPool.Callbacks<T> CreateCallbacks<T>() where T : Usable
		{
			return default;
		}

		private ObjectPool.Callbacks<AoEHit> CreateAoEHitCallBacks()
		{
			return default;
		}

		private void InitLightMembers<T>(AtlasShaders atlasShaders, MaterialDuplicator materialDuplicator, LightWorld lightWorld) where T : UsableBehaviour
		{
		}
	}
}
