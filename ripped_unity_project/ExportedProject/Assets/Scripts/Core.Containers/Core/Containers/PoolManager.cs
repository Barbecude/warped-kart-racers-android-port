using System.Collections.Generic;
using Core.Application;

namespace Core.Containers
{
	public class PoolManager
	{
		private Dictionary<string, IPool> _pools;

		public void Init()
		{
			_pools = new Dictionary<string, IPool>();
		}

		public void DeInit()
		{
			if (_pools != null)
			{
				_pools.Clear();
			}
		}

		public void AddPool(string key, IPool pool)
		{
			if (_pools == null)
			{
				Init();
			}

			_pools[key] = pool;
		}

		public void RemovePool(string key)
		{
			if (_pools != null)
			{
				_pools.Remove(key);
			}
		}

		public bool TryGetPool<T>(string key, out IPool<T> pool)
		{
			return TryGetPoolImpl(key, out pool);
		}

		public bool TryGetPool<T>(out IPool<T> pool)
		{
			return TryGetPoolImpl(typeof(T).Name, out pool);
		}

		public bool TryGetObjectPool<T>(string key, out ObjectPool<T> pool)
		{
			return TryGetPoolImpl(key, out pool);
		}

		public bool TryGetObjectPool<T>(out ObjectPool<T> pool)
		{
			return TryGetPoolImpl(typeof(T).Name, out pool);
		}

		public bool TryGetGameObjectPool<TComponent>(string key, out GameObjectPool<TComponent> pool)
		{
			return TryGetPoolImpl(key, out pool);
		}

		public bool TryGetGameObjectPool<TComponent>(out GameObjectPool<TComponent> pool)
		{
			return TryGetPoolImpl(typeof(TComponent).Name, out pool);
		}

		private bool TryGetPoolImpl<TPoolType>(string key, out TPoolType pool)
		{
			if (_pools != null && !string.IsNullOrEmpty(key) && _pools.TryGetValue(key, out IPool rawPool) && rawPool is TPoolType typedPool)
			{
				pool = typedPool;
				return true;
			}

			pool = default;
			return false;
		}

		public IPool<T> GetPool<T>(string key)
		{
			return GetPoolImpl<IPool<T>>(key);
		}

		public IPool<T> GetPool<T>()
		{
			return GetPoolImpl<IPool<T>>(typeof(T).Name);
		}

		public ObjectPool<T> GetObjectPool<T>(string key)
		{
			return GetPoolImpl<ObjectPool<T>>(key);
		}

		public ObjectPool<T> GetObjectPool<T>()
		{
			return GetPoolImpl<ObjectPool<T>>(typeof(T).Name);
		}

		public GameObjectPool<TComponent> GetGameObjectPool<TComponent>(string key)
		{
			return GetPoolImpl<GameObjectPool<TComponent>>(key);
		}

		public GameObjectPool<TComponent> GetGameObjectPool<TComponent>()
		{
			return GetPoolImpl<GameObjectPool<TComponent>>(typeof(TComponent).Name);
		}

		public void DeInitAndRemovePool<T>()
		{
			DeInitAndRemovePool<T>(typeof(T).Name);
		}

		public void DeInitAndRemovePool<T>(string poolName)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				pool.DeInit();
			}
			RemovePool(poolName);
		}

		private TPoolType GetPoolImpl<TPoolType>(string key)
		{
			TryGetPoolImpl(key, out TPoolType pool);
			return pool;
		}

		public bool TryAcquireObject<T>(string poolName, out T pooledObject)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				return pool.TryAcquire(out pooledObject);
			}
			pooledObject = default;
			return false;
		}

		public bool TryAcquireObject<T>(out T pooledObject)
		{
			return TryAcquireObject(typeof(T).Name, out pooledObject);
		}

		public bool TryAcquireTimedObject<T>(string poolName, out T pooledObject, float time)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				return pool.TryTimedAcquire(out pooledObject, time);
			}
			pooledObject = default;
			return false;
		}

		public bool TryAcquireTimedObject<T>(out T pooledObject, float time)
		{
			return TryAcquireTimedObject(typeof(T).Name, out pooledObject, time);
		}

		public T AcquireObject<T>(string poolName)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				return pool.Acquire();
			}
			return default;
		}

		public T AcquireObject<T>()
		{
			return AcquireObject<T>(typeof(T).Name);
		}

		public T AcquireTimedObject<T>(string poolName, float returnTimestamp)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				return pool.TimedAcquire(returnTimestamp);
			}
			return default;
		}

		public T AcquireTimedObject<T>(float returnTimestamp)
		{
			return AcquireTimedObject<T>(typeof(T).Name, returnTimestamp);
		}

		public bool ReturnObject<T>(string poolName, T pooledObject)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				return pool.Return(pooledObject);
			}
			return false;
		}

		public bool ReturnObject<T>(T pooledObject)
		{
			return ReturnObject(typeof(T).Name, pooledObject);
		}

		public bool ReturnObjectAtTime<T>(string poolName, T pooledObject, float timestamp)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				pool.ReturnAtTime(pooledObject, timestamp);
				return true;
			}
			return false;
		}

		public bool ReturnObjectAtTime<T>(T pooledObject, float timestamp)
		{
			return ReturnObjectAtTime(typeof(T).Name, pooledObject, timestamp);
		}

		public bool TryReleaseAllInPool<T>(string poolName)
		{
			if (TryGetPool<T>(poolName, out IPool<T> pool))
			{
				pool.ReleaseAll();
				return true;
			}
			return false;
		}

		public bool TryReleaseAllInPool<T>()
		{
			return TryReleaseAllInPool<T>(typeof(T).Name);
		}

		public void Update(IUpdateParams updateParams)
		{
			if (_pools == null)
			{
				return;
			}

			foreach (IPool pool in _pools.Values)
			{
				pool.Update(updateParams);
			}
		}
	}
}
