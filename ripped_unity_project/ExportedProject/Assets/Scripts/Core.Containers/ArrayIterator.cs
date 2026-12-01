using System;

namespace Core.Containers
{
	public struct ArrayIterator<T>
	{
		public T[] Array;
		public int Index;
	}

	public static class ArrayIteratorExtensions
	{
		public static ArrayIterator<T> Begin<T>(this T[] array)
		{
			return new ArrayIterator<T> { Array = array, Index = 0 };
		}

		public static ArrayIterator<T> End<T>(this T[] array)
		{
			return new ArrayIterator<T> { Array = array, Index = array != null ? array.Length : 0 };
		}

		public static ArrayIterator<T> IteratorAt<T>(this T[] array, int index)
		{
			return new ArrayIterator<T> { Array = array, Index = index };
		}

		public static T GetCurrent<T>(this ArrayIterator<T> it)
		{
			return it.Array[it.Index];
		}

		public static void SetCurrent<T>(this ArrayIterator<T> it, T val)
		{
			it.Array[it.Index] = val;
		}

		public static ArrayIterator<T> GetNext<T>(this ArrayIterator<T> it)
		{
			return new ArrayIterator<T> { Array = it.Array, Index = it.Index + 1 };
		}

		public static ArrayIterator<T> GetPrev<T>(this ArrayIterator<T> it)
		{
			return new ArrayIterator<T> { Array = it.Array, Index = it.Index - 1 };
		}

		public static bool IsEqual<T>(this ArrayIterator<T> it, ArrayIterator<T> other)
		{
			return it.Array == other.Array && it.Index == other.Index;
		}

		public static bool NotEqual<T>(this ArrayIterator<T> it, ArrayIterator<T> other)
		{
			return !it.IsEqual(other);
		}

		public static ArrayIterator<T> GetAdvanced<T>(this ArrayIterator<T> it, int distance)
		{
			return new ArrayIterator<T> { Array = it.Array, Index = it.Index + distance };
		}

		public static int Distance<T>(this ArrayIterator<T> first, ArrayIterator<T> last)
		{
			return last.Index - first.Index;
		}

		public static bool AllOf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (!pred(first.Array[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool AnyOf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static bool NoneOf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			return !first.AnyOf(last, pred);
		}

		public static void ForEach<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Action<T> callback)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				callback(first.Array[i]);
			}
		}

