using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Core.Assets
{
	public enum AssetCachingStrategy
	{
		NoCaching = 0,
		None = 0,
		Manual = 1,
		ReferenceCount = 1,
		MaximumAlive = 2,
		LeastRecentlyUsed = 2
	}

	public class AssetManager
	{
		public delegate void AssetLoadSuccessHandler(object asset, string path, AssetManagerHandle handle);
		public delegate void AssetLoadFailedHandler(string error, string path, AssetManagerHandle handle);

		private struct AssetRequest
		{
			public AssetManagerHandle ReferenceHandle;
			public AssetManagerHandle AssetHandle;
			public AssetLoadSuccessHandler AssetLoadSuccessHandler;
			public AssetLoadFailedHandler AssetLoadFailedHandler;
			public bool Cancelled;
		}

		private struct Asset
		{
			public AssetManagerHandle Handle;
			public string KeyOrLabel;
			public string BucketName;
			public bool MultipleAssets;
			public bool IsSprite;
			public AsyncOperationHandle<UnityEngine.Object> AddressableHandle;
			public AsyncOperationHandle<Sprite> SpriteAddressableHandle;
			public AsyncOperationHandle<IList<UnityEngine.Object>> MultipleAddressableHandle;
			public int RefCount;

			public bool IsAddressableDone()
			{
				if (MultipleAssets)
				{
					return !MultipleAddressableHandle.IsValid() || MultipleAddressableHandle.IsDone;
				}
				if (IsSprite)
				{
					return !SpriteAddressableHandle.IsValid() || SpriteAddressableHandle.IsDone;
				}
				return !AddressableHandle.IsValid() || AddressableHandle.IsDone;
			}

			public bool IsAddressableStatusSuceeded()
			{
				if (MultipleAssets)
				{
					return MultipleAddressableHandle.IsValid() && MultipleAddressableHandle.Status == AsyncOperationStatus.Succeeded;
				}
				if (IsSprite)
				{
					return SpriteAddressableHandle.IsValid() && SpriteAddressableHandle.Status == AsyncOperationStatus.Succeeded;
				}
				return AddressableHandle.IsValid() && AddressableHandle.Status == AsyncOperationStatus.Succeeded;
			}

			public string GetAddressableFailedMessage()
			{
				Exception ex = null;
				if (MultipleAssets)
				{
					if (MultipleAddressableHandle.IsValid())
					{
						ex = MultipleAddressableHandle.OperationException;
					}
				}
				else if (IsSprite)
				{
					if (SpriteAddressableHandle.IsValid())
					{
						ex = SpriteAddressableHandle.OperationException;
					}
				}
				else if (AddressableHandle.IsValid())
				{
					ex = AddressableHandle.OperationException;
				}

				return ex != null ? ex.Message : "Unknown Addressables error";
			}
		}

		private class BucketInstance
		{
			public AssetBucketDescription Bucket;
			public HashSet<AssetManagerHandle> AssetHandles;
		}

		public const string DefaultBucket = "Default";

		private List<AssetRequest> _assetRequestList;
		private Dictionary<AssetManagerHandle, Asset> _assetHandleToAssetLookup;
		private Dictionary<string, AssetManagerHandle> _pathToAssetHandleLookup;
		private Dictionary<AssetManagerHandle, AssetManagerHandle> _referenceHandleToAssetHandleLookup;
		private Dictionary<string, BucketInstance> _assetBuckets;
		private uint _nextHandleValue;
		private AsyncOperationHandle<IResourceLocator> _initialiseHandle;
		private bool _inited;

		private static readonly ProfilerMarker _updateProfilerMarker = new ProfilerMarker("AssetManager.Update");

		public bool IsInited => _inited;

		public AssetManager()
		{
			EnsureContainersInitialized();
		}

		private void EnsureContainersInitialized()
		{
			if (_assetRequestList == null)
			{
				_assetRequestList = new List<AssetRequest>();
			}
			if (_assetHandleToAssetLookup == null)
			{
				_assetHandleToAssetLookup = new Dictionary<AssetManagerHandle, Asset>();
			}
			if (_pathToAssetHandleLookup == null)
			{
				_pathToAssetHandleLookup = new Dictionary<string, AssetManagerHandle>();
			}
			if (_referenceHandleToAssetHandleLookup == null)
			{
				_referenceHandleToAssetHandleLookup = new Dictionary<AssetManagerHandle, AssetManagerHandle>();
			}
			if (_assetBuckets == null)
			{
				_assetBuckets = new Dictionary<string, BucketInstance>();
			}
			if (!_assetBuckets.ContainsKey(DefaultBucket))
			{
				AddAssetBucket(DefaultBucket, AssetCachingStrategy.NoCaching, 0);
			}
		}

		public IEnumerator Init()
		{
			if (_inited)
			{
				yield break;
			}

			EnsureContainersInitialized();
			_initialiseHandle = Addressables.InitializeAsync();
			yield return _initialiseHandle;
			_inited = true;
		}

		public IEnumerator DeInit()
		{
			_inited = false;
			CancelAllLoadingAssets();
			yield return WaitForAllAssetsToLoad();

			if (_assetBuckets != null)
			{
				string[] bucketNames = new string[_assetBuckets.Count];
				_assetBuckets.Keys.CopyTo(bucketNames, 0);
				for (int i = 0; i < bucketNames.Length; i++)
				{
					RemoveAssetBucket(bucketNames[i]);
				}
			}

			_nextHandleValue = 0u;
			_assetHandleToAssetLookup?.Clear();
			_assetRequestList?.Clear();
			_referenceHandleToAssetHandleLookup?.Clear();
			_pathToAssetHandleLookup?.Clear();
		}

		public void Update()
		{
			using (_updateProfilerMarker.Auto())
			{
				EnsureContainersInitialized();

				for (int i = 0; i < _assetRequestList.Count; i++)
				{
					AssetRequest request = _assetRequestList[i];
					if (!_assetHandleToAssetLookup.TryGetValue(request.AssetHandle, out Asset asset))
					{
						_assetRequestList.RemoveAt(i);
						i--;
						continue;
					}

					if (asset.IsAddressableDone())
					{
						if (request.Cancelled)
						{
							RemoveReference(request.ReferenceHandle);
						}
						else if (!asset.IsAddressableStatusSuceeded())
						{
							request.AssetLoadFailedHandler?.Invoke(asset.GetAddressableFailedMessage(), asset.KeyOrLabel, request.ReferenceHandle);
						}
						else
						{
							object result;
							if (asset.MultipleAssets)
							{
								result = asset.MultipleAddressableHandle.IsValid() ? asset.MultipleAddressableHandle.Result : null;
							}
							else if (asset.IsSprite)
							{
								result = asset.SpriteAddressableHandle.IsValid() ? asset.SpriteAddressableHandle.Result : null;
							}
							else
							{
								result = asset.AddressableHandle.IsValid() ? asset.AddressableHandle.Result : null;
							}

							request.AssetLoadSuccessHandler?.Invoke(result, asset.KeyOrLabel, request.ReferenceHandle);
						}

						_assetRequestList.RemoveAt(i);
						i--;
					}
				}

				foreach (BucketInstance bucket in _assetBuckets.Values)
				{
					if (bucket.Bucket.CachingStrategy == AssetCachingStrategy.MaximumAlive && bucket.AssetHandles.Count > bucket.Bucket.Limit)
					{
						List<AssetManagerHandle> toRelease = new List<AssetManagerHandle>(bucket.AssetHandles.Count);
						foreach (AssetManagerHandle handle in bucket.AssetHandles)
						{
							if (_assetHandleToAssetLookup.TryGetValue(handle, out Asset asset) && asset.RefCount == 0)
							{
								toRelease.Add(handle);
							}
						}

						foreach (AssetManagerHandle handle in toRelease)
						{
							ReleaseAsset(handle);
						}
					}
				}
			}
		}

		public void AddAssetBucket(string name, AssetCachingStrategy cachingStrategy, int limit = 0)
		{
			if (string.IsNullOrEmpty(name))
			{
				return;
			}

			if (_assetBuckets == null)
			{
				_assetBuckets = new Dictionary<string, BucketInstance>();
			}

			BucketInstance instance = new BucketInstance
			{
				Bucket = new AssetBucketDescription(name, cachingStrategy, limit),
				AssetHandles = new HashSet<AssetManagerHandle>()
			};
			_assetBuckets[name] = instance;
		}

		public bool RemoveAssetBucket(string name)
		{
			if (_assetBuckets == null || string.IsNullOrEmpty(name))
			{
				return false;
			}

			PurgeAllAssets(name);
			return _assetBuckets.Remove(name);
		}

		public AssetManagerHandle RequestAsset(string key, string bucketName = DefaultBucket, AssetLoadSuccessHandler assetLoadSuccessHandler = null, AssetLoadFailedHandler assetLoadFailedHandler = null)
		{
			return RequestAsset(key, false, false, bucketName, assetLoadSuccessHandler, assetLoadFailedHandler);
		}

		public AssetManagerHandle RequestAsset(AssetReference assetRef, string bucketName = DefaultBucket, AssetLoadSuccessHandler assetLoadSuccessHandler = null, AssetLoadFailedHandler assetLoadFailedHandler = null)
		{
			if (assetRef == null || !assetRef.RuntimeKeyIsValid())
			{
				return AssetManagerHandle.Invalid;
			}

			string key = assetRef.RuntimeKey != null ? assetRef.RuntimeKey.ToString() : assetRef.AssetGUID;
			return RequestAsset(key, false, false, bucketName, assetLoadSuccessHandler, assetLoadFailedHandler);
		}

		public AssetManagerHandle RequestSpriteAsset(string key, string bucketName = DefaultBucket, AssetLoadSuccessHandler assetLoadSuccessHandler = null, AssetLoadFailedHandler assetLoadFailedHandler = null)
		{
			return RequestAsset(key, false, true, bucketName, assetLoadSuccessHandler, assetLoadFailedHandler);
		}

		public AssetManagerHandle RequestSpriteAsset(AssetReference assetRef, string bucketName = DefaultBucket, AssetLoadSuccessHandler assetLoadSuccessHandler = null, AssetLoadFailedHandler assetLoadFailedHandler = null)
		{
			if (assetRef == null || !assetRef.RuntimeKeyIsValid())
			{
				return AssetManagerHandle.Invalid;
			}

			string key = assetRef.RuntimeKey != null ? assetRef.RuntimeKey.ToString() : assetRef.AssetGUID;
			return RequestAsset(key, false, true, bucketName, assetLoadSuccessHandler, assetLoadFailedHandler);
		}

		public AssetManagerHandle RequestMultipleAssets(string label, string bucketName = DefaultBucket, AssetLoadSuccessHandler assetLoadSuccessHandler = null, AssetLoadFailedHandler assetLoadFailedHandler = null)
		{
			return RequestAsset(label, true, false, bucketName, assetLoadSuccessHandler, assetLoadFailedHandler);
		}

		public AssetManagerHandle RequestAsset(string keyOrLabel, bool multipleAssets, bool isSprite, string bucketName = DefaultBucket, AssetLoadSuccessHandler assetLoadSuccessHandler = null, AssetLoadFailedHandler assetLoadFailedHandler = null)
		{
			EnsureContainersInitialized();

			if (string.IsNullOrEmpty(keyOrLabel) || string.IsNullOrEmpty(bucketName) || !_assetBuckets.TryGetValue(bucketName, out BucketInstance bucket))
			{
				return AssetManagerHandle.Invalid;
			}

			string lookupKey = BuildLookupKey(keyOrLabel, multipleAssets, isSprite);
			AssetManagerHandle refHandle = GetNextHandle();

			Asset asset;
			if (_pathToAssetHandleLookup.TryGetValue(lookupKey, out AssetManagerHandle existingAssetHandle) && _assetHandleToAssetLookup.TryGetValue(existingAssetHandle, out asset))
			{
				asset.RefCount++;
				_assetHandleToAssetLookup[existingAssetHandle] = asset;
			}
			else
			{
				asset = AddAsset(keyOrLabel, bucketName, multipleAssets, isSprite);
			}

			_referenceHandleToAssetHandleLookup[refHandle] = asset.Handle;
			bucket.AssetHandles.Add(asset.Handle);

			_assetRequestList.Add(new AssetRequest
			{
				ReferenceHandle = refHandle,
				AssetHandle = asset.Handle,
				AssetLoadSuccessHandler = assetLoadSuccessHandler,
				AssetLoadFailedHandler = assetLoadFailedHandler,
				Cancelled = false
			});

			return refHandle;
		}

		public void Release(AssetManagerHandle referenceHandle)
		{
			if (!referenceHandle.IsValid() || _assetRequestList == null)
			{
				return;
			}

			for (int i = 0; i < _assetRequestList.Count; i++)
			{
				AssetRequest request = _assetRequestList[i];
				if (request.ReferenceHandle == referenceHandle)
				{
					request.Cancelled = true;
					_assetRequestList[i] = request;
					return;
				}
			}

			RemoveReference(referenceHandle);
		}

		public void Release(List<AssetManagerHandle> referenceHandles)
		{
			if (referenceHandles == null)
			{
				return;
			}

			for (int i = 0; i < referenceHandles.Count; i++)
			{
				Release(referenceHandles[i]);
			}
		}

		public int PurgeUnreferencedAssets(string bucketName)
		{
			if (_assetBuckets == null || string.IsNullOrEmpty(bucketName) || !_assetBuckets.TryGetValue(bucketName, out BucketInstance bucket))
			{
				return 0;
			}

			List<AssetManagerHandle> toRelease = new List<AssetManagerHandle>(bucket.AssetHandles.Count);
			foreach (AssetManagerHandle assetHandle in bucket.AssetHandles)
			{
				if (_assetHandleToAssetLookup.TryGetValue(assetHandle, out Asset asset) && asset.RefCount == 0)
				{
					toRelease.Add(assetHandle);
				}
			}

			foreach (AssetManagerHandle assetHandle in toRelease)
			{
				ReleaseAsset(assetHandle);
			}

			return toRelease.Count;
		}

		public int PurgeAllAssets(string bucketName)
		{
			if (_assetBuckets == null || string.IsNullOrEmpty(bucketName) || !_assetBuckets.TryGetValue(bucketName, out BucketInstance bucket))
			{
				return 0;
			}

			List<AssetManagerHandle> refsToRemove = new List<AssetManagerHandle>();
			foreach (AssetManagerHandle assetHandle in bucket.AssetHandles)
			{
				foreach (KeyValuePair<AssetManagerHandle, AssetManagerHandle> kv in _referenceHandleToAssetHandleLookup)
				{
					if (kv.Value == assetHandle)
					{
						refsToRemove.Add(kv.Key);
					}
				}
			}

			for (int i = 0; i < refsToRemove.Count; i++)
			{
				_referenceHandleToAssetHandleLookup.Remove(refsToRemove[i]);
			}

			foreach (AssetManagerHandle assetHandle in bucket.AssetHandles)
			{
				if (_assetHandleToAssetLookup.TryGetValue(assetHandle, out Asset asset))
				{
					asset.RefCount = 0;
					_assetHandleToAssetLookup[assetHandle] = asset;
				}
			}

			return PurgeUnreferencedAssets(bucketName);
		}

		public bool TryGetLoadedAsset(AssetManagerHandle handle, out UnityEngine.Object outObject)
		{
			outObject = null;
			if (!handle.IsValid() || _referenceHandleToAssetHandleLookup == null || !_referenceHandleToAssetHandleLookup.TryGetValue(handle, out AssetManagerHandle assetHandle))
			{
				return false;
			}

			if (!_assetHandleToAssetLookup.TryGetValue(assetHandle, out Asset asset) || asset.MultipleAssets || !asset.IsAddressableDone() || !asset.IsAddressableStatusSuceeded())
			{
				return false;
			}

			outObject = asset.IsSprite
				? (asset.SpriteAddressableHandle.IsValid() ? (UnityEngine.Object)asset.SpriteAddressableHandle.Result : null)
				: (asset.AddressableHandle.IsValid() ? asset.AddressableHandle.Result : null);

			return outObject != null;
		}

		public bool TryGetLoadedAsset<TAsset>(AssetManagerHandle handle, out TAsset outObject)
		{
			EditorVerifyAssetType<TAsset>(handle);
			outObject = default;
			if (TryGetLoadedAsset(handle, out UnityEngine.Object obj) && obj is TAsset typed)
			{
				outObject = typed;
				return true;
			}

			return false;
		}

		public TAsset GetLoadedAsset<TAsset>(AssetManagerHandle handle)
		{
			TryGetLoadedAsset(handle, out TAsset result);
			return result;
		}

		public bool TryGetLoadedMultipleAssets(AssetManagerHandle handle, out IList<UnityEngine.Object> outObjects)
		{
			outObjects = null;
			if (!handle.IsValid() || _referenceHandleToAssetHandleLookup == null || !_referenceHandleToAssetHandleLookup.TryGetValue(handle, out AssetManagerHandle assetHandle))
			{
				return false;
			}

			if (!_assetHandleToAssetLookup.TryGetValue(assetHandle, out Asset asset) || !asset.MultipleAssets || !asset.IsAddressableDone() || !asset.IsAddressableStatusSuceeded())
			{
				return false;
			}

			outObjects = asset.MultipleAddressableHandle.IsValid() ? asset.MultipleAddressableHandle.Result : null;
			return outObjects != null;
		}

		public IList<UnityEngine.Object> GetLoadedMultipleAssets(AssetManagerHandle handle)
		{
			TryGetLoadedMultipleAssets(handle, out IList<UnityEngine.Object> list);
			return list;
		}

		public T[] GetLoadedMultipleAssets<T>(AssetManagerHandle handle)
		{
			if (!TryGetLoadedMultipleAssets(handle, out IList<UnityEngine.Object> list) || list == null)
			{
				return Array.Empty<T>();
			}

			List<T> result = new List<T>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] is T t)
				{
					result.Add(t);
				}
			}

			return result.ToArray();
		}

		[Conditional("UNITY_EDITOR")]
		private void EditorVerifyAssetType<TAsset>(AssetManagerHandle handle)
		{
		}

		public bool HasAssetFinishedLoading(AssetManagerHandle handle)
		{
			if (!handle.IsValid() || _referenceHandleToAssetHandleLookup == null || !_referenceHandleToAssetHandleLookup.TryGetValue(handle, out AssetManagerHandle assetHandle))
			{
				return true;
			}

			if (!_assetHandleToAssetLookup.TryGetValue(assetHandle, out Asset asset))
			{
				return true;
			}

			return asset.IsAddressableDone();
		}

		public IEnumerator WaitForAllAssetsToLoad()
		{
			while (AreAssetsLoading())
			{
				yield return null;
			}
		}

		public IEnumerator WaitForAllAssetsToLoad(string bucketName)
		{
			while (AreAssetsLoading(bucketName))
			{
				yield return null;
			}
		}

		public IEnumerator WaitForAsset(AssetManagerHandle handle)
		{
			while (!HasAssetFinishedLoading(handle))
			{
				yield return null;
			}
		}

		public int CancelAllLoadingAssets()
		{
			if (_assetRequestList == null)
			{
				return 0;
			}

			int cancelledCount = 0;
			for (int i = 0; i < _assetRequestList.Count; i++)
			{
				AssetRequest request = _assetRequestList[i];
				if (!request.Cancelled)
				{
					cancelledCount++;
					request.Cancelled = true;
					_assetRequestList[i] = request;
				}
			}

			_assetRequestList.Clear();
			return cancelledCount;
		}

		public IEnumerator WaitForAssets(List<AssetManagerHandle> handles)
		{
			if (handles == null)
			{
				yield break;
			}

			for (int i = 0; i < handles.Count; i++)
			{
				while (!HasAssetFinishedLoading(handles[i]))
				{
					yield return null;
				}
			}
		}

		public bool AreAssetsLoading()
		{
			if (_assetHandleToAssetLookup == null)
			{
				return false;
			}

			foreach (KeyValuePair<AssetManagerHandle, Asset> kv in _assetHandleToAssetLookup)
			{
				if (!kv.Value.IsAddressableDone())
				{
					return true;
				}
			}

			return false;
		}

		public bool AreAssetsLoading(string bucketName)
		{
			if (_assetHandleToAssetLookup == null)
			{
				return false;
			}

			foreach (KeyValuePair<AssetManagerHandle, Asset> kv in _assetHandleToAssetLookup)
			{
				if (kv.Value.BucketName == bucketName && !kv.Value.IsAddressableDone())
				{
					return true;
				}
			}

			return false;
		}

		private Asset AddAsset(string keyOrLabel, string bucketName, bool multipleAssets, bool isSprite)
		{
			Asset asset = new Asset
			{
				Handle = GetNextHandle(),
				KeyOrLabel = keyOrLabel,
				BucketName = bucketName,
				MultipleAssets = multipleAssets,
				IsSprite = isSprite,
				RefCount = 1
			};

			if (multipleAssets)
			{
				asset.MultipleAddressableHandle = Addressables.LoadAssetsAsync<UnityEngine.Object>(keyOrLabel, null);
			}
			else if (isSprite)
			{
				asset.SpriteAddressableHandle = Addressables.LoadAssetAsync<Sprite>(keyOrLabel);
			}
			else
			{
				asset.AddressableHandle = Addressables.LoadAssetAsync<UnityEngine.Object>(keyOrLabel);
			}

			string lookupKey = BuildLookupKey(keyOrLabel, multipleAssets, isSprite);
			_pathToAssetHandleLookup[lookupKey] = asset.Handle;
			_assetHandleToAssetLookup[asset.Handle] = asset;
			return asset;
		}

		private void RemoveReference(AssetManagerHandle referenceHandle)
		{
			if (_referenceHandleToAssetHandleLookup != null && _referenceHandleToAssetHandleLookup.TryGetValue(referenceHandle, out AssetManagerHandle assetHandle))
			{
				_referenceHandleToAssetHandleLookup.Remove(referenceHandle);
				RemoveAssetReference(assetHandle);
			}
		}

		private void RemoveAssetReference(AssetManagerHandle assetHandle)
		{
			if (_assetHandleToAssetLookup != null && _assetHandleToAssetLookup.TryGetValue(assetHandle, out Asset asset))
			{
				asset.RefCount--;
				if (asset.RefCount == 0 && _assetBuckets != null && _assetBuckets.TryGetValue(asset.BucketName, out BucketInstance bucket) && bucket.Bucket.CachingStrategy == AssetCachingStrategy.NoCaching)
				{
					ReleaseAsset(assetHandle);
					return;
				}

				if (asset.RefCount >= 0)
				{
					_assetHandleToAssetLookup[assetHandle] = asset;
				}
			}
		}

		private void ReleaseAsset(AssetManagerHandle assetHandle)
		{
			if (_assetHandleToAssetLookup == null || !_assetHandleToAssetLookup.TryGetValue(assetHandle, out Asset asset))
			{
				return;
			}

			if (asset.MultipleAssets)
			{
				if (asset.MultipleAddressableHandle.IsValid())
				{
					Addressables.Release(asset.MultipleAddressableHandle);
				}
			}
			else if (asset.IsSprite)
			{
				if (asset.SpriteAddressableHandle.IsValid())
				{
					Addressables.Release(asset.SpriteAddressableHandle);
				}
			}
			else if (asset.AddressableHandle.IsValid())
			{
				Addressables.Release(asset.AddressableHandle);
			}

			_assetHandleToAssetLookup.Remove(assetHandle);
			string lookupKey = BuildLookupKey(asset.KeyOrLabel, asset.MultipleAssets, asset.IsSprite);
			_pathToAssetHandleLookup?.Remove(lookupKey);

			if (_assetBuckets != null && !string.IsNullOrEmpty(asset.BucketName) && _assetBuckets.TryGetValue(asset.BucketName, out BucketInstance bucket))
			{
				bucket.AssetHandles.Remove(assetHandle);
			}
		}

		private bool AreAssetsEqual(Asset asset1, Asset asset2)
		{
			if (asset1.MultipleAssets && asset2.MultipleAssets)
			{
				return AreAddressableHandlesEqual(asset1.MultipleAddressableHandle, asset2.MultipleAddressableHandle);
			}
			if (asset1.IsSprite && asset2.IsSprite)
			{
				return AreAddressableHandlesEqual(asset1.SpriteAddressableHandle, asset2.SpriteAddressableHandle);
			}
			if (!asset1.MultipleAssets && !asset2.MultipleAssets && !asset1.IsSprite && !asset2.IsSprite)
			{
				return AreAddressableHandlesEqual(asset1.AddressableHandle, asset2.AddressableHandle);
			}
			return false;
		}

		private bool AreAddressableHandlesEqual<TObject>(AsyncOperationHandle<TObject> ao1, AsyncOperationHandle<TObject> ao2)
		{
			return ao1.Equals(ao2);
		}

		private bool AreAddressableHandlesEqual<TObject>(AsyncOperationHandle<IList<TObject>> ao1s, AsyncOperationHandle<IList<TObject>> ao2s)
		{
			return ao1s.Equals(ao2s);
		}

		private AssetManagerHandle GetNextHandle()
		{
			uint value = _nextHandleValue++;
			if (_nextHandleValue == uint.MaxValue)
			{
				_nextHandleValue = 0u;
			}
			return new AssetManagerHandle(value);
		}

		[Conditional("UNITY_EDITOR")]
		private void LogDebugMessage(string message)
		{
		}

		private static string BuildLookupKey(string keyOrLabel, bool multipleAssets, bool isSprite)
		{
			return (isSprite ? "sprite:" : (multipleAssets ? "multi:" : "obj:")) + keyOrLabel;
		}
	}
}
