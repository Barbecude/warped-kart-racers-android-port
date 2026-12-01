using System;
using System.Collections.Generic;

namespace Core.Containers
{
	public struct ListIterator<T>
	{
		public IList<T> List;
		public int Index;
	}

	public static class ListIteratorExtensions
	{
		public static ListIterator<T> Begin<T>(this IList<T> list)
		{
			return new ListIterator<T> { List = list, Index = 0 };
		}

		public static ListIterator<T> End<T>(this IList<T> list)
		{
			return new ListIterator<T> { List = list, Index = list != null ? list.Count : 0 };
		}

		public static ListIterator<T> IteratorAt<T>(this IList<T> list, int index)
		{
			return new ListIterator<T> { List = list, Index = index };
		}

		public static T GetCurrent<T>(this ListIterator<T> it)
		{
			return it.List[it.Index];
		}

		public static void SetCurrent<T>(this ListIterator<T> it, T val)
		{
			it.List[it.Index] = val;
		}

		public static ListIterator<T> GetNext<T>(this ListIterator<T> it)
		{
			return new ListIterator<T> { List = it.List, Index = it.Index + 1 };
		}

		public static ListIterator<T> GetPrev<T>(this ListIterator<T> it)
		{
			return new ListIterator<T> { List = it.List, Index = it.Index - 1 };
		}

		public static bool IsEqual<T>(this ListIterator<T> it, ListIterator<T> other)
		{
			return it.List == other.List && it.Index == other.Index;
		}

		public static bool NotEqual<T>(this ListIterator<T> it, ListIterator<T> other)
		{
			return !it.IsEqual(other);
		}

		public static ListIterator<T> GetAdvanced<T>(this ListIterator<T> it, int distance)
		{
			return new ListIterator<T> { List = it.List, Index = it.Index + distance };
		}

		public static int Distance<T>(this ListIterator<T> first, ListIterator<T> last)
		{
			return last.Index - first.Index;
		}

		public static bool AllOf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (!pred(first.List[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool AnyOf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static bool NoneOf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			return !first.AnyOf(last, pred);
		}

		public static void ForEach<T>(this ListIterator<T> first, ListIterator<T> last, Action<T> callback)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				callback(first.List[i]);
			}
		}

