using Core.Containers;

namespace Core.Actors
{
	public class PooledActorManager
	{
		private PoolManager _poolManager;
		private ActorManager _actorManager;

		public void Init(ActorManager actorManager, PoolManager poolManager)
		{
			_poolManager = poolManager;
			_actorManager = actorManager;
		}

		public void Init(object actorManager, object poolManager)
		{
			Init(actorManager as ActorManager, poolManager as PoolManager);
		}

		public void DeInit()
		{
			_poolManager = null;
			_actorManager = null;
		}

		public T Spawn<T>(string poolName)
		{
			TrySpawn<T>(poolName, out T actor);
			return actor;
		}

		public T Spawn<T>()
		{
			return Spawn<T>(typeof(T).Name);
		}

		public bool TrySpawn<T>(string poolName, out T actor)
		{
			actor = default;
			if (_poolManager != null && _poolManager.TryAcquireObject(poolName, out actor))
			{
				if (_actorManager == null || !_actorManager.TryAddToGroup(actor))
				{
					_poolManager.ReturnObject(poolName, actor);
					return false;
				}
				return true;
			}
			return false;
		}

		public bool TrySpawn<T>(out T actor)
		{
			return TrySpawn(typeof(T).Name, out actor);
		}

		public void DeSpawn<T>(string poolName, T pooledObject)
		{
			if (_actorManager != null)
			{
				_actorManager.TryRemoveFromGroup<T>(pooledObject as IActor);
			}
			if (_poolManager != null)
			{
				_poolManager.ReturnObject(poolName, pooledObject);
			}
		}

		public void DeSpawn<T>(T pooledObject)
		{
			DeSpawn(typeof(T).Name, pooledObject);
		}

		public void DeSpawnAllInGroup<T>(string poolName)
		{
			if (_poolManager != null && _poolManager.TryReleaseAllInPool<T>(poolName))
			{
				if (_actorManager != null)
				{
					_actorManager.TryRemoveAllFromGroup<T>();
				}
			}
		}

		public void DeSpawnAllInGroup<T>()
		{
			DeSpawnAllInGroup<T>(typeof(T).Name);
		}

		public void DeInitAndRemovePool<T>()
		{
			DeInitAndRemovePool<T>(typeof(T).Name);
		}

		public void DeInitAndRemovePool<T>(string poolName)
		{
			DeSpawnAllInGroup<T>(poolName);
			if (_poolManager != null)
			{
				_poolManager.DeInitAndRemovePool<T>(poolName);
			}
		}
	}
}
