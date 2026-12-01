using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugMenu
	{
		private enum ElementType
		{
			Canvas = 0,
			Panel = 1,
			Button = 2,
			RootButton = 3,
			Label = 4,
			Slider = 5,
			Dropdown = 6,
			Toggle = 7,
			HorizontalLayout = 8,
		}

		private struct DelayedId
		{
			public float Timer;
			public int Id;
		}

		private struct Element
		{
			public int Id;
			public int PanelId;
			public ElementType ElementType;
			public RectTransform RectTransform;
			public MonoBehaviour Behaviour;
			public WeakReference CreateBy;
		}

		private struct InstantiateUIResult
		{
			public RectTransform _rootTransform;
			public RectTransform _behaviourTransform;
		}

		public const int InvalidId = -1;
		public const int MaxStringLength = 14000;
		public const float DefaultPanelWidthPerc = 40f;
		private const float _cellHeight = 50f;
		public const float _cellPadding = 3f;
		private const float _horizontalCellSpacing = 15f;
		private const float _dPanelAlpha = 15f;
		private const float _delayedShowTime = 0.15f;
		private const float _defaultLabelPerc = 20f;
		private const float _defaultToggleLabelPerc = 70f;
		private const float _rootPanelWidth = 500f;
		private const float _rootPanelHeight = 500f;
		private const float _rootButtonDoubleClickTimeMs = 750f;

		private static readonly string[] _prefabPaths = new string[]
		{
			"Debug/DebugUICanvas",
			"Debug/DebugUIPanel",
			"Debug/DebugUIButton",
			"Debug/DebugUIRootButton",
			"Debug/DebugUILabel",
			"Debug/DebugUISlider",
			"Debug/DebugUIDropdown",
			"Debug/DebugUIToggle",
			"Debug/DebugUIHorizontalLayout",
		};

		private List<object> _prefabHandles;
		private List<GameObject> _prefabGameObjects;
		private RectTransform _rootRectTransform;
		private Canvas _rootCanvas;
		private CanvasGroup _rootCanvasGroup;
		private int _debugMenuPanelId = InvalidId;
		private int _rootPanelId = InvalidId;
		private int _nextId;
		private Dictionary<int, Element> _elementLookup;
		private List<DelayedId> _showingPanelIds;
		private List<DelayedId> _hidingPanelIds;
		private int _minimisedPanelId = InvalidId;
		private DateTime _lastRootButtonPressedTime;
		private int _consecutiveRootButtonPressed;
		private DebugMenuControllerInputSupport _controllerSupport;
		private bool _inited;
		private static ProfilerMarker _updateProfilerMarker = new ProfilerMarker("DebugMenu.Update()");

		private bool IsControllerSupported => _controllerSupport != null;
		public int DebugMenuPanelId => _debugMenuPanelId;
		public int RootPanelId => _rootPanelId;
		public RectTransform RootRectTransform => _rootRectTransform;

		public bool Visible
		{
			get => _rootCanvas.enabled;
			set => _rootCanvas.enabled = value;
		}

		public float Opacity
		{
			get => _rootCanvasGroup.alpha;
			set => _rootCanvasGroup.alpha = value;
		}

		public bool IsInited => _inited;

		public DebugMenu()
		{
			_debugMenuPanelId = InvalidId;
			_rootPanelId = InvalidId;
			_minimisedPanelId = InvalidId;
			_lastRootButtonPressedTime = DateTime.UtcNow;
		}

		public IEnumerator Init(Transform rootTransform)
		{
			_prefabGameObjects = new List<GameObject>(_prefabPaths.Length);
			_prefabHandles = new List<object>(_prefabPaths.Length);

			MethodInfo loadMethod = GetAddressablesGenericMethod("LoadAssetAsync", 1);
			MethodInfo loadGameObjectMethod = loadMethod != null ? loadMethod.MakeGenericMethod(typeof(GameObject)) : null;

			for (int i = 0; i < _prefabPaths.Length; i++)
			{
				if (loadGameObjectMethod != null)
				{
					object handle = loadGameObjectMethod.Invoke(null, new object[] { _prefabPaths[i] });
					_prefabHandles.Add(handle);
				}
				else
				{
					_prefabHandles.Add(null);
				}
			}

			if (loadGameObjectMethod != null)
			{
				while (true)
				{
					bool allDone = true;
					for (int i = 0; i < _prefabHandles.Count; i++)
					{
						object handle = _prefabHandles[i];
						if (handle != null && !GetHandleIsDone(handle))
						{
							allDone = false;
						}
					}

					if (allDone)
					{
						break;
					}

					yield return null;
				}
			}

			for (int i = 0; i < _prefabPaths.Length; i++)
			{
				object handle = i < _prefabHandles.Count ? _prefabHandles[i] : null;
				GameObject prefab = handle != null ? GetHandleResult(handle) : null;
				if (prefab == null)
				{
					prefab = Resources.Load<GameObject>(_prefabPaths[i]);
				}
				_prefabGameObjects.Add(prefab);
			}

			_elementLookup = new Dictionary<int, Element>(200);
			_showingPanelIds = new List<DelayedId>(4);
			_hidingPanelIds = new List<DelayedId>(4);

			_rootRectTransform = InstantiateUI(ElementType.Canvas, "DebugMenu", 0f, 0f)._rootTransform;
			_rootRectTransform.SetParent(rootTransform, false);
			_rootCanvas = _rootRectTransform.GetComponent<Canvas>();
			_rootCanvasGroup = _rootRectTransform.GetComponent<CanvasGroup>();

			_debugMenuPanelId = AddPanel(0f, 250f, 56f, false, string.Empty, this, InvalidId);
			_rootPanelId = AddPanel(0f, 0f, 400f, true, "Debug Menu", this, InvalidId);

			if (TryGetElementCopy(_debugMenuPanelId, ElementType.Panel, out Element debugPanelElem))
			{
				DebugUIPanelBehaviour panelBehaviour = (DebugUIPanelBehaviour)debugPanelElem.Behaviour;
				panelBehaviour.MinimiseButton.gameObject.SetActive(false);
			}

			AddSlider(_rootPanelId, 10f, 100f, 100f, 0, OnOpacitySliderChange, this, "Opacity", _defaultLabelPerc);
			AddRootButton(_debugMenuPanelId, true, null, this, _rootPanelId, InvalidId, null, _defaultLabelPerc);

			_controllerSupport = new DebugMenuControllerInputSupport();
			_controllerSupport.Init(this);
			_inited = true;
		}

		public void DeInit()
		{
			_inited = false;
			if (_controllerSupport != null)
			{
				_controllerSupport.DeInit();
				_controllerSupport = null;
			}

			if (_rootRectTransform != null)
			{
				UnityEngine.Object.Destroy(_rootRectTransform.gameObject);
			}

			if (_prefabGameObjects != null)
			{
				_prefabGameObjects.Clear();
				_prefabGameObjects = null;
			}

			_rootRectTransform = null;
			_rootCanvas = null;
			_rootCanvasGroup = null;
			_debugMenuPanelId = InvalidId;
			_rootPanelId = InvalidId;

			if (_elementLookup != null)
			{
				_elementLookup.Clear();
				_elementLookup = null;
			}

			if (_showingPanelIds != null)
			{
				_showingPanelIds.Clear();
				_showingPanelIds = null;
			}

			if (_hidingPanelIds != null)
			{
				_hidingPanelIds.Clear();
				_hidingPanelIds = null;
			}

			if (_prefabHandles != null)
			{
				MethodInfo releaseGeneric = GetAddressablesGenericMethod("Release", 1);
				MethodInfo releaseGameObject = releaseGeneric != null ? releaseGeneric.MakeGenericMethod(typeof(GameObject)) : null;
				for (int i = 0; i < _prefabHandles.Count; i++)
				{
					object handle = _prefabHandles[i];
					if (handle != null && releaseGameObject != null)
					{
						try
						{
							releaseGameObject.Invoke(null, new object[] { handle });
						}
						catch (Exception)
						{
						}
					}
				}
				_prefabHandles.Clear();
				_prefabHandles = null;
			}
		}

		public void Update(float dt)
		{
			using (_updateProfilerMarker.Auto())
			{
				UpdateMouse();
				UpdateTouch();
				UpdateCanvasAlphaAndRemoveAtTarget(_showingPanelIds, _dPanelAlpha, 1f, dt);
				UpdateCanvasAlphaAndRemoveAtTarget(_hidingPanelIds, -_dPanelAlpha, 0f, dt);
				if (_controllerSupport != null)
				{
					_controllerSupport.Update();
				}
			}
		}

		public bool IsPanelShowing(int panelId)
		{
			if (TryGetElementCopy(panelId, ElementType.Panel, out Element element))
			{
				return element.Behaviour.gameObject.activeSelf;
			}
			return false;
		}

		public bool IsOnlyPanelShowing(int panelId)
		{
			return _showingPanelIds != null && _showingPanelIds.Count == 1 && _showingPanelIds[0].Id == panelId;
		}

		public void ShowRootPanel()
		{
			if (_rootPanelId != InvalidId)
			{
				PushPanel(_rootPanelId, InvalidId);
			}
		}

		public void HideAllPanels()
		{
			if (_showingPanelIds != null && _showingPanelIds.Count > 0)
			{
				PopPanels(_showingPanelIds[_showingPanelIds.Count - 1].Id, 0);
			}
		}

		public void HideLastPanel()
		{
			if (_showingPanelIds != null && _showingPanelIds.Count > 0)
			{
				PopPanel(_showingPanelIds[_showingPanelIds.Count - 1].Id);
			}
		}

		public int AddButtonAndPanel(int parentPanelId, string name, object owner, float widthPerc = 50f)
		{
			float width = widthPerc * 1000f * 0.01f;
			int panelId = AddPanel(0f, 0f, width, true, name, owner, InvalidId);
			AddButton(parentPanelId, name, true, null, owner, panelId, InvalidId, null, _defaultLabelPerc);
			return panelId;
		}

		private void UpdateMouse()
		{
			if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
			{
				TryPressRootButton(Mouse.current.position.ReadValue());
			}
		}

		private void UpdateTouch()
		{
			if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
			{
				TryPressRootButton(Touchscreen.current.primaryTouch.position.ReadValue());
			}
		}

		private void TryPressRootButton(Vector2 normPos)
		{
			float normX = normPos.x / Screen.width;
			float normY = normPos.y / Screen.height;
			if (normX > 0.8f && normY > 0.75f)
			{
				RootButtonPressed();
			}
		}

		private void UpdateCanvasAlphaAndRemoveAtTarget(List<DelayedId> elementIdList, float dValue, float target, float dt)
		{
			if (elementIdList == null)
			{
				return;
			}

			for (int i = 0; i < elementIdList.Count; i++)
			{
				DelayedId delayedId = elementIdList[i];
				if (delayedId.Timer > 0f)
				{
					delayedId.Timer -= dt;
					elementIdList[i] = delayedId;
					continue;
				}

				if (TryGetElementCopy(delayedId.Id, ElementType.Panel, out Element element))
				{
					DebugUIPanelBehaviour panel = element.Behaviour.GetComponent<DebugUIPanelBehaviour>();
					panel.UpdateRootHeightFromContent();
					float currentAlpha = panel.CanvasGroup.alpha;
					float nextAlpha = currentAlpha + (dValue * dt);
					if (dValue > 0f)
					{
						if (nextAlpha > target)
						{
							nextAlpha = target;
						}
					}
					else if (nextAlpha < target)
					{
						nextAlpha = target;
					}

					if (currentAlpha != nextAlpha)
					{
						panel.CanvasGroup.alpha = nextAlpha;
						panel.CanvasGroup.blocksRaycasts = nextAlpha >= 1f;
						element.Behaviour.gameObject.SetActive(nextAlpha > 0f);
						element.RectTransform.anchoredPosition = new Vector2(panel.StartPosition.x + ((1f - nextAlpha) * -50f), panel.StartPosition.y);
					}

					if (nextAlpha <= 0f)
					{
						elementIdList.RemoveAt(i);
						i--;
					}
				}
				else
				{
					elementIdList.RemoveAt(i);
					i--;
				}
			}
		}

		public int AddPanelByScreenPercentage(float topLeftXPerc, float topLeftYPerc, float widthPerc, bool showHeader, string title, object createdBy, int parentPanelId = -1)
		{
			return AddPanel(
				topLeftXPerc * 1000f * 0.01f,
				topLeftYPerc * 1000f * 0.01f,
				widthPerc * 1000f * 0.01f,
				showHeader,
				title,
				createdBy,
				parentPanelId);
		}

		public int AddPanel(float topLeftX, float topLeftY, float width, bool showHeader, string title, object createdBy, int parentPanelId = -1)
		{
			InstantiateUIResult ui = InstantiateUI(ElementType.Panel, "Panel", 0f, 0f);
			ui._rootTransform.sizeDelta = new Vector2(width, 100f);
			ui._rootTransform.localPosition = new Vector3(topLeftX, -topLeftY, 0f);

			DebugUIPanelBehaviour panel = ui._behaviourTransform.GetComponent<DebugUIPanelBehaviour>();
			panel.HeaderVisible = showHeader;
			panel.TitleText = title;
			panel.BackButton.gameObject.SetActive(false);
			panel.CloseButton.gameObject.SetActive(true);
			panel.StartPosition = new Vector2(topLeftX, -topLeftY);
			panel.CanvasGroup.alpha = 0f;
			panel.CanvasGroup.blocksRaycasts = false;

			ui._rootTransform.SetParent(_rootRectTransform, false);
			ui._rootTransform.gameObject.SetActive(false);

			int id = CreateElement<DebugUIPanelBehaviour>(ElementType.Panel, InvalidId, ui._rootTransform, ui._behaviourTransform, createdBy);
			if (showHeader)
			{
				panel.MinimiseButton.onClick.AddListener(() =>
				{
					HidePanel(id, 0f);
					_minimisedPanelId = id;
				});
				panel.BackButton.onClick.AddListener(() => PopPanel(id));
				panel.CloseButton.onClick.AddListener(() => PopPanels(id, 0));
			}

			if (parentPanelId != InvalidId && TryGetElementCopy(parentPanelId, ElementType.Panel, out Element parentElem))
			{
				DebugUIPanelBehaviour parentPanel = parentElem.RectTransform.GetComponentInChildren<DebugUIPanelBehaviour>();
				if (parentPanel.ChildPanelIds == null)
				{
					parentPanel.ChildPanelIds = new List<int>();
				}
				parentPanel.ChildPanelIds.Add(id);
			}

			return id;
		}

		public int AddButton(int panelId, string buttonText, bool interactable, UnityAction<int> onPressAction, object createdBy, int pushPanelId = -1, int showPanelId = -1, string optionalLabel = null, float optionalLabelWidthPerc = 20f)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return InvalidId;
			}

			InstantiateUIResult ui = InstantiateUIWithOptionalLabel(
				ElementType.Button,
				"Button",
				panelElem.RectTransform.sizeDelta.x - (_cellPadding * 2f),
				_cellHeight,
				optionalLabel,
				optionalLabelWidthPerc);

			int id = CreateElement<DebugUIButtonBehaviour>(ElementType.Button, panelId, ui._rootTransform, ui._behaviourTransform, createdBy);
			ConfigureButton(id, buttonText, interactable, onPressAction, pushPanelId, showPanelId);
			((DebugUIPanelBehaviour)panelElem.Behaviour).AddContent(ui._rootTransform);
			return id;
		}

		public int AddRootButton(int panelId, bool interactable, UnityAction<int> onPressAction, object createdBy, int pushPanelId = -1, int showPanelId = -1, string optionalLabel = null, float optionalLabelWidthPerc = 20f)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return InvalidId;
			}

			panelElem.RectTransform.sizeDelta = new Vector2(_rootPanelWidth, _rootPanelHeight);
			InstantiateUIResult ui = InstantiateUIWithOptionalLabel(
				ElementType.RootButton,
				"RootButton",
				panelElem.RectTransform.sizeDelta.x - (_cellPadding * 2f),
				panelElem.RectTransform.sizeDelta.y - (_cellPadding * 2f),
				optionalLabel,
				optionalLabelWidthPerc);

			int id = CreateElement<DebugUIButtonBehaviour>(ElementType.RootButton, panelId, ui._rootTransform, ui._behaviourTransform, createdBy);
			ConfigureButton(id, string.Empty, interactable, onPressAction, pushPanelId, showPanelId);

			DebugUIPanelBehaviour panel = (DebugUIPanelBehaviour)panelElem.Behaviour;
			panel.ImageColour = new Color(0f, 0f, 0f, 0f);
			panel.AddContent(ui._rootTransform);
			return id;
		}

		public void RemoveElement(int elementId)
		{
			if (TryGetElementCopy(elementId, ElementType.Panel, out _))
			{
				PopPanel(elementId);
			}

			if (_elementLookup != null && _elementLookup.TryGetValue(elementId, out Element element))
			{
				if (element.RectTransform != null)
				{
					UnityEngine.Object.Destroy(element.RectTransform.gameObject);
				}
				_elementLookup.Remove(elementId);
			}
		}

		public int RemoveAllElementsCreatedBy(object createdBy)
		{
			List<int> idsToRemove = new List<int>();
			if (_elementLookup != null)
			{
				foreach (KeyValuePair<int, Element> pair in _elementLookup)
				{
					if (pair.Value.CreateBy != null && pair.Value.CreateBy.Target == createdBy)
					{
						idsToRemove.Add(pair.Key);
					}
				}
			}

			for (int i = 0; i < idsToRemove.Count; i++)
			{
				RemoveElement(idsToRemove[i]);
			}

			return idsToRemove.Count;
		}

		public int AddSlider(int panelId, float minValue, float value, float maxValue, int decimalPlaces, UnityAction<int, float> onValueChangeAction, object createdBy, string optionalLabel = null, float optionalLabelWidthPerc = 20f)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return InvalidId;
			}

			InstantiateUIResult ui = InstantiateUIWithOptionalLabel(
				ElementType.Slider,
				"Slider",
				panelElem.RectTransform.sizeDelta.x - (_cellPadding * 2f),
				_cellHeight,
				optionalLabel,
				optionalLabelWidthPerc);

			int id = CreateElement<DebugUISliderBehaviour>(ElementType.Slider, panelId, ui._rootTransform, ui._behaviourTransform, createdBy);
			ConfigureSlider(id, minValue, value, maxValue, decimalPlaces, true, onValueChangeAction);
			((DebugUIPanelBehaviour)panelElem.Behaviour).AddContent(ui._rootTransform);
			return id;
		}

		public int AddLabel(int panelId, string labelText, object createdBy, string optionalLabel = null, float optionalLabelWidthPerc = 20f)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return InvalidId;
			}

			InstantiateUIResult ui = InstantiateUIWithOptionalLabel(
				ElementType.Label,
				"Label",
				panelElem.RectTransform.sizeDelta.x - (_cellPadding * 2f),
				-1f,
				optionalLabel,
				optionalLabelWidthPerc);

			int id = CreateElement<DebugUILabelBehaviour>(ElementType.Label, panelId, ui._rootTransform, ui._behaviourTransform, createdBy);
			ConfigureLabel(id, labelText, true);
			((DebugUIPanelBehaviour)panelElem.Behaviour).AddContent(ui._rootTransform);
			return id;
		}

		public int AddDropdown(int panelId, int optionIndex, List<string> options, UnityAction<int, int> onValueChangeAction, object createdBy, string optionalLabel = null, float optionalLabelWidthPerc = 20f)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return InvalidId;
			}

			InstantiateUIResult ui = InstantiateUIWithOptionalLabel(
				ElementType.Dropdown,
				"Dropdown",
				panelElem.RectTransform.sizeDelta.x - (_cellPadding * 2f),
				_cellHeight,
				optionalLabel,
				optionalLabelWidthPerc);

			int id = CreateElement<DebugUIDropdownBehaviour>(ElementType.Dropdown, panelId, ui._rootTransform, ui._behaviourTransform, createdBy);
			ConfigureDropdown(id, optionIndex, options, onValueChangeAction);
			((DebugUIPanelBehaviour)panelElem.Behaviour).AddContent(ui._rootTransform);
			return id;
		}

		public int AddToggle(int panelId, bool toggled, UnityAction<int, bool> onValueChangeAction, object createdBy, string optionalLabel = null, float optionalLabelWidthPerc = 70f)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return InvalidId;
			}

			InstantiateUIResult ui = InstantiateUIWithOptionalLabel(
				ElementType.Toggle,
				"Toggle",
				panelElem.RectTransform.sizeDelta.x - (_cellPadding * 2f),
				_cellHeight,
				optionalLabel,
				optionalLabelWidthPerc);

			int id = CreateElement<DebugUIToggleBehaviour>(ElementType.Toggle, panelId, ui._rootTransform, ui._behaviourTransform, createdBy);
			ConfigureToggle(id, toggled, onValueChangeAction);
			((DebugUIPanelBehaviour)panelElem.Behaviour).AddContent(ui._rootTransform);
			return id;
		}

		public DebugUIButtonBehaviour GetButton(int id)
		{
			if (TryGetElementCopy(id, ElementType.Button, out Element element) ||
			    TryGetElementCopy(id, ElementType.RootButton, out element))
			{
				return (DebugUIButtonBehaviour)element.Behaviour;
			}
			return null;
		}

		public bool ConfigureButton(int id, string buttonText, bool interactable, UnityAction<int> onPressAction, int pushPanelId = -1, int showPanelId = -1)
		{
			if (!TryGetElementCopy(id, ElementType.Button, out Element element) &&
			    !TryGetElementCopy(id, ElementType.RootButton, out element))
			{
				return false;
			}

			DebugUIButtonBehaviour button = (DebugUIButtonBehaviour)element.Behaviour;
			button.Text = buttonText;
			button.Interactable = interactable;
			button.PushPanelId = pushPanelId;
			button.ShowPanelId = showPanelId;
			button.Button.onClick.RemoveAllListeners();

			if (pushPanelId != InvalidId || showPanelId != InvalidId)
			{
				button.Button.onClick.AddListener(() => ButtonPressed(id));
			}

			if (onPressAction != null)
			{
				button.Button.onClick.AddListener(() =>
				{
					if (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed)
					{
						HideAllPanels();
					}
					onPressAction.Invoke(id);
				});
			}

			return true;
		}

		public bool ConfigureButton(int id, string buttonText, bool interactable)
		{
			if (!TryGetElementCopy(id, ElementType.Button, out Element element) &&
			    !TryGetElementCopy(id, ElementType.RootButton, out element))
			{
				return false;
			}

			DebugUIButtonBehaviour button = (DebugUIButtonBehaviour)element.Behaviour;
			button.Text = buttonText;
			button.Interactable = interactable;
			return true;
		}

		public bool SetButtonInteractable(int id, bool interactable)
		{
			if (TryGetElementCopy(id, ElementType.Button, out Element element))
			{
				if (element.Behaviour is DebugUIButtonBehaviour button)
				{
					button.Interactable = interactable;
					return true;
				}
			}
			return false;
		}

		public bool ConfigureSlider(int id, float minValue, float value, float maxValue, int decimalPlaces, bool interactable, UnityAction<int, float> onValueChangeAction)
		{
			if (!TryGetElementCopy(id, ElementType.Slider, out Element element))
			{
				return false;
			}

			DebugUISliderBehaviour sliderBehaviour = (DebugUISliderBehaviour)element.Behaviour;
			Slider slider = sliderBehaviour.Slider;
			slider.interactable = interactable;
			slider.minValue = minValue;
			slider.maxValue = maxValue;
			slider.value = value;
			sliderBehaviour.SetDecimalPlaces(decimalPlaces);
			sliderBehaviour.MinValueText = minValue;
			sliderBehaviour.MaxValueText = maxValue;
			sliderBehaviour.ValueText = value;
			slider.wholeNumbers = decimalPlaces == 0;
			slider.onValueChanged.RemoveAllListeners();

			if (onValueChangeAction != null)
			{
				slider.onValueChanged.AddListener((float newValue) => onValueChangeAction.Invoke(id, newValue));
			}

			sliderBehaviour.AddListenerToUpdateValueText();
			return true;
		}

		public bool ConfigureSlider(int id, float value)
		{
			if (!TryGetElementCopy(id, ElementType.Slider, out Element element))
			{
				return false;
			}

			DebugUISliderBehaviour sliderBehaviour = (DebugUISliderBehaviour)element.Behaviour;
			sliderBehaviour.Value = value;
			return true;
		}

		public bool ConfigureLabel(int id, string labelText, bool raycastTarget = true)
		{
			if (!TryGetElementCopy(id, ElementType.Label, out Element element))
			{
				return false;
			}

			DebugUILabelBehaviour label = (DebugUILabelBehaviour)element.Behaviour;
			label.Text = labelText;
			label.RaycastTarget = raycastTarget;
			return true;
		}

		public void SetDropdownIndex(int id, int newIndex)
		{
			if (TryGetElementCopy(id, ElementType.Dropdown, out Element element))
			{
				DebugUIDropdownBehaviour dropdown = element.RectTransform.GetComponentInChildren<DebugUIDropdownBehaviour>();
				dropdown.SetIndex(newIndex);
			}
		}

		public bool ConfigureDropdown(int id, int optionIndex, List<string> options, UnityAction<int, int> onValueChangeAction)
		{
			if (!TryGetElementCopy(id, ElementType.Dropdown, out Element element))
			{
				return false;
			}

			DebugUIDropdownBehaviour dropdown = element.RectTransform.GetComponentInChildren<DebugUIDropdownBehaviour>();
			dropdown.Text = options[optionIndex];
			dropdown.Options = options;
			dropdown.TemplateItemHeight = _cellHeight;
			dropdown.SetIndex(optionIndex);
			dropdown.Dropdown.onValueChanged.RemoveAllListeners();

			if (onValueChangeAction != null)
			{
				dropdown.Dropdown.onValueChanged.AddListener((int index) => onValueChangeAction.Invoke(id, index));
			}

			return true;
		}

		public bool ConfigureDropdown(int id, int optionIndex)
		{
			if (!TryGetElementCopy(id, ElementType.Dropdown, out Element element))
			{
				return false;
			}

			DebugUIDropdownBehaviour dropdown = element.RectTransform.GetComponentInChildren<DebugUIDropdownBehaviour>();
			dropdown.Text = dropdown.Options[optionIndex];
			dropdown.SetIndex(optionIndex);
			return true;
		}

		public bool ConfigureToggle(int id, bool toggled, UnityAction<int, bool> onValueChangeAction)
		{
			if (!TryGetElementCopy(id, ElementType.Toggle, out Element element))
			{
				return false;
			}

			DebugUIToggleBehaviour toggle = element.RectTransform.GetComponentInChildren<DebugUIToggleBehaviour>();
			toggle.Toggled = toggled;
			toggle.Toggle.onValueChanged.RemoveAllListeners();

			if (onValueChangeAction != null)
			{
				toggle.Toggle.onValueChanged.AddListener((bool toggledState) => onValueChangeAction.Invoke(id, toggledState));
			}

			return true;
		}

		public bool ConfigureToggle(int id, bool toggled)
		{
			if (!TryGetElementCopy(id, ElementType.Toggle, out Element element))
			{
				return false;
			}

			DebugUIToggleBehaviour toggle = element.RectTransform.GetComponentInChildren<DebugUIToggleBehaviour>();
			toggle.Toggled = toggled;
			return true;
		}

		public float SyncSliderValue(int sliderId, float value)
		{
			if (TryGetElementCopy(sliderId, ElementType.Slider, out Element element))
			{
				DebugUISliderBehaviour slider = element.RectTransform.GetComponentInChildren<DebugUISliderBehaviour>();
				if (slider.ValueNeedsSyncing)
				{
					value = slider.Value;
				}
				else
				{
					slider.Value = value;
				}
				slider.ValueNeedsSyncing = false;
			}
			return value;
		}

		private InstantiateUIResult InstantiateUIWithOptionalLabel(ElementType elementType, string name, float width, float height, string label, float labelWidthPerc)
		{
			if (string.IsNullOrEmpty(label))
			{
				return InstantiateUI(elementType, name, width, height);
			}
			return InstantiateComponentUIWithLabel(elementType, name, width, height, label, labelWidthPerc);
		}

		private InstantiateUIResult InstantiateUI(ElementType elementType, string name, float width, float height)
		{
			RectTransform root = InstantiatePrefab<RectTransform>(_prefabGameObjects[(int)elementType], name);
			LayoutElement layoutElement = root.GetComponent<LayoutElement>();
			if (layoutElement != null)
			{
				layoutElement.minWidth = width;
				layoutElement.minHeight = height;
				layoutElement.preferredWidth = width;
				layoutElement.preferredHeight = height;
			}

			return new InstantiateUIResult
			{
				_rootTransform = root,
				_behaviourTransform = root
			};
		}

		private InstantiateUIResult InstantiateComponentUIWithLabel(ElementType elementType, string name, float width, float height, string label, float labelWidthPerc)
		{
			float usableWidth = width - _horizontalCellSpacing;
			float componentWidth = usableWidth * (100f - labelWidthPerc) * 0.01f;
			float labelWidth = usableWidth * labelWidthPerc * 0.01f;

			RectTransform componentRect = InstantiateUI(elementType, name, componentWidth, height)._rootTransform;
			RectTransform labelRect = InstantiateUI(ElementType.Label, name + "Label", labelWidth, height)._rootTransform;
			RectTransform layoutRect = InstantiateUI(ElementType.HorizontalLayout, name + "HorizontalLayout", width, height)._rootTransform;

			if (componentRect.TryGetComponent<Selectable>(out Selectable selectable) &&
			    layoutRect.TryGetComponent<ProxySelectable>(out ProxySelectable proxy))
			{
				proxy.ForwardToSelectable = selectable;
			}

			labelRect.GetComponent<Text>().text = label;
			labelRect.SetParent(layoutRect, false);
			componentRect.SetParent(layoutRect, false);

			return new InstantiateUIResult
			{
				_rootTransform = layoutRect,
				_behaviourTransform = componentRect
			};
		}

		private GameObject InstantiatePrefab(GameObject prefab, string name)
		{
			GameObject instance = UnityEngine.Object.Instantiate(prefab);
			instance.name = name;
			return instance;
		}

		private T InstantiatePrefab<T>(GameObject prefab, string name)
		{
			return InstantiatePrefab(prefab, name).GetComponent<T>();
		}

		private int CreateElement<T>(ElementType elementType, int panelId, RectTransform rectTransform, RectTransform behaviourTransform, object createdBy)
		{
			int id = GetNextIdAndIncrement();
			MonoBehaviour behaviour = behaviourTransform.GetComponent<T>() as MonoBehaviour;
			Element element = new Element
			{
				Id = id,
				PanelId = panelId,
				ElementType = elementType,
				RectTransform = rectTransform,
				Behaviour = behaviour,
				CreateBy = new WeakReference(createdBy)
			};
			_elementLookup[id] = element;
			return id;
		}

		private bool TryGetElementCopy(int id, ElementType elementType, out Element outElement)
		{
			if (_elementLookup != null && _elementLookup.TryGetValue(id, out Element element) && element.ElementType == elementType)
			{
				outElement = element;
				return true;
			}

			outElement = default;
			return false;
		}

		private bool IsValidId(int id)
		{
			return id != InvalidId;
		}

		private void PushPanel(int panelId, int fromPanelId)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return;
			}

			DebugUIPanelBehaviour panel = (DebugUIPanelBehaviour)panelElem.Behaviour;
			if (panel.StackPanelIds != null)
			{
				if (IsControllerSupported)
				{
					panel.TryFocusFirstChild();
				}
				return;
			}

			if (TryGetElementCopy(fromPanelId, ElementType.Panel, out Element fromElem))
			{
				DebugUIPanelBehaviour fromPanel = (DebugUIPanelBehaviour)fromElem.Behaviour;
				if (fromPanel.StackPanelIds != null && fromPanel.StackPanelIds.Peek() == fromPanelId)
				{
					panel.StackPanelIds = fromPanel.StackPanelIds;
					panel.StackPanelIds.Push(panelId);
					panel.BackButton.gameObject.SetActive(true);
					ShowPanel(panelId, _delayedShowTime);
					HidePanel(fromPanelId, 0f);
				}
			}
			else
			{
				panel.StackPanelIds = new Stack<int>();
				panel.StackPanelIds.Push(panelId);
				panel.BackButton.gameObject.SetActive(false);
				ShowPanel(panelId, 0f);
			}
		}

		private void PopPanel(int panelId)
		{
			if (TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				DebugUIPanelBehaviour panel = (DebugUIPanelBehaviour)panelElem.Behaviour;
				if (panel.StackPanelIds != null)
				{
					if (panel.StackPanelIds.Count >= 2)
					{
						panel.StackPanelIds.Pop();
						ShowPanel(panel.StackPanelIds.Peek(), _delayedShowTime);
					}
					panel.StackPanelIds = null;
				}

				HidePanel(panelId, 0f);
				if (_minimisedPanelId == panelId)
				{
					_minimisedPanelId = InvalidId;
				}
			}
		}

		private void PopAll(int panelId)
		{
			PopPanels(panelId, 0);
		}

		private void PopPanelToFirst(int panelId)
		{
			PopPanels(panelId, 1);
		}

		private void PopPanels(int panelId, int stackCountOffset)
		{
			if (!TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				return;
			}

			DebugUIPanelBehaviour panel = (DebugUIPanelBehaviour)panelElem.Behaviour;
			panel.StackPanelIds.Pop();
			int countToPop = panel.StackPanelIds.Count - stackCountOffset;
			while (countToPop > 0)
			{
				int poppedId = panel.StackPanelIds.Pop();
				if (TryGetElementCopy(poppedId, ElementType.Panel, out Element poppedElem))
				{
					((DebugUIPanelBehaviour)poppedElem.Behaviour).StackPanelIds = null;
				}
				countToPop--;
			}

			if (panel.StackPanelIds.Count > 0)
			{
				ShowPanel(panel.StackPanelIds.Peek(), _delayedShowTime);
			}

			panel.StackPanelIds = null;
			HidePanel(panelId, 0f);
		}

		public void ShowPanel(int panelId, float delayTime = 0f)
		{
			if (panelId == InvalidId)
			{
				return;
			}

			RemoveFromFirstListAndAddToSecond(_hidingPanelIds, _showingPanelIds, panelId, delayTime);
			if (TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				DebugUIPanelBehaviour panel = panelElem.RectTransform.GetComponentInChildren<DebugUIPanelBehaviour>();
				if (IsControllerSupported)
				{
					panel.enabled = true;
				}

				if (panel.ChildPanelIds != null)
				{
					for (int i = 0; i < panel.ChildPanelIds.Count; i++)
					{
						ShowPanel(panel.ChildPanelIds[i], delayTime);
					}
				}

				panel.TryFocusFirstChild();
			}
		}

		public void HidePanel(int panelId, float delayTime = 0f)
		{
			if (panelId == InvalidId)
			{
				return;
			}

			RemoveFromFirstListAndAddToSecond(_showingPanelIds, _hidingPanelIds, panelId, delayTime);
			if (TryGetElementCopy(panelId, ElementType.Panel, out Element panelElem))
			{
				DebugUIPanelBehaviour panel = panelElem.RectTransform.GetComponentInChildren<DebugUIPanelBehaviour>();
				if (IsControllerSupported)
				{
					panel.enabled = false;
				}

				if (panel.ChildPanelIds != null)
				{
					for (int i = 0; i < panel.ChildPanelIds.Count; i++)
					{
						HidePanel(panel.ChildPanelIds[i], delayTime);
					}
				}
			}
		}

		private void RemoveFromFirstListAndAddToSecond(List<DelayedId> firstList, List<DelayedId> secondList, int removeAddId, float delayTime)
		{
			if (firstList != null)
			{
				for (int i = 0; i < firstList.Count; i++)
				{
					if (firstList[i].Id == removeAddId)
					{
						firstList.RemoveAt(i);
						i--;
					}
				}
			}

			if (secondList != null)
			{
				for (int i = 0; i < secondList.Count; i++)
				{
					if (secondList[i].Id == removeAddId)
					{
						return;
					}
				}

				secondList.Add(new DelayedId
				{
					Timer = delayTime,
					Id = removeAddId
				});
			}
		}

		private void ButtonPressed(int id)
		{
			if (!TryGetElementCopy(id, ElementType.Button, out Element element) &&
			    !TryGetElementCopy(id, ElementType.RootButton, out element))
			{
				return;
			}

			DebugUIButtonBehaviour button = element.RectTransform.GetComponentInChildren<DebugUIButtonBehaviour>();
			if (button.PushPanelId != InvalidId)
			{
				PushPanel(button.PushPanelId, element.PanelId);
			}
			if (button.ShowPanelId != InvalidId)
			{
				PushPanel(button.ShowPanelId, InvalidId);
			}
		}

		private void MinimiseButtonPressed(int id)
		{
			HidePanel(id, 0f);
			_minimisedPanelId = id;
		}

		private void BackButtonPressed(int id)
		{
			PopPanel(id);
		}

		private void CloseButtonPressed(int id)
		{
			PopPanels(id, 0);
		}

		private void RootButtonPressed()
		{
			DateTime now = DateTime.UtcNow;
			if ((float)(now - _lastRootButtonPressedTime).TotalMilliseconds < _rootButtonDoubleClickTimeMs)
			{
				_consecutiveRootButtonPressed++;
				if (_consecutiveRootButtonPressed >= 2)
				{
					if (_minimisedPanelId != InvalidId)
					{
						ShowPanel(_minimisedPanelId, 0f);
					}
					else if (_rootPanelId != InvalidId)
					{
						PushPanel(_rootPanelId, InvalidId);
					}
					_minimisedPanelId = InvalidId;
				}
			}
			else
			{
				_consecutiveRootButtonPressed = 0;
			}

			_lastRootButtonPressedTime = now;
		}

		private int GetNextIdAndIncrement()
		{
			return _nextId++;
		}

		private void OnOpacitySliderChange(int elementId, float value)
		{
			_rootCanvasGroup.alpha = value * 0.01f;
		}

		private static MethodInfo GetAddressablesGenericMethod(string methodName, int paramCount)
		{
			Type addressablesType = Type.GetType("UnityEngine.AddressableAssets.Addressables, Unity.Addressables");
			if (addressablesType == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				for (int i = 0; i < assemblies.Length; i++)
				{
					addressablesType = assemblies[i].GetType("UnityEngine.AddressableAssets.Addressables");
					if (addressablesType != null)
					{
						break;
					}
				}
			}

			if (addressablesType == null)
			{
				return null;
			}

			MethodInfo[] methods = addressablesType.GetMethods(BindingFlags.Public | BindingFlags.Static);
			for (int i = 0; i < methods.Length; i++)
			{
				MethodInfo m = methods[i];
				if (m.Name == methodName && m.IsGenericMethodDefinition && m.GetParameters().Length == paramCount)
				{
					return m;
				}
			}

			return null;
		}

		private static bool GetHandleIsDone(object handle)
		{
			PropertyInfo prop = handle.GetType().GetProperty("IsDone", BindingFlags.Public | BindingFlags.Instance);
			return prop != null && (bool)prop.GetValue(handle);
		}

		private static GameObject GetHandleResult(object handle)
		{
			PropertyInfo prop = handle.GetType().GetProperty("Result", BindingFlags.Public | BindingFlags.Instance);
			return prop != null ? prop.GetValue(handle) as GameObject : null;
		}
	}

	public static class UIExtensions
	{
		private static Vector3[] corners = new Vector3[4];

		public static Bounds TransformBoundsTo(this RectTransform source, Transform target)
		{
			if (source == null)
			{
				return default;
			}

			source.GetWorldCorners(corners);
			Matrix4x4 worldToLocal = target.worldToLocalMatrix;

			Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

			for (int i = 0; i < 4; i++)
			{
				Vector3 v = worldToLocal.MultiplyPoint3x4(corners[i]);
				min.x = Mathf.Min(v.x, min.x);
				min.y = Mathf.Min(v.y, min.y);
				min.z = Mathf.Min(v.z, min.z);
				max.x = Mathf.Max(v.x, max.x);
				max.y = Mathf.Max(v.y, max.y);
				max.z = Mathf.Max(v.z, max.z);
			}

			Bounds bounds = new Bounds(min, Vector3.zero);
			bounds.Encapsulate(max);
			return bounds;
		}

		public static float NormalizeScrollDistance(this ScrollRect scrollRect, int axis, float distance)
		{
			RectTransform view = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();
			Rect viewRect = view.rect;
			Bounds viewBounds = new Bounds(viewRect.center, viewRect.size);
			RectTransform content = scrollRect.content;
			Bounds contentBounds = content != null ? content.TransformBoundsTo(view) : default;
			float scrollableSize = contentBounds.size[axis] - viewBounds.size[axis];
			return distance / scrollableSize;
		}

		public static void ScrollToCentre(this ScrollRect scrollRect, RectTransform target)
		{
			RectTransform view = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();
			Rect viewRect = view.rect;
			Bounds targetBounds = target.TransformBoundsTo(view);
			float deltaY = viewRect.center.y - targetBounds.center.y;
			float normalized = scrollRect.verticalNormalizedPosition - scrollRect.NormalizeScrollDistance(1, deltaY);
			scrollRect.verticalNormalizedPosition = Mathf.Clamp(normalized, 0f, 1f);
		}

		public static bool IsTransformADescendentOf(this Transform transform, Transform other)
		{
			while (transform != null)
			{
				if (transform.parent == other)
				{
					return true;
				}
				transform = transform.parent;
			}
			return false;
		}

		public static bool TryFindComponentInParentChain<TComponent>(this GameObject gameObject, out TComponent component)
		{
			Transform current = gameObject.transform;
			while (current != null)
			{
				current = current.parent;
				if (current == null)
				{
					break;
				}
				if (current.TryGetComponent<TComponent>(out TComponent found))
				{
					component = found;
					return true;
				}
			}

			component = default;
			return false;
		}
	}
}
