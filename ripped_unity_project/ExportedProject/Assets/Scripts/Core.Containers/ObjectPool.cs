using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Application;

namespace Core.Containers
{
	public interface IPool
	{
		void Update(IUpdateParams updateParams);
	}

	public interface IPool<T> : IPool
	{
		T Acquire();
		T TimedAcquire(float returnTimestamp);
		bool TryAcquire(out T pooledObject);
		bool TryTimedAcquire(out T pooledObject, float secondsUntilReturned);
		bool Return(T pooledObject);
		void ReturnAtTime(T pooledObject, float secondsUntilReturned);
		int ReleaseAll();
		void DeInit();
		int GetNumOfAvailableObjects();
	}

	public static class ObjectPool
	{
		public static class Callbacks
		{
			public delegate T InitCallback<T>();
			public delegate void OnLeavePoolCallback<T>(T pooledObject);
			public delegate void OnEnterPoolCallback<T>(T pooledObject);
			public delegate void OnDeInitPoolCallback<T>(T pooledObject);
		}

		public struct Callbacks<T>
		{
			public Callbacks.InitCallback<T> Init;
			public Callbacks.OnLeavePoolCallback<T> OnLeavePool;
			public Callbacks.OnEnterPoolCallback<T> OnEnterPool;
			public Callbacks.OnDeInitPoolCallback<T> OnDeInitPool;
		}

		public delegate void OnPoolDeInitCallback<T>();

		internal static class PoolableMethodCache
		{
			private struct Entry
			{
				public MethodInfo OnLeavePool;
				public MethodInfo OnEnterPool;
				public MethodInfo OnUpdate;
			}

			private static readonly Dictionary<Type, Entry> Cache = new Dictionary<Type, Entry>();
			private static readonly Type[] UpdateParamsSig = { typeof(IUpdateParams) };

			private static Entry GetEntry(Type type)
			{
				if (!Cache.TryGetValue(type, out Entry entry))
				{
					entry = new Entry
					{
						OnLeavePool = type.GetMethod("OnLeavePool", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null),
						OnEnterPool = type.GetMethod("OnEnterPool", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null),
						OnUpdate = type.GetMethod("OnUpdate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, UpdateParamsSig, null)
					};
					Cache[type] = entry;
				}
				return entry;
			}

			public static void InvokeOnLeavePool(object obj)
			{
				if (obj == null) return;
				Entry entry = GetEntry(obj.GetType());
				if (entry.OnLeavePool != null)
				{
					entry.OnLeavePool.Invoke(obj, null);
				}
			}

			public static void InvokeOnEnterPool(object obj)
			{
				if (obj == null) return;
				Entry entry = GetEntry(obj.GetType());
				if (entry.OnEnterPool != null)
				{
					entry.OnEnterPool.Invoke(obj, null);
				}
			}

			public static Action<IUpdateParams> CreateUpdateDelegate(object obj)
			{
				if (obj == null) return null;
				Entry entry = GetEntry(obj.GetType());
				if (entry.OnUpdate == null) return null;
				return Delegate.CreateDelegate(typeof(Action<IUpdateParams>), obj, entry.OnUpdate, false) as Action<IUpdateParams>;
			}
		}
	}

	public class ObjectPool<T> : IPool<T>, IPool
	{
		private struct TimedPoolObject
		{
			public T PoolObject;
			public Action<IUpdateParams> OnUpdate;
			public float TimeToReturn;
		}

		public ObjectPool.OnPoolDeInitCallback<T> OnPoolDeInit;

		private int _capacity;
		private ObjectPool.Callbacks<T> _callbacks;
		private Stack<T> _availableObjects;
		private List<T> _inUseObjects;
		private List<TimedPoolObject> _timedInUsePoolables;
		private float _currentTime;

		public Stack<T> AvailableObjects => _availableObjects;

		public void Init(int capacity, ObjectPool.Callbacks<T> callbacks)
		{
			_capacity = capacity;
			_callbacks = callbacks;
			_availableObjects = new Stack<T>(capacity);
			_inUseObjects = new List<T>(capacity);
			_timedInUsePoolables = new List<TimedPoolObject>(capacity);
			_currentTime = 0f;

			for (int i = 0; i < _capacity; i++)
			{
				if (_callbacks.Init == null)
				{
					break;
				}
				T obj = _callbacks.Init();
				_availableObjects.Push(obj);
			}
		}

