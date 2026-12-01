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
	public class GameContextDefinition : Definition
	{
		[SerializeField] private string _displayName;
		[SerializeField] private string _displayNameLocKey;
		[SerializeField] private string _gameContextName;
		[SerializeField] private DefinitionRef<MapDefinition>[] _mapDefinitionsList;
		[SerializeField] private DefinitionID _followCameraConfigID;
		[SerializeField] private int _veryShortDuration;
		[SerializeField] private int _shortDuration;
		[SerializeField] private int _mediumDuration;
		[SerializeField] private int _longDuration;
		[SerializeField] private AssetManagerAtlasedSpriteRef _iconSpriteRef;
		[SerializeField] private int[] _finishingPositionStarsAwarded;
		[SerializeField] private int _dnfFinishingPositionStarsAwarded;
		[SerializeField] private float _usableShuffleDuration;
		[SerializeField] private float _frenzyDuration;
		[SerializeField] private int _frenzyScoreMultiplier;
		[SerializeField] private float _transitionOutRespawnTime;
		[SerializeField] private float _exitPortalDelayRespawnTime;
		[SerializeField] private float _exitPortalInvulnTime;
		public string DisplayName { get => default; }
		public string DisplayNameLocKey { get => default; }
		public string GameContextName { get => default; }
		public DefinitionRef<MapDefinition>[] MapDefinitionsList { get => default; }
		public DefinitionID FollowCameraConfigID { get => default; }
		public int VeryShortDuration { get => default; }
		public int ShortDuration { get => default; }
		public int MediumDuration { get => default; }
		public int LongDuration { get => default; }
		public AssetManagerAtlasedSpriteRef IconSpriteRef { get => default; }
		public int[] FinishingPositionStarsAwarded { get => default; }
		public int DnfFinishingPositionStarsAwarded { get => default; }
		public int UsableShuffleDuration { get => default; }
		public int FrenzyDuration { get => default; }
		public int FrenzyScoreMultiplier { get => default; }
		public float TransitionOutRespawnTime { get => default; }
		public float ExitPortalDelayRespawnTime { get => default; }
		public float ExitPortalInvulnTime { get => default; }
		public List<SceneInfo> GenerateListOfAllSceneInfos(List<MapDefinition> mapDefinitions) { return default; }
	}
}
