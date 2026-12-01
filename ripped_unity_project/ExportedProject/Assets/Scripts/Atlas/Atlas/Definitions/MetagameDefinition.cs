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

namespace Atlas.Definitions
{
	public class MetagameDefinition : Definition
	{
		public enum XPDifficulty
		{
			None = 0,
			Prologue = 1,
			Easy = 2,
			Medium = 3,
			Hard = 4,
			Quickplay = 5,
			Tournament = 6,
			Legend = 7,
		}
		public class XPRewardData
		{
			public MetagameDefinition.XPDifficulty _XPDifficulty;
			public int[] FinishingPositionXPRewards;
		}
		public class TournamentXPRewardData : MetagameDefinition.XPRewardData
		{
		}
		[Serializable]
		public struct Rank
		{
			public int XP;
			public AssetManagerAtlasedSpriteRef SmallIcon;
			public AssetManagerAtlasedSpriteRef LargeIcon;
		}
		[Serializable]
		public struct Rankings
		{
			public static readonly int NUM_RANKS;
			public MetagameDefinition.Rank Rank1;
			public MetagameDefinition.Rank Rank2;
			public MetagameDefinition.Rank Rank3;
			public MetagameDefinition.Rank GetRankByIndex(int index) { return default; }
		}
		[Serializable]
		public struct FrontEndSceneMapping
		{
			public FrontEndSceneType SceneType;
			public AssetReference SceneAsset;
		}
		[Serializable]
		public struct CollisionAestheticSurfaceTypeToCollisionMaterialsMap
		{
			public AestheticSurfaceType AestheticSurfaceType;
			public KartAudio.CollisionMaterials CollisionMaterial;
		}
		[SerializeField] private int _maxAIVotesPerRound;
		[SerializeField] private float _secondsFromEndBeforeFirstAIVote;
		[SerializeField] private int _minMsBetweenAIVotes;
		[SerializeField] private int _maxMsBetweenAIVotes;
		[SerializeField] private int _chanceAIWillVoteHumanMajority;
		[SerializeField] private float _raceMapWeight;
		[SerializeField] private float _battleMapWeight;
		[SerializeField] private float _preferredRaceMapWeight;
		[SerializeField] private float _preferredBattleMapWeight;
		[SerializeField] private MetagameDefinition.XPRewardData[] _XPRewards;
		[SerializeField] private int[] _seasonRewardThresholds;
		[SerializeField] private float _rewardScreenDuration;
		[SerializeField] private MetagameDefinition.Rankings _rankInfo;
		[SerializeField] private List<string> _ordinalLocKeys;
		[SerializeField] private List<AssetManagerAtlasedSpriteRef> _positionIcons;
		[SerializeField] private KartLoadout _defaultKartLoadout;
		[SerializeField] private AssetReference _backgroundScreenPrefabAddress;
		[SerializeField] private AssetReference _pedestalPrefabAddress;
		[SerializeField] private MetagameDefinition.FrontEndSceneMapping[] _sceneMappings;
		[SerializeField] private string[] _uiAudioEventsToPreload;
		[SerializeField] private List<MetagameDefinition.CollisionAestheticSurfaceTypeToCollisionMaterialsMap> _collisionAestheticSurfaceTypeToCollisionMaterialsMap;
		[SerializeField] private Color[] _playerColors;
		[SerializeField] private AssetReferenceSprite[] _loadingSprites;
		[SerializeField] private DefinitionRef<ChapterDefinition>[] _unlockedLiveOpsChapterRefs;
		[SerializeField] private DefinitionRef<SeasonDefinition> _currentSeasonRef;
		[SerializeField] private DefinitionRef<SeasonsRotationDefinition> _seasonsRotationRef;
		[SerializeField] private List<NotificationBoxManager.NotificationBoxData> _notificationBoxDataList;
		[SerializeField] private DefinitionRef<ArcadeDefinition> _arcadeDefinitionRef;
		[SerializeField] private DefinitionRef<LeagueModeDefinition> _leagueDefinitionRef;
		public int MaxAIVotesPerRound { get => default; }
		public float SecondsFromEndBeforeFirstAIVote { get => default; }
		public int MinTimeBetweenAIVotes { get => default; }
		public int MaxTimeBetweenAIVotes { get => default; }
		public float ChanceAIWillVoteHumanMajority { get => default; }
		public float RaceMapWeight { get => default; }
		public float BattleMapWeight { get => default; }
		public float PreferredRaceMapWeight { get => default; }
		public float PreferredBattleMapWeight { get => default; }
		public float RewardScreenDuration { get => default; }
		public MetagameDefinition.Rankings RankInfo { get => default; }
		public List<string> OrdinalLocKeys { get => default; }
		public List<AssetManagerAtlasedSpriteRef> PositionIcons { get => default; }
		public KartLoadout DefaultKartLoadout { get => default; }
		public AssetReference BackgroundScreenPrefabAddress { get => default; }
		public AssetReference PedestalPrefabAddress { get => default; }
		public MetagameDefinition.FrontEndSceneMapping[] SceneMappings { get => default; }
		public string[] UIAudioEventsToPreload { get => default; }
		public int[] SeasonRewardThresholds { get => default; }
		public AssetReferenceSprite[] LoadingSprites { get => default; }
		public DefinitionRef<ChapterDefinition>[] UnlockedLiveOpsChapterRefs { get => default; }
		public DefinitionRef<SeasonsRotationDefinition> SeasonsRotationRef { get => default; }
		public List<NotificationBoxManager.NotificationBoxData> NotificationBoxDataList { get => default; }
		public DefinitionRef<ArcadeDefinition> ArcadeDefinitionRef { get => default; }
		public DefinitionRef<LeagueModeDefinition> LeagueModeDefinitionRef { get => default; }
		public string GetOrdinalLocKey(int playerPosition) { return default; }
		public MetagameDefinition.XPRewardData GetXPRewardData(MetagameDefinition.XPDifficulty xpDifficulty) { return default; }
		public Color PlayerColor(int index) { return default; }
		public KartAudio.CollisionMaterials GetCollisionMaterialFromSurface(AestheticSurfaceType aestheticSurfaceType) { return default; }
	}
}
