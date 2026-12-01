using System.Collections.Generic;

namespace Core.Containers
{
	public static class ReorderListExtension
	{
		public static void ReorderRemoveAt<T>(this List<T> list, int index)
		{
			int last = list.Count - 1;
			list[index] = list[last];
			list.RemoveAt(last);
		}
	}
}
