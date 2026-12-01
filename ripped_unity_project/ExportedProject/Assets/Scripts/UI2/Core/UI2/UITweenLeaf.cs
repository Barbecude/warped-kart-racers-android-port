using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI2
{
	public class UITweenLeaf : MonoBehaviour
	{
		[SerializeField]
		private bool _muteAudio;

		private RectTransform _rectTransform;
		private Animator _animator;
		private bool _previousAnimatorEnabledState;
		private bool _dontReactivateAnimatorAfterTweens;

		public void PerformTweenAnimation(UITweenAnimation tweenAnim, float delay = 0f, bool dontReactivateAnimatorsAfterwards = false)
		{
			_dontReactivateAnimatorAfterTweens = dontReactivateAnimatorsAfterwards;

			if (!_rectTransform)
			{
				_rectTransform = GetComponent<RectTransform>();
			}

			if (!_animator)
			{
				_animator = GetComponent<Animator>();
			}

			_rectTransform.DOKill(false);

			if (_animator)
			{
				_previousAnimatorEnabledState = _animator.enabled;
				_animator.enabled = false;
			}

			LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);

			Vector3 origScale = _rectTransform.localScale;
			Vector3 origPos = _rectTransform.localPosition;
			float moveDistance = tweenAnim.GetParam(UITweenParamName.MoveDistance, 2000f);
			Vector3 startPos = CalculateOffScreenStartingPosition(_rectTransform, tweenAnim.Direction, moveDistance);
			Vector3 endPos = CalculateOffScreenEndingPosition(_rectTransform, tweenAnim.Direction, moveDistance);
			float duration = tweenAnim.GetParam(UITweenParamName.Duration, 0.4f);
			float quarterDuration = duration * 0.25f;

			switch (tweenAnim.TweenType)
			{
				case UITweenType.ScaleUpAndIn:
				{
					_rectTransform.localScale = Vector3.zero;
					_rectTransform
						.DOScale(origScale, duration)
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutBack), tweenAnim.GetParam(UITweenParamName.Overshoot, 2f))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.ScaleUp, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.SlideIn:
				{
					_rectTransform
						.DOLocalMove(startPos, duration, false)
						.From()
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutBack), tweenAnim.GetParam(UITweenParamName.Overshoot, 1.2f))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.SlideIn, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.DropInAndWiggle:
				{
					_rectTransform.localPosition = new Vector3(origPos.x, 2500f, origPos.z);
					float dropDuration = quarterDuration * 3f;
					_rectTransform
						.DOLocalMove(origPos, dropDuration, false)
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutBack), tweenAnim.GetParam(UITweenParamName.Overshoot, 1.2f))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.DropIn, _muteAudio));

					_rectTransform
						.DOShakeRotation(quarterDuration, tweenAnim.GetParam(UITweenParamName.RotationAngle, 20f), 10, 90f, true)
						.SetDelay(delay + dropDuration)
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.Wiggle, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.SlideInAndShake:
				{
					float slideDuration = quarterDuration * 2f;
					_rectTransform
						.DOLocalMove(startPos, slideDuration, false)
						.From()
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutSine))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.SlideIn, _muteAudio));

					_rectTransform
						.DOPunchPosition(tweenAnim.Direction.GetDirectionVector() * 200f, quarterDuration * 4f, 100, 0.75f, false)
						.SetDelay(delay + slideDuration)
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.Shake, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.SlideInAndSwing:
				{
					float angle = tweenAnim.GetParam(UITweenParamName.RotationAngle, 20f);
					if (tweenAnim.Direction == UITweenAnimationDirection.TowardsLeft)
					{
						angle = -angle;
					}

					float slideDuration = quarterDuration * 3f;
					_rectTransform
						.DOLocalMove(startPos, slideDuration, false)
						.From()
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutSine))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.SlideIn, _muteAudio));

					_rectTransform
						.DOLocalRotate(Vector3.forward * angle, quarterDuration, RotateMode.Fast)
						.SetDelay(delay + slideDuration)
						.SetLoops(2, LoopType.Yoyo)
						.SetEase(Ease.OutSine)
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.Swing, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.SlideInAndSqueeze:
				{
					Vector3 halfDir = tweenAnim.Direction.GetDirectionVector() * 0.5f;
					Vector3 squeeze = new Vector3(Mathf.Abs(halfDir.x), Mathf.Abs(halfDir.y), Mathf.Abs(halfDir.z));
					float slideDuration = quarterDuration * 3f;

					_rectTransform
						.DOLocalMove(startPos, slideDuration, false)
						.From()
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutSine))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.SlideIn, _muteAudio));

					_rectTransform
						.DOScale(Vector3.one - squeeze, quarterDuration)
						.SetDelay(delay + slideDuration)
						.SetLoops(2, LoopType.Yoyo)
						.SetEase(Ease.OutSine)
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.Squeeze, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.ScaleUpAndSqueezeIn:
				{
					_rectTransform.localScale = Vector3.zero;
					float scaleDuration = quarterDuration * 2f;

					_rectTransform
						.DOScale(origScale, scaleDuration)
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.InCubic))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.ScaleUp, _muteAudio));

					_rectTransform
						.DOPunchScale(new Vector3(0.15f, 0.75f, 0.15f), scaleDuration, 10, 1f)
						.SetDelay(delay + scaleDuration)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.InCubic))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.Squeeze, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.ScaleDownAndOut:
				{
					_rectTransform
						.DOScale(Vector3.zero, duration)
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.InBack), tweenAnim.GetParam(UITweenParamName.Overshoot, 2f))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.ScaleDown, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.SlideOut:
				{
					_rectTransform
						.DOLocalMove(endPos, duration, false)
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutBack), tweenAnim.GetParam(UITweenParamName.Overshoot, 1.2f))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.SlideOut, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
				case UITweenType.SlideBackToZero:
				{
					_rectTransform
						.DOLocalMove(Vector3.zero, duration, false)
						.SetDelay(delay)
						.SetEase(tweenAnim.GetEaseOverrideOrDefault(Ease.OutBack), tweenAnim.GetParam(UITweenParamName.Overshoot, 1.2f))
						.SetUpdate(true)
						.OnStart(() => UITweener.NotifyTweenPhaseStarted(UITweenPhase.SlideIn, _muteAudio))
						.OnComplete(OnTweenPlaybackFinished);
					break;
				}
			}
		}

		private void OnDestroy()
		{
			if (_rectTransform)
			{
				_rectTransform.DOKill(false);
			}
		}

		private static Vector3 CalculateOffScreenStartingPosition(RectTransform element, UITweenAnimationDirection direction, float magnitude)
		{
			return element.localPosition - direction.GetDirectionVector() * magnitude;
		}

		private static Vector3 CalculateOffScreenEndingPosition(RectTransform element, UITweenAnimationDirection direction, float magnitude)
		{
			return element.localPosition + direction.GetDirectionVector() * magnitude;
		}

		private void OnTweenPlaybackFinished()
		{
			if (_animator && !_dontReactivateAnimatorAfterTweens && _previousAnimatorEnabledState)
			{
				_animator.enabled = true;
			}
		}
	}
}
