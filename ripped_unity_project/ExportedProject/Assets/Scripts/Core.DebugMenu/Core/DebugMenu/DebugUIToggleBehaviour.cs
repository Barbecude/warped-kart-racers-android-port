using UnityEngine;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugUIToggleBehaviour : MonoBehaviour
	{
		[SerializeField] private Toggle _toggle;

		public Toggle Toggle => _toggle;

		public bool Toggled
		{
			get => _toggle.isOn;
			set => _toggle.isOn = value;
		}

		public bool Interactable
		{
			set => _toggle.interactable = value;
		}
	}
}
