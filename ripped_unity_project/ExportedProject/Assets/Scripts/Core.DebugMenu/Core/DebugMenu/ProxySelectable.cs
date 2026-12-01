using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class ProxySelectable : Selectable
	{
		[SerializeField] private Selectable _forwardToSelectable;

		public Selectable ForwardToSelectable
		{
			get => _forwardToSelectable;
			set => _forwardToSelectable = value;
		}

		public override void OnSelect(BaseEventData eventData)
		{
			if (_forwardToSelectable)
			{
				_forwardToSelectable.OnSelect(eventData);
				if (EventSystem.current != null)
				{
					EventSystem.current.StartCoroutine(SelectOnNextFrameRoutine(_forwardToSelectable.gameObject));
				}
			}
		}

		private IEnumerator SelectOnNextFrameRoutine(GameObject go)
		{
			yield return null;
			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(go);
			}
		}

		public override void OnDeselect(BaseEventData eventData)
		{
			if (_forwardToSelectable)
			{
				_forwardToSelectable.OnDeselect(eventData);
			}
		}
	}
}
