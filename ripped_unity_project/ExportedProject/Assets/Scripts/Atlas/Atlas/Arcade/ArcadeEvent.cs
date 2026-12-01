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

namespace Atlas.Arcade
{
	public abstract class ArcadeEvent
	{
		private const int FinishEventAferTimeMs = 300000;
		protected GameContextBase _gameContextBase;
		protected AtlasDefinitions _atlasDefinitions;
		protected NetworkSession _networkSession;
		protected AtlasPoolCreator _poolCreator;
		protected SaveManager _saveManager;
		protected AtlasStats _atlasStats;
		protected ArcadeModeDefinition _modeDefinition;
		protected ArcadeEventDefinition _eventDefinition;
		protected ArcadeEventMetagameData _eventMetagameData;
		protected GameContextPlayer _localPlayer;
		protected GameInProgressScreen _inProgressScreen;
		protected GameInProgressScreenBehaviour _inProgressScreenBehaviour;
		private int _score;
		private string _bestResultString;
		private StringBuilder _reusableStringBuilder;
		private ArcadeEventDefinition.Medal _lastMedal;
		private bool _eventRunning;
		private bool _eventEnded;
		private bool _eventEndedWithTimeOut;
		private bool _userExit;
		private AudioEvent _medalThresholdEvent;
		public ArcadeModeDefinition ModeDefinition { get => default; }
		public ArcadeEventMetagameData EventMetagameData { get => default; }
		public ArcadeEventMetagameData MetagameData { get => EventMetagameData; }
		public ArcadeEventDefinition EventDefinition { get => default; }
		public bool DisablePickupBoxes { get => default; }
		public int Score { get => default; }
		public bool EventRunning { get => default; }
		public bool EventEnded { get => default; }
		public bool EventEndedWithTimeOut { get => default; }
		public abstract GameType GameType { get; }
		public void Init(DefinitionID mapId, GameContextBase gameContextBase, AtlasDefinitions atlasDefinitions, NetworkSession networkSession, AtlasPoolCreator poolCreator, SaveManager saveManager, AtlasStats statsManager) { }
		public void PostInit(GameContextPlayer localPlayer, GameContextBaseOutroState outroState) { }
		public void InitPools(Transform poolRoot) { }
		public void DeInit() { }
		public void Update(float dt) { }
		public void LateUpdate(float dt) { }
		public int TimeMsInProgress() { return default; }
		public static int GetFakeFinishPositionForMedal(ArcadeEventDefinition.Medal medal) { return default; }
		private void LogVerbose(string message) { }
		protected void IncrementScore() { }
		protected void SetScore(int value) { }
		public void InProgressStateStartFirstUpdate() { }
		public void UserExitRequested() { }
		public void UsableUsed(GameContextPlayer player, UsableDefinition usable, int usesRemaining) { }
		public void UsableHitPlayer(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition usable) { }
		public void FindAndInitBehaviours(MapDefinition mapDefinition, AddressablesSceneLoader sceneLoader) { }
		public void PostSetupGameContextScreen(GameInProgressScreen screen, GameInProgressScreenBehaviour behaviour) { }
		public virtual List<SceneInfo> GetAdditionalScenesToLoad() { return default; }
		protected void EndEvent(bool timedOut) { }
		protected virtual void OnInit() { }
		protected virtual void OnInitPools(Transform poolRoot) { }
		protected virtual void OnDeInit() { }
		protected virtual void OnUpdate(float dt) { }
		protected virtual void OnLateUpdate(float dt) { }
		protected virtual void OnInProgressStateStartFirstUpdate() { }
		protected virtual void OnUsableUsed(GameContextPlayer player, UsableDefinition usable, int usesRemaining) { }
		protected virtual void OnUsableHitPlayer(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition usable) { }
		protected virtual void OnFindAndInitBehaviours(MapDefinition mapDefinition, AddressablesSceneLoader sceneLoader) { }
		protected abstract void RecordStats();
		protected abstract int GetMaxScore();
		protected virtual int GetVisualScore() { return default; }
		public static ArcadeEvent InstantiateEvent(GameType gameType) { return default; }
		public static bool IsArcadeGameType(GameType gameType) { return default; }
	}
	public abstract class ArcadeEvent<T> : ArcadeEvent
	{
		protected T EventDefinition { get => default; }
	}
}
