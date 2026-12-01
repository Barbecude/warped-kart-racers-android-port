using System;
using System.Collections.Generic;
using System.Text;
using Unity.Collections.LowLevel.Unsafe;

namespace Core.Containers
{
	public class FixedArrayConstants
	{
		public const string GetterMethodName = "Get";
		public const string SetterMethodName = "Set";
		public const string LengthPropertyName = "Length";
	}

	public interface IFixedArray<T>
	{
		int Length { get; }
		T Get(int idx);
		void Set(int idx, ref T value);
	}

	public static class FixedArrayExtensionMethods
	{
		public static bool Contains<TArray, TElem>(this TArray fixedArray, TElem elem) where TArray : IFixedArray<TElem>
		{
			EqualityComparer<TElem> comparer = EqualityComparer<TElem>.Default;
			int len = fixedArray.Length;
			for (int i = 0; i < len; i++)
			{
				if (comparer.Equals(fixedArray.Get(i), elem))
				{
					return true;
				}
			}
			return false;
		}

		public static void SetAll<TArray, TElem>(this ref TArray fixedArray, TElem elem) where TArray : struct, IFixedArray<TElem>
		{
			int len = fixedArray.Length;
			for (int i = 0; i < len; i++)
			{
				fixedArray.Set(i, ref elem);
			}
		}
	}

	[Serializable]
	public struct FixedArray2<T> : IFixedArray<T> where T : struct
	{
		public T _value0;
		public T _value1;
		public const int kLength = 2;

		public int Length => kLength;

		public unsafe ref T this[int index]
		{
			get
			{
				if ((uint)index >= kLength)
				{
					throw new IndexOutOfRangeException();
				}
				return ref UnsafeUtility.ArrayElementAsRef<T>(UnsafeUtility.AddressOf(ref _value0), index);
			}
		}

		public FixedArray2(T val)
		{
			_value0 = val;
			_value1 = val;
		}

		public static explicit operator FixedArray2<T>(T[] array)
		{
			FixedArray2<T> result = default;
			if (array != null)
			{
				int count = Math.Min(array.Length, kLength);
				for (int i = 0; i < count; i++)
				{
					result[i] = array[i];
				}
			}
			return result;
		}

		public T Get(int idx) => this[idx];

		public void Set(int idx, ref T value)
		{
			this[idx] = value;
		}

		public override string ToString()
		{
			return string.Concat("[", _value0.ToString(), ", ", _value1.ToString(), "]");
		}
	}

	[Serializable]
	public struct FixedArray4<T> : IFixedArray<T> where T : struct
	{
		private FixedArray2<T> _value0;
		private FixedArray2<T> _value1;
		public const int kLength = 4;

		public int Length => kLength;

		public unsafe ref T this[int index]
		{
			get
			{
				if ((uint)index >= kLength)
				{
					throw new IndexOutOfRangeException();
				}
				return ref UnsafeUtility.ArrayElementAsRef<T>(UnsafeUtility.AddressOf(ref _value0), index);
			}
		}

		public FixedArray4(T val)
		{
			_value0 = new FixedArray2<T>(val);
			_value1 = new FixedArray2<T>(val);
		}

		public static explicit operator FixedArray4<T>(T[] array)
		{
			FixedArray4<T> result = default;
			if (array != null)
			{
				int count = Math.Min(array.Length, kLength);
				for (int i = 0; i < count; i++)
				{
					result[i] = array[i];
				}
			}
			return result;
		}

		public T Get(int idx) => this[idx];

