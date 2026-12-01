using System.Collections.Generic;

namespace Core.UI2
{
	internal class TweenTopologicalSort
	{
		public static unsafe bool Sort(
			IList<PlannedTweenData> source,
			List<PlannedTweenData> destination,
			int sourceCount,
			List<TweenDependencyIndexPair> dependencies)
		{
			if (sourceCount <= 1)
			{
				destination.AddRange(source);
				return true;
			}

			bool* visited = stackalloc bool[sourceCount];
			for (int i = 0; i < sourceCount; i++)
			{
				visited[i] = false;
			}

			for (int i = 0; i < sourceCount; i++)
			{
				Visit(i, visited, destination, source, dependencies);
			}

			return true;
		}

		private static unsafe void Visit(
			int itemIndex,
			bool* visited,
			List<PlannedTweenData> destination,
			IList<PlannedTweenData> source,
			List<TweenDependencyIndexPair> dependencies)
		{
			if (visited[itemIndex])
			{
				return;
			}

			visited[itemIndex] = true;

			int depIndex = TryFindTweenDepIndex(dependencies, itemIndex);
			if (depIndex != -1 && !dependencies[depIndex].IsEmpty())
			{
				Visit(dependencies[depIndex].Item2, visited, destination, source, dependencies);
			}

			destination.Add(source[itemIndex]);
		}

		private static int TryFindTweenDepIndex(IList<TweenDependencyIndexPair> dependencies, int key)
		{
			for (int i = 0; i < dependencies.Count; i++)
			{
				if (dependencies[i].Item1 == key)
				{
					return i;
				}
			}
			return -1;
		}
	}
}
