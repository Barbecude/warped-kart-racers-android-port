using System.Collections.Generic;
using Atlas.Definitions;
using Atlas.Gameplay.Player;
using Atlas.Settings;
using Core.Audio;
using FMOD;
using FMOD.Studio;

namespace Atlas.Audio
{
	public class AtlasAudioManager : AudioManager
	{
		public enum MODE
		{
			FrontEnd = 0,
			Race = 1,
			Battle = 2,
		}

		public const string SpeechRulesDefinitionDefaultID = "SpeechRulesDefinitionDefault";

		private MusicManager _musicManager;
		private SpeechManager _speechManager;
		private SpeechManager _aiSpeechManager;
		private WeaponAudioManager _weaponManager;
		private AtlasDefinitions _atlasDefinitions;
		private KartAudio _playerKartAudio;
		private MODE _mode;
		private int _lapCounter;
		private int _maxLaps;
		private AudioMapBehaviour _mapBehaviour;
		private GameContextPlayer[] _players;
		private float _collisionTimer;
		private float _overtakeTimer;
		private EventInstance _pauseSnapshot;
		private AtlasQualitySettings _qualitySettings;
		private float _aiSpeechCooldown;
		private float _mapTimer;
		private bool _raceOver;
		private AudioEvent _audioManagerEvent;
		private AudioEvent _culturePodAlert;
		private AudioEvent _countdownEvent;
		private AudioEvent _pauseSound;
		private AudioEvent _battleLastTenSeconds;
		private SpeechRulesDefinition _speechRulesDefinition;
		private bool _fullEngine;
		private bool _terrain;
		private bool _voiceOver;
		private bool _aiVoiceOver;
		private bool _aiEngines;
		private bool _collisions;
		private bool _reverbs;
		private bool _ambiences;
		private bool _weapons;
		private bool _sos;
		private bool _mapSounds;
		private float _sfxVolume;
		private int _battleTimeRemaining;
		private int _cachedOutput;
		private List<AudioTrigger> _crowds;

		public KartAudio PlayerKart => _playerKartAudio;
		public WeaponAudioManager WeaponManager => _weaponManager;
		public bool Quality_FullEngine => _fullEngine;
		public bool Quality_Terrain => _terrain;

		public void Init() { }
		public void SetMusicVolume(float volume) { }
		public void SetSfxVolume(float volume) { _sfxVolume = volume; }
		public void SetVOVolume(float volume) { }
		public void SpeakBoostPad(KartAudio kart, float incline) { }
		public void SpeakHitOtherKart(KartAudio kart) { }
		public void SpeakHitOtherKartTurd(KartAudio kart) { }
		public void SpeakIncoming(KartAudio kart) { }
		public void SpeakPickupUsable(KartAudio kart) { }
		public void SpeakSneer(KartAudio kart) { }
		public void SpeakThrowProjectile(KartAudio kart) { }
	}
}