		public void Update(IUpdateParams updateParams)
		{
			if (updateParams == null)
			{
				return;
			}

			_currentTime += updateParams.DeltaTime;
			if (_timedInUsePoolables == null)
			{
				return;
			}

			for (int i = _timedInUsePoolables.Count - 1; i >= 0; i--)
			{
				TimedPoolObject timed = _timedInUsePoolables[i];
				timed.OnUpdate?.Invoke(updateParams);
				if (timed.TimeToReturn <= _currentTime)
				{
					Return(timed.PoolObject);
				}
			}
		}

		public void DeInit()
		{
			ReleaseAll();
			if (_availableObjects != null)
			{
				while (_availableObjects.Count > 0)
				{
					T obj = _availableObjects.Pop();
					_callbacks.OnDeInitPool?.Invoke(obj);
				}
			}

			_capacity = 0;
			OnPoolDeInit?.Invoke();
			OnPoolDeInit = null;
		}

		public int GetNumOfAvailableObjects()
		{
			return _availableObjects != null ? _availableObjects.Count : 0;
		}

		public bool TryAcquire(out T pooledObject)
		{
			if (_availableObjects == null || _availableObjects.Count == 0)
			{
				pooledObject = default;
				return false;
			}

			pooledObject = _availableObjects.Pop();
			_inUseObjects.Add(pooledObject);
			_callbacks.OnLeavePool?.Invoke(pooledObject);
			ObjectPool.PoolableMethodCache.InvokeOnLeavePool(pooledObject);
			return true;
		}

		public bool TryTimedAcquire(out T pooledObject, float secondsUntilReturned)
		{
			if (TryAcquire(out pooledObject))
			{
				ReturnAtTime(pooledObject, secondsUntilReturned);
				return true;
			}
			return false;
		}

		public T Acquire()
		{
			TryAcquire(out T pooledObject);
			return pooledObject;
		}

		public T TimedAcquire(float secondsUntilReturned)
		{
			TryTimedAcquire(out T pooledObject, secondsUntilReturned);
			return pooledObject;
		}

		public bool Return(T pooledObject)
		{
			if (_inUseObjects == null)
			{
				return false;
			}

			int idx = _inUseObjects.IndexOf(pooledObject);
			if (idx == -1)
			{
				return false;
			}

			_callbacks.OnEnterPool?.Invoke(pooledObject);
			ObjectPool.PoolableMethodCache.InvokeOnEnterPool(pooledObject);
			_availableObjects.Push(pooledObject);
			_inUseObjects.RemoveAt(idx);

			if (_timedInUsePoolables != null)
			{
				EqualityComparer<T> comparer = EqualityComparer<T>.Default;
				for (int i = _timedInUsePoolables.Count - 1; i >= 0; i--)
				{
					if (comparer.Equals(_timedInUsePoolables[i].PoolObject, pooledObject))
					{
						_timedInUsePoolables.RemoveAt(i);
					}
				}
			}

			return true;
		}

		public void ReturnAtTime(T pooledObject, float secondsUntilReturned)
		{
			if (_timedInUsePoolables == null)
			{
				return;
			}

			float targetTime = _currentTime + secondsUntilReturned;
			EqualityComparer<T> comparer = EqualityComparer<T>.Default;
			for (int i = 0; i < _timedInUsePoolables.Count; i++)
			{
				if (comparer.Equals(_timedInUsePoolables[i].PoolObject, pooledObject))
				{
					TimedPoolObject updated = _timedInUsePoolables[i];
					updated.TimeToReturn = targetTime;
					_timedInUsePoolables[i] = updated;
					return;
				}
			}

			_timedInUsePoolables.Add(new TimedPoolObject
			{
				PoolObject = pooledObject,
				OnUpdate = ObjectPool.PoolableMethodCache.CreateUpdateDelegate(pooledObject),
				TimeToReturn = targetTime
			});
		}

		public int ReleaseAll()
		{
			if (_inUseObjects == null)
			{
				return 0;
			}

			int count = _inUseObjects.Count;
			while (_inUseObjects.Count > 0)
			{
				Return(_inUseObjects[_inUseObjects.Count - 1]);
			}

			return count;
		}
	}
}
