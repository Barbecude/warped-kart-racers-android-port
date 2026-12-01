using System;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

namespace Core.UI2
{
	public static class UITweener
	{
		private const int MaxLeavesInTotal = 512;
		private const int MaxLeavesPerGroup = 256;
		private const int MaxGroups = 32;

		private static readonly float[] OrderRankings = new float[MaxLeavesPerGroup];
		private static readonly PlannedTweenData[] PlannedTweenDatas = new PlannedTweenData[MaxGroups];
		private static readonly List<UITweenLeaf> FoundLeaves = new List<UITweenLeaf>(MaxLeavesInTotal);
		private static readonly List<TweenDependencyIndexPair> DependencyLookup = new List<TweenDependencyIndexPair>(MaxGroups);
		private static readonly List<PlannedTweenData> OrderedDatas = new List<PlannedTweenData>(MaxGroups);

		public static event TweenAnimPlannedCallback OnTweensPlanned;
		public static event TweenPhaseStartedCallback OnTweenPhaseStarted;

		public static void NotifyTweenPhaseStarted(UITweenPhase phase, bool muteAudio)
		{
			OnTweenPhaseStarted?.Invoke(phase, muteAudio);
		}

		public static float RunTweenAnimationInGroups(
			string key,
			Transform rootTransform,
			bool dontReactivateAnimatorsAfterwards = false,
			TweenCallback onComplete = null,
			List<UITweenLeaf> overrideLeaves = null)
		{
			FoundLeaves.Clear();

			if (overrideLeaves == null)
			{
				rootTransform.GetComponentsInChildren(true, FoundLeaves);
			}
			else
			{
				for (int i = 0; i < overrideLeaves.Count; i++)
				{
					FoundLeaves.Add(overrideLeaves[i]);
				}
			}

			int numPlannedTweens = PlanTweensForLeaves(FoundLeaves);
			CalculateTweenDurationsAndDependencies(key, numPlannedTweens);

			OrderedDatas.Clear();
			TweenTopologicalSort.Sort(PlannedTweenDatas, OrderedDatas, numPlannedTweens, DependencyLookup);

			float maxDuration = 0f;
			for (int i = 0; i < OrderedDatas.Count; i++)
			{
				PlannedTweenData item = OrderedDatas[i];
				if (!item.IsValid)
				{
					break;
				}

				if (item.ResolvedAnim != null)
				{
					item.CalculateDependencyAnimDuration(PlannedTweenDatas, DependencyLookup);
					PlayTweenAnimOnLeaves(
						item.ResolvedAnim,
						item.AffectedLeaves,
						item.NumLeaves,
						item.PrecedingAnimsDuration,
						dontReactivateAnimatorsAfterwards,
						null);
					maxDuration = Mathf.Max(maxDuration, item.SelfAnimDuration + item.PrecedingAnimsDuration);
					OrderedDatas[i] = item;
				}
			}

			OnTweensPlanned?.Invoke(OrderedDatas, numPlannedTweens);

			for (int i = 0; i < numPlannedTweens; i++)
			{
				PlannedTweenDatas[i].Invalidate();
			}

			TryCreateOnCompleteVirtualTween(maxDuration, onComplete, rootTransform);
			return maxDuration;
		}

		private static int PlanTweensForLeaves(IList<UITweenLeaf> leaves)
		{
			if (leaves == null)
			{
				return 0;
			}

			int numGroups = 0;
			for (int i = 0; i < leaves.Count; i++)
			{
				UITweenLeaf leaf = leaves[i];
				UITweenGroup group = leaf.gameObject.GetComponentInParent<UITweenGroup>(true);
				if (!group)
				{
					continue;
				}

				int existingIdx = TryFindTweenDataByGroup(group);
				if (existingIdx == -1)
				{
					if (numGroups >= PlannedTweenDatas.Length)
					{
						continue;
					}

					UITweenLeaf[] affected = new UITweenLeaf[MaxLeavesPerGroup];
					affected[0] = leaf;
					PlannedTweenDatas[numGroups] = new PlannedTweenData
					{
						Group = group,
						ResolvedAnim = null,
						AffectedLeaves = affected,
						NumLeaves = 1,
						SelfAnimDuration = 0f,
						PrecedingAnimsDuration = 0f
					};
					numGroups++;
				}
				else
				{
					PlannedTweenData data = PlannedTweenDatas[existingIdx];
					if (data.AffectedLeaves != null && data.NumLeaves < data.AffectedLeaves.Length)
					{
						data.AffectedLeaves[data.NumLeaves] = leaf;
						data.NumLeaves++;
						PlannedTweenDatas[existingIdx] = data;
					}
				}
			}

			return numGroups;
		}

		private static void CalculateTweenDurationsAndDependencies(string key, int numPlannedTweens)
		{
			DependencyLookup.Clear();
			for (int i = 0; i < numPlannedTweens; i++)
			{
				PlannedTweenData data = PlannedTweenDatas[i];
				if (TryResolveTweenAnim(data.Group, key, out data.ResolvedAnim))
				{
					data.CalculateAnimDuration();
					PlannedTweenDatas[i] = data;
					DiscoverDependencies(i);
				}
			}
		}

