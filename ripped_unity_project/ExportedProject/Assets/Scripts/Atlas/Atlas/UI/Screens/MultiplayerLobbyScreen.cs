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

namespace Atlas.UI.Screens
{
	public class MultiplayerLobbyScreen : AtlasScreen<MultiplayerLobbyScreenBehaviour, MultiplayerLobbyScreen.TransitionData>
	{
		public delegate void ButtonPressed();
		public delegate bool NextPressed();
		public enum LobbyState
		{
			None = 0,
			MatchMaking = 1,
			PreGameGroup = 2,
			StartingMatch = 3,
		}
		public class TransitionData : UIScreenParameters
		{
			public EventInfo EventInfo;
			public UnityEvent<bool> ConnectingEvent;
			public MultiplayerLobbyScreen.ButtonPressed ChangeLoadoutSelected;
			public TopBarManager.TopBarDelegate.ButtonPressed NextPressed;
		}
		[Serializable]
		public struct KartTimePairing
		{
			public int Index;
			public float SpawnTime;
		}
		private const int LobbySettingsScreenLayer = 5;
		private static readonly DefinitionID FTUEStage_ID;
		private static readonly DefinitionID FTUEStage_PWF_ID;
		private Network _network;
		private ServicesManager _servicesManager;
		private LocalisationManager _localisationManager;
		private MatchMakingManager _matchMakingManager;
		private List<MultiplayerLobbyScreen.KartTimePairing> _kartSpawnTimes;
		private GenericFrontEndSubsceneBehaviour _genericFrontEndSubsceneBehaviour;
		private List<LobbyPlayer> _lobbyPlayers;
		private readonly List<uint> _triggeredPlayerAnimations;
		private bool _hasUpdatedSubscene;
		private bool _enteredLockedState;
		private int _cachedPlayerCount;
		private MultiplayerLobbyScreen.LobbyState _cachedLobbyState;
		private bool _hasBegunMM;
		private FrontEndScene _frontEndScene;
		protected override void OnBeforeEnter() { }
		protected override void OnBeforeExit() { }
		protected override void OnAfterExit() { }
		protected override void OnUpdate(float dt) { }
		public void SetConnecting(bool enabled) { }
		private void UpdateState(float dt) { }
		public void ClearLobby(bool hideKarts) { }
		public void AddOrUpdateLobbyPlayer(uint id, string name, NetworkLoadout loadout, bool isLocalPlayer, bool isGroupLeader, bool isAway) { }
		private void SetStatusTextFromState() { }
		private void UpdateAllLobbyPlayers(bool forceAbleToBeginStatus) { }
		private void CheckInvalidPlayers() { }
		private bool IsLoadoutValid(NetworkLoadout loadout) { return default; }
		public void RemoveLobbyPlayer(uint id) { }
		private int GetLobbyPlayerIndex(uint id) { return default; }
		private void OnLockPlayersIntoLobby() { }
		private void StartPortalling(float startTime) { }
		private void UpdateSpawnTimes(float localTime) { }
		private void CloseLobbySettingsScreen() { }
		private void OnLobbySettingsButtonPressed() { }
		private void OnRequestCloseLobbySettingsScreen() { }
		private void OnLobbySettingsScreenFinishedExiting() { }
		private void SetPlayerCountText() { }
		private void OnGroupLeaderChangedJoined(Player player) { }
		private void SetHostOptionsVisuals(bool locked) { }
	}
}
