using System.Collections.Generic;
using Atlas.Definitions;
using Core.Audio;
using Core.UI2;

namespace Atlas.Audio
{
	public class UIAudio
	{
		private const string VOEventName = "event:/VO/FRONT_END";
		private const string DOTweenScaleUpEventName = "event:/UI/PopAnimMulti";
		private const string DOTweenScaleDownEventName = "event:/UI/Front_End/Dotween_ScaleDown";
		private const string DOTweenDropInEventName = "event:/UI/Front_End/Dotween_DropIn";
		private const string DOTweenSlideInEventName = "event:/UI/Front_End/Dotween_SlideIn";
		private const string DOTweenSlideOutEventName = "event:/UI/Front_End/Dotween_SlideOut";
		private const string DOTweenSqueezeEventName = "event:/UI/Front_End/Dotween_Squeeze";
		private const string DOTweenShakeEventName = "event:/UI/Front_End/Dotween_Shake";
		private const string DOTweenWiggleEventName = "event:/UI/Front_End/Dotween_Shake";
		private const string DOTweenSwingEventName = "event:/UI/Front_End/Dotween_ScaleDownWhoosh";

		private static UIAudio _instance;
		private string _selectedCharacter;
		private int _selectedCharacterId;
		private Dictionary<string, AudioEvent> _events;

		public void Init(AtlasAudioManager audioManager)
		{
			_instance = this;
			_events = new Dictionary<string, AudioEvent>();
		}

		public void Init(AtlasDefinitions definitions)
		{
			_instance = this;
			_events = new Dictionary<string, AudioEvent>();
		}

		public void DeInit()
		{
			_events?.Clear();
			_events = null;
			if (_instance == this)
			{
				_instance = null;
			}
		}

		public void DeInitEditor()
		{
			DeInit();
		}

		private void OnTweenPhaseStarted(UITweenPhase phase, bool muteAudio)
		{
		}

		public static void Play(string name)
		{
		}

		public static bool IsPlaying(string name)
		{
			return false;
		}
	}
}
