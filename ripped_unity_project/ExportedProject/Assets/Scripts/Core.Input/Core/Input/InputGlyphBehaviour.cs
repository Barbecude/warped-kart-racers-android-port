using Core.Assets;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Core.Input
{
	public class InputGlyphBehaviour : MonoBehaviour, IInputFamilyChangeListener
	{
		[InputControl]
		[SerializeField]
		private string _controllerInputMapping;

		[InputControl]
		[SerializeField]
		private string _keyboardInputMapping;

		[SerializeField] private Selectable _targetButton;
		[SerializeField] private Image _glyphImage;
		[SerializeField] private bool _controlGameObjectInsteadOfComponent;

		private AssetManagerAtlasedSpriteRef _pendingSpriteRef;
		private string _controllerChildActionPath;
		private bool _isControllerActionSubmit;
		private string _keyboardChildActionPath;
		private bool _isKeyboardActionSubmit;
		private int _screenLayer;

		public event Action OnBoundInputPressed;

		public bool IsSubmitAction => _isControllerActionSubmit || _isKeyboardActionSubmit;
		public int ScreenLayer => _screenLayer;
		public bool HasTarget => _targetButton != null || OnBoundInputPressed != null;
		public Selectable TargetButton => _targetButton;

		private void Start()
		{
			InputManager.RegisterListener(this);
			InputManager.RegisterGlyph(this);

			_controllerChildActionPath = GetLastInputPathComponent(_controllerInputMapping);
			_keyboardChildActionPath = GetLastInputPathComponent(_keyboardInputMapping);

			if (EventSystem.current && EventSystem.current.currentInputModule)
			{
				InputSystemUIInputModule uiModule = EventSystem.current.currentInputModule as InputSystemUIInputModule;
				if (uiModule != null && uiModule.submit != null)
				{
					InputAction submitAction = uiModule.submit.ToInputAction();
					if (submitAction != null)
					{
						var controls = submitAction.controls;
						for (int i = 0; i < controls.Count; i++)
						{
							string controlName = controls[i].name;
							if (controlName == _controllerChildActionPath)
							{
								_isControllerActionSubmit = true;
							}
							if (controlName == _keyboardChildActionPath)
							{
								_isKeyboardActionSubmit = true;
							}
						}
					}
				}
			}

			_screenLayer = InputManager.GetScreenLayerFromGameObject(gameObject);
		}

		private void OnDestroy()
		{
			InputManager.UnregisterGlyph(this);
			InputManager.UnregisterListener(this);
		}

		private static string GetLastInputPathComponent(string fullPath)
		{
			if (string.IsNullOrEmpty(fullPath))
			{
				return string.Empty;
			}
			int lastSlash = fullPath.LastIndexOf('/');
			return fullPath.Substring(lastSlash + 1);
		}

		private void Update()
		{
			if (_targetButton != null || OnBoundInputPressed != null)
			{
				HandlePressedState();
			}

			if (_pendingSpriteRef != null)
			{
				HandleSpriteLoading();
			}
		}

		private void HandlePressedState()
		{
			bool checkKeyboard = true;
			bool skipController = false;

			if (_targetButton != null)
			{
				EventSystem eventSystem = EventSystem.current;
				if (eventSystem != null && eventSystem.currentSelectedGameObject == _targetButton.gameObject)
				{
					checkKeyboard = !_isKeyboardActionSubmit;
					skipController = _isControllerActionSubmit;
				}
			}

			bool controllerPressed = false;
			if (!skipController && !string.IsNullOrEmpty(_controllerChildActionPath))
			{
				controllerPressed = InputManager.WasActionPressedThisFrame(_controllerChildActionPath, ActionType.Controller);
			}

			bool keyboardPressed = false;
			if (checkKeyboard && Keyboard.current != null && !string.IsNullOrEmpty(_keyboardChildActionPath))
			{
				keyboardPressed = InputManager.WasActionPressedThisFrame(_keyboardChildActionPath, ActionType.Keyboard);
			}

			if (controllerPressed || keyboardPressed)
			{
				if (_screenLayer == -1 || InputManager.IsScreenLayerInputActive(_screenLayer))
				{
					InputManager.ConsumeAction(_controllerChildActionPath, ActionType.Controller);
					InputManager.ConsumeAction(_keyboardChildActionPath, ActionType.Keyboard);
					PressButton();
				}
			}
		}

		private void HandleSpriteLoading()
		{
			if (_pendingSpriteRef != null && _pendingSpriteRef.Sprite)
			{
				if (_glyphImage != null)
				{
					_glyphImage.sprite = _pendingSpriteRef.Sprite;
				}
				SetGlyphEnabled(true);
				_pendingSpriteRef = null;
			}
		}

		private void SetGlyphEnabled(bool enabled)
		{
			if (_glyphImage == null)
			{
				return;
			}

			if (_controlGameObjectInsteadOfComponent)
			{
				_glyphImage.gameObject.SetActive(enabled);
			}
			else
			{
				_glyphImage.enabled = enabled;
			}
		}

		private void PressButton()
		{
			if (_targetButton != null)
			{
				GlyphEventData eventData = new GlyphEventData(EventSystem.current);
				ExecuteEvents.Execute(_targetButton.gameObject, eventData, ExecuteEvents.submitHandler);
			}

			OnBoundInputPressed?.Invoke();
		}

		private static bool TryGetSpriteRefFromMapping(InputGlyphMapping[] mappings, string input, out AssetManagerAtlasedSpriteRef spriteRef)
		{
			if (mappings != null)
			{
				for (int i = 0; i < mappings.Length; i++)
				{
					if (mappings[i].InputMapping != input)
					{
						continue;
					}

					RemappableControllerButton origButton = mappings[i].ButtonForRemappingPurposes;
					AssetManagerAtlasedSpriteRef result = mappings[i].GlyphSprite;
					RemappableControllerButton remapped = ControllerRemappingsNative.GetRemappedButton(InputManager.CurrentInputFamily, origButton);

					if (remapped != origButton)
					{
						bool foundRemapped = false;
						for (int j = 0; j < mappings.Length; j++)
						{
							if (mappings[j].ButtonForRemappingPurposes == remapped)
							{
								result = mappings[j].GlyphSprite;
								foundRemapped = true;
								break;
							}
						}

						if (!foundRemapped)
						{
							break;
						}
					}

					spriteRef = result;
					return true;
				}
			}

			spriteRef = null;
			return false;
		}

		public void OnInputFamilyChanged(InputFamily input, InputGlyphMapping[] mappings)
		{
			if (!_glyphImage)
			{
				return;
			}

			SetGlyphEnabled(false);
			_pendingSpriteRef = null;

			if (!input.IsControllerOrKeyboard() || mappings == null)
			{
				return;
			}

			string mappingKey = input == InputFamily.Keyboard ? _keyboardInputMapping : _controllerInputMapping;
			if (!string.IsNullOrEmpty(mappingKey) && TryGetSpriteRefFromMapping(mappings, mappingKey, out _pendingSpriteRef))
			{
				InputManager.RequestLoadGlyphSprite(_pendingSpriteRef);
			}
		}
	}
}
