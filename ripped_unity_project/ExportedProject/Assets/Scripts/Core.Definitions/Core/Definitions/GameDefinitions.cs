using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Core.Assets;
using UnityEngine;

namespace Core.Definitions
{
	public class GameDefinitions
	{
		private const int InitialDataListCapacity = 10;
		private const string AssetBucketName = "Definitions";
		private AssetManager _assetManager;
		private List<DefinitionData> _dataList;
		private List<AssetManagerHandle> _dataHandleList;
		private HashSet<DefinitionID> _validIDs;

		private static readonly Dictionary<Type, MemberInfo> _cachedIdMembers = new Dictionary<Type, MemberInfo>();

		public void Init(AssetManager assetManager)
		{
			_assetManager = assetManager;
			_dataList = new List<DefinitionData>(InitialDataListCapacity);
			_dataHandleList = new List<AssetManagerHandle>(InitialDataListCapacity);
			_validIDs = new HashSet<DefinitionID>();
			if (_assetManager != null)
			{
				_assetManager.AddAssetBucket(AssetBucketName, AssetCachingStrategy.ReferenceCount);
			}
		}

		public void DeInit()
		{
			if (_dataHandleList != null && _assetManager != null)
			{
				_assetManager.Release(_dataHandleList);
			}
			if (_assetManager != null)
			{
				_assetManager.RemoveAssetBucket(AssetBucketName);
			}
			_dataList = null;
			_assetManager = null;
			_validIDs = null;
			_dataHandleList = null;
		}

		public void RegisterType<T>()
		{
			RegisterType<T>(typeof(T).Name);
		}

		public void RegisterType<T>(string path)
		{
			if (!IsTypeRegistered<T>())
			{
				_dataList.Add(new DefinitionData(typeof(T), path));
			}
		}

		public void RequestLoad()
		{
			if (_dataList == null || _assetManager == null)
			{
				return;
			}
			_dataHandleList = new List<AssetManagerHandle>(_dataList.Count);
			foreach (DefinitionData data in _dataList)
			{
				AssetManagerHandle handle = _assetManager.RequestMultipleAssets(data.DataPath, AssetBucketName);
				_dataHandleList.Add(handle);
			}
		}

		public IEnumerator WaitOnLoad()
		{
			if (_assetManager == null)
			{
				yield break;
			}
			yield return _assetManager.WaitForAssets(_dataHandleList);
			if (_dataList != null)
			{
				for (int i = 0; i < _dataList.Count; i++)
				{
					DefinitionData data = _dataList[i];
					if (_assetManager.TryGetLoadedMultipleAssets(_dataHandleList[i], out IList<UnityEngine.Object> objects))
					{
						InitDefinitionData(data, objects);
					}
				}
			}
		}

		public void InitDefinitionData(DefinitionData data, IList<UnityEngine.Object> objects)
		{
			if (objects == null || data == null)
			{
				return;
			}
			foreach (UnityEngine.Object obj in objects)
			{
				IDefinition def = obj as IDefinition;
				if (def == null)
				{
					continue;
				}
				DefinitionID id = GetDefinitionID(def);
				if (string.IsNullOrEmpty(id.Value))
				{
					continue;
				}
				if (_validIDs.Contains(id))
				{
					GetDefinitionById(id);
					continue;
				}
				_validIDs.Add(id);
				data.IDDefinitionMap[id] = def;
				data.DefinitionList.Add(def);
			}
		}

		public T GetDefinition<T>(DefinitionID id)
		{
			if (TryGetDefinitionData<T>(out DefinitionData data) && data.IDDefinitionMap != null && data.IDDefinitionMap.TryGetValue(id, out IDefinition def))
			{
				return def is T typed ? typed : default(T);
			}
			return default(T);
		}

		public bool TryGetDefinition<T>(DefinitionID id, out T outDefinition)
		{
			if (TryGetDefinitionData<T>(out DefinitionData data) && data.IDDefinitionMap != null && data.IDDefinitionMap.TryGetValue(id, out IDefinition def) && def is T typed)
			{
				outDefinition = typed;
				return true;
			}
			outDefinition = default(T);
			return false;
		}

		public bool TryGetDefinition<T>(DefinitionID id, out IDefinition outDefinition)
		{
			if (TryGetDefinition<T>(id, out T typed))
			{
				outDefinition = typed as IDefinition;
				return outDefinition != null;
			}
			outDefinition = null;
			return false;
		}

