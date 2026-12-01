using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugMenuControllerInputSupport
	{
		private DebugMenu _debugMenu;
		private InputAction _backAction;
		private InputAction[] _showHideActions;
		private static ProfilerMarker _updateProfilerMarker = new ProfilerMarker("DebugMenuControllerInputSupport.Update()");

		public void Init(DebugMenu debugMenu)
		{
			_debugMenu = debugMenu;
			if (Gamepad.all.Count > 0)
			{
				_debugMenu.HideAllPanels();
			}

			_backAction = new InputAction(null, InputActionType.Value, "*/{cancel}");
			_backAction.performed += HandleGoBack;
			_backAction.Enable();

			_showHideActions = new InputAction[2];
			_showHideActions[0] = new InputAction(null, InputActionType.Value, "*/select");
			_showHideActions[0].performed += HandleShowHide;
			_showHideActions[0].Enable();

			_showHideActions[1] = new InputAction(null, InputActionType.Value, "*/rightStickPress");
			_showHideActions[1].performed += HandleShowHide;
			_showHideActions[1].Enable();
		}

		public void DeInit()
		{
			if (_backAction != null)
			{
				_backAction.performed -= HandleGoBack;
				_backAction.Disable();
			}

			if (_showHideActions != null)
			{
				for (int i = 0; i < _showHideActions.Length; i++)
				{
					InputAction action = _showHideActions[i];
					if (action != null)
					{
						action.performed -= HandleShowHide;
						action.Disable();
					}
				}
				_showHideActions = null;
			}
		}

		public void Update()
		{
			if (Gamepad.current == null)
			{
				return;
			}

			using (_updateProfilerMarker.Auto())
			{
				EventSystem current = EventSystem.current;
				GameObject selected = current != null ? current.currentSelectedGameObject : null;
				if (selected != null && selected.TryGetComponent<Selectable>(out _) && selected.transform.IsTransformADescendentOf(_debugMenu.RootRectTransform))
				{
					if (selected.TryFindComponentInParentChain<ScrollRect>(out ScrollRect scrollRect))
					{
						scrollRect.ScrollToCentre(selected.GetComponent<RectTransform>());
					}

					if (!_debugMenu.RootRectTransform.gameObject.activeSelf)
					{
						_debugMenu.RootRectTransform.gameObject.SetActive(true);
					}
				}
			}
		}

		private void HandleGoBack(InputAction.CallbackContext _)
		{
			_debugMenu.HideLastPanel();
		}

		private void HandleShowHide(InputAction.CallbackContext _)
		{
			_debugMenu.ShowRootPanel();
		}
	}
}
