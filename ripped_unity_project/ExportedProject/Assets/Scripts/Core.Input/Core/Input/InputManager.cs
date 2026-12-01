using Core.Assets;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;

namespace Core.Input
{
	public class InputManager
	{
		public delegate int GetLayerFromGameObjectFunc(GameObject go);

		private static InputManager Instance;

		private AssetManager _assetManager;
		private InputFamily _currentInputFamily;
		private ActionPressManager _actionPressManager;
		private bool _onDeviceCallbackAdded;
		private bool _currentSelectionIsNotFromUser;
		private string _glyphAssetBucketName;
		private LayerInfo[] _screenLayers;
		private int _activeLayer;
		private GetLayerFromGameObjectFunc _getLayerFromGameObject;
		private int _inputDisablers;
		private bool _isFocusDirty;
		private bool _joystickRotatedLeft;
		private bool _joystickRotatedRight;
		private readonly List<IInputFamilyChangeListener> _listeners;
		private readonly List<InputGlyphBehaviour> _glyphs;
		private readonly Dictionary<InputFamily, InputGlyphMapping[]> _familyLookup;

		public static InputFamily CurrentInputFamily => Instance != null ? Instance._currentInputFamily : InputFamily.None;

		public static bool JoystickRotatedLeft
		{
			get => Instance != null && Instance._joystickRotatedLeft;
			set
			{
				if (Instance != null)
				{
					Instance._joystickRotatedLeft = value;
				}
			}
		}

		public static bool JoystickRotatedRight
		{
			get => Instance != null && Instance._joystickRotatedRight;
			set
			{
				if (Instance != null)
				{
					Instance._joystickRotatedRight = value;
				}
			}
		}

		public static bool IsCurrentSelectionFromUser => Instance == null || !Instance._currentSelectionIsNotFromUser;

		public InputManager()
		{
			_listeners = new List<IInputFamilyChangeListener>();
			_glyphs = new List<InputGlyphBehaviour>();
			_familyLookup = new Dictionary<InputFamily, InputGlyphMapping[]>();
		}

		public void Init(AssetManager assetManager, string glyphAssetBucketName, int initialScreenLayer, int numLayers, GetLayerFromGameObjectFunc getLayerFromGameObjectFunc)
		{
			Instance = this;
			_assetManager = assetManager;
			_glyphAssetBucketName = glyphAssetBucketName;

			ControllerRemappingsNative.Init();
			ControllerRemappingsNative.ControllerMappingsChanged += OnControllerRemappingsChanged;

			_actionPressManager = new ActionPressManager();
			_actionPressManager.Init();

			InputSystem.onDeviceChange += OnDeviceChange;
			InputSystem.onEvent += OnInputEvent;
			_onDeviceCallbackAdded = true;

			_currentInputFamily = GetMostAppropriateInputFamily();
			FireOnInputDeviceChanged();

			int clampedLayers = numLayers > 0 ? numLayers : 1;
			_screenLayers = new LayerInfo[clampedLayers];
			_activeLayer = initialScreenLayer;
			_getLayerFromGameObject = getLayerFromGameObjectFunc;
		}

		public void Init(string glyphTag, object assetManager)
		{
			Init(assetManager as AssetManager, glyphTag, 0, 8, null);
		}

		public void DeInit()
		{
			_actionPressManager?.DeInit();
			_actionPressManager = null;
			_assetManager = null;
			_glyphAssetBucketName = null;
			DeInitStatics();
		}

		private void DeInitStatics()
		{
			if (_onDeviceCallbackAdded)
			{
				InputSystem.onDeviceChange -= OnDeviceChange;
				InputSystem.onEvent -= OnInputEvent;
				_onDeviceCallbackAdded = false;
			}

			ControllerRemappingsNative.ControllerMappingsChanged -= OnControllerRemappingsChanged;
			ControllerRemappingsNative.DeInit();
			Instance = null;
		}

		public void Update()
		{
			if (_actionPressManager == null)
			{
				return;
			}

			_actionPressManager.Update(Time.frameCount);

			if (_isFocusDirty)
			{
				_isFocusDirty = false;
				EventSystem eventSystem = EventSystem.current;
				if (eventSystem != null)
				{
					GameObject selected = eventSystem.currentSelectedGameObject;
					if (selected)
					{
						int layer = GetScreenLayerFromGameObject(selected);
						if (_screenLayers != null && layer >= 0 && layer < _screenLayers.Length)
						{
							if (selected.activeInHierarchy)
							{
								_screenLayers[layer].CurrentSelection = selected;
							}
							else
							{
								_screenLayers[layer].CurrentSelection = null;
								ReselectTopmostActiveLayer();
							}
						}
					}
				}
			}
		}

