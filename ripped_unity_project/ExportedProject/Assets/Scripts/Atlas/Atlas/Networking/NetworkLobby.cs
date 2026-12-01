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

namespace Atlas.Networking
{
	public class NetworkLobby
	{
		public Action<NetworkLobbyPlayerData> OnRemotePlayerVisualsUpdated;
		public Action<NetworkHostConfig> OnHostConfigReceived;
		public Action<NetworkHostConfig> OnHostConfigReceivedMatchStarted;
		public Action<NetworkHostConfig> OnAllPlayersReadyHostConfigValid;
		private ServicesManager _services;
		private NetworkHostConfig _hostConfig;
		private NetworkLobbySessionData _sessionData;
		private bool _clearNextFrame;
		private bool _singlePlayerFallback;
		private GameType _lobbyGameType;
		private Network _parent;
		private bool _updateHostSessionDataOnUpdate;
		private bool _hasValidHostConfig;
		private bool _calledReady;
		private bool _ownSessionDataHasSize;
		private Player? _cachedServicesPlayer;
		private bool _matchStarted;
		public FixedString64Bytes LastSessionId { get => default; set { } }
		public bool HasMatchStarted { get => default; }
		public List<NetworkLobbyPlayerData> RemotePlayers { get => default; set { } }
		public NetworkLobbyPlayerData LocalPlayer { get => default; set { } }
		public List<NetworkPlayer> AiPlayers { get => default; set { } }
		public void Init(DependencyManager dependencyManager, Network parent) { }
		public void DeInit() { }
		public void Update() { }
		public void Clear(bool continuation) { }
		public void EnableSinglePlayerFallback(bool enable) { }
		public bool IsSinglePlayerFallbackEnabled() { return default; }
		public bool IsHostConfigValid() { return default; }
		public NetworkHostConfig GetHostConfig() { return default; }
		public void SetHostConfig(NetworkHostConfig networkHostConfig) { }
		public void SetLocalPlayerVisuals(NetworkLoadout loadOut) { }
		public NetworkLoadout GetLoadoutFromSyncId(uint syncId) { return default; }
		public List<NetworkPlayer> GetNetworkPlayerList() { return default; }
		private void GenerateFallbackSyncIds() { }
		public GameType GetLobbyGameType() { return default; }
		public void SetLobbyGameType(GameType type) { }
		public void SetAi(int amountOfAi, bool isHost) { }
		public void SetLocalPlayerInLobby(bool isInLobby) { }
		public bool AllPlayersInLobby() { return default; }
		public void SetLocalPlayer(Player? player) { }
		private string FormatDisplayName(string name) { return default; }
		private void OnMatchStarted(Match match) { }
		private NetworkPlayer SetNetworkPlayerOnLobbyData(Player player) { return default; }
		private void OnSessionPlayerConnected(Player player) { }
		private void OnSessionPlayerDisconnected(Player player) { }
		private void OnSessionPlayerActive(Player player) { }
		private void OnGroupLeaderChanged(Player _) { }
		private void OnSessionPlayerInactive(Player player) { }
		private void OnSessionOtherPlayerDataUpdated(Player player) { }
		private void VerifyOwnSessionData() { }
		private void ForceUpdateCachedPlayer() { }
		private void OnPlayerAuthenticated(Player player) { }
		private void OnLocalPlayerAuthenticated(Player player) { }
		private void OnSessionJoined() { }
		private void SetLocalPlayerReady(bool ready) { }
		public void ResetReady() { }
		private void OnMatchLeft() { }
	}
}
