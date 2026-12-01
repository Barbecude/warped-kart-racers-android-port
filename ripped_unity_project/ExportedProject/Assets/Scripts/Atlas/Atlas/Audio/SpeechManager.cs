using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Atlas.Analytics;
using Atlas.Arcade;
using Atlas.Audio;
using Atlas.Contexts;
using Atlas.Debugging;
using Atlas.Definitions;
using Atlas.FrontEnd;
using Atlas.Gameplay;
using Atlas.Gameplay.FTUE;
using Atlas.Gameplay.Kart;
using Atlas.Gameplay.Pickups;
using Atlas.Gameplay.Player;
using Atlas.Gameplay.Usables;
using Atlas.Geometry;
using Atlas.Helpers;
using Atlas.Input;
using Atlas.League;
using Atlas.Lighting;
using Atlas.Maps;
using Atlas.Maths;
using Atlas.Networking;
using Atlas.Rendering;
using Atlas.Save;
using Atlas.Settings;
using Atlas.Stats;
using Atlas.UI;
using Atlas.UI.League;
using Atlas.UI.Screens;
using Cinemachine;
using Code.Atlas.Geometry;
using Core.Actors;
using Core.Analytics;
using Core.Application;
using Core.Assets;
using Core.Audio;
using Core.Cameras;
using Core.Containers;
using Core.Contexts;
using Core.DebugMenu;
using Core.Definitions;
using Core.Environment;
using Core.Input;
using Core.Localisation;
using Core.Networking;
using Core.Scenes;
using Core.Services;
using Core.Settings;
using Core.StateManagement;
using Core.UI2;
using DG.Tweening;
using FMOD;
using FMOD.Studio;
using TMPro;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.Timeline;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using Network = Atlas.Networking.Network;
using NetworkPlayer = Core.Networking.NetworkPlayer;
using ProfilerMarker = Unity.Profiling.ProfilerMarker;
using NetworkEventStanding = Core.Networking.NetworkEventStanding;
using EventInstance = FMOD.Studio.EventInstance;
using Random = Unity.Mathematics.Random;
using Usable = Atlas.Gameplay.Usables.Usable;

namespace Atlas.Audio
{
	public class SpeechManager
	{
		public enum QueueType
		{
			NORMAL = 0,
			INSTANT_CLEARQUEUE = 1,
			INSTANT_KEEP_QUEUE = 2,
			PLAY_NEXT = 3,
			ONLY_IF_QUEUE_EMPTY = 4,
		}
		public class SpeechEvent
		{
			public string _id;
			public float _character;
			public Transform _transform;
			public float _delay;
			public List<SpeechParam> _parameters;
		}
		public const float SpeechFadeTime = 0.25f;
		private AtlasAudioManager _audioManager;
		private AudioEvent _event;
		private SpeechRulesDefinition _speechRulesDefinition;
		private Dictionary<string, SpeechRulesDefinition.SpeechRule> _speechRulesLookup;
		private float _playTimer;
		private bool _isAI;
		private float _fadeTimer;
		private bool _fadeTriggered;
		private List<SpeechManager.SpeechEvent> _queue;
		private Dictionary<string, AudioEvent> _events;
		private bool CanSpeak { get => default; }
		public void Init(AtlasAudioManager manager, SpeechRulesDefinition speechRulesDefinition) { }
		public void Init(AtlasAudioManager manager, SpeechManager other) { }
		public void DeInit() { }
		public void Reset() { }
		public bool TryPlay(KartAudio kart, string id, float character, Transform transform, float delay, string paramName, int val, SpeechManager.QueueType type) { return default; }
		public bool TryPlay(KartAudio kart, string id, float character, Transform transform, float delay, List<SpeechParam> parameters, SpeechManager.QueueType type) { return default; }
		public void Stop() { }
		public void Queue(string id, float character, Transform transform, float delay, List<SpeechParam> parameters) { }
		public void FrontOfQueue(string id, float character, Transform transform, float delay, List<SpeechParam> parameters) { }
		public void ClearQueue() { }
		protected bool CheckSpeechRules(KartAudio kart, string id, List<SpeechParam> parameters, ref SpeechManager.QueueType type) { return default; }
		private void TriggerCurrentVOFadeOut() { }
		private void PrintInfo(SpeechManager.SpeechEvent e, bool playerOnly) { }
		public void Update(float dt) { }
		public bool IsPlaying() { return default; }
	}
}
