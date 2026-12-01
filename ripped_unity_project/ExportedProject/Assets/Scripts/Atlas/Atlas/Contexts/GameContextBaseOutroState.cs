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

namespace Atlas.Contexts
{
	public class GameContextBaseOutroState : State
	{
		private GameContextBase _gameContextBase;
		private bool _showPoints;
		private bool _showTimer;
		private AtlasUIManager _uiManager;
		private MusicManager _musicManager;
		private AtlasAudioManager _audioManager;
		private AtlasStats _atlasStats;
		private SaveManager _saveManager;
		private AchievementManager _achievementManager;
		private AtlasDefinitions _atlasDefinitions;
		private NetworkResultsUpdater _resultsUpdater;
		private StateMachine _stateMachine;
		private Network _network;
		private OutroSequenceBeginRoundCompleteState _beginRoundCompleteState;
		private OutroSequenceShowPlacementsState _showPlacementsState;
		private OutroSequenceEndGameState _endGameState;
		private bool _isArcadeEvent;
		public bool ShowPoints { get => default; set { } }
		public bool ShowTimer { get => default; set { } }
		public bool IsArcadeEvent { get => default; set { } }
		public StateMachine StateMachine { get => default; }
		public OutroSequenceBeginRoundCompleteState BeginRoundCompleteState { get => default; }
		public OutroSequenceShowPlacementsState ShowPlacementsState { get => default; }
		public void Init(GameContextBase gameContextBase, NetworkResultsUpdater resultsUpdater, KartFollowCamera kartFollowCamera, DependencyManager dependencyManager) { }
		private void OnGameModeUpdated(NetworkGameMode networkGameMode) { }
		private void OnLocalPlayerFinished(List<NetworkEventStanding> standings) { }
		protected override void OnEnter() { }
		protected override void OnUpdate(IUpdateParams updateParams) { }
		protected override void OnFixedUpdate(IUpdateParams updateParams) { }
		protected override void OnExit() { }
		protected override void OnDeInit() { }
		private void TransitionToBeginRoundCompleteState() { }
		private void TransitionToShowPlacementState() { }
	}
}
