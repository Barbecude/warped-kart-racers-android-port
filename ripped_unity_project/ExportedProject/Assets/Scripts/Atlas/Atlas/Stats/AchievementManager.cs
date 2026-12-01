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
	public class AchievementManager
	{
		[Serializable]
		public struct StatAchievementProgress
		{
			public float Progress;
			public bool IsDirty;
			public Action[] OnStatChanged;
			public bool IsComplete { get => default; }
		}
		private const int ReusableProgressSubmissionsCapacity = 20;
		private AchievementManager.StatAchievementProgress[] _statAchievementsProgress;
		private StatsManager _statsManager;
		private AsyncOperationHandle<StatAchievementConfig> _statAchievementConfigHandle;
		private ServicesManager _servicesManager;
		private StatAchievementConfig _statAchievementConfig;
		private StatAchievementConfig.StatAchievement[] _statAchievements;
		private Dictionary<string, float> _reusableProgressSubmissions;
		private Dictionary<string, float> _maxSubmittedProgressInSession;
		private EventDefinition.EventDuration _currentDuration;
		private DefinitionID _currentMap;
		private DefinitionID _currentCharacter;
		private DefinitionID _currentKart;
		private DefinitionID _currentAntenna;
		private const int PlayLargeNumberOfDifferentMapsCondition = 12;
		private const int PlayEventsWithLargeNumberOfDifferentCharactersCondition = 20;
		private const int PlayEventsWithLargeNumberOfDifferentKartsCondition = 12;
		private const int WinEventWithSmallNumberOfUniqueSkinsCondition = 1;
		private const int WinEventWithMediumNumberOfUniqueSkinsCondition = 10;
		private const int WinEventWithLargeNumberOfUniqueSkinsCondition = 20;
		private const int AchievementTotal = 60;
		public IEnumerator Init(ServicesManager servicesManager, string achievementListHandle) { return default; }
		public void DeInit() { }
		public void DeInitEditor() { }
		public void OnInitGameContext(EventDefinition.EventDuration currentDuration, DefinitionID currentMap, KartLoadout kartLoadout) { }
		public void OnDeInitGameContext() { }
		public void ResetAndPopulate(StatsManager statsManager, SaveData saveData, AtlasDefinitions atlasDefinitions) { }
		public void LateUpdate() { }
		public void ProgressAchievement(string achievementName, float progress) { }
		public void UnlockAchievement(string achievementName) { }
		public void SubmitAllRequiredAchievementsProgress() { }
		public void OnMapPlayed(int numMapsPlayed) { }
		public void OnKartPlayed(int numOfKartsPlayedAs) { }
		public void OnCharacterPlayed(List<DefinitionID> charactersPlayedAs, GameDefinitions gameDefinitions) { }
		public void OnPlayerCharacterWinRegistered(List<DefinitionID> characterWins, DefinitionID newlyAddedCharacter, GameDefinitions gameDefinitions) { }
		public void OnArcadeEventEnded(ArcadeEventDefinition.Medal medal, bool arcadeEventEventEndedWithTimeOut, AtlasDefinitions atlasDefinitions, SaveManager saveManager) { }
		public void UpdateUnlockedCampaigns(DefinitionID unlockedCampaign) { }
		public void UpdateCampaignChallengesCompleted(DefinitionID campaignDefinitionID, AtlasDefinitions atlasDefinitions, SaveData saveData) { }
		public void CheckDailyChallengeBespokeAchievements(bool allChallengesComplete, int streak) { }
		public void OnClamHit(int bounceCount) { }
		public void OnLeagueEventPlacementUpdate(LeaguePlayerSave save) { }
		public void OnBootLeagueUpdate(LeaguePlayerSave save) { }
		public void OnPodiumSequence(List<LeagueLeaderboardData> data, int currentLeague) { }
		private void PopulateStatAchievementProgress(StatsManager statsManager) { }
		private void Reset() { }
		private void ResetAllAchievements(SaveManager saveManager, AtlasDefinitions atlasDefinitions) { }
		private void ConditionalModifyListeners(bool registerListeners) { }
		private void UnregisterStatListeners(int achievementIndex) { }
		private void UpdateSkinWinsProgress(int numberOfSkinWins) { }
		private void SubmitAllBespokeAchievementProgress(SaveData saveData, AtlasDefinitions atlasDefinitions) { }
		private int GetNumberOfSkinWins(List<DefinitionID> characterWins, GameDefinitions gameDefinitions) { return default; }
		private void OnAchievementProgressChanged(int achievementIndex) { }
		private bool UpdateStatAchievementProgress(int achievementIndex, bool updateProgressEvenIfNotComplete) { return default; }
		private bool DoesAchievementHaveConditions(StatAchievementConfig.StatAchievement statAchievement) { return default; }
		private bool DoesAchievementPassConditions(StatAchievementConfig.StatAchievement statAchievement) { return default; }
		public IEnumerator Init(string config, ServicesManager servicesManager) { yield break; }
		public void SubmitAchievementProgress() { }
	}
}