		[Conditional("INPUT_MANAGER_DEBUG")]
		private static void InputManagerDebugLog(string what)
		{
		}

		public static void RequestLoadGlyphSprite(AssetManagerAtlasedSpriteRef spriteRef)
		{
			if (Instance != null && spriteRef != null)
			{
				spriteRef.RequestLoad(Instance._assetManager, Instance._glyphAssetBucketName);
			}
		}

		public static void RegisterGlyph(InputGlyphBehaviour glyph)
		{
			if (Instance != null)
			{
				Instance._glyphs.Add(glyph);
			}
		}

		public static void UnregisterGlyph(InputGlyphBehaviour glyph)
		{
			if (Instance != null)
			{
				Instance._glyphs.Remove(glyph);
			}
		}

		public static InputGlyphBehaviour GetGlyphCurrentlyHandlingSubmit()
		{
			if (Instance == null)
			{
				return null;
			}

			for (int i = 0; i < Instance._glyphs.Count; i++)
			{
				InputGlyphBehaviour glyph = Instance._glyphs[i];
				if (glyph != null && glyph.IsSubmitAction && glyph.HasTarget)
				{
					Selectable target = glyph.TargetButton;
					if (target == null || (target.gameObject.activeInHierarchy && IsScreenLayerInputActive(glyph.ScreenLayer)))
					{
						return glyph;
					}
				}
			}

			return null;
		}

		public static void RegisterListener(IInputFamilyChangeListener listener)
		{
			if (Instance == null || listener == null)
			{
				return;
			}

			Instance._listeners.Add(listener);
			listener.OnInputFamilyChanged(Instance._currentInputFamily, Instance.TryGetGlyphMappingsForFamily(Instance._currentInputFamily));
		}

		public static void UnregisterListener(IInputFamilyChangeListener listener)
		{
			if (Instance == null)
			{
				return;
			}

			List<IInputFamilyChangeListener> listeners = Instance._listeners;
			for (int i = 0; i < listeners.Count; i++)
			{
				if (listeners[i] == listener)
				{
					int lastIndex = listeners.Count - 1;
					listeners[i] = listeners[lastIndex];
					listeners.RemoveAt(lastIndex);
					break;
				}
			}
		}

		public static bool IsScreenLayerInputActive(int layer)
		{
			if (Instance == null)
			{
				return true;
			}

			if (IsAllInputSuspended())
			{
				return false;
			}

			LayerInfo[] layers = Instance._screenLayers;
			if (layers == null || layer < 0 || layer >= layers.Length)
			{
				return false;
			}

			if (layers[layer].IsDisabled)
			{
				return false;
			}

			if (Instance.HasExclusiveLayers())
			{
				return layers[layer].IsExclusive && Instance.FindTopmostExclusiveLayer() == layer;
			}

			return true;
		}

		public static int GetScreenLayerFromGameObject(GameObject gameObject)
		{
			if (Instance != null && Instance._getLayerFromGameObject != null)
			{
				return Instance._getLayerFromGameObject(gameObject);
			}
			return 0;
		}

		public static void SetSelectedObject(int layerIndex, GameObject newObject, bool notifyEventSystem = true)
		{
			if (Instance == null || Instance._screenLayers == null || layerIndex < 0 || layerIndex >= Instance._screenLayers.Length)
			{
				return;
			}

			Instance._screenLayers[layerIndex].CurrentSelection = newObject;

			if (IsScreenLayerInputActive(layerIndex))
			{
				if (notifyEventSystem && EventSystem.current != null)
				{
					Instance._currentSelectionIsNotFromUser = true;
					EventSystem.current.SetSelectedGameObject(newObject);
					Instance._currentSelectionIsNotFromUser = false;
				}

				if (!newObject)
				{
					Instance.ReselectTopmostActiveLayer();
				}
			}
		}

