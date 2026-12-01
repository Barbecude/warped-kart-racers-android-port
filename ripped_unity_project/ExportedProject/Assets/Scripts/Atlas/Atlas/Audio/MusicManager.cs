using System.Collections.Generic;
using Atlas.Contexts;
using Atlas.Definitions;
using Atlas.Maths;
using Core.Audio;

namespace Atlas.Audio
{
	public class MusicManager
	{
		public enum Mode
		{
			None = 0,
			FrontEnd = 1,
			Race = 2,
			Battle = 3,
		}

		public enum FrontEndMusicType
		{
			None = 0,
			Main = 1,
			Multiplayer = 2,
		}

		private const string MusicPath = "event:/Music/";
		private const string MUSIC_FRONTEND_MUSIC = "PrototypeMusic/RetentionLayer_Music";
		private const string RACE_CONTEXT = "RaceMusic_Context";
		private const string BATTLE_CONTEXT = "BattleMusic_Context";
		private const string FRONTEND_CONTEXT = "RetentionMusic_Context";

		private static readonly FrontEndMusicType[] MultiplayerMusicTypeList;

		private AudioEvent _baseLayerMusicEvent;
		private AudioEvent _frontEndMusicEvent;
		private FrontEndMusicType _setFrontEndMusicType;
		private Stack<FrontEndMusicType> _frontEndMusicTypeHistory;
		private Mode _mode;
		private AtlasAudioManager _audioManager;
		private float _savedBaseLayerContextParam;
		private NiceRandomSelection _multiplayerMusicEventsSelection;
		private FrontEndMusicType _activeMultiplayerMusicType;

		public AtlasAudioManager AudioManager => _audioManager;
		public Mode MusicMode => _mode;

		public void Init(AtlasAudioManager audioManager)
		{
			_audioManager = audioManager;
			_frontEndMusicTypeHistory = new Stack<FrontEndMusicType>();
		}

		public void DeInit()
		{
			_audioManager = null;
			_frontEndMusicTypeHistory?.Clear();
		}

		public void PlayFrontEndMusic()
		{
			PlayFrontEndMusic(FrontEndMusicType.Main);
		}

		public void PlayBaseLayerMusic(MapDefinition mapDefinition)
		{
		}

		public void PlayFrontEndMusic(CampaignDefinition campaignDefinition)
		{
			PlayFrontEndMusic(FrontEndMusicType.Main);
		}

		public void PlayFrontEndMusicForMultiplayer()
		{
			PlayFrontEndMusic(FrontEndMusicType.Multiplayer);
		}

		public void PlayFrontEndMusic(FrontEndMusicType feContext = FrontEndMusicType.Main)
		{
			PlayFrontEndMusic(feContext, false);
		}

		public void PlayFrontEndMusicPush(FrontEndMusicType feContext = FrontEndMusicType.Main)
		{
			PlayFrontEndMusic(feContext, true);
		}

		public void PlayFrontEndMusicPop()
		{
			if (_frontEndMusicTypeHistory != null && _frontEndMusicTypeHistory.Count > 0)
			{
				PlayFrontEndMusic(_frontEndMusicTypeHistory.Pop(), false);
			}
		}

		public void PlayBaseLayerMusic(GameContextBase gameContextBase, string musicEvent, bool useAlternativeIntro)
		{
			PlayBaseLayerMusic(Mode.Race, musicEvent, useAlternativeIntro);
		}

		public void PlayBaseLayerMusic(GameContextDefinition gameContextDefinition, MapDefinition mapDefinition)
		{
		}

		private void PlayFrontEndMusic(FrontEndMusicType musicType, bool pushToStack)
		{
			if (pushToStack && _frontEndMusicTypeHistory != null)
			{
				_frontEndMusicTypeHistory.Push(_setFrontEndMusicType);
			}
			_setFrontEndMusicType = musicType;
			_mode = Mode.FrontEnd;
		}

		private void PlayBaseLayerMusic(Mode mode, string musicEvent, bool useAlternativeIntro)
		{
			_mode = mode;
		}
	}
}
