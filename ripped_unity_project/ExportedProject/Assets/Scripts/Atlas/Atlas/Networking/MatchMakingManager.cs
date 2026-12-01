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

namespace Atlas.Networking
{
	public class MatchMakingManager
	{
		public enum MatchType
		{
			Matchmaking = 0,
			GroupCreate = 1,
			GroupJoin = 2,
		}
		public delegate void OnQuit();
		public delegate void OnDeclineToQuit();
		public Action OnSinglePlayerFallback;
		public Action OnLockplayerIntoLobby;
		public Action<GameType, string> OnGameTypeChanged;
		public Action<ErrorCode> OnFatalError;
		public Action<ErrorCode> OnRecoverableError;
		private ServicesManager _services;
		private Network _network;
		private AtlasDefinitions _atlasDefinitions;
		private MessageBoxManager _messageBoxManager;
		private VotingManager _votingManager;
		private ContextManager _contextManager;
		private MPErrorManager _mpErrorManager;
		private SeasonsManager _seasonsManager;
		private UnlockManager _unlockManager;
		private AtlasAnalyticsManager _analyticsManager;
		private SaveManager _saveManager;
		private bool _connecting;
		private bool _delegatesAdded;
		private float _totalMatchMakingTime;
		private float _waitTimeSinceMatchStart;
		private bool _waitingForHostConfig;
		private bool _startingSinglePlayerFallback;
		private float _timeNoMatch;
		private bool _hostConfigConfirmed;
		private float _forceDelayForVoting;
		private bool _lobbyStartVotingTimer;
		private EventInfo _eventInfo;
		private string _msgBoxID;
		private GameType _cachedGameType;
		private bool _ignoreDisconnectCallback;
		public bool IsConnecting { get => default; }
		public bool AlwaysMatchMakeOnEntryToLoadout { get => default; set { } }
		public bool ShouldLockPlayersIntoLobby { get => default; }
		public bool GroupMatchMakingEnabled { get => default; set { } }
		public EventInfo EventInfo { get => default; }
		public void Init(DependencyManager dependencyManager) { }
		public void StartMatchMaking(EventInfo eventInfo) { }
		public void FindCreateMatch(EventInfo eventInfo, MatchMakingManager.MatchType matchType, string roomCode) { }
		private FindPublicMatchParams SetupPublicMatch() { return default; }
		public void CreatePrivateMatch() { }
		public void FindPublicMatchWithGroup() { }
		private void HandleException(Exception ex, bool showMessage, bool resetState) { }
		public void AddDelegates() { }
		private void RemoveDelegates() { }
		public void Reset() { }
		public void Quit(MatchMakingManager.OnQuit onQuit, MatchMakingManager.OnDeclineToQuit onDeclineToQuit) { }
		public bool IsMatchMakingOrInGroup() { return default; }
		public bool IsMatchMaking() { return default; }
		public bool IsInGroup() { return default; }
		public bool IsGroupLeader() { return default; }
		public void LeaveMatch() { }
		public void LeaveGroup() { }
		public void SetVisuals() { }
		public void SetEventInfo(EventInfo eventInfo) { }
		public bool IsGroupPlayerAbleToBeginMatch(in NetworkLobbyPlayerData networkLobbyPlayerData) { return default; }
		private void OnMatchStarted(Match match) { }
		private void OnSessionPlayerConnected(Player player) { }
		private void OnSessionPlayerDisconnected(Player player) { }
		private void OnDisconnected(DisconnectCause cause) { }
		private void OnMatchQueueLeft(MatchQueueLeftReason reason) { }
		private void OnAllPlayersReadyHostConfigValid(NetworkHostConfig hostConfig) { }
		public void Update(IUpdateParams updateParams) { }
		private void OnVoteStarted(NetworkVoteStart networkVoteStart) { }
		private void OnHostMigrationCompleted() { }
		private void OnHostMigrationStateReceived(NetworkMigrationState state) { }
		private void SetHostConfig(int totalPlayers) { }
		private void OnConnectionError() { }
		private void FireAnalytics(int reasonCode) { }
		private static void GetMatchMakingErrorInfo(ServicesException servicesException, out string outTitleLocKey, out string outBodyLocKey, out bool outIsFatalError, out ErrorCode outErrorCode) { outTitleLocKey = default; outBodyLocKey = default; outIsFatalError = default; outErrorCode = default; }
	}
}
