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

namespace Atlas.Gameplay
{
	public class NetworkResultsUpdater
	{
		private Network _network;
		private ServicesManager _services;
		private GameContextPlayerManager _playerManager;
		private GameContextBase _gameContext;
		private GameContextDefinition _gameContextDefinition;
		private NetworkSessionTime _raceEndedTime;
		private Func<NetworkEventStanding, NetworkEventStanding, bool> _raceComparison;
		private Func<NetworkEventStanding, NetworkEventStanding, bool> _battleComparison;
		private Action<ReadOnlyCollection<NetworkResultsStanding>> ResultsUpdated;
		public Action<NetworkResultsStanding> OnSingleResultUpdated;
		public void AddOnStandingUpdated(uint syncId, Action<NetworkResultsStanding> callback) { OnSingleResultUpdated += callback; }
		public void RemoveOnStandingUpdated(uint syncId, Action<NetworkResultsStanding> callback) { OnSingleResultUpdated -= callback; }
		private int _localPlayerFinishPosition;
		private bool _isGameModeFinished;
		private GameContextPlayer[] _finishedGameContextPlayers;
		private List<uint> _finishedPlayersBySyncId;
		private List<NetworkEventStanding> _resultsCache;
		private List<NetworkResultsStanding> _networkResults;
		private ReadOnlyCollection<NetworkResultsStanding> _networkResultsReadOnly;
		public uint GetStarsAwardedForPosition(int position) { return default; }
		public uint GetStarsAwardedForDnf() { return default; }
		private static bool EventStandingRaceComparison(NetworkEventStanding first, NetworkEventStanding second) { return default; }
		private static bool EventStandingBattleComparison(NetworkEventStanding first, NetworkEventStanding second) { return default; }
		public void Init(DependencyManager dependencyManager, GameContextPlayerManager playerManager, GameContextBase gameContext, GameContextDefinition gameContextDefinition) { }
		public void DeInit() { }
		public int GetLocalPlayerFinishPosition() { return default; }
		public NetworkSessionTime GetRaceEndedTime() { return default; }
		public ReadOnlyCollection<NetworkResultsStanding> GetNetworkResults() { return default; }
		private void SortPlayersByResults(IReadOnlyList<GameContextPlayer> players, List<NetworkEventStanding> eventResults, bool sortAllPlayers) { }
		private void SetResult(int position, NetworkEventStanding result, NetworkPlayer localPlayer, IReadOnlyList<GameContextPlayer> players, bool sortAllPlayers) { }
		private void OnLocalPlayerFinished(List<NetworkEventStanding> standings) { }
		private void OnRemotePlayerFinished(List<NetworkEventStanding> standings) { }
		private void PlayerFinished(List<NetworkEventStanding> standings) { }
		private void OnHostMigrationSynced(NetworkSessionTime _, uint delta) { }
		private void OnLocalPlayerFinishTimeUpdated(List<NetworkEventStanding> standings) { }
		private void OnHostAllFinishDataReceived() { }
		private void OnEventResults(NetworkEventResult results) { }
		private void CallIndividualResults() { }
		private bool IsSinglePlayerRace() { return default; }
		private bool IsLeagueGame() { return default; }
	}
}
