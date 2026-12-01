using UnityEngine;
using UnityEngine.EventSystems;

namespace Core.Input
{
	public struct ControllerMapping
	{
		public RemappableControllerButton OriginalButton;
		public RemappableControllerButton ChosenButton;
	}

	public class GlyphEventData : BaseEventData
	{
		public GlyphEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
		}
	}

	internal struct LayerInfo
	{
		public GameObject CurrentSelection { get; set; }
		public bool IsDisabled { get; set; }
		public bool IsExclusive { get; set; }
	}
}