		public static GameObject GetSelectedObject(int layerIndex)
		{
			if (Instance == null || Instance._screenLayers == null || layerIndex < 0 || layerIndex >= Instance._screenLayers.Length)
			{
				return null;
			}

			return Instance._screenLayers[layerIndex].CurrentSelection;
		}

		public static bool IsAnythingSelected()
		{
			EventSystem eventSystem = EventSystem.current;
			return eventSystem && eventSystem.currentSelectedGameObject;
		}

		public static void SuspendAllInput()
		{
			if (Instance != null)
			{
				Instance._inputDisablers++;
			}
		}

		public static void ResumeAllInput()
		{
			if (Instance != null)
			{
				Instance._inputDisablers--;
			}
		}

		public static bool IsAllInputSuspended()
		{
			return Instance != null && Instance._inputDisablers > 0;
		}

		public static bool IsActionPressed(string action, ActionType type)
		{
			return Instance != null && Instance._actionPressManager != null && Instance._actionPressManager.IsPressed(action, type);
		}

		public static bool WasActionPressedThisFrame(string action, ActionType type)
		{
			return Instance != null && Instance._actionPressManager != null && Instance._actionPressManager.WasPressedThisFrame(action, type);
		}

		public static bool ConsumeAction(string action, ActionType type)
		{
			return Instance != null && Instance._actionPressManager != null && Instance._actionPressManager.Consume(action, type);
		}

		public static string GetFriendlyNameForInputFamily(InputFamily inputFamily)
		{
			switch (inputFamily)
			{
				case InputFamily.Siri:
					return "Siri";
				case InputFamily.Keyboard:
					return "Keyboard";
				case InputFamily.GenericGamepad:
					return "Gamepad";
				case InputFamily.Xbox:
					return "Xbox";
				case InputFamily.PlayStation:
					return "PlayStation";
				case InputFamily.JoyCon:
					return "JoyCon";
				default:
					return "None";
			}
		}

		public void SetScreenLayerInputDisabled(int screenLayer, bool disabled)
		{
			if (_screenLayers != null && screenLayer >= 0 && screenLayer < _screenLayers.Length)
			{
				_screenLayers[screenLayer].IsDisabled = disabled;
				ReselectTopmostActiveLayer();
			}
		}

		public void SetScreenLayerInputExclusive(int screenLayer, bool exclusive)
		{
			if (_screenLayers != null && screenLayer >= 0 && screenLayer < _screenLayers.Length)
			{
				_screenLayers[screenLayer].IsExclusive = exclusive;
				ReselectTopmostActiveLayer();
			}
		}

		public void SetMultiTouchEnabled(bool multiTouchEnabled)
		{
			EventSystem eventSystem = EventSystem.current;
			if (eventSystem != null && eventSystem.currentInputModule is InputSystemUIInputModule uiModule)
			{
				uiModule.pointerBehavior = multiTouchEnabled
					? UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack
					: UIPointerBehavior.SingleUnifiedPointer;
			}
		}

		public void SetActiveLayer(int screenLayer)
		{
			_activeLayer = screenLayer;
			ReselectTopmostActiveLayer();
		}

		public void AddGlyphMappingsForFamily(InputFamily family, InputGlyphMapping[] mappings)
		{
			if (!_familyLookup.ContainsKey(family))
			{
				_familyLookup.Add(family, mappings);
			}
		}

		private int FindTopmostExclusiveLayer()
		{
			int topmost = -1;
			if (_screenLayers == null)
			{
				return topmost;
			}

			for (int i = 0; i < _screenLayers.Length; i++)
			{
				if (!_screenLayers[i].IsDisabled && _screenLayers[i].IsExclusive)
				{
					topmost = i;
				}
			}

			return topmost;
		}

		private bool HasExclusiveLayers()
		{
			if (_screenLayers == null)
			{
				return false;
			}

			for (int i = 0; i < _screenLayers.Length; i++)
			{
				if (_screenLayers[i].IsExclusive)
				{
					return true;
				}
			}

			return false;
		}

		private void ReselectTopmostActiveLayer()
		{
			int layer = Math.Max(_activeLayer, FindTopmostExclusiveLayer());
			if (layer == -1 || _screenLayers == null || layer >= _screenLayers.Length)
			{
				return;
			}

			if (_screenLayers[layer].IsDisabled)
			{
				return;
			}

			if (Instance != null)
			{
				Instance._currentSelectionIsNotFromUser = true;
			}

			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(_screenLayers[layer].CurrentSelection);
			}

