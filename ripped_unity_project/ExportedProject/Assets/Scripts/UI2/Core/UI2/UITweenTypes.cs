using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Core.UI2
{
	public enum UITweenPhase
	{
		ScaleUp = 0,
		ScaleDown = 1,
		DropIn = 2,
		SlideIn = 3,
		SlideOut = 4,
		Squeeze = 5,
		Shake = 6,
		Wiggle = 7,
		Swing = 8
	}

	public enum UITweenAnimationDirection
	{
		NotSet = 0,
		TowardsLeft = 1,
		TowardsRight = 2,
		TowardsTop = 3,
		TowardsBottom = 4
	}

	public enum UITweenFillDirection
	{
		Instant = 0,
		ChildIndexOrder = 1,
		LeftToRight = 2,
		RightToLeft = 3,
		TopToBottom = 4,
		BottomToTop = 5,
		TopRightToBottomLeft = 6,
		BottomLeftToTopRight = 7,
		TopLeftToBottomRight = 8,
		BottomRightToTopLeft = 9
	}

	[Serializable]
	public class UITweenAnimation
	{
		public string Key;

		[SerializeField]
		[Header("Scheduling")]
		private float _startAtOffsetSecs;

		[SerializeField]
		private UITweenGroup _startAfterGroup;

		[SerializeField]
		[Header("Animation")]
		private UITweenType _tweenType;

		[SerializeField]
		private UITweenAnimationDirection _direction;

		[SerializeField]
		private Ease _easeOverride;

		[SerializeField]
		private TweenParamPair[] _tweenParams;

		[SerializeField]
		[Header("Leaves")]
		private UITweenFillDirection _leafFillDirection;

		[SerializeField]
		private float _leafStaggerInterval;

		public float StartAtOffsetSecs => _startAtOffsetSecs;
		public UITweenGroup StartAfterGroup => _startAfterGroup;
		public UITweenType TweenType => _tweenType;
		public UITweenAnimationDirection Direction => _direction;
		public TweenParamPair[] TweenParams => _tweenParams;
		public UITweenFillDirection LeafFillDirection => _leafFillDirection;
		public float LeafStaggerInterval => _leafStaggerInterval;

		public Ease GetEaseOverrideOrDefault(Ease defaultTween)
		{
			if (_easeOverride == Ease.Unset || _easeOverride == Ease.INTERNAL_Zero || _easeOverride == Ease.INTERNAL_Custom)
			{
				return defaultTween;
			}
			return _easeOverride;
		}

		internal float GetParam(UITweenParamName param, float defaultValue = 0f)
		{
			if (_tweenParams != null)
			{
				for (int i = 0; i < _tweenParams.Length; i++)
				{
					if (_tweenParams[i].Name == param)
					{
						return _tweenParams[i].Value;
					}
				}
			}
			return defaultValue;
		}

		public float GetDuration(float defaultValue = 0.4f)
		{
			return GetParam(UITweenParamName.Duration, defaultValue);
		}

		public float GetRotationAngle(float defaultValue = 0f)
		{
			return GetParam(UITweenParamName.RotationAngle, defaultValue);
		}

		public float GetOvershoot(float defaultValue = 0f)
		{
			return GetParam(UITweenParamName.Overshoot, defaultValue);
		}

		public float GetMoveDistance(float defaultValue = 2000f)
		{
			return GetParam(UITweenParamName.MoveDistance, defaultValue);
		}
	}

	public struct PlannedTweenData : IEquatable<PlannedTweenData>
	{
		public UITweenGroup Group;
		public UITweenAnimation ResolvedAnim;
		public UITweenLeaf[] AffectedLeaves;
		public int NumLeaves;
		public float SelfAnimDuration;
		public float PrecedingAnimsDuration;

		public bool IsValid => Group != null;

		public void Invalidate()
		{
			Group = null;
		}

		public void CalculateAnimDuration()
		{
			int leafCount = Mathf.Max(1, NumLeaves);
			SelfAnimDuration = ResolvedAnim.GetDuration(0.4f) + ResolvedAnim.LeafStaggerInterval * (leafCount - 1);
		}

		public void CalculateDependencyAnimDuration(IList<PlannedTweenData> data, List<TweenDependencyIndexPair> dependencies)
		{
			int tweenDataIndex = TryFindTweenDataIndex(data);
			int depIndex = TryFindTweenDepData(dependencies, tweenDataIndex);
			float totalPreceding = 0f;
			bool hasNonEmptyDep = false;

			if (depIndex >= 0)
			{
				while (depIndex >= 0)
				{
					TweenDependencyIndexPair pair = dependencies[depIndex];
					if (pair.IsEmpty())
					{
						break;
					}

					totalPreceding += data[pair.Item2].SelfAnimDuration + data[pair.Item1].ResolvedAnim.StartAtOffsetSecs;
					depIndex = TryFindTweenDepData(dependencies, pair.Item2);
					hasNonEmptyDep = true;
				}

				if (!hasNonEmptyDep)
				{
					totalPreceding += data[tweenDataIndex].ResolvedAnim.StartAtOffsetSecs;
				}
			}
			else
			{
				totalPreceding += data[tweenDataIndex].ResolvedAnim.StartAtOffsetSecs;
			}

			PrecedingAnimsDuration = totalPreceding;
		}

		private int TryFindTweenDataIndex(IList<PlannedTweenData> plannedTweens)
		{
			for (int i = 0; i < plannedTweens.Count; i++)
			{
				if (!plannedTweens[i].IsValid)
				{
					break;
				}
				if (plannedTweens[i] == this)
				{
					return i;
				}
			}
			return -1;
		}

		private int TryFindTweenDepData(List<TweenDependencyIndexPair> dependencies, int tweenDepIndex)
		{
			for (int i = 0; i < dependencies.Count; i++)
			{
				if (dependencies[i].Item1 == tweenDepIndex)
				{
					return i;
				}
			}
			return -1;
		}

		public static bool operator ==(PlannedTweenData d1, PlannedTweenData d2)
		{
			if (!d1.IsValid && !d2.IsValid)
			{
				return true;
			}
			if (!d1.IsValid || !d2.IsValid)
			{
				return false;
			}
			return d1.Group == d2.Group;
		}

		public static bool operator !=(PlannedTweenData d1, PlannedTweenData d2)
		{
			return !(d1 == d2);
		}

		public bool Equals(PlannedTweenData other)
		{
			return this == other;
		}

		public override bool Equals(object obj)
		{
			return obj is PlannedTweenData other && this == other;
		}

		public override int GetHashCode()
		{
			return IsValid ? Group.GetHashCode() : 0;
		}
	}

	public delegate void TweenAnimPlannedCallback(List<PlannedTweenData> tweenData, int numTweens);
	public delegate void TweenPhaseStartedCallback(UITweenPhase phase, bool muteAudio);
}
