using System;
using UnityEngine;

namespace Core.UI2
{
	public enum UITweenParamName
	{
		Duration = 0,
		RotationAngle = 1,
		Overshoot = 2,
		MoveDistance = 3
	}

	[Serializable]
	public struct TweenParamPair
	{
		public UITweenParamName Name;
		public float Value;
	}

	public enum UITweenType
	{
		None = 0,
		ScaleUpAndIn = 1,
		SlideIn = 2,
		DropInAndWiggle = 3,
		SlideInAndShake = 4,
		SlideInAndSwing = 5,
		SlideInAndSqueeze = 6,
		ScaleUpAndSqueezeIn = 7,
		ScaleDownAndOut = 8,
		SlideOut = 9,
		SlideBackToZero = 10
	}

	public static class CannedTweenAnimationName
	{
		public const string Enter = "enter";
		public const string Exit = "exit";
		public const string CustomEnter = "custom_enter";
		public const string HUDEnter = "hud_enter";
		public const string HUDExit = "hud_exit";
	}

	public static class UITweenAnimationDirectionExtensions
	{
		public static Vector3 GetDirectionVector(this UITweenAnimationDirection direction)
		{
			switch (direction)
			{
				case UITweenAnimationDirection.TowardsLeft:
					return Vector3.left;
				case UITweenAnimationDirection.TowardsRight:
					return Vector3.right;
				case UITweenAnimationDirection.TowardsTop:
					return Vector3.up;
				case UITweenAnimationDirection.TowardsBottom:
					return Vector3.down;
				default:
					return Vector3.zero;
			}
		}
	}

	public class TweenDependencyIndexPair : Tuple<int, int>
	{
		public TweenDependencyIndexPair(int item1, int item2)
			: base(item1, item2)
		{
		}

		public static TweenDependencyIndexPair CreateEmpty(int tweenIndex)
		{
			return new TweenDependencyIndexPair(tweenIndex, tweenIndex);
		}

		public bool IsEmpty()
		{
			return Item1 == Item2;
		}
	}
}