			if (Instance != null)
			{
				Instance._currentSelectionIsNotFromUser = false;
			}
		}

		private static string GetLayerString(int layer)
		{
			if (Instance == null || Instance._screenLayers == null || layer < 0 || layer >= Instance._screenLayers.Length)
			{
				return string.Format("L{0} --", layer);
			}

			LayerInfo info = Instance._screenLayers[layer];
			return string.Format("L{0} {1}{2}", layer, info.IsDisabled ? "d" : "-", info.IsExclusive ? "X" : "-");
		}

		private InputGlyphMapping[] TryGetGlyphMappingsForFamily(InputFamily family)
		{
			return _familyLookup.TryGetValue(family, out InputGlyphMapping[] mappings) ? mappings : null;
		}

		private void OnDeviceChange(InputDevice device, InputDeviceChange change)
		{
			if (change != InputDeviceChange.Removed && change != InputDeviceChange.Disconnected)
			{
				return;
			}

			if (device.GetInputFamily() != _currentInputFamily)
			{
				return;
			}

			InputFamily fallback = GetMostAppropriateInputFamily();
			if (fallback != _currentInputFamily)
			{
				_currentInputFamily = fallback;
				FireOnInputDeviceChanged();
			}
		}

		private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
		{
			if (IsDeviceIgnored(in device))
			{
				return;
			}

			if (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>())
			{
				return;
			}

			_joystickRotatedLeft = false;

			foreach (InputControl control in eventPtr.EnumerateChangedControls(device, 0.5f))
			{
				InputFamily fam = control.device.GetInputFamily();
				if (fam != _currentInputFamily)
				{
					_currentInputFamily = fam;
					FireOnInputDeviceChanged();
					break;
				}
			}

			if (EventSystem.current)
			{
				_isFocusDirty = true;
			}
		}

		private void OnControllerRemappingsChanged(Dictionary<InputFamily, List<ControllerMapping>> mappings)
		{
			FireOnInputDeviceChanged();
		}

		public void ForceRefreshControllerMappings()
		{
			ControllerRemappingsNative.PollForUpdatedMappings();
			FireOnInputDeviceChanged();
		}

		private void FireOnInputDeviceChanged()
		{
			for (int i = 0; i < _listeners.Count; i++)
			{
				InputGlyphMapping[] mappings = TryGetGlyphMappingsForFamily(_currentInputFamily);
				_listeners[i]?.OnInputFamilyChanged(_currentInputFamily, mappings);
			}
		}

		[Conditional("UNITY_TVOS")]
		private void EnforceSiriRemotePolicy()
		{
			bool hasSiriRemote = false;
			bool hasOtherGamepad = false;

			var devices = InputSystem.devices;
			for (int i = 0; i < devices.Count; i++)
			{
				if (devices[i] is Gamepad gamepad)
				{
					bool isSiri = gamepad.IsDeviceSiriRemote();
					hasSiriRemote |= isSiri;
					hasOtherGamepad |= !isSiri;
				}
			}

			_joystickRotatedLeft = hasSiriRemote && !hasOtherGamepad;
		}

		private bool IsDeviceIgnored(in InputDevice device)
		{
			if (device == null || !device.native)
			{
				return true;
			}
			return device is Mouse;
		}

		private InputFamily GetMostAppropriateInputFamily()
		{
			int psCount = 0;
			int xboxCount = 0;
			InputFamily best = InputFamily.None;

			var devices = InputSystem.devices;
			for (int i = 0; i < devices.Count; i++)
			{
				InputDevice device = devices[i];
				if (!device.enabled || !device.native)
				{
					continue;
				}

				InputFamily fam = device.GetInputFamily();
				if (fam == InputFamily.PlayStation)
				{
					psCount++;
				}
				else if (fam == InputFamily.Xbox)
				{
					xboxCount++;
				}

				if (fam > best && fam != InputFamily.Keyboard)
				{
					best = fam;
				}
			}

			if (best.IsController())
			{
				if (xboxCount > 0 && psCount == 0)
				{
					return InputFamily.Xbox;
				}
				if (psCount > 0 && xboxCount == 0)
				{
					return InputFamily.PlayStation;
				}
				return InputFamily.GenericGamepad;
			}

			return best;
		}
	}
}