		private static void DiscoverDependencies(int dataIndex)
		{
			UITweenAnimation anim = PlannedTweenDatas[dataIndex].ResolvedAnim;
			UITweenGroup dependencyGroup = anim.StartAfterGroup;

			if (!dependencyGroup)
			{
				DependencyLookup.Add(TweenDependencyIndexPair.CreateEmpty(dataIndex));
				return;
			}

			for (int i = 0; i < PlannedTweenDatas.Length; i++)
			{
				PlannedTweenData other = PlannedTweenDatas[i];
				if (!other.IsValid)
				{
					break;
				}

				if (i != dataIndex && other.Group == dependencyGroup)
				{
					DependencyLookup.Add(new TweenDependencyIndexPair(dataIndex, i));
				}
			}
		}

		public static void PlayTweenAnimOnLeaves(
			UITweenAnimation animation,
			UITweenLeaf[] leaves,
			int numLeaves,
			float overrideDelayTimeSecs = -1f,
			bool dontReactivateAnimatorsAfterwards = false,
			TweenCallback onComplete = null)
		{
			if (numLeaves == 0)
			{
				onComplete?.Invoke();
				return;
			}

			if (leaves == null || leaves.Length > OrderRankings.Length)
			{
				return;
			}

			for (int i = 0; i < numLeaves; i++)
			{
				OrderRankings[i] = CalculateOrderRankingForLeaf(leaves[i], animation.LeafFillDirection);
			}

			Array.Sort(OrderRankings, leaves, 0, numLeaves);

			float baseDelay = overrideDelayTimeSecs < 0f ? animation.StartAtOffsetSecs : overrideDelayTimeSecs;

			for (int i = 0; i < numLeaves; i++)
			{
				leaves[i].PerformTweenAnimation(
					animation,
					baseDelay + animation.LeafStaggerInterval * i,
					dontReactivateAnimatorsAfterwards);
			}

			float totalDuration = baseDelay + animation.GetParam(UITweenParamName.Duration, 0.4f) + animation.LeafStaggerInterval * (numLeaves - 1);
			TryCreateOnCompleteVirtualTween(totalDuration, onComplete, leaves[numLeaves - 1].transform);
		}

		private static bool TryCreateOnCompleteVirtualTween(float totalDuration, TweenCallback onComplete, Transform transform)
		{
			if (onComplete == null)
			{
				return false;
			}

			if (totalDuration > 0f)
			{
				DOVirtual.Float(0f, 1f, totalDuration, _ => { })
					.OnComplete(() => CallAndSurfaceExceptions(onComplete))
					.SetTarget(transform)
					.Play();
			}
			else
			{
				CallAndSurfaceExceptions(onComplete);
			}

			return true;
		}

		private static void CallAndSurfaceExceptions(TweenCallback callback)
		{
			callback?.Invoke();
		}

		private static float CalculateOrderRankingForLeaf(UITweenLeaf leaf, UITweenFillDirection fillDirection)
		{
			Vector3 pos = leaf.transform.position;
			switch (fillDirection)
			{
				case UITweenFillDirection.ChildIndexOrder:
					return leaf.transform.GetSiblingIndex();
				case UITweenFillDirection.LeftToRight:
					return pos.x;
				case UITweenFillDirection.RightToLeft:
					return -pos.x;
				case UITweenFillDirection.TopToBottom:
					return -pos.y;
				case UITweenFillDirection.BottomToTop:
					return pos.x;
				case UITweenFillDirection.TopRightToBottomLeft:
					return -pos.y - pos.x;
				case UITweenFillDirection.BottomLeftToTopRight:
					return pos.x + pos.y;
				case UITweenFillDirection.TopLeftToBottomRight:
					return pos.x - pos.y;
				case UITweenFillDirection.BottomRightToTopLeft:
					return pos.y - pos.x;
				default:
					return 0f;
			}
		}

		private static int TryFindTweenDataByGroup(UITweenGroup group)
		{
			for (int i = 0; i < PlannedTweenDatas.Length; i++)
			{
				if (!PlannedTweenDatas[i].IsValid)
				{
					break;
				}
				if (PlannedTweenDatas[i].Group == group)
				{
					return i;
				}
			}
			return -1;
		}

		private static bool TryResolveTweenAnim(UITweenGroup group, string key, out UITweenAnimation anim)
		{
			UITweenAnimation[] animations = group.TweenAnimations;
			if (animations != null)
			{
				for (int i = 0; i < animations.Length; i++)
				{
					UITweenAnimation candidate = animations[i];
					if (candidate.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase))
					{
						anim = candidate;
						return true;
					}
				}
			}

			anim = null;
			return false;
		}

		[Conditional("UNITY_EDITOR")]
		private static void TweenDebugLog(string what)
		{
		}
	}
}