		public T GetFirstDefinition<T>()
		{
			if (TryGetDefinitionData<T>(out DefinitionData data) && data.DefinitionList != null && data.DefinitionList.Count > 0)
			{
				return data.DefinitionList[0] is T typed ? typed : default(T);
			}
			return default(T);
		}

		public T GetRandomDefinition<T>()
		{
			if (TryGetDefinitionData<T>(out DefinitionData data) && data.DefinitionList != null && data.DefinitionList.Count > 0)
			{
				int idx = UnityEngine.Random.Range(0, data.DefinitionList.Count);
				return data.DefinitionList[idx] is T typed ? typed : default(T);
			}
			return default(T);
		}

		public void GetDefinitionList<T>(List<T> definitions)
		{
			if (definitions == null)
			{
				return;
			}
			if (TryGetDefinitionData<T>(out DefinitionData data) && data.IDDefinitionMap != null)
			{
				foreach (IDefinition def in data.IDDefinitionMap.Values)
				{
					if (def is T typed)
					{
						definitions.Add(typed);
					}
				}
			}
		}

		public List<T> GetDefinitionList<T>()
		{
			List<T> list = new List<T>();
			GetDefinitionList(list);
			return list;
		}

		public bool TryGetDefinitionList<T>(out ReadOnlyCollection<IDefinition> outDefinitionReadOnlyList)
		{
			if (TryGetDefinitionData<T>(out DefinitionData data))
			{
				outDefinitionReadOnlyList = data.DefinitionReadOnlyList;
				return true;
			}
			outDefinitionReadOnlyList = null;
			return false;
		}

		public IDefinition GetDefinitionById(DefinitionID id)
		{
			if (_dataList != null)
			{
				foreach (DefinitionData data in _dataList)
				{
					if (data.DefinitionList == null)
					{
						continue;
					}
					foreach (IDefinition def in data.DefinitionList)
					{
						if (def != null && GetDefinitionID(def) == id)
						{
							return def;
						}
					}
				}
			}
			return null;
		}

		public List<string> CreateDefinitionIdStringList<T>()
		{
			List<string> list = new List<string>();
			if (TryGetDefinitionData<T>(out DefinitionData data) && data.DefinitionList != null)
			{
				foreach (IDefinition def in data.DefinitionList)
				{
					if (def != null)
					{
						list.Add(GetDefinitionID(def).Value);
					}
				}
			}
			return list;
		}

		public bool IsValidID(DefinitionID id)
		{
			return _validIDs != null && _validIDs.Contains(id);
		}

		public bool IsValidID<T>(DefinitionID id)
		{
			return TryGetDefinition<T>(id, out IDefinition _);
		}

		private bool IsTypeRegistered<T>()
		{
			return TryGetDefinitionData<T>(out _);
		}

		private bool TryGetDefinitionData<T>(out DefinitionData outDefinitionData)
		{
			if (_dataList != null)
			{
				Type targetType = typeof(T);
				foreach (DefinitionData data in _dataList)
				{
					if (data != null && data.Type == targetType)
					{
						outDefinitionData = data;
						return true;
					}
				}
			}
			outDefinitionData = null;
			return false;
		}

		private static DefinitionID GetDefinitionID(IDefinition def)
		{
			if (def == null)
			{
				return DefinitionID.Null;
			}
			Type t = def.GetType();
			if (!_cachedIdMembers.TryGetValue(t, out MemberInfo member))
			{
				BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
				member = (MemberInfo)t.GetProperty("ID", flags)
					?? (MemberInfo)t.GetProperty("DefinitionID", flags)
					?? (MemberInfo)t.GetField("_id", flags)
					?? (MemberInfo)t.GetField("_definitionID", flags);
				_cachedIdMembers[t] = member;
			}
			if (member is PropertyInfo prop && prop.PropertyType == typeof(DefinitionID))
			{
				DefinitionID val = (DefinitionID)prop.GetValue(def, null);
				if (val.IsValid)
				{
					return val;
				}
			}
			else if (member is FieldInfo field && field.FieldType == typeof(DefinitionID))
			{
				DefinitionID val = (DefinitionID)field.GetValue(def);
				if (val.IsValid)
				{
					return val;
				}
			}
			if (def is UnityEngine.Object unityObj)
			{
				return new DefinitionID(unityObj.name);
			}
			return DefinitionID.Null;
		}
	}
}
