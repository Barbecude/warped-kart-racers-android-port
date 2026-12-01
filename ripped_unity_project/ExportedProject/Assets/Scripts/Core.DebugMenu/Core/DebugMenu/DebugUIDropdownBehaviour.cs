using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugUIDropdownBehaviour : MonoBehaviour
	{
		[SerializeField] private Dropdown _dropdown;
		[SerializeField] private Text _text;
		[SerializeField] private RectTransform _templateContent;
		[SerializeField] private RectTransform _templateItem;
		private List<string> _options;

		public Dropdown Dropdown => _dropdown;

		public string Text
		{
			set => _text.text = value;
		}

		public List<string> Options
		{
			get => _options;
			set
			{
				_options = value;
				_dropdown.ClearOptions();
				_dropdown.AddOptions(value);
			}
		}

		public float TemplateItemHeight
		{
			set
			{
				_templateItem.sizeDelta = new Vector2(_templateItem.sizeDelta.x, value);
				_templateContent.sizeDelta = new Vector2(_templateContent.sizeDelta.x, value);
			}
		}

		public void SetIndex(int newIndex)
		{
			_dropdown.value = newIndex;
		}
	}
}
