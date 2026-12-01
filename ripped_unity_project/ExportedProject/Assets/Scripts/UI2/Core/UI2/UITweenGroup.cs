using System;
using UnityEngine;

namespace Core.UI2
{
	public class UITweenGroup : MonoBehaviour
	{
		[SerializeField]
		private UITweenAnimation[] _tweenAnimations;

		public UITweenAnimation[] TweenAnimations => _tweenAnimations;

		public UITweenAnimation GetTweenAnimation(string key)
		{
			if (_tweenAnimations == null)
			{
				return null;
			}

			for (int i = 0; i < _tweenAnimations.Length; i++)
			{
				UITweenAnimation anim = _tweenAnimations[i];
				if (anim != null && anim.Key != null && anim.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase))
				{
					return anim;
				}
			}

			return null;
		}
	}
}
