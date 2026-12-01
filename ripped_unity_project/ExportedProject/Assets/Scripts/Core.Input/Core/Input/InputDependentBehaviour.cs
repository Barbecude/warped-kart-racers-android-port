using UnityEngine;

namespace Core.Input
{
	public class InputDependentBehaviour : MonoBehaviour, IInputFamilyChangeListener
	{
		[SerializeField] private bool _showForKeyboard;
		[SerializeField] private bool _showForController;
		[SerializeField] private bool _showForTouchOnly;

		public bool ShowForKeyboard => _showForKeyboard;
		public bool ShowForController => _showForController;
		public bool ShowForTouchOnly => _showForTouchOnly;

		private void Awake()
		{
			InputManager.RegisterListener(this);
		}

		private void OnDestroy()
		{
			InputManager.UnregisterListener(this);
		}

		public void OnInputFamilyChanged(InputFamily input, InputGlyphMapping[] mappings)
		{
			bool show;
			if (input.IsController())
			{
				show = _showForController;
			}
			else if (input == InputFamily.Keyboard)
			{
				show = _showForKeyboard;
			}
			else
			{
				show = _showForTouchOnly;
			}

			if (gameObject)
			{
				gameObject.SetActive(show);
			}
		}
	}
}
