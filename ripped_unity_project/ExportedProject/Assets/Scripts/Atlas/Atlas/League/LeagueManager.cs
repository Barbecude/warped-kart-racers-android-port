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

namespace Atlas.League
{
	public class LeagueManager
	{
		private const int ResultsLength = 12;
		private const int AILength = 11;
		private AtlasDefinitions _atlasDefinitions;
		private LeagueModeDefinition _leagueMode;
		private SeasonsManager _seasonsManager;
		private SaveManager _saveManager;
		private GameDefinitions _gameDefinitions;
		private MapDefinition[] _mapSchedule;
		private Dictionary<string, int> _mapIdToScheduleIndex;
		private List<LeagueCharacterPosition> _aiRoster;
		private LeaguePlacementData _playerPlacementData;
		private Dictionary<DefinitionID, LeaguePlacementData> _aiPlacementData;
		private List<LeagueLeaderboardData> _leaderboardData;
		private List<LeagueLeaderboardData> _previousLeaderboardData;
		private Network _network;
		private UnlockManager _unlockManager;
		private AtlasAnalyticsManager _analyticsManager;
		private DateTime _leagueStartDate;
		private bool _predictPreviousDays;
		private AchievementManager _achievementManager;
		private LeagueManager _leagueManager;
		private Dictionary<int, List<LeagueEventPlacementData>> _eventPlacements;
		private LeaguePlayerSave _leaguePlayerSave;
		public bool ScoreboardHasUpdated;
		public MapDefinition[] MapSchedule { get => default; }
		public LeagueModeDefinition.DaySchedule[] WeeklySchedule { get => default; }
		public List<LeagueLeaderboardData> LeaderboardData { get => default; }
		public List<LeagueLeaderboardData> PreviousLeaderboardData { get => default; }
		public NetworkPlayer Player { get => default; }
		public LeagueModeDefinition LeagueModeDefinition { get => default; }
		public DateTime LeagueStartDate { get => default; }
		public LeaguePlacementData PlayerPlacementData { get => default; }
		public void Init(DependencyManager dependencyManager) { }
		public void SetupLeagueMode() { }
		public void SetupNewLeague() { }
		private void SetupLeague(DateTime date, bool evaluateWholeWeek) { }
		private bool HasEverPlayedLeagueEvent() { return default; }
		private bool HasEverOpenedLeagueMode() { return default; }
		public bool LastOpenedInCurrentWeek() { return default; }
		private bool LastOpenedOrPlayedInFuture() { return default; }
		public void SetDebugMenuBindings(DebugMenu debugMenu, int rootPanelId) { }
		private void GenerateScheduleForDate(DateTime dateTime) { }
		private void GenerateCharacters() { }
		private void GenerateCharactersForDate(DateTime dateTime) { }
		private void PreparePlacementData() { }
		public void EvaluatePlacements(NetworkResultsUpdater networkResults, string mapId) { }
		public void PrepareLeaderboardData() { }
		public int GetTodayIndex() { return default; }
		public bool HasPlayedEvent(int index) { return default; }
		public int GetPlayerPlacementForDayIndex(int index) { return default; }
		public bool IsEventPlayable(int index) { return default; }
		public void UpdateEventPlacementData() { }
		private void PrepareEventPlacementData(int dayIndex, KartLoadout playerLoadout) { }
		private void EvaluateMissingDays(DateTime dateToEvaluate, bool evaluateWholeWeek) { }
		private void ChangeCurrentLeague(int leagueNumber) { }
		public void SetLastPlayedDate() { }
		public int GetCurrentLeague() { return default; }
		public LeagueDefinition GetCurrentLeagueDefinition() { return default; }
		public int GetPlayerStars() { return default; }
		public int GetPlayerLeaderboardPosition() { return default; }
		public bool FirstInMaster() { return default; }
		public bool TopOfMaster() { return default; }
		public bool BottomOfBronze() { return default; }
		public void SetStarsAwardedLatch() { }
		public bool StarsAwardedLatch() { return default; }
		public DefinitionID GetUnlockedRewardOrNull() { return default; }
		public int GetNextLeague(out LeagueUpdate leagueUpdate) { leagueUpdate = default; return default; }
		public void ApplyNextLeague() { }
		public bool ShouldShowPodium() { return default; }
		public bool IsUnlockSeen(string rewardID) { return default; }
		public void SetIsSeen(string rewardID) { }
		public LeagueDecayType CheckForDemotionAndApply() { return default; }
		public LeagueDecayType CheckForDemotion(out int newLeagueIndex) { newLeagueIndex = default; return default; }
		private void ChangePredictPreviousDays(bool newValue) { }
		public void UpdateLeagueStats() { }
		public void SetLastOpenedDate() { }
		private void SetLatestCheckedStatsDate() { }
		public string GetCurrentSeed() { return default; }
		private string GetSeedForLatestPlayedDate() { return default; }
		public int GetMapDayIndex(string mapId) { return default; }
		public int GetReplayCountAndUpdate(int dayIndex) { return default; }
		public int GetPlayedEventCount() { return default; }
		public string GetLeagueStandingsForAnalytics() { return default; }
		private int FindIndexOfAI(DefinitionID character, List<LeagueCharacterPosition> leagueCharacterPositions) { return default; }
		public void DispatchPromotionAnalytics() { }
		public LeagueLeaderboardData[] GetSavedLeaderboard() { return default; }
		public void SaveLeaderboardForUI() { }
	}
}
