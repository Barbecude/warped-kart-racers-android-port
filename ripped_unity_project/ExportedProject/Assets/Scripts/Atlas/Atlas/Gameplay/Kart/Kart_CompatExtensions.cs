using System.Collections.Generic;
using UnityEngine;

namespace Atlas.Gameplay.Kart
{
	public static class KartCompatExtensions
	{
		public static void ReorderRemoveAt<T>(this List<T> list, int index)
		{
			if (list == null || index < 0 || index >= list.Count)
			{
				return;
			}
			int last = list.Count - 1;
			if (index != last)
			{
				list[index] = list[last];
			}
			list.RemoveAt(last);
		}

		public static int GetAreaIndex(this BattleAIMapBoundsBehaviour bounds, Vector3 pos)
		{
			return bounds != null ? bounds.GetNearestTargetAreaIndex(pos) : -1;
		}

		public static void GetConnectedAreas(this BattleAIMapBoundsBehaviour bounds, int currentAreaIndex, List<int> result)
		{
			if (result == null) return;
			result.Clear();
			if (bounds != null && bounds.TargetAreasList != null)
			{
				for (int i = 0; i < bounds.TargetAreasList.Count; i++)
				{
					result.Add(i);
				}
			}
		}

		public static Vector3 GetRandomPoint(this BattleAIMapBoundsBehaviour bounds, int currentAreaIndex, int prevAreaIndex, out int targetArea)
		{
			if (bounds != null && bounds.TargetAreasList != null && bounds.TargetAreasList.Count > 0)
			{
				targetArea = Random.Range(0, bounds.TargetAreasList.Count);
				Transform t = bounds.TargetAreasList[targetArea];
				return t != null ? bounds.RandomPointWithinTransform(t) : bounds.RandomPointWithinBounds();
			}
			targetArea = -1;
			return bounds != null ? bounds.RandomPointWithinBounds() : Vector3.zero;
		}
	}
}

