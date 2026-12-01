using System.Collections.Generic;

namespace Core.Containers
{
	public static class ObjectCache
	{
		public class Entry<TKeyType, TObject>
		{
			public TKeyType Key;
			public TObject Object;
		}
	}

	public class ObjectCache<TKeyType, TObject>
	{
		private int _capacity;
		private List<ObjectCache.Entry<TKeyType, TObject>> _entries;

		public void Init(int capacity)
		{
			_capacity = capacity;
			_entries = new List<ObjectCache.Entry<TKeyType, TObject>>(capacity);
		}

		public void DeInit()
		{
			_capacity = 0;
			if (_entries != null)
			{
				_entries.Clear();
			}
		}

		public void Add(TKeyType key, TObject obj)
		{
			_entries.Add(new ObjectCache.Entry<TKeyType, TObject>
			{
				Key = key,
				Object = obj
			});

			while (_entries.Count > _capacity)
			{
				_entries.RemoveAt(0);
			}
		}

		public bool TryGet(TKeyType key, out TObject outObj)
		{
			EqualityComparer<TKeyType> comparer = EqualityComparer<TKeyType>.Default;
			int idx = _entries.FindIndex(e => comparer.Equals(e.Key, key));
			if (idx != -1)
			{
				ObjectCache.Entry<TKeyType, TObject> entry = _entries[idx];
				_entries.RemoveAt(idx);
				_entries.Add(entry);
				outObj = entry.Object;
				return true;
			}

			outObj = default;
			return false;
		}

		public TObject Get(TKeyType key)
		{
			TryGet(key, out TObject outObj);
			return outObj;
		}

		public bool Remove(TKeyType key)
		{
			EqualityComparer<TKeyType> comparer = EqualityComparer<TKeyType>.Default;
			int idx = _entries.FindIndex(e => comparer.Equals(e.Key, key));
			if (idx != -1)
			{
				_entries.RemoveAt(idx);
				return true;
			}

			return false;
		}

		public int RemoveAll()
		{
			int count = _entries.Count;
			_entries.Clear();
			return count;
		}
	}

	public class SimpleObjectCache<TObject> : ObjectCache<int, TObject>
	{
	}
}
