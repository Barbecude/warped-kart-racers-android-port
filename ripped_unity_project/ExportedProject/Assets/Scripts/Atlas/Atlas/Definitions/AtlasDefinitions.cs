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

namespace Atlas.Definitions
{
	public class AtlasDefinitions
	{
		private const int ClientContentVersion = 6;
		public const string MenuPath = "Definitions/";
		public const string RaceContextDefinitionID = "RaceGameContext";
		public const string BattleContextDefinitionID = "BattleGameContext";
		public const string ShooterModeDefinitionID = "ArcadeMode_Shooter";
		public const string TimeTrialModeDefinitionID = "ArcadeMode_TimeTrial";
		public const string CollectorModeDefinitionID = "ArcadeMode_Collector";
		public const string FreeplayCampaignDefinitionID = "Campaign_Freeplay";
		public const string ArcadeCampaignDefinitionID = "Campaign_Arcade";
		public const string LeagueCampaignDefinitionID = "Campaign_League";
		private GameDefinitions _gameDefinitions;
		private AssetManager _assetManager;
		private SeasonsManager _seasonsManager;
		private SaveManager _saveManager;
		private UnlockManager _unlockManager;
		private AtlasDefinitions _definitions;
		private AtlasAnalyticsManager _analyticsManager;
		public GameDefinitions GameDefinitions { get => default; }
		public int ContentVersion { get => default; }
		public void Init(AssetManager assetManager, SeasonsManager seasonsManager, SaveManager saveManager, UnlockManager unlockManager, AtlasDefinitions definitions, AtlasAnalyticsManager analyticsManager) { }
		public void DeInit() { }
		public IEnumerator RequestLoad() { return default; }
		public List<DefinitionID> GenerateLoadoutUnlockedByDefaultList() { return default; }
		private void ResolveReferences() { }
		private void RequestLoadAssets() { }
		private void RegisterTypes() { }
		public CharacterDefinition GetCharacterOwnerOrCharacterIfNone(DefinitionID characterId) { return default; }
		public void GetAllCharactersWithoutOwners(List<CharacterDefinition> characterDefinitionsListToFill) { }
		public void GetAllChildrenCharacters(DefinitionID ownerId, List<CharacterDefinition> characterDefinitionsListToFill) { }
		public CharacterDefinition GetMainCharacter(DefinitionID characterId) { return default; }
		public CharacterDefinition GetMainCharacter(CharacterDefinition characterDefinition) { return default; }
		public void GetAllMapDefinitionsOfType(DefinitionID ownerId, List<MapDefinition> mapDefinitionsListToFill, bool onlyPlayerFacing) { }
		public void GetAllMapDefinitionsOfType(GameContextDefinition gameContext, List<MapDefinition> mapDefinitionsListToFill, bool onlyPlayerFacing) { }
		public void GetAllBattleMaps(List<MapDefinition> reusableMapDefinitions, bool onlyPlayerFacing) { }
		public void GetAllRaceMaps(List<MapDefinition> reusableMapDefinitions, bool onlyPlayerFacing) { }
		public void GetAllPlayerFacingMapDefinitions(List<MapDefinition> mapDefinitionsListToFill) { }
		public bool IsContentValid(ContentDefinition contentDefintion) { return default; }
		public DefinitionID GetContextTypeFromMap(MapDefinition mapDefinition) { return default; }
		public KartDefinition GetFirstKartWithStockWheel(DefinitionID wheelId) { return default; }
		public ChapterDefinition GetFirstChapterWithEvent(DefinitionID eventId) { return default; }
		public int GetEventIndexInFirstChapter(DefinitionID eventId) { return default; }
		public int GetEventIndexInChapter(DefinitionID eventId, ChapterDefinition chapterDefinition) { return default; }
		public CampaignDefinition GetFirstCampaignWithChapter(DefinitionID chapterId) { return default; }
		public ChapterDefinition GetFirstChapterForChampaign(DefinitionID campaignId) { return default; }
		public int GetChapterCountForChampaign(DefinitionID campaignId) { return default; }
		public CharacterDefinition GetFirstCharacterRewardForChapter(DefinitionID chapterId) { return default; }
		public bool TryGetCharacterKartOrAnntennaDefinition(DefinitionID contentId, out AssetDefinition outAssetDefinition) { outAssetDefinition = default; return default; }
		public IPDefinition GetIPDefinitionForChapter(DefinitionID chapterId) { return default; }
		public int GetFirstCampaignIndex(DefinitionID campaignId) { return default; }
		public EventDefinition GetNextEventDefinition(DefinitionID eventId, bool returnFirstEventIfNoNext) { return default; }
		public EventDefinition GetNextEventDefinition(DefinitionID eventId, DefinitionID chapterId, bool returnFirstEventIfNoNext) { return default; }
		public int GetChallengeCountForChapter(DefinitionID chapterId) { return default; }
		public int GetChallengeCountForCampaign(DefinitionID campaignId) { return default; }
		public int GetChallengeCountForCampaign(CampaignDefinition campaignDefinition) { return default; }
		public ArcadeModeDefinition GetArcadeMode(GameType gameType) { return default; }
		public ArcadeEventDefinition GetArcadeEvent(DefinitionID mapID, GameType gameType) { return default; }
	}
}
