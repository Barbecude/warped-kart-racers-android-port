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
	public class FrontEndContextModeSelectState : State<FrontEndContextModeSelectState.ModeSelectStateData, FrontEndContextModeSelectState.ModeSelectTransitionData>
	{
		public class ModeSelectTransitionData : TransitionData
		{
			public EventInfo LastSelectedEventInfo;
			public bool TransitionToLastMode;
			public string PartyInviteRoomCode;
		}
		public class ModeSelectStateData : StateData
		{
			public EventInfo SelectedEventInfo;
			public override void Reset() { }
		}
		private Action<Type, bool, TransitionData> OnExitingModeState;
		private Action<KartLoadout> TryFixLoadout;
		private AtlasUIManager _uiManager;
		private TopBarManager _topBarManager;
		private AtlasDefinitions _atlasDefinitions;
		private FrontEndScene _frontEndScene;
		private ServicesManager _servicesManager;
		private MessageBoxManager _messageBoxManager;
		private SaveManager _saveManager;
		private MatchMakingManager _matchMakingManager;
		private TransitionManager _transitionManager;
		private LeagueManager _leagueManager;
		private LeagueModeUIManager _leagueUIManager;
		private UnityEvent _joinGroupFailed;
		public void Init(DependencyManager dependencyManager, FrontEndScene frontEndScene) { }
		protected override void OnEnter() { }
		protected override void OnUpdate(IUpdateParams updateParams) { }
		protected override void OnExit() { }
		protected override void OnDeInit() { }
		private bool ShowModeSelect() { return default; }
		private bool BackToModeSelect() { return default; }
		private void CheckAndProceedToMultiplayerModeSelect() { }
		private bool MultiplayerModeSelected() { return default; }
		private void CreateRoom() { }
		private void OnCreateRoomFailed(ErrorCode errorCode) { }
		private void ShowPlayWithFriendsJoinScreen() { }
		private void ShowPlayWithFriendsJoinScreen(string roomCode) { }
		private void SetPWFDefaultEventInfo() { }
		private void TryJoinRoom(string roomCode) { }
		private void OnGroupJoined(Group group) { }
		private void OnJoinRoomFailed(ErrorCode errorCode) { }
		private void EndJoinOrCreateGroup() { }
		private void GameTypeSelected(GameType gameType, DefinitionID mode) { }
		private void MoveToLoadoutState() { }
		private void MoveToSingleplayerState() { }
		private void MoveToPlayWithFriendsState() { }
		private bool MoveToSettingsState() { return default; }
		private bool ShowGameCenterOverlay() { return default; }
		private bool CheckAndWarnIfMultiplayerIsUnavailable() { return default; }
		private void RequestMultiplayerConsent() { }
		private void MultiplayerConsentGiven() { }
	}
}
