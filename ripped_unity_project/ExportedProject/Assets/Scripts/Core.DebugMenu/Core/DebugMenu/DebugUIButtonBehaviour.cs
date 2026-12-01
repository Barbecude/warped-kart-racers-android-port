using System;
using UnityEngine;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugUIButtonBehaviour : MonoBehaviour
	{
		[SerializeField] private Button _button;
		[SerializeField] private Text _text;
		private int _pushPanelId = DebugMenu.InvalidId;
		private int _showPanelId = DebugMenu.InvalidId;

		public Button Button => _button;

		public string Text
		{
			set
			{
				if (_text != null)
				{
					_text.text = value;
				}
			}
		}

		public bool Interactable
		{
			set => _button.interactable = value;
		}

		public int ShowPanelId
		{
			get => _showPanelId;
			set => _showPanelId = value;
		}

		public int PushPanelId
		{
			get => _pushPanelId;
			set => _pushPanelId = value;
		}
	}
}
