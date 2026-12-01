using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace Core.Input
{
	internal struct ActionState
	{
		public string Path;
		public bool IsPressed;
		public int FramePressed;
		public bool WasConsumed;
		public ActionType Type;
	}

	public class ActionPressManager
	{
		private readonly List<ActionState> _actions;
		private readonly Dictionary<string, int> _actionLookup;
		private int _frameNumber;

		public ActionPressManager()
		{
			_actions = new List<ActionState>();
			_actionLookup = new Dictionary<string, int>();
		}

		public void Init()
		{
		}

		public void Update(int frameNumber)
		{
			_frameNumber = frameNumber;
			for (int i = 0; i < _actions.Count; i++)
			{
				ActionState current = _actions[i];
				bool isPressed = CalculatePressedState(current);
				ActionState updated = current;
				updated.IsPressed = isPressed;
				if (!isPressed)
				{
					updated.WasConsumed = false;
				}
				else if (!current.IsPressed)
				{
					updated.FramePressed = frameNumber;
				}
				_actions[i] = updated;
			}
		}

		public void DeInit()
		{
		}

		private void AddWatchedAction(string path, ActionType type)
		{
			if (string.IsNullOrEmpty(path) || _actionLookup.ContainsKey(path))
			{
				return;
			}

			_actions.Add(new ActionState
			{
				Path = path,
				IsPressed = false,
				FramePressed = 0,
				WasConsumed = false,
				Type = type
			});
			_actionLookup.Add(path, _actions.Count - 1);
		}

		public bool IsPressed(string action, ActionType type)
		{
			if (string.IsNullOrEmpty(action))
			{
				return false;
			}

			if (_actionLookup.TryGetValue(action, out int idx))
			{
				ActionState state = _actions[idx];
				return state.IsPressed && !state.WasConsumed;
			}

			AddWatchedAction(action, type);
			return false;
		}

		public bool WasPressedThisFrame(string action, ActionType type)
		{
			if (string.IsNullOrEmpty(action))
			{
				return false;
			}

			if (_actionLookup.TryGetValue(action, out int idx))
			{
				ActionState state = _actions[idx];
				return state.IsPressed && !state.WasConsumed && state.FramePressed == _frameNumber;
			}

			AddWatchedAction(action, type);
			return false;
		}

		public bool Consume(string action, ActionType type)
		{
			if (string.IsNullOrEmpty(action))
			{
				return false;
			}

			if (_actionLookup.TryGetValue(action, out int idx))
			{
				ActionState state = _actions[idx];
				state.WasConsumed = true;
				_actions[idx] = state;
				return true;
			}

			return false;
		}

		private bool CalculatePressedState(ActionState action)
		{
			if (string.IsNullOrEmpty(action.Path))
			{
				return false;
			}

			if (action.Type == ActionType.Keyboard)
			{
				Keyboard keyboard = Keyboard.current;
				if (keyboard == null)
				{
					return false;
				}
				InputControl ctrl = keyboard.TryGetChildControl(action.Path);
				return ctrl != null && ctrl.IsPressed();
			}

			if (action.Type == ActionType.Controller)
			{
				var gamepads = Gamepad.all;
				for (int i = 0; i < gamepads.Count; i++)
				{
					Gamepad gp = gamepads[i];
					if (gp != null)
					{
						InputControl ctrl = gp.TryGetChildControl(action.Path);
						if (ctrl != null && ctrl.IsPressed())
						{
							return true;
						}
					}
				}
			}

			return false;
		}
	}
}
