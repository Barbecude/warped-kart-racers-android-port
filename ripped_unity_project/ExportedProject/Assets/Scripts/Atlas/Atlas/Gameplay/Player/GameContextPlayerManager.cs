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

namespace Atlas.Gameplay.Player
{
	public class GameContextPlayerManager
	{
		private ActorManager _actorManager;
		private GameContextBase _gameContext;
		private Network _network;
		private GameContextPlayer[] _players;
		private PlayerRankingPair[] _playerRanking;
		private List<GameContextPlayer> _humanPlayers;
		private List<GameContextPlayer> _aiPlayers;
		private Func<PlayerRankingPair, PlayerRankingPair, bool> _comparisonFunc;
		private bool _eventCompleted;
		private AtlasAudioManager _audioManager;
		private GameContextPlayerEvents.UsablePickedUpDelegate OnUsablePickedUp;
		private GameContextPlayerEvents.PlayerDelegate OnUsablePickupCancelled;
		private GameContextPlayerEvents.UsableActionDelegate OnUsableAttached;
		private GameContextPlayerEvents.UsableActionDetachDelegate OnUsableDetached;
		private GameContextPlayerEvents.UsableActionDelegate OnUsableUsed;
		private GameContextPlayerEvents.PlayerDelegate OnBeforeRespawn;
		private GameContextPlayerEvents.PlayerDriftButtonStateDelegate OnDriftButtonStateChanged;
		private GameContextPlayerEvents.UsableHitPlayerDelegate OnUsableHitPlayer;
		private GameContextPlayerEvents.UsableHitShieldDelegate OnUsableHitShield;
		private GameContextPlayerEvents.UsableHoppedOverDelegate OnUsableHoppedOver;
		private GameContextPlayerEvents.SplatDelegate PlaySplat;
		private GameContextPlayerEvents.SplatDelegate StopSplat;
		public IList<GameContextPlayer> Players { get => default; }
		public IReadOnlyList<GameContextPlayer> PlayersReadOnly { get => default; }
		public List<GameContextPlayer> AIPlayers { get => default; }
		public void FireOnUsablePickedUp(GameContextPlayer player, int shuffleTimeMs) { }
		public void FireOnUsablePickedUpCancelled(GameContextPlayer player) { }
		public void FireOnUsableShuffleCancelled(GameContextPlayer player) => FireOnUsablePickedUpCancelled(player);
		public void FireOnUsableAttached(GameContextPlayer player, UsableDefinition usable, int usesRemaining) { }
		public void FireOnUsableDetached(GameContextPlayer player, UsableDefinition usable, int usesRemaining, bool immediate) { }
		public void FireOnUsableUsed(GameContextPlayer player, UsableDefinition usable, int usesRemaining) { }
		public void FireOnBeforeRespawn(GameContextPlayer player) { }
		public void FireOnDriftButtonStateChanged(GameContextPlayer player, bool buttonState) { }
		public void FireOnUsableHitPlayer(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition projectile) { }
		public void FireOnUsableHitShield(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition usable, UsableDefinition shieldDefinition) { }
		public void FireOnUsableHoppedOver(GameContextPlayer gameContextPlayer, UsableType usableType) { }
		public void InvokePlaySplat(string id, bool loop) { }
		public void InvokeStopSplat(string id) { }
		public void Init(List<KartComposite> kartComposites, ActorManager actorManager, MapBehaviour mapBehaviour, GameContextBase gameContext, Network network) { }
		public GameContextPlayer GetPlayerFromKartComposite(KartComposite kartComposite) { return default; }
		public void Update() { }
		public void DeInit() { }
		public GameContextPlayer GetNthPlacedPlayer(int placement) { return default; }
		public GameContextPlayer GetLocalGameContextPlayer() { return default; }
		private void OnRemotePlayerFinished(List<NetworkEventStanding> standings) { }
		private void OnEventResults(NetworkEventResult results) { }
		private void SortPlayers() { }
		public int GetAIPlacement(GameContextPlayer player) { return default; }
		public GameContextPlayer GetNthPlacedAI(int placement) { return default; }
		public GameContextPlayer GetLastHumanPlayer() { return default; }
		public GameContextPlayer GetLocalHumanPlayer() { return default; }
		private void UpdatePlayerTypeArrays() { }
		public void GetHigherAndLowerPositionedPlayers(GameContextPlayer localPlayer, int higher, int lower, List<GameContextPlayer> playersInRange) { }
		private int GetPlacementIndex(GameContextPlayer player) { return default; }
		private void OnGameModeStarted(NetworkGameMode gameMode) { }
		private void SetStartTime(NetworkSessionTime time) { }
	}
}
