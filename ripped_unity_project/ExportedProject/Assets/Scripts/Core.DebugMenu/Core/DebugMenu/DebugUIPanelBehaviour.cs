using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugUIPanelBehaviour : MonoBehaviour
	{
		[SerializeField] private Text _title;
		[SerializeField] private Button _minimiseButton;
		[SerializeField] private Button _backButton;
		[SerializeField] private Button _closeButton;
		[SerializeField] private RectTransform _headerRectTransform;
		[SerializeField] private RectTransform _contentRectTransform;
		[SerializeField] private RectTransform _viewportRectTransform;
		[SerializeField] private ScrollRect _scrollRect;
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private Image _image;
		private RectTransform _scrollRectTransform;
		private Vector2 _startPosition = Vector2.zero;

		public string TitleText
		{
			set => _title.text = value;
		}

		public Color ImageColour
		{
			set => _image.color = value;
		}

		public bool HeaderVisible
		{
			set
			{
				_headerRectTransform.gameObject.SetActive(value);
				_scrollRectTransform.offsetMax = new Vector2(_scrollRectTransform.offsetMax.x, value ? -53f : 0f);
			}
		}

		public bool BackButtonInteractable
		{
			set => _backButton.interactable = value;
		}

		public Button MinimiseButton => _minimiseButton;
		public Button BackButton => _backButton;
		public Button CloseButton => _closeButton;
		public CanvasGroup CanvasGroup => _canvasGroup;

		public Vector2 StartPosition
		{
			get => _startPosition;
			set => _startPosition = value;
		}

		public Stack<int> StackPanelIds { get; set; }
		public List<int> ChildPanelIds { get; set; }

		public float ContentHeight => _contentRectTransform.sizeDelta.y;

		private void Awake()
		{
			_scrollRectTransform = _scrollRect.transform as RectTransform;
			_headerRectTransform.offsetMax = new Vector2(-3f, -3f);
			_headerRectTransform.offsetMin = new Vector2(3f, 3f);
			_viewportRectTransform.offsetMax = new Vector2(-3f, -3f);
			_viewportRectTransform.offsetMin = new Vector2(3f, 3f);
		}

		public void AddContent(RectTransform contentRectTransform)
		{
			contentRectTransform.SetParent(_contentRectTransform, false);
		}

		public void TryFocusFirstChild()
		{
			Selectable firstChild = _contentRectTransform.GetComponentInChildren<Selectable>();
			if (firstChild)
			{
				firstChild.enabled = true;
				firstChild.OnSelect(null);
				if (EventSystem.current != null)
				{
					EventSystem.current.SetSelectedGameObject(firstChild.gameObject);
				}
			}
		}

		public void UpdateRootHeightFromContent()
		{
			RectTransform rootRect = (RectTransform)transform;
			float targetHeight = _contentRectTransform.sizeDelta.y - _scrollRectTransform.offsetMax.y + 6f;
			float maxScreenHeight = ((float)Screen.height / (float)Screen.width) * 1000f;
			float anchoredY = rootRect.anchoredPosition.y;
			bool needsScroll = (targetHeight + anchoredY) > maxScreenHeight;
			float clampedHeight = needsScroll ? (maxScreenHeight - anchoredY) : targetHeight;
			rootRect.sizeDelta = new Vector2(rootRect.sizeDelta.x, clampedHeight);
			if (needsScroll != _scrollRect.vertical)
			{
				_scrollRect.vertical = needsScroll;
				if (!needsScroll)
				{
					_contentRectTransform.offsetMax = new Vector2(_contentRectTransform.offsetMax.x, 0f);
				}
			}
		}
	}
}