		public void Set(int idx, ref T value)
		{
			this[idx] = value;
		}

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append('[');
			for (int i = 0; i < kLength; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(this[i]);
			}
			sb.Append(']');
			return sb.ToString();
		}
	}

	[Serializable]
	public struct FixedArray8<T> : IFixedArray<T> where T : struct
	{
		private FixedArray4<T> _value0;
		private FixedArray4<T> _value1;
		public const int kLength = 8;

		public int Length => kLength;

		public unsafe ref T this[int index]
		{
			get
			{
				if ((uint)index >= kLength)
				{
					throw new IndexOutOfRangeException();
				}
				return ref UnsafeUtility.ArrayElementAsRef<T>(UnsafeUtility.AddressOf(ref _value0), index);
			}
		}

		public FixedArray8(T val)
		{
			_value0 = new FixedArray4<T>(val);
			_value1 = new FixedArray4<T>(val);
		}

		public static explicit operator FixedArray8<T>(T[] array)
		{
			FixedArray8<T> result = default;
			if (array != null)
			{
				int count = Math.Min(array.Length, kLength);
				for (int i = 0; i < count; i++)
				{
					result[i] = array[i];
				}
			}
			return result;
		}

		public T Get(int idx) => this[idx];

		public void Set(int idx, ref T value)
		{
			this[idx] = value;
		}

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append('[');
			for (int i = 0; i < kLength; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(this[i]);
			}
			sb.Append(']');
			return sb.ToString();
		}
	}

	[Serializable]
	public struct FixedArray16<T> : IFixedArray<T> where T : struct
	{
		private FixedArray4<T> _value0;
		private FixedArray4<T> _value1;
		private FixedArray4<T> _value2;
		private FixedArray4<T> _value3;
		public const int kLength = 16;

		public int Length => kLength;

		public unsafe ref T this[int index]
		{
			get
			{
				if ((uint)index >= kLength)
				{
					throw new IndexOutOfRangeException();
				}
				return ref UnsafeUtility.ArrayElementAsRef<T>(UnsafeUtility.AddressOf(ref _value0), index);
			}
		}

		public FixedArray16(T val)
		{
			_value0 = new FixedArray4<T>(val);
			_value1 = new FixedArray4<T>(val);
			_value2 = new FixedArray4<T>(val);
			_value3 = new FixedArray4<T>(val);
		}

		public static explicit operator FixedArray16<T>(T[] array)
		{
			FixedArray16<T> result = default;
			if (array != null)
			{
				int count = Math.Min(array.Length, kLength);
				for (int i = 0; i < count; i++)
				{
					result[i] = array[i];
				}
			}
			return result;
		}

		public T Get(int idx) => this[idx];

		public void Set(int idx, ref T value)
		{
			this[idx] = value;
		}

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append('[');
			for (int i = 0; i < kLength; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(this[i]);
			}
			sb.Append(']');
			return sb.ToString();
		}
	}

	[Serializable]
	public struct FixedArray32<T> : IFixedArray<T> where T : struct
	{
		private FixedArray16<T> _value0;
		private FixedArray16<T> _value1;
		public const int kLength = 32;

		public int Length => kLength;

		public unsafe ref T this[int index]
		{
			get
			{
				if ((uint)index >= kLength)
				{
					throw new IndexOutOfRangeException();
				}
				return ref UnsafeUtility.ArrayElementAsRef<T>(UnsafeUtility.AddressOf(ref _value0), index);
			}
		}

		public FixedArray32(T val)
		{
			_value0 = new FixedArray16<T>(val);
			_value1 = new FixedArray16<T>(val);
		}

		public static explicit operator FixedArray32<T>(T[] array)
		{
			FixedArray32<T> result = default;
			if (array != null)
			{
				int count = Math.Min(array.Length, kLength);
				for (int i = 0; i < count; i++)
				{
					result[i] = array[i];
				}
			}
			return result;
		}

		public T Get(int idx) => this[idx];

		public void Set(int idx, ref T value)
		{
			this[idx] = value;
		}

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append('[');
			for (int i = 0; i < kLength; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(this[i]);
			}
			sb.Append(']');
			return sb.ToString();
		}
	}

	[Serializable]
	public struct FixedArray64<T> : IFixedArray<T> where T : struct
	{
		private FixedArray32<T> _value0;
		private FixedArray32<T> _value1;
		public const int kLength = 64;

		public int Length => kLength;

		public unsafe ref T this[int index]
		{
			get
			{
				if ((uint)index >= kLength)
				{
					throw new IndexOutOfRangeException();
				}
				return ref UnsafeUtility.ArrayElementAsRef<T>(UnsafeUtility.AddressOf(ref _value0), index);
			}
		}

		public FixedArray64(T val)
		{
			_value0 = new FixedArray32<T>(val);
			_value1 = new FixedArray32<T>(val);
		}

		public static explicit operator FixedArray64<T>(T[] array)
		{
			FixedArray64<T> result = default;
			if (array != null)
			{
				int count = Math.Min(array.Length, kLength);
				for (int i = 0; i < count; i++)
				{
					result[i] = array[i];
				}
			}
			return result;
		}

		public T Get(int idx) => this[idx];

		public void Set(int idx, ref T value)
		{
			this[idx] = value;
		}

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append('[');
			for (int i = 0; i < kLength; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(this[i]);
			}
			sb.Append(']');
			return sb.ToString();
		}
	}

	[Serializable]
	public struct FixedArray128<T> : IFixedArray<T> where T : struct
	{
		private FixedArray64<T> _value0;
		private FixedArray64<T> _value1;
		public const int kLength = 128;

		public int Length => kLength;

		public unsafe ref T this[int index]
		{
			get
			{
				if ((uint)index >= kLength)
				{
					throw new IndexOutOfRangeException();
				}
				return ref UnsafeUtility.ArrayElementAsRef<T>(UnsafeUtility.AddressOf(ref _value0), index);
			}
		}

		public FixedArray128(T val)
		{
			_value0 = new FixedArray64<T>(val);
			_value1 = new FixedArray64<T>(val);
		}

		public static explicit operator FixedArray128<T>(T[] array)
		{
			FixedArray128<T> result = default;
			if (array != null)
			{
				int count = Math.Min(array.Length, kLength);
				for (int i = 0; i < count; i++)
				{
					result[i] = array[i];
				}
			}
			return result;
		}

		public T Get(int idx) => this[idx];

		public void Set(int idx, ref T value)
		{
			this[idx] = value;
		}

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append('[');
			for (int i = 0; i < kLength; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(this[i]);
			}
			sb.Append(']');
			return sb.ToString();
		}
	}
}
