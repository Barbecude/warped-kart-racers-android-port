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
	public class UnlockManager
	{
		[Serializable]
		public struct XPAward
		{
			[Serializable]
			public struct Award
			{
				public enum AwardType
				{
					Placement = 0,
					Challenge = 1,
					Stars = 2,
					DailyChallenge = 3,
					Medal = 4,
				}
				public int DisplayValue;
				public string DisplayName;
				public uint XP;
				public UnlockManager.XPAward.Award.AwardType Type;
				public GameType GameType;
				public string GameContext;
			}
			public DefinitionID CharacterId;
			public List<UnlockManager.XPAward.Award> Awards;
			public List<uint> CharacterXPBeforeAward;
		}
		public enum Challenge
		{
			NoChallenge = 0,
			FirstChallenge = 1,
			SecondChallenge = 2,
			ThirdChallenge = 4,
		}
		public enum UnlockStatus
		{
			None = 0,
			RewardUnseen = 1,
			New = 2,
		}
		public const int ChallengesPerEvent = 3;
		public static readonly UnlockManager.Challenge[] Challenges;
		public static readonly int[] FlagsToUnlockChapterRewards;
		public static readonly int MaxFlagsToUnlockChapterRewards;
		private const int InvalidIndex = -1;
		private AtlasDefinitions _atlasDefinitions;
		private StatsManager _statsManager;
		private SaveManager _saveManager;
		private AchievementManager _achievementManager;
		private SeasonsManager _seasonsManager;
		private AtlasAnalyticsManager _analyticsManager;
		private MetagameDefinition _metagameDefinition;
		private bool _hasInited;
		private List<UnlockManager.XPAward> _xpAwardHistory;
		private Dictionary<DefinitionID, ArcadeEventDefinition.Medal> _arcadeEventMedalHistory;
		private int[] _medalCount;
		private int[] _medalAndAboveCount;
		private ArcadeEventDefinition.Medal _cachedMedalRank;
		private PostArcadeScreen.ArcadeScreenData _previousArcadeScreenData;
		public void Init(AtlasDefinitions atlasDefinitions, StatsManager statsManager, SaveManager saveManager, AchievementManager achievementManager, SeasonsManager seasonsManager, AtlasAnalyticsManager analyticsManager) { }
		public void DeInit() { }
		private uint AddPlacementXPAwards(List<UnlockManager.XPAward.Award> xpAwards, MetagameDefinition.XPRewardData xpRewardData, int finishingPosition, LocalisationManager localisationManager, EventInfo lastEvent) { return default; }
		public void UpdateCharacterXPAndUnlocks(List<UnlockManager.XPAward.Award> xpAwards, CharacterDefinition characterDefinition, uint xp) { }
		public int EvaluateSinglePlayerAwards(EventInfo eventInfo, DefinitionID characterId, int finishingPosition, LocalisationManager localisationManager, DailyChallengeManager dailyChallengeManager, AtlasAnalyticsManager analyticsManager, bool awardXP) { return default; }
		public void EvaluateCharacterXPAwards(DefinitionID characterId, int finishingPosition, MetagameDefinition.XPRewardData xpRewardData, LocalisationManager localisationManager, DailyChallengeManager dailyChallengeManager, EventInfo eventInfo) { }
		public void EvaluateSeasonAwards(int starsToAdd, DateTime gameStartTime, LocalisationManager localisationManager, EventInfo lastEvent) { }
		public void EvaluateArcadeXPAwards(DefinitionID characterId, int result, bool timedOut, ArcadeEventMetagameData eventMetagameData, LocalisationManager localisationManager, EventInfo lastEvent) { }
		private int GetArcadeRewardId(ArcadeEventDefinition.Medal medal) { return default; }
		private void DispatchAnalyticsArcadeProgressEvent(ArcadeEventDefinition.Medal medal) { }
		public byte GetChallengesCompletedBitFieldForEvent(DefinitionID eventId) { return default; }
		public byte GetSeenCompletedChallengesBitFieldForEvent(DefinitionID eventId) { return default; }
		public static byte GetChallengesCompletedBitFieldForEvent(DefinitionID eventId, SaveData saveData) { return default; }
		public int GetChallengesCompletedCountForEvent(DefinitionID eventId) { return default; }
		public static int GetChallengesCompletedCountForEvent(DefinitionID eventId, SaveData saveData) { return default; }
		public int GetSeenChallengesCompletedCountForEvent(DefinitionID eventId) { return default; }
		public bool HaveAllChallengesBeenCompletedForEvent(DefinitionID eventId) { return default; }
		public int GetChallengesNotCompletedCountForEvent(DefinitionID eventId) { return default; }
		public void SetAllCompletedChallengesAsSeenForChapter(DefinitionID chapterId) { }
		public void SetAllCompletedChallengesAsSeenForEvent(DefinitionID eventId) { }
		public static int GetChallengesNotCompletedCountForEvent(DefinitionID eventId, SaveData saveData) { return default; }
		public int GetChallengesCompletedCountForChapter(ChapterDefinition chapterDefinition) { return default; }
		public static int GetChallengesCompletedCountForChapter(ChapterDefinition chapterDefinition, SaveData saveData) { return default; }
		public int GetSeenCompletedChallengesCountForChapter(ChapterDefinition chapterDefinition) { return default; }
		public int GetChallengesNotCompletedCountForChapter(ChapterDefinition chapterDefinition) { return default; }
		public static int GetChallengesNotCompletedCountForChapter(ChapterDefinition chapterDefinition, SaveData saveData) { return default; }
		public EventDefinition GetFirstEventWithUncompletedChallenges(ChapterDefinition chapterDefinition) { return default; }
		public static EventDefinition GetFirstEventWithUncompletedChallenges(ChapterDefinition chapterDefinition, SaveData saveData) { return default; }
		public int GetChallengesCompletedCountForCampaign(DefinitionID campaignId) { return default; }
		public int GetChallengesCompletedCountForCampaign(CampaignDefinition campaignDefinition) { return default; }
		public bool HasCompletedAllChallengesForCampaign(CampaignDefinition campaignDefinition) { return default; }
		public static bool HasCompletedRequiredChallengesForLeague(SaveData saveData) { return default; }
		public static int GetChallengesCompletedCount(SaveData saveData) { return default; }
		public static int GetChallengesCompletedCountForCampaign(CampaignDefinition campaignDefinition, SaveData saveData) { return default; }
		public bool AddOrUpdateEventProgression(DefinitionID eventId, UnlockManager.Challenge challengeCompleted) { return default; }
		public uint GetXpForCharacter(DefinitionID characterId) { return default; }
		public static uint GetXpForCharacter(DefinitionID characterId, SaveData saveData) { return default; }
		public string GetLastUsedSkinIDForCharacter(DefinitionID characterId) { return default; }
		public void AddOrUpdateCharacterProgression(DefinitionID characterId, uint XP) { }
		public void AddOrUpdateCharacterLastUsedSkin(DefinitionID characterId, DefinitionID skinId) { }
		public bool IsUnlocked(string id) { return default; }
		public static bool IsUnlocked(string id, SaveData saveData) { return default; }
		public bool IsUnlockUnseen(string id) { return default; }
		public bool IsUnlockNew(string id) { return default; }
		public bool IsUnlockStatusFlagSet(string id, UnlockManager.UnlockStatus unlockStatus) { return default; }
		public static bool ChallengeCompleted(byte challengesCompletedBitField, UnlockManager.Challenge challenge) { return default; }
		public static int ChallengeCompletedCount(byte challengesCompletedBitField) { return default; }
		public bool TryGetAndRemoveAwardFromHistory(DefinitionID characterID, out UnlockManager.XPAward.Award outAward, out uint outCharacterXPBeforeReward) { outAward = default; outCharacterXPBeforeReward = default; return default; }
		public bool TryAndRemoveArcadeMedalFromHistory(DefinitionID eventID) { return default; }
		public void ClearArcadeMedalHistory() { }
		public ArcadeEventDefinition.Medal GetArcadeMedalFromHistory(DefinitionID eventID) { return default; }
		public bool HasAwardOfType(UnlockManager.XPAward.Award.AwardType awardType) { return default; }
		public void Reset() { }
		public void AddXPAwardToHistory(DefinitionID characterId, uint characterXPPriorToAward, List<UnlockManager.XPAward.Award> awards) { }
		public void AddArcadeEventMedalToHistory(DefinitionID arcadeEventID, ArcadeEventDefinition.Medal medal) { }
		private void UpdateCharacterUnlocksAndUpdateSave(CharacterDefinition characterDefinition) { }
		private void UpdateChapterUnlocksAndUpdateSave(ChapterDefinition chapterDefinition) { }
		public void UpdateSeasonUnlocksAndUpdateSave(SeasonDefinition seasonDef, bool isDebug) { }
		private void UpdateCampaignUnlocksAndUpdateSave(CampaignDefinition campaignDefinition) { }
		public bool HaveAllCharactersBeenUnlockedForCampaign(CampaignDefinition campaignDefinition) { return default; }
		public bool HasNextCampaignBeenUnlockedAndNotSeenAndIsValidContent(CampaignDefinition campaignDefinition) { return default; }
		public bool AddUnlockedIfNotExist(string id, bool isUnseen) { return default; }
		public bool RemoveUnlockedIfExist(string id) { return default; }
		public bool MarkUnlockSeen(string id) { return default; }
		public bool MarkNewAsSeen(string id) { return default; }
		public bool UnsetUnlockStatus(string id, UnlockManager.UnlockStatus unlockStatus) { return default; }
		public void SetUnlockStatus(string id, UnlockManager.UnlockStatus unlockStatus) { }
		public void UnlockAll(bool unlockAsUnseen) { }
		public bool HasEventProgress(DefinitionID eventId) { return default; }
		public int GetEventProgressCount() { return default; }
		public void UnlockDefinition(string id, bool unlockAsUnseen) { }
		private void UnlockAllCampaign(bool unlockAsUnseen) { }
		private void CompleteAllChallengesChapter(DefinitionID chapterId) { }
		private void CompleteAllChallengesForEvent(DefinitionID eventId) { }
		public void MarkUnlockUnSeen(string id) { }
		private int GetEventProgressionIndex(DefinitionID eventId) { return default; }
		private static int GetEventProgressionIndex(DefinitionID eventId, SaveData saveData) { return default; }
		private int GetCharacterProgressionIndex(DefinitionID characterId) { return default; }
		private static int GetCharacterProgressionIndex(DefinitionID characterId, SaveData saveData) { return default; }
		private bool UpdateSaveDataForUnlock(DefinitionID unlockId, bool isUnseen) { return default; }
		public bool IsCharacterMaxRank(DefinitionID characterId) { return default; }
		public void CacheArcadeMedals() { }
		public void CacheArcadeMedals(ArcadeEventDefinition.Medal medal) { }
		public void CacheCurrentArcadeRank() { }
		public void StorePreviousArcadeScreenData(PostArcadeScreen.ArcadeScreenData data) { }
		public PostArcadeScreen.ArcadeScreenData GetPreviousArcadeScreenData() { return default; }
		public int[] GetCachedArcadeMedals() { return default; }
		public ArcadeEventDefinition.Medal GetCachedArcadeRank() { return default; }
		private int GetMaxRankXP() { return default; }
	}
}
