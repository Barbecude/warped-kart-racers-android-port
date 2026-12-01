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
using UnityEngine.Experimental.Rendering;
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

namespace Atlas.Definitions
{
	public class EventDefinition : Definition
	{
		public enum EventDuration
		{
			VeryShort = -1,
			Short = 0,
			Medium = 1,
			Long = 2,
		}
		[Serializable]
		public struct Challenge
		{
			public StatCondition StatCondition;
			public bool HideProgressBar;
			public string LongDisplayNameLocKey;
			public string ShortDisplayNameLocKey;
			public string[] ArgsToInject;
			public bool Exists { get => default; }
		}
		[Serializable]
		public struct Modifier
		{
			public AssetManagerAtlasedSpriteRef SpriteRef;
			public string DisplayName;
		}
		public const int ChallengeCount = 3;
		[SerializeField] private string _displayNameLocKey;
		[SerializeField] private DefinitionRef<GameContextDefinition> _gameContextDefinitionRef;
		[SerializeField] private DefinitionRef<MapDefinition> _mapDefinitionRef;
		[SerializeField] private DefinitionRef<IPDefinition> _IPDefinitionRef;
		[SerializeField] private EventDefinition.EventDuration _duration;
		[SerializeField] private DefinitionID _aiKartHandlingDefinition;
		[SerializeField] private DefinitionID _aiDefinition;
		[SerializeField] private DefinitionID _pickupBoxDefinition;
		[SerializeField] private EventDefinition.Challenge _challenge1;
		[SerializeField] private EventDefinition.Challenge _challenge2;
		[SerializeField] private EventDefinition.Challenge _challenge3;
		[SerializeField] private int _numberOfAI;
		[SerializeField] private DefinitionID _aiLoadoutDefinition;
		[SerializeField] private int _playerStartPosition;
		[SerializeField] private bool _skipCountdownSequence;
		[SerializeField] private DefinitionID _ftueID;
		[SerializeField] private MetagameDefinition.XPDifficulty _XPDifficultyOverride;
		[SerializeField] private DefinitionID _pickupLimitsOverride;
		[SerializeField] private DefinitionID _leagueEventID;
		public string DisplayNameLocKey { get => default; }
		public DefinitionRef<GameContextDefinition> GameContextDefinitionRef { get => default; }
		public DefinitionRef<MapDefinition> MapDefinitionRef { get => default; }
		public DefinitionRef<IPDefinition> IPDefinitionRef { get => default; }
		public EventDefinition.EventDuration Duration { get => default; }
		public DefinitionID AIHandlingDefinition { get => default; }
		public DefinitionID AiDefinition { get => default; set { } }
		public DefinitionID PickupBoxDefinition { get => default; }
		public EventDefinition.Challenge Challenge1 { get => default; }
		public EventDefinition.Challenge Challenge2 { get => default; }
		public EventDefinition.Challenge Challenge3 { get => default; }
		public int NumberOfAi { get => default; }
		public DefinitionID EventAiLoadoutDefinition { get => default; }
		public int PlayerStartIndex { get => default; }
		public bool SkipCountdownSequence { get => default; }
		public DefinitionID FtueID { get => default; }
		public MetagameDefinition.XPDifficulty XPDifficultyOverride { get => default; }
		public DefinitionID PickupLimitsOverride { get => default; }
		public DefinitionID LeagueEventDefinitionID { get => default; }
		public ref EventDefinition.Challenge GetChallengeByIndex(int index) { throw new NotImplementedException(); }
		public bool ChallengesExist() { return default; }
	}
}
