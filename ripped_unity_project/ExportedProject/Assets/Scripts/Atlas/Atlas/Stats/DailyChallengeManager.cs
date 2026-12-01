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
	public class DailyChallengeManager
	{
		[Serializable]
		public struct DailyChallenge
		{
			public string ID;
			public StatCondition StatCondition;
			public ConditionLocKeyPair ConditionTypeLocKeyPair;
			public DefinitionID Condition;
			public int AchievedValue;
			public int SessionStartValue;
		}
		private AsyncOperationHandle<DailyChallengesConfig> _dailyChallengeConfigHandle;
		private DailyChallengesConfig _dailyChallengeConfig;
		private AtlasStats _atlasStats;
		private TimeSpan _refreshTimeSpan;
		private readonly TimeSpan _oneDay;
		private StatsManager _statsManager;
		private SaveManager _saveManager;
		private UnlockManager _unlockManager;
		private AtlasDefinitions _atlasDefinitions;
		private LocalisationManager _localisationManager;
		private AchievementManager _achievementManager;
		private SeasonsManager _seasonsManager;
		private AtlasAnalyticsManager _analyticsManager;
		private DefinitionID _currentMap;
		private DefinitionID _currentMainCharacter;
		private DefinitionID _currentKart;
		private int[] _sessionStartValues;
		private int[] _sessionStartAchievedValues;
		private bool _isTracking;
		private List<DailyChallengeData> _reusableRandomChallengeDataList;
		private List<DailyChallengeConditionType> _reusableDifficultyConditions;
		private List<KartDefinition> _reusableKartDefinitions;
		private List<CharacterDefinition> _reusableCharacterDefinitions;
		private List<MapDefinition> _reusableMapDefinitions;
		public IEnumerator Init(string dailyChallengeConfigHandleID, AtlasStats atlasStats, SaveManager saveManager, AtlasDefinitions atlasDefinitions, LocalisationManager localisationManager, AchievementManager achievementManager, SeasonsManager seasonsManager, AtlasAnalyticsManager analyticsManager, UnlockManager unlockManager) { return default; }
		public void DeInit() { }
		public void OnInitGameContext(DefinitionID currentMap, KartLoadout kartLoadout, bool recordStartValues) { }
		public void OnDeInitGameContext(bool clearStartValues) { }
		public bool PollForChallengeRefresh() { return default; }
		public void EnableTracking(bool enable) { }
		private bool IsFirstTimeGeneratingChallenges() { return default; }
		public bool AreCurrentChallengesFTUE() { return default; }
		private void CreateAndSetFTUEChallenges() { }
		public bool ShouldCreateNewDailyChallenges() { return default; }
		public void Update() { }
		public string GetLocKeyForChallenge(string challengeID, DailyChallengeConditionType conditionType) { return default; }
		public string GetLocalisedFormattedStringForChallenge(SaveData.DailyChallenge dailyChallenge) { return default; }
		public void UpdateAllDailyChallengeProgress() { }
		public uint EvaluateDailyChallengeRewards(List<UnlockManager.XPAward.Award> xpAwards) { return default; }
		public uint GetChallengeXPReward(SaveData.DailyChallenge challenge) { return default; }
		public bool AreChallengesValid() { return default; }
		public bool AreAllChallengesComplete() { return default; }
		public bool AnyChallengesCompletedThisSession() { return default; }
		public bool AnyCurrentChallengesCompleted() { return default; }
		public TimeSpan GetTimeLeftUntilRefresh() { return default; }
		public float GetPercentCompleteForSessionStartAchievedValue(SaveData.DailyChallenge challenge) { return default; }
		public bool WasCompeltedThisSession(SaveData.DailyChallenge challenge) { return default; }
		public DateTime GetDailyChallengeDate() { return default; }
		public DateTime GetYesterdaysDailyChallengeDate() { return default; }
		public bool IsYesterdaysDailyChallengeDate(DateTime date) { return default; }
		public static bool IsChallengeComplete(SaveData.DailyChallenge challenge) { return default; }
		public static float GetPercentageComplete(SaveData.DailyChallenge challenge) { return default; }
		public static void MergeDailyChallenges(SaveData intoSaveData, SaveData fromSaveData) { }
		private int GetChallengeIndex(SaveData.DailyChallenge challenge) { return default; }
		private int CountCompletedChallenges() { return default; }
		private void CreateAndSetAllDailyChallenges() { }
		private void CreateAndSetDailyChallenge(int index) { }
		private void UpdateDailyChallenge(int challengeIndex) { }
		private bool DoesCurrentContextPassConditions(SaveData.DailyChallenge challenge) { return default; }
		private bool IsConditionValid(DefinitionID challengeCondition, DefinitionID current) { return default; }
		private DefinitionID GetCondition(DailyChallengeConditionType typeOfCondition, Stat[] statsTracked) { return default; }
		private DefinitionID GetCharacterLoadoutCondition() { return default; }
		private bool IsChallengeValid(ref DailyChallengeData challengeData, DailyChallengesConfig.ChallengeDifficultySpecification difficultySpec) { return default; }
		private bool TrySelectChallenge(DailyChallengesConfig.ChallengeDifficultySpecification difficultySpec, out DailyChallengeData selectedChallenge) { selectedChallenge = default; return default; }
		private DailyChallengeConditionType GetConditionTypeLocKeyPair(DailyChallengesConfig.ChallengeDifficultySpecification difficultySpecification, DailyChallengeData challengeData) { return default; }
		private bool CanGetCondition(DailyChallengesConfig.ChallengeDifficultySpecification difficultySpecification, DailyChallengeData challengeData) { return default; }
		private DailyChallengesConfig.ChallengeDifficultySpecification GetDifficultySpecification(DailyChallengesConfig.ChallengeDifficulty selectedDifficulty) { return default; }
		private int GetComparisonValue(DailyChallengeData selectedChallenge, DailyChallengesConfig.ChallengeDifficulty selectedDifficulty) { return default; }
		private bool AlreadySelected(string challengeID) { return default; }
		private bool WasPreviousChallenge(string challengeDataChallengeID) { return default; }
		private bool HasDifficulty(DailyChallengesConfig.ChallengeDifficulty difToFind, DailyChallengeDifficultyValue[] challengeDataDifficulties) { return default; }
		private void GetMapConditionList(Stat[] statsTracked, List<MapDefinition> mapDefinitions) { }
		private DefinitionID GetMapCondition(Stat[] statsTracked) { return default; }
		private bool TryGetChallengeFromConfig(string challengeID, out DailyChallengeData dailyChallengeData) { dailyChallengeData = default; return default; }
	}
}
