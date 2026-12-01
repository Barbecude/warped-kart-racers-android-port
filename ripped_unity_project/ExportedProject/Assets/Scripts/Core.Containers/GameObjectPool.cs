using Core.Application;
using UnityEngine;

namespace Core.Containers
{
	public class GameObjectPool<T> : IPool<T>, IPool
	{
		private struct TransformData
		{
			public Vector3 LocalPosition;
			public Quaternion LocalRotation;
			public Vector3 LocalScale;
		}

		private readonly ObjectPool<T> _innerPool;
		private GameObject _prefab;
		private Transform _rootTransform;
		private TransformData _originalTransformData;

		private bool _usePrefabMode => _prefab != null;
		public ObjectPool<T> InnerPool => _innerPool;

		public GameObjectPool()
		{
			_innerPool = new ObjectPool<T>();
		}

		public void Init(int capacity, GameObject prefab, string rootGameObjectName, Transform parentTransform)
		{
			GameObject rootGo = new GameObject(rootGameObjectName);
			_rootTransform = rootGo.transform;
			_rootTransform.SetParent(parentTransform, false);
			_prefab = prefab;

			ObjectPool.Callbacks<T> callbacks = new ObjectPool.Callbacks<T>
			{
				Init = InitPooledObject,
				OnLeavePool = OnLeavePool,
				OnEnterPool = OnEnterPool,
				OnDeInitPool = null
			};

			_innerPool.Init(capacity, callbacks);
		}

		public void DeInit()
		{
			_innerPool.DeInit();
		}

		private T InitPooledObject()
		{
			T result = default;
			if (_usePrefabMode)
			{
				GameObject go = UnityEngine.Object.Instantiate(_prefab, _rootTransform);
				if (go == null || !go.TryGetComponent(out result))
				{
					return default;
				}
			}
			else
			{
				GameObject go = new GameObject("Pooled Object", typeof(T));
				if (go != null && go.GetComponent(typeof(T)) is T typed)
				{
					result = typed;
				}
			}

			if (result is Component comp && comp != null)
			{
				Transform tr = comp.transform;
				_originalTransformData = new TransformData
				{
					LocalPosition = tr.localPosition,
					LocalRotation = tr.localRotation,
					LocalScale = tr.localScale
				};
				OnEnterPool(result);
			}

			return result;
		}

		private void OnLeavePool(T pooledObject)
		{
			if (pooledObject is Component comp && comp != null)
			{
				comp.gameObject.SetActive(true);
			}
		}

		private void OnEnterPool(T pooledObject)
		{
			if (pooledObject is Component comp && comp != null)
			{
				Transform tr = comp.transform;
				tr.SetParent(_rootTransform, false);
				tr.localPosition = _originalTransformData.LocalPosition;
				tr.localRotation = _originalTransformData.LocalRotation;
				tr.localScale = _originalTransformData.LocalScale;
				comp.gameObject.SetActive(false);
			}
		}

		public int GetNumOfAvailableObjects()
		{
			return _innerPool.GetNumOfAvailableObjects();
		}

		public T Acquire()
		{
			return _innerPool.Acquire();
		}

		public T TimedAcquire(float returnTimestamp)
		{
			return _innerPool.TimedAcquire(returnTimestamp);
		}

		public bool TryAcquire(out T pooledObject)
		{
			return _innerPool.TryAcquire(out pooledObject);
		}

		public bool TryTimedAcquire(out T pooledObject, float secondsUntilReturned)
		{
			return _innerPool.TryTimedAcquire(out pooledObject, secondsUntilReturned);
		}

		public bool Return(T pooledObject)
		{
			return _innerPool.Return(pooledObject);
		}

		public void ReturnAtTime(T pooledObject, float secondsUntilReturned)
		{
			_innerPool.ReturnAtTime(pooledObject, secondsUntilReturned);
		}

		public int ReleaseAll()
		{
			return _innerPool.ReleaseAll();
		}

		public void Update(IUpdateParams updateParams)
		{
			_innerPool.Update(updateParams);
		}
	}
}
