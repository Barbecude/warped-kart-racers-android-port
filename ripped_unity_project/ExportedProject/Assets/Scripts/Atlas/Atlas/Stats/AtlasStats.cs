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

namespace Atlas.Stats
{
	public class AtlasStats
	{
		public enum TrackingState
		{
			None = 0,
			BaseLayerInProgress = 1,
			BaseLayerOutro = 2,
		}
		private StatsManager _statsManager;
		private KartComposite _trackKartComposite;
		private RaceGameContext _raceGameContext;
		private int _trackedFixedUpdateCount;
		private Vector3 _lastPosition;
		private float _distanceTravelledDrifting;
		private float _distanceTravelledGliding;
		private float _distanceTravelledBoosting;
		private float _distanceTravelledOffRoadBoosting;
		private float _distanceTravelledHopping;
		private List<StringID> _shortcutsCompletedThisLap;
		private int _highestLapThisRace;
		private bool _respawnedThisLap;
		private bool _isTracking;
		private AtlasStats.TrackingState _currentTrackingState;
		private bool _hopping;
		private bool _inited;
		private static readonly Stat[] RaceStats;
		private static readonly Stat[] BattleStats;
		public StatsManager StatsManager { get => default; }
		public bool IsInited { get => default; }
		public void Init() { }
		public void DeInit() { }
		public void EnableTracking(bool enable) { }
		public void SetTrackingMode(AtlasStats.TrackingState state) { }
		public void StartGameContextKartTracking(KartComposite kartComposite, GameContextBase gameContextBase, bool resetState) { }
		public bool OnlyTrackedInRaceContext(Stat[] stats) { return default; }
		public bool OnlyTrackedInBattleContext(Stat[] stats) { return default; }
		public void RecordFinish(int finishPosition, int numberOfPlayers, bool isRaceMode, bool isSinglePlayer) { }
		public void RecordBattlePoints(int points) { }
		private void OnLapIncreased() { }
		public void FixedUpdateGameContextKartTracking() { }
		public void UpdateGameContextKartTracking() { }
		public void EndGameContextKartTracking() { }
		public void OnTournamentEnd(int localPlayerFinishPosition) { }
		public void OnArcadeEnd(ArcadeEventDefinition.Medal medal, bool newMedal, ArcadeEventDefinition.Medal previousBestMedal, bool timedOut, GameType gameType) { }
		public void OnUsableHitPlayer(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition usable) { }
		public void OnUsableHitShield(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition usable, UsableDefinition shieldDefinition) { }
		public void OnUsableUsed(GameContextPlayer player, UsableDefinition usable, int usesRemaining) { }
		public void OnUsableHoppedOver(GameContextPlayer player, UsableType usableType) { }
		public void OnBoxHit(GameContextPlayer gameContextPlayer) { }
		public void OnKartEnterShortcut(KartComposite kartComposite, HitVolumeBehaviour hitVolumeBehaviour) { }
		public void OnRespawn(GameContextPlayer gamecontextPlayer) { }
		public static Stat GetHazardAvoidedByShieldStat(UsableDefinition usableDefinition, UsableDefinition shieldDefinition) { return default; }
		public static Stat GetHazardAvoidedByNormalShieldStat(UsableDefinition usableDefinition) { return default; }
		public static Stat GetHazardAvoidedByTimeCheaterStat(UsableDefinition usableDefinition) { return default; }
		private void ResetKartTracking(bool resetState) { }
		private bool IsSubSetOfOtherStats(Stat[] subset, Stat[] superset) { return default; }
	}
}