		public static ArrayIterator<T> Find<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i], val))
				{
					return new ArrayIterator<T> { Array = first.Array, Index = i };
				}
			}
			return last;
		}

		public static ArrayIterator<T> FindIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i]))
				{
					return new ArrayIterator<T> { Array = first.Array, Index = i };
				}
			}
			return last;
		}

		public static ArrayIterator<T> FindIfNot<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (!pred(first.Array[i]))
				{
					return new ArrayIterator<T> { Array = first.Array, Index = i };
				}
			}
			return last;
		}

		public static ArrayIterator<T> FindEnd<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return last1;
			}

			ArrayIterator<T> ret = last1;
			ArrayIterator<T> cur = first1;
			while (cur.NotEqual(last1))
			{
				ArrayIterator<T> it1 = cur;
				ArrayIterator<T> it2 = first2;
				while (pred(it1.GetCurrent(), it2.GetCurrent()))
				{
					it1 = it1.GetNext();
					it2 = it2.GetNext();
					if (it2.IsEqual(last2))
					{
						ret = cur;
						break;
					}
					if (it1.IsEqual(last1))
					{
						return ret;
					}
				}
				cur = cur.GetNext();
			}
			return ret;
		}

		public static ArrayIterator<T> FindFirstOf<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> pred)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				for (int j = first2.Index; j < last2.Index; j++)
				{
					if (pred(first1.Array[i], first2.Array[j]))
					{
						return new ArrayIterator<T> { Array = first1.Array, Index = i };
					}
				}
			}
			return last1;
		}

		public static ArrayIterator<T> AdjacentFind<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			for (int i = first.Index; i + 1 < last.Index; i++)
			{
				if (pred(first.Array[i], first.Array[i + 1]))
				{
					return new ArrayIterator<T> { Array = first.Array, Index = i };
				}
			}
			return last;
		}

		public static int Count<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> pred)
		{
			int count = 0;
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i], val))
				{
					count++;
				}
			}
			return count;
		}

		public static int CountIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			int count = 0;
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i]))
				{
					count++;
				}
			}
			return count;
		}

		public static void Mismatch<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, Func<T, T, bool> pred, out ArrayIterator<T> mismatch1, out ArrayIterator<T> mismatch2)
		{
			ArrayIterator<T> it1 = first1;
			ArrayIterator<T> it2 = first2;
			while (it1.NotEqual(last1) && pred(it1.GetCurrent(), it2.GetCurrent()))
			{
				it1 = it1.GetNext();
				it2 = it2.GetNext();
			}
			mismatch1 = it1;
			mismatch2 = it2;
		}

		public static bool Equal<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, Func<T, T, bool> pred)
		{
			for (int i = first1.Index, j = first2.Index; i < last1.Index; i++, j++)
			{
				if (!pred(first1.Array[i], first2.Array[j]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool IsPermutation<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, Func<T, T, bool> pred)
		{
			first1.Mismatch(last1, first2, pred, out first1, out first2);
			if (first1.IsEqual(last1))
			{
				return true;
			}

			int len = last1.Index - first1.Index;
			ArrayIterator<T> last2 = first2.GetAdvanced(len);

			for (ArrayIterator<T> it1 = first1; it1.NotEqual(last1); it1 = it1.GetNext())
			{
				if (first1.Find(it1, it1.GetCurrent(), pred).IsEqual(it1))
				{
					int n2 = first2.Count(last2, it1.GetCurrent(), pred);
					if (n2 == 0 || it1.Count(last1, it1.GetCurrent(), pred) != n2)
					{
						return false;
					}
				}
			}
			return true;
		}

		public static ArrayIterator<T> Search<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return first1;
			}

			ArrayIterator<T> cur = first1;
			while (cur.NotEqual(last1))
			{
				ArrayIterator<T> it1 = cur;
				ArrayIterator<T> it2 = first2;
				while (pred(it1.GetCurrent(), it2.GetCurrent()))
				{
					it1 = it1.GetNext();
					it2 = it2.GetNext();
					if (it2.IsEqual(last2))
					{
						return cur;
					}
					if (it1.IsEqual(last1))
					{
						return last1;
					}
				}
				cur = cur.GetNext();
			}
			return last1;
		}

		public static ArrayIterator<T> SearchN<T>(this ArrayIterator<T> first, ArrayIterator<T> last, int count, T val, Func<T, T, bool> pred)
		{
			if (count <= 0)
			{
				return first;
			}

			int limit = last.Index - count;
			for (int i = first.Index; i <= limit; i++)
			{
				int matched = 0;
				while (matched < count && pred(first.Array[i + matched], val))
				{
					matched++;
				}
				if (matched == count)
				{
					return new ArrayIterator<T> { Array = first.Array, Index = i };
				}
			}
			return last;
		}

		public static ArrayIterator<T> Copy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				result.Array[result.Index++] = first.Array[i];
			}
			return result;
		}

		public static ArrayIterator<T> CopyN<T>(this ArrayIterator<T> first, int n, ArrayIterator<T> result)
		{
			for (int i = 0; i < n; i++)
			{
				result.Array[result.Index + i] = first.Array[first.Index + i];
			}
			return result.GetAdvanced(n);
		}

		public static ArrayIterator<T> CopyIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i]))
				{
					result.Array[result.Index++] = first.Array[i];
				}
			}
			return result;
		}

		public static ArrayIterator<T> CopyBackward<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			int i = last.Index;
			while (i > first.Index)
			{
				i--;
				result.Index--;
				result.Array[result.Index] = first.Array[i];
			}
			return result;
		}

		public static ArrayIterator<T> SwapRanges<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				T tmp = first1.Array[i];
				first1.Array[i] = first2.Array[first2.Index];
				first2.Array[first2.Index] = tmp;
				first2.Index++;
			}
			return first2;
		}

		public static void Swap<T>(this ArrayIterator<T> a, ArrayIterator<T> b)
		{
			T tmp = a.Array[a.Index];
			a.Array[a.Index] = b.Array[b.Index];
			b.Array[b.Index] = tmp;
		}

		public static ArrayIterator<T> Transform<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> result, Func<T, T> op)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				result.Array[result.Index++] = op(first1.Array[i]);
			}
			return result;
		}

		public static ArrayIterator<T> Transform<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> result, Func<T, T, T> binaryOp)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				result.Array[result.Index++] = binaryOp(first1.Array[i], first2.Array[first2.Index++]);
			}
			return result;
		}

		public static void ReplaceIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred, T newValue)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i]))
				{
					first.Array[i] = newValue;
				}
			}
		}

		public static ArrayIterator<T> ReplaceCopyIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result, Func<T, bool> pred, T newValue)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				result.Array[result.Index++] = pred(first.Array[i]) ? newValue : first.Array[i];
			}
			return result;
		}

		public static ArrayIterator<T> Unique<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			int write = first.Index;
			for (int read = first.Index + 1; read < last.Index; read++)
			{
				if (!pred(first.Array[write], first.Array[read]))
				{
					write++;
					first.Array[write] = first.Array[read];
				}
			}
			return new ArrayIterator<T> { Array = first.Array, Index = write + 1 };
		}

		public static ArrayIterator<T> UniqueCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result, Func<T, T, bool> pred)
		{
			if (first.Index >= last.Index)
			{
				return result;
			}

			T lastWritten = first.Array[first.Index];
			result.Array[result.Index++] = lastWritten;
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (!pred(lastWritten, first.Array[i]))
				{
					lastWritten = first.Array[i];
					result.Array[result.Index++] = lastWritten;
				}
			}
			return result;
		}

		public static void Reverse<T>(this ArrayIterator<T> first, ArrayIterator<T> last)
		{
			int left = first.Index;
			int right = last.Index - 1;
			while (left < right)
			{
				T tmp = first.Array[left];
				first.Array[left] = first.Array[right];
				first.Array[right] = tmp;
				left++;
				right--;
			}
		}

		public static ArrayIterator<T> ReverseCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			for (int i = last.Index - 1; i >= first.Index; i--)
			{
				result.Array[result.Index++] = first.Array[i];
			}
			return result;
		}

		public static void Rotate<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last)
		{
			if (first.Index >= middle.Index || middle.Index >= last.Index)
			{
				return;
			}
			first.Reverse(middle);
			middle.Reverse(last);
			first.Reverse(last);
		}

		public static ArrayIterator<T> RotateCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			result = middle.Copy(last, result);
			return first.Copy(middle, result);
		}

		public static void RandomShuffle<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<int, int> gen)
		{
			int count = last.Index - first.Index;
			for (int i = count - 1; i > 0; i--)
			{
				int j = gen(i + 1);
				T tmp = first.Array[first.Index + i];
				first.Array[first.Index + i] = first.Array[first.Index + j];
				first.Array[first.Index + j] = tmp;
			}
		}

		public static bool IsPartitioned<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			int i = first.Index;
			while (i < last.Index && pred(first.Array[i]))
			{
				i++;
			}
			while (i < last.Index)
			{
				if (pred(first.Array[i]))
				{
					return false;
				}
				i++;
			}
			return true;
		}

		public static ArrayIterator<T> Partition<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			int left = first.Index;
			int right = last.Index;
			while (true)
			{
				while (left < right && pred(first.Array[left]))
				{
					left++;
				}
				do
				{
					right--;
				}
				while (left < right && !pred(first.Array[right]));

				if (left >= right)
				{
					break;
				}

				T tmp = first.Array[left];
				first.Array[left] = first.Array[right];
				first.Array[right] = tmp;
				left++;
			}
			return new ArrayIterator<T> { Array = first.Array, Index = left };
		}

		public static void PartitionCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> resultTrue, ArrayIterator<T> resultFalse, Func<T, bool> pred, out ArrayIterator<T> outResultTrue, out ArrayIterator<T> outResultFalse)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.Array[i]))
				{
					resultTrue.Array[resultTrue.Index++] = first.Array[i];
				}
				else
				{
					resultFalse.Array[resultFalse.Index++] = first.Array[i];
				}
			}
			outResultTrue = resultTrue;
			outResultFalse = resultFalse;
		}

		public static ArrayIterator<T> PartitionPoint<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			int lo = first.Index;
			int len = last.Index - lo;
			while (len > 0)
			{
				int half = len >> 1;
				int mid = lo + half;
				if (pred(first.Array[mid]))
				{
					lo = mid + 1;
					len = len - half - 1;
				}
				else
				{
					len = half;
				}
			}
			return new ArrayIterator<T> { Array = first.Array, Index = lo };
		}

		public static void Sort<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			first.PartialSort(last, last, comp);
		}

		public static void StableSort<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return;
			}
			ArrayIterator<T> middle = new ArrayIterator<T> { Array = first.Array, Index = first.Index + (len >> 1) };
			first.StableSort(middle, comp);
			middle.StableSort(last, comp);
			first.InplaceMerge(middle, last, comp);
		}

		public static void PartialSort<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (middle.Index <= first.Index)
			{
				return;
			}
			first.MakeHeap(middle, comp);
			for (int i = middle.Index; i < last.Index; i++)
			{
				if (comp(first.Array[i], first.Array[first.Index]))
				{
					T tmp = first.Array[i];
					first.Array[i] = first.Array[first.Index];
					first.Array[first.Index] = tmp;
					first.Array.AdjustHeap(first.Index, first.Index, middle.Index, comp);
				}
			}
			first.SortHeap(middle, comp);
		}

		public static bool IsSorted<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			return first.IsSortedUntil(last, comp).IsEqual(last);
		}

		public static ArrayIterator<T> IsSortedUntil<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (comp(first.Array[i], first.Array[i - 1]))
				{
					return new ArrayIterator<T> { Array = first.Array, Index = i };
				}
			}
			return last;
		}

		public static void NthElement<T>(this ArrayIterator<T> first, ArrayIterator<T> nth, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (nth.Index < first.Index || nth.Index >= last.Index)
			{
				return;
			}
			int left = first.Index;
			int right = last.Index - 1;
			while (left < right)
			{
				int mid = left + ((right - left) >> 1);
				T pivot = first.Array[mid];
				int i = left;
				int j = right;
				while (i <= j)
				{
					while (comp(first.Array[i], pivot)) i++;
					while (comp(pivot, first.Array[j])) j--;
					if (i <= j)
					{
						T tmp = first.Array[i];
						first.Array[i] = first.Array[j];
						first.Array[j] = tmp;
						i++;
						j--;
					}
				}
				if (nth.Index <= j)
				{
					right = j;
				}
				else if (nth.Index >= i)
				{
					left = i;
				}
				else
				{
					break;
				}
			}
		}

		public static ArrayIterator<T> LowerBound<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int lo = first.Index;
			int len = last.Index - lo;
			while (len > 0)
			{
				int half = len >> 1;
				int mid = lo + half;
				if (comp(first.Array[mid], val))
				{
					lo = mid + 1;
					len = len - half - 1;
				}
				else
				{
					len = half;
				}
			}
			return new ArrayIterator<T> { Array = first.Array, Index = lo };
		}

		public static ArrayIterator<T> UpperBound<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int lo = first.Index;
			int len = last.Index - lo;
			while (len > 0)
			{
				int half = len >> 1;
				int mid = lo + half;
				if (!comp(val, first.Array[mid]))
				{
					lo = mid + 1;
					len = len - half - 1;
				}
				else
				{
					len = half;
				}
			}
			return new ArrayIterator<T> { Array = first.Array, Index = lo };
		}

		public static void EqualRange<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp, out ArrayIterator<T> lower, out ArrayIterator<T> upper)
		{
			lower = first.LowerBound(last, val, comp);
			upper = lower.UpperBound(last, val, comp);
		}

		public static bool BinarySearch<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp)
		{
			ArrayIterator<T> lb = first.LowerBound(last, val, comp);
			return lb.Index < last.Index && !comp(val, lb.Array[lb.Index]);
		}

		public static ArrayIterator<T> Merge<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first2.Array[first2.Index], first1.Array[first1.Index]))
				{
					result.Array[result.Index++] = first2.Array[first2.Index++];
				}
				else
				{
					result.Array[result.Index++] = first1.Array[first1.Index++];
				}
			}
			result = first1.Copy(last1, result);
			return first2.Copy(last2, result);
		}

		public static void InplaceMerge<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int len1 = middle.Index - first.Index;
			int len2 = last.Index - middle.Index;
			if (len1 == 0 || len2 == 0)
			{
				return;
			}

			T[] temp = new T[len1];
			Array.Copy(first.Array, first.Index, temp, 0, len1);
			int i = 0;
			int j = middle.Index;
			int dest = first.Index;
			while (i < len1 && j < last.Index)
			{
				if (comp(first.Array[j], temp[i]))
				{
					first.Array[dest++] = first.Array[j++];
				}
				else
				{
					first.Array[dest++] = temp[i++];
				}
			}
			while (i < len1)
			{
				first.Array[dest++] = temp[i++];
			}
		}

		public static bool Includes<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first2.Array[first2.Index], first1.Array[first1.Index]))
				{
					return false;
				}
				if (!comp(first1.Array[first1.Index], first2.Array[first2.Index]))
				{
					first2.Index++;
				}
				first1.Index++;
			}
			return first2.Index == last2.Index;
		}

		public static ArrayIterator<T> SetUnion<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.Array[first1.Index], first2.Array[first2.Index]))
				{
					result.Array[result.Index++] = first1.Array[first1.Index++];
				}
				else if (comp(first2.Array[first2.Index], first1.Array[first1.Index]))
				{
					result.Array[result.Index++] = first2.Array[first2.Index++];
				}
				else
				{
					result.Array[result.Index++] = first1.Array[first1.Index++];
					first2.Index++;
				}
			}
			result = first1.Copy(last1, result);
			return first2.Copy(last2, result);
		}

		public static ArrayIterator<T> SetIntersection<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.Array[first1.Index], first2.Array[first2.Index]))
				{
					first1.Index++;
				}
				else if (comp(first2.Array[first2.Index], first1.Array[first1.Index]))
				{
					first2.Index++;
				}
				else
				{
					result.Array[result.Index++] = first1.Array[first1.Index++];
					first2.Index++;
				}
			}
			return result;
		}

		public static ArrayIterator<T> SetDifference<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.Array[first1.Index], first2.Array[first2.Index]))
				{
					result.Array[result.Index++] = first1.Array[first1.Index++];
				}
				else if (comp(first2.Array[first2.Index], first1.Array[first1.Index]))
				{
					first2.Index++;
				}
				else
				{
					first1.Index++;
					first2.Index++;
				}
			}
			return first1.Copy(last1, result);
		}

		public static ArrayIterator<T> SetSymmetricDifference<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.Array[first1.Index], first2.Array[first2.Index]))
				{
					result.Array[result.Index++] = first1.Array[first1.Index++];
				}
				else if (comp(first2.Array[first2.Index], first1.Array[first1.Index]))
				{
					result.Array[result.Index++] = first2.Array[first2.Index++];
				}
				else
				{
					first1.Index++;
					first2.Index++;
				}
			}
			result = first1.Copy(last1, result);
			return first2.Copy(last2, result);
		}

		public static void PushHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return;
			}

			int holeIndex = len - 1;
			T value = first.Array[first.Index + holeIndex];
			int parent = (holeIndex - 1) >> 1;
			while (holeIndex > 0 && comp(first.Array[first.Index + parent], value))
			{
				first.Array[first.Index + holeIndex] = first.Array[first.Index + parent];
				holeIndex = parent;
				parent = (holeIndex - 1) >> 1;
			}
			first.Array[first.Index + holeIndex] = value;
		}

		public static void PopHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return;
			}

			int lastIdx = last.Index - 1;
			T tmp = first.Array[first.Index];
			first.Array[first.Index] = first.Array[lastIdx];
			first.Array[lastIdx] = tmp;
			first.Array.AdjustHeap(first.Index, first.Index, lastIdx, comp);
		}

		public static void MakeHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len < 2)
			{
				return;
			}

			for (int pos = (len - 2) >> 1; pos >= 0; pos--)
			{
				first.Array.AdjustHeap(first.Index, first.Index + pos, last.Index, comp);
			}
		}

		public static void SortHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			ArrayIterator<T> cur = last;
			while (cur.Index - first.Index > 1)
			{
				first.PopHeap(cur, comp);
				cur.Index--;
			}
		}

		public static ArrayIterator<T> MinElement<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			int best = first.Index;
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (comp(first.Array[i], first.Array[best]))
				{
					best = i;
				}
			}
			return new ArrayIterator<T> { Array = first.Array, Index = best };
		}

		public static ArrayIterator<T> MaxElement<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			int best = first.Index;
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (comp(first.Array[best], first.Array[i]))
				{
					best = i;
				}
			}
			return new ArrayIterator<T> { Array = first.Array, Index = best };
		}

		public static void MinMaxElement<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp, out ArrayIterator<T> min, out ArrayIterator<T> max)
		{
			min = first.MinElement(last, comp);
			max = first.MaxElement(last, comp);
		}

		public static bool LexicographicalCompare<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.Array[first1.Index], first2.Array[first2.Index]))
				{
					return true;
				}
				if (comp(first2.Array[first2.Index], first1.Array[first1.Index]))
				{
					return false;
				}
				first1.Index++;
				first2.Index++;
			}
			return first1.Index == last1.Index && first2.Index < last2.Index;
		}

		public static bool NextPermutation<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return false;
			}

			int i = last.Index - 1;
			while (true)
			{
				int i1 = i;
				i--;
				if (comp(first.Array[i], first.Array[i1]))
				{
					int i2 = last.Index;
					while (!comp(first.Array[i], first.Array[--i2]))
					{
					}
					T tmp = first.Array[i];
					first.Array[i] = first.Array[i2];
					first.Array[i2] = tmp;
					new ArrayIterator<T> { Array = first.Array, Index = i1 }.Reverse(last);
					return true;
				}
				if (i == first.Index)
				{
					first.Reverse(last);
					return false;
				}
			}
		}

		public static bool PrevPermutation<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return false;
			}

			int i = last.Index - 1;
			while (true)
			{
				int i1 = i;
				i--;
				if (comp(first.Array[i1], first.Array[i]))
				{
					int i2 = last.Index;
					while (!comp(first.Array[--i2], first.Array[i]))
					{
					}
					T tmp = first.Array[i];
					first.Array[i] = first.Array[i2];
					first.Array[i2] = tmp;
					new ArrayIterator<T> { Array = first.Array, Index = i1 }.Reverse(last);
					return true;
				}
				if (i == first.Index)
				{
					first.Reverse(last);
					return false;
				}
			}
		}

		private static void AdjustHeap<T>(this T[] array, int first, int position, int last, Func<T, T, bool> comp)
		{
			int len = last - first;
			int holeIndex = position - first;
			int topIndex = holeIndex;
			T value = array[position];
			int secondChild = 2 * holeIndex + 2;

			while (secondChild < len)
			{
				if (comp(array[first + secondChild], array[first + secondChild - 1]))
				{
					secondChild--;
				}
				array[first + holeIndex] = array[first + secondChild];
				holeIndex = secondChild;
				secondChild = 2 * (secondChild + 1);
			}

			if (secondChild == len)
			{
				array[first + holeIndex] = array[first + secondChild - 1];
				holeIndex = secondChild - 1;
			}

			int parent = (holeIndex - 1) >> 1;
			while (holeIndex > topIndex && comp(array[first + parent], value))
			{
				array[first + holeIndex] = array[first + parent];
				holeIndex = parent;
				parent = (holeIndex - 1) >> 1;
			}
			array[first + holeIndex] = value;
		}

		public static bool IsHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			return first.IsHeapUntil(last, comp).IsEqual(last);
		}

		public static ArrayIterator<T> IsHeapUntil<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int n = last.Index - first.Index;
			int p = 0;
			for (int c = 1; c < n; c++)
			{
				if (comp(first.Array[first.Index + p], first.Array[first.Index + c]))
				{
					return new ArrayIterator<T> { Array = first.Array, Index = first.Index + c };
				}
				if ((c & 1) == 0)
				{
					p++;
				}
			}
			return last;
		}
	}
}