		public static ListIterator<T> Find<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i], val))
				{
					return new ListIterator<T> { List = first.List, Index = i };
				}
			}
			return last;
		}

		public static ListIterator<T> FindIf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i]))
				{
					return new ListIterator<T> { List = first.List, Index = i };
				}
			}
			return last;
		}

		public static ListIterator<T> FindIfNot<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (!pred(first.List[i]))
				{
					return new ListIterator<T> { List = first.List, Index = i };
				}
			}
			return last;
		}

		public static ListIterator<T> FindEnd<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return last1;
			}

			ListIterator<T> ret = last1;
			ListIterator<T> cur = first1;
			while (cur.NotEqual(last1))
			{
				ListIterator<T> it1 = cur;
				ListIterator<T> it2 = first2;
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

		public static ListIterator<T> FindFirstOf<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> pred)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				for (int j = first2.Index; j < last2.Index; j++)
				{
					if (pred(first1.List[i], first2.List[j]))
					{
						return new ListIterator<T> { List = first1.List, Index = i };
					}
				}
			}
			return last1;
		}

		public static ListIterator<T> AdjacentFind<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			for (int i = first.Index; i + 1 < last.Index; i++)
			{
				if (pred(first.List[i], first.List[i + 1]))
				{
					return new ListIterator<T> { List = first.List, Index = i };
				}
			}
			return last;
		}

		public static int Count<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> pred)
		{
			int count = 0;
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i], val))
				{
					count++;
				}
			}
			return count;
		}

		public static int CountIf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			int count = 0;
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i]))
				{
					count++;
				}
			}
			return count;
		}

		public static void Mismatch<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, Func<T, T, bool> pred, out ListIterator<T> mismatch1, out ListIterator<T> mismatch2)
		{
			ListIterator<T> it1 = first1;
			ListIterator<T> it2 = first2;
			while (it1.NotEqual(last1) && pred(it1.GetCurrent(), it2.GetCurrent()))
			{
				it1 = it1.GetNext();
				it2 = it2.GetNext();
			}
			mismatch1 = it1;
			mismatch2 = it2;
		}

		public static bool Equal<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, Func<T, T, bool> pred)
		{
			for (int i = first1.Index, j = first2.Index; i < last1.Index; i++, j++)
			{
				if (!pred(first1.List[i], first2.List[j]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool IsPermutation<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, Func<T, T, bool> pred)
		{
			first1.Mismatch(last1, first2, pred, out first1, out first2);
			if (first1.IsEqual(last1))
			{
				return true;
			}

			int len = last1.Index - first1.Index;
			ListIterator<T> last2 = first2.GetAdvanced(len);

			for (ListIterator<T> it1 = first1; it1.NotEqual(last1); it1 = it1.GetNext())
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

		public static ListIterator<T> Search<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return first1;
			}

			ListIterator<T> cur = first1;
			while (cur.NotEqual(last1))
			{
				ListIterator<T> it1 = cur;
				ListIterator<T> it2 = first2;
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

		public static ListIterator<T> SearchN<T>(this ListIterator<T> first, ListIterator<T> last, int count, T val, Func<T, T, bool> pred)
		{
			if (count <= 0)
			{
				return first;
			}

			int limit = last.Index - count;
			for (int i = first.Index; i <= limit; i++)
			{
				int matched = 0;
				while (matched < count && pred(first.List[i + matched], val))
				{
					matched++;
				}
				if (matched == count)
				{
					return new ListIterator<T> { List = first.List, Index = i };
				}
			}
			return last;
		}

		public static ListIterator<T> Copy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				result.List[result.Index++] = first.List[i];
			}
			return result;
		}

		public static ListIterator<T> CopyN<T>(this ListIterator<T> first, int n, ListIterator<T> result)
		{
			for (int i = 0; i < n; i++)
			{
				result.List[result.Index + i] = first.List[first.Index + i];
			}
			return result.GetAdvanced(n);
		}

		public static ListIterator<T> CopyIf<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result, Func<T, bool> pred)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i]))
				{
					result.List[result.Index++] = first.List[i];
				}
			}
			return result;
		}

		public static ListIterator<T> CopyBackward<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result)
		{
			int i = last.Index;
			while (i > first.Index)
			{
				i--;
				result.Index--;
				result.List[result.Index] = first.List[i];
			}
			return result;
		}

		public static ListIterator<T> SwapRanges<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				T tmp = first1.List[i];
				first1.List[i] = first2.List[first2.Index];
				first2.List[first2.Index] = tmp;
				first2.Index++;
			}
			return first2;
		}

		public static void Swap<T>(this ListIterator<T> a, ListIterator<T> b)
		{
			T tmp = a.List[a.Index];
			a.List[a.Index] = b.List[b.Index];
			b.List[b.Index] = tmp;
		}

		public static ListIterator<T> Transform<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> result, Func<T, T> op)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				result.List[result.Index++] = op(first1.List[i]);
			}
			return result;
		}

		public static ListIterator<T> Transform<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> result, Func<T, T, T> binaryOp)
		{
			for (int i = first1.Index; i < last1.Index; i++)
			{
				result.List[result.Index++] = binaryOp(first1.List[i], first2.List[first2.Index++]);
			}
			return result;
		}

		public static void ReplaceIf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred, T newValue)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i]))
				{
					first.List[i] = newValue;
				}
			}
		}

		public static ListIterator<T> ReplaceCopyIf<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result, Func<T, bool> pred, T newValue)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				result.List[result.Index++] = pred(first.List[i]) ? newValue : first.List[i];
			}
			return result;
		}

		public static ListIterator<T> Unique<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			int write = first.Index;
			for (int read = first.Index + 1; read < last.Index; read++)
			{
				if (!pred(first.List[write], first.List[read]))
				{
					write++;
					first.List[write] = first.List[read];
				}
			}
			return new ListIterator<T> { List = first.List, Index = write + 1 };
		}

		public static ListIterator<T> UniqueCopy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result, Func<T, T, bool> pred)
		{
			if (first.Index >= last.Index)
			{
				return result;
			}

			T lastWritten = first.List[first.Index];
			result.List[result.Index++] = lastWritten;
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (!pred(lastWritten, first.List[i]))
				{
					lastWritten = first.List[i];
					result.List[result.Index++] = lastWritten;
				}
			}
			return result;
		}

		public static void Reverse<T>(this ListIterator<T> first, ListIterator<T> last)
		{
			int left = first.Index;
			int right = last.Index - 1;
			while (left < right)
			{
				T tmp = first.List[left];
				first.List[left] = first.List[right];
				first.List[right] = tmp;
				left++;
				right--;
			}
		}

		public static ListIterator<T> ReverseCopy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result)
		{
			for (int i = last.Index - 1; i >= first.Index; i--)
			{
				result.List[result.Index++] = first.List[i];
			}
			return result;
		}

		public static void Rotate<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last)
		{
			if (first.Index >= middle.Index || middle.Index >= last.Index)
			{
				return;
			}
			first.Reverse(middle);
			middle.Reverse(last);
			first.Reverse(last);
		}

		public static ListIterator<T> RotateCopy<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last, ListIterator<T> result)
		{
			result = middle.Copy(last, result);
			return first.Copy(middle, result);
		}

		public static void RandomShuffle<T>(this ListIterator<T> first, ListIterator<T> last, Func<int, int> gen)
		{
			int count = last.Index - first.Index;
			for (int i = count - 1; i > 0; i--)
			{
				int j = gen(i + 1);
				T tmp = first.List[first.Index + i];
				first.List[first.Index + i] = first.List[first.Index + j];
				first.List[first.Index + j] = tmp;
			}
		}

		public static bool IsPartitioned<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			int i = first.Index;
			while (i < last.Index && pred(first.List[i]))
			{
				i++;
			}
			while (i < last.Index)
			{
				if (pred(first.List[i]))
				{
					return false;
				}
				i++;
			}
			return true;
		}

		public static ListIterator<T> Partition<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			int left = first.Index;
			int right = last.Index;
			while (true)
			{
				while (left < right && pred(first.List[left]))
				{
					left++;
				}
				do
				{
					right--;
				}
				while (left < right && !pred(first.List[right]));

				if (left >= right)
				{
					break;
				}

				T tmp = first.List[left];
				first.List[left] = first.List[right];
				first.List[right] = tmp;
				left++;
			}
			return new ListIterator<T> { List = first.List, Index = left };
		}

		public static void PartitionCopy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> resultTrue, ListIterator<T> resultFalse, Func<T, bool> pred, out ListIterator<T> outResultTrue, out ListIterator<T> outResultFalse)
		{
			for (int i = first.Index; i < last.Index; i++)
			{
				if (pred(first.List[i]))
				{
					resultTrue.List[resultTrue.Index++] = first.List[i];
				}
				else
				{
					resultFalse.List[resultFalse.Index++] = first.List[i];
				}
			}
			outResultTrue = resultTrue;
			outResultFalse = resultFalse;
		}

		public static ListIterator<T> PartitionPoint<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			int lo = first.Index;
			int len = last.Index - lo;
			while (len > 0)
			{
				int half = len >> 1;
				int mid = lo + half;
				if (pred(first.List[mid]))
				{
					lo = mid + 1;
					len = len - half - 1;
				}
				else
				{
					len = half;
				}
			}
			return new ListIterator<T> { List = first.List, Index = lo };
		}

		public static void Sort<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			first.PartialSort(last, last, comp);
		}

		public static void StableSort<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return;
			}
			ListIterator<T> middle = new ListIterator<T> { List = first.List, Index = first.Index + (len >> 1) };
			first.StableSort(middle, comp);
			middle.StableSort(last, comp);
			first.InplaceMerge(middle, last, comp);
		}

		public static void PartialSort<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (middle.Index <= first.Index)
			{
				return;
			}
			first.MakeHeap(middle, comp);
			for (int i = middle.Index; i < last.Index; i++)
			{
				if (comp(first.List[i], first.List[first.Index]))
				{
					T tmp = first.List[i];
					first.List[i] = first.List[first.Index];
					first.List[first.Index] = tmp;
					first.List.AdjustHeap(first.Index, first.Index, middle.Index, comp);
				}
			}
			first.SortHeap(middle, comp);
		}

		public static bool IsSorted<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			return first.IsSortedUntil(last, comp).IsEqual(last);
		}

		public static ListIterator<T> IsSortedUntil<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (comp(first.List[i], first.List[i - 1]))
				{
					return new ListIterator<T> { List = first.List, Index = i };
				}
			}
			return last;
		}

		public static void NthElement<T>(this ListIterator<T> first, ListIterator<T> nth, ListIterator<T> last, Func<T, T, bool> comp)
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
				T pivot = first.List[mid];
				int i = left;
				int j = right;
				while (i <= j)
				{
					while (comp(first.List[i], pivot)) i++;
					while (comp(pivot, first.List[j])) j--;
					if (i <= j)
					{
						T tmp = first.List[i];
						first.List[i] = first.List[j];
						first.List[j] = tmp;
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

		public static ListIterator<T> LowerBound<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int lo = first.Index;
			int len = last.Index - lo;
			while (len > 0)
			{
				int half = len >> 1;
				int mid = lo + half;
				if (comp(first.List[mid], val))
				{
					lo = mid + 1;
					len = len - half - 1;
				}
				else
				{
					len = half;
				}
			}
			return new ListIterator<T> { List = first.List, Index = lo };
		}

		public static ListIterator<T> UpperBound<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int lo = first.Index;
			int len = last.Index - lo;
			while (len > 0)
			{
				int half = len >> 1;
				int mid = lo + half;
				if (!comp(val, first.List[mid]))
				{
					lo = mid + 1;
					len = len - half - 1;
				}
				else
				{
					len = half;
				}
			}
			return new ListIterator<T> { List = first.List, Index = lo };
		}

		public static void EqualRange<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp, out ListIterator<T> lower, out ListIterator<T> upper)
		{
			lower = first.LowerBound(last, val, comp);
			upper = lower.UpperBound(last, val, comp);
		}

		public static bool BinarySearch<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp)
		{
			ListIterator<T> lb = first.LowerBound(last, val, comp);
			return lb.Index < last.Index && !comp(val, lb.List[lb.Index]);
		}

		public static ListIterator<T> Merge<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first2.List[first2.Index], first1.List[first1.Index]))
				{
					result.List[result.Index++] = first2.List[first2.Index++];
				}
				else
				{
					result.List[result.Index++] = first1.List[first1.Index++];
				}
			}
			result = first1.Copy(last1, result);
			return first2.Copy(last2, result);
		}

		public static void InplaceMerge<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int len1 = middle.Index - first.Index;
			int len2 = last.Index - middle.Index;
			if (len1 == 0 || len2 == 0)
			{
				return;
			}

			T[] temp = new T[len1];
			for (int k = 0; k < len1; k++)
			{
				temp[k] = first.List[first.Index + k];
			}

			int i = 0;
			int j = middle.Index;
			int dest = first.Index;
			while (i < len1 && j < last.Index)
			{
				if (comp(first.List[j], temp[i]))
				{
					first.List[dest++] = first.List[j++];
				}
				else
				{
					first.List[dest++] = temp[i++];
				}
			}
			while (i < len1)
			{
				first.List[dest++] = temp[i++];
			}
		}

		public static bool Includes<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first2.List[first2.Index], first1.List[first1.Index]))
				{
					return false;
				}
				if (!comp(first1.List[first1.Index], first2.List[first2.Index]))
				{
					first2.Index++;
				}
				first1.Index++;
			}
			return first2.Index == last2.Index;
		}

		public static ListIterator<T> SetUnion<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.List[first1.Index], first2.List[first2.Index]))
				{
					result.List[result.Index++] = first1.List[first1.Index++];
				}
				else if (comp(first2.List[first2.Index], first1.List[first1.Index]))
				{
					result.List[result.Index++] = first2.List[first2.Index++];
				}
				else
				{
					result.List[result.Index++] = first1.List[first1.Index++];
					first2.Index++;
				}
			}
			result = first1.Copy(last1, result);
			return first2.Copy(last2, result);
		}

		public static ListIterator<T> SetIntersection<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.List[first1.Index], first2.List[first2.Index]))
				{
					first1.Index++;
				}
				else if (comp(first2.List[first2.Index], first1.List[first1.Index]))
				{
					first2.Index++;
				}
				else
				{
					result.List[result.Index++] = first1.List[first1.Index++];
					first2.Index++;
				}
			}
			return result;
		}

		public static ListIterator<T> SetDifference<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.List[first1.Index], first2.List[first2.Index]))
				{
					result.List[result.Index++] = first1.List[first1.Index++];
				}
				else if (comp(first2.List[first2.Index], first1.List[first1.Index]))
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

		public static ListIterator<T> SetSymmetricDifference<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.List[first1.Index], first2.List[first2.Index]))
				{
					result.List[result.Index++] = first1.List[first1.Index++];
				}
				else if (comp(first2.List[first2.Index], first1.List[first1.Index]))
				{
					result.List[result.Index++] = first2.List[first2.Index++];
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

		public static void PushHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return;
			}

			int holeIndex = len - 1;
			T value = first.List[first.Index + holeIndex];
			int parent = (holeIndex - 1) >> 1;
			while (holeIndex > 0 && comp(first.List[first.Index + parent], value))
			{
				first.List[first.Index + holeIndex] = first.List[first.Index + parent];
				holeIndex = parent;
				parent = (holeIndex - 1) >> 1;
			}
			first.List[first.Index + holeIndex] = value;
		}

		public static void PopHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len <= 1)
			{
				return;
			}

			int lastIdx = last.Index - 1;
			T tmp = first.List[first.Index];
			first.List[first.Index] = first.List[lastIdx];
			first.List[lastIdx] = tmp;
			first.List.AdjustHeap(first.Index, first.Index, lastIdx, comp);
		}

		public static void MakeHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int len = last.Index - first.Index;
			if (len < 2)
			{
				return;
			}

			for (int pos = (len - 2) >> 1; pos >= 0; pos--)
			{
				first.List.AdjustHeap(first.Index, first.Index + pos, last.Index, comp);
			}
		}

		public static void SortHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			ListIterator<T> cur = last;
			while (cur.Index - first.Index > 1)
			{
				first.PopHeap(cur, comp);
				cur.Index--;
			}
		}

		public static ListIterator<T> MinElement<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			int best = first.Index;
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (comp(first.List[i], first.List[best]))
				{
					best = i;
				}
			}
			return new ListIterator<T> { List = first.List, Index = best };
		}

		public static ListIterator<T> MaxElement<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Index >= last.Index)
			{
				return last;
			}

			int best = first.Index;
			for (int i = first.Index + 1; i < last.Index; i++)
			{
				if (comp(first.List[best], first.List[i]))
				{
					best = i;
				}
			}
			return new ListIterator<T> { List = first.List, Index = best };
		}

		public static void MinMaxElement<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp, out ListIterator<T> min, out ListIterator<T> max)
		{
			min = first.MinElement(last, comp);
			max = first.MaxElement(last, comp);
		}

		public static bool LexicographicalCompare<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> comp)
		{
			while (first1.Index < last1.Index && first2.Index < last2.Index)
			{
				if (comp(first1.List[first1.Index], first2.List[first2.Index]))
				{
					return true;
				}
				if (comp(first2.List[first2.Index], first1.List[first1.Index]))
				{
					return false;
				}
				first1.Index++;
				first2.Index++;
			}
			return first1.Index == last1.Index && first2.Index < last2.Index;
		}

		public static bool NextPermutation<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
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
				if (comp(first.List[i], first.List[i1]))
				{
					int i2 = last.Index;
					while (!comp(first.List[i], first.List[--i2]))
					{
					}
					T tmp = first.List[i];
					first.List[i] = first.List[i2];
					first.List[i2] = tmp;
					new ListIterator<T> { List = first.List, Index = i1 }.Reverse(last);
					return true;
				}
				if (i == first.Index)
				{
					first.Reverse(last);
					return false;
				}
			}
		}

		public static bool PrevPermutation<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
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
				if (comp(first.List[i1], first.List[i]))
				{
					int i2 = last.Index;
					while (!comp(first.List[--i2], first.List[i]))
					{
					}
					T tmp = first.List[i];
					first.List[i] = first.List[i2];
					first.List[i2] = tmp;
					new ListIterator<T> { List = first.List, Index = i1 }.Reverse(last);
					return true;
				}
				if (i == first.Index)
				{
					first.Reverse(last);
					return false;
				}
			}
		}

		private static void AdjustHeap<T>(this IList<T> list, int first, int position, int last, Func<T, T, bool> comp)
		{
			int len = last - first;
			int holeIndex = position - first;
			int topIndex = holeIndex;
			T value = list[position];
			int secondChild = 2 * holeIndex + 2;

			while (secondChild < len)
			{
				if (comp(list[first + secondChild], list[first + secondChild - 1]))
				{
					secondChild--;
				}
				list[first + holeIndex] = list[first + secondChild];
				holeIndex = secondChild;
				secondChild = 2 * (secondChild + 1);
			}

			if (secondChild == len)
			{
				list[first + holeIndex] = list[first + secondChild - 1];
				holeIndex = secondChild - 1;
			}

			int parent = (holeIndex - 1) >> 1;
			while (holeIndex > topIndex && comp(list[first + parent], value))
			{
				list[first + holeIndex] = list[first + parent];
				holeIndex = parent;
				parent = (holeIndex - 1) >> 1;
			}
			list[first + holeIndex] = value;
		}

		public static bool IsHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			return first.IsHeapUntil(last, comp).IsEqual(last);
		}

		public static ListIterator<T> IsHeapUntil<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int n = last.Index - first.Index;
			int p = 0;
			for (int c = 1; c < n; c++)
			{
				if (comp(first.List[first.Index + p], first.List[first.Index + c]))
				{
					return new ListIterator<T> { List = first.List, Index = first.Index + c };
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
