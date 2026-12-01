using UnityEngine;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugUILabelBehaviour : MonoBehaviour
	{
		[SerializeField] private Text _text;

		public string Text
		{
			set => _text.text = value;
		}

		public bool RaycastTarget
		{
			set => _text.raycastTarget = value;
		}
	}
}
