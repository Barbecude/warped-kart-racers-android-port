using System.Collections.Generic;

namespace Core.Containers
{
	public struct ReorderArray<T>
	{
		private T[] _array;
		private int _count;

		public int Count => _count;
		public int Capacity => _array != null ? _array.Length : 0;

		public T this[int index]
		{
			get => _array[index];
			set => _array[index] = value;
		}

		public void Init(int capacity)
		{
			_array = new T[capacity];
			_count = 0;
		}

		public void DeInit()
		{
			_array = null;
			_count = 0;
		}

		public void Add(T value)
		{
			_array[_count] = value;
			_count++;
		}

		public void Remove(T value)
		{
			EqualityComparer<T> comparer = EqualityComparer<T>.Default;
			for (int i = 0; i < _count; i++)
			{
				if (comparer.Equals(_array[i], value))
				{
					RemoveAt(i);
					return;
				}
			}
		}

		public void RemoveAt(int index)
		{
			_count--;
			_array[index] = _array[_count];
			_array[_count] = default;
		}

		public void Clear()
		{
			for (int i = 0; i < _count; i++)
			{
				_array[i] = default;
			}
			_count = 0;
		}

		public void CopyTo(ref ReorderArray<T> destinationArray)
		{
			for (int i = 0; i < _count; i++)
			{
				destinationArray.Add(_array[i]);
			}
		}

		public void CopyToAndClear(ref ReorderArray<T> destinationArray)
		{
			for (int i = 0; i < _count; i++)
			{
				destinationArray.Add(_array[i]);
				_array[i] = default;
			}
			_count = 0;
		}
	}
}
