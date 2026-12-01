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
	public class Network
	{
		public delegate void SessionChangeDelegate(NetworkSession session);
		private ServicesManager _services;
		private NetworkSession _session;
		private NetworkLobby _networkLobby;
		private PauseManager _pauseManager;
		private AtlasQualitySettings _atlasQualitySettings;
		private Player _player;
		private bool _isSinglePlayer;
		private Network.SessionChangeDelegate SessionCreated;
		private Network.SessionChangeDelegate SessionDestroyed;
		private static readonly ProfilerMarker _updateProfilerMarker;
		private static readonly ProfilerMarker _lateUpdateProfilerMarker;
		private NetworkSessionTime _migrationResumeTime;
		public bool IsSinglePlayer { get => default; }
		public bool IsMultiplayer => !IsSinglePlayer;
		public NetworkSession Session => GetSession();
		public uint LocalPlayerSyncId { get => default; }
		public bool IsInited { get => default; set { } }
		public void Init(DependencyManager dependencyManager) { }
		public void DeInit() { }
		public void EarlyUpdate() { }
		public void Update(IUpdateParams updateParams) { }
		public void LateUpdate() { }
		public NetworkSession GetSession() { return default; }
		public NetworkLobby Lobby() { return default; }
		public FixedString64Bytes GetLastSessionId() { return default; }
		public void EndSession() { }
		public bool IsSessionHost() { return default; }
		private void OnMatchStarted(Match match) { }
		public void OnSinglePlayerRequested(int numberOfAi) { }
		public void OnSinglePlayerFallBackRequested(NetworkHostConfig config) { }
		private void OnAuthenticated(Player player) { }
		private void OnHostChanged(Player player) { }
		private void OnHostMigrationSynced(NetworkSessionTime resumeTime, uint delta) { }
		public void StartDebugHostMigration() { }
		public void EndDebugHostMigration() { }
		private void Disconnect() { }
	}
}
