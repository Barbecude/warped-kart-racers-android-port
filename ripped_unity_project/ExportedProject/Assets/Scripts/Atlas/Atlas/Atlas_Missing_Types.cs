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

public class LeaderboardSuffixLocIDs
{
	public string prefix;
	public string first;
	public string second;
	public string third;
	public string fourth;
	public string fifth;
	public string sixth;
	public string seventh;
	public string eighth;
	public string ninth;
	public string tenth;
	public string eleventh;
	public string twelfth;
	public string GetLocID(int position) { return default; }
}
[Serializable]
public struct PolyLinePointBurst
{
	public float4 Location;
	public float4 Delta;
	public float4 Tangent;
	public float4 Perpendicular;
	public float4 Normal;
	public float LeftWidth;
	public float RightWidth;
	public float DistanceFromStart;
	public float DistanceToNext;
	public float DistanceToEnd;
	public float ReciprocalDeltaLength;
	public float ReciprocalSquaredDeltaLength;
	public float DistanceFromPrev;
	public float3 Position => Location.xyz;
	public float3 Forward => Tangent.xyz;
	public float3 Up => Normal.xyz;
	public static NativeArray<PolyLinePointBurst> FromRacePolyLine(RacePolyLine line) { return default; }
}
[Serializable]
public struct RacePolyLineBurst
{
	public int StartKnotIndex;
	public int EndKnotIndex;
	public float TotalDistance;
	public int PointsStartIndex;
	public int PointsEndIndex;
	public int PointCount;
	public bool IsLoop;
	public int SplineBranchIndex;
}
namespace Atlas
{
	public class RandomDefinitionIDPool
	{
		private List<DefinitionID> _definitionList;
		private int _index;
		public List<DefinitionID> DefinitionList { get => default; }
		public bool IsValid() { return default; }
		public DefinitionID GetNextDefinitionID() { return default; }
		public bool IsIndexLooped() { return default; }
		public void ResetIndex() { }
		public void AddDefinitionIDToList(DefinitionID id) { }
	}
	public class RandomPoolByDefinitionID
	{
		private Dictionary<DefinitionID, RandomDefinitionIDPool> _randomDefinitionIDPools;
		private List<DefinitionID> _poolKeys;
		private int _keyIndex;
		public DefinitionID GetNextDefinitionIDFromPoolByKey(DefinitionID key) { return default; }
		public DefinitionID GetNextRandomDefinitionID() { return default; }
	}
}
namespace Atlas.Audio
{
	public class SpeechParam
	{
		public string _name;
		public float _value;
	}
}
namespace Atlas.Debugging
{
	public class DebugBucketDisplay
	{
		public int headerID;
		public int textID;
		public int cachedNumAssets;
	}
}
namespace Atlas.Definitions
{
	public class Date
	{
		[SerializeField] private int _day;
		[SerializeField] private int _month;
		[SerializeField] private int _year;
		[SerializeField] private int _hour;
		[SerializeField] private int _minute;
		[SerializeField] private int _second;
		private DateTime _cachedDateTime;
		private bool _isDirty;
		public int Day { get => default; }
		public int Month { get => default; }
		public int Year { get => default; }
		public int Hour { get => default; }
		public int Minute { get => default; }
		public int Second { get => default; }
		public bool IsValidDate() { return default; }
		public DateTime GetDateTime() { return default; }
		public void Set(int day, int month, int year) { }
		public void Set(int day, int month, int year, int minute, int second) { }
	}
	[Serializable]
	public struct DateRange
	{
		public Date StartTime;
		public Date EndTime;
		public bool IsDateTimeWithinRange(DateTime dateTime) { return default; }
		public bool DoesDateRangeOverlap(DateRange comparisonDateRange) { return default; }
	}
	public class FeatureableMap
	{
		public DefinitionRef<MapDefinition> Map;
	}
	[Serializable]
	public struct HomeScreenIPSetup
	{
		public Color BackgroundColour;
		public Color FloorDiscColour;
		public int FloorObjectsIndex;
		public int IPBackgroundIndex;
	}
	[Serializable]
	public struct PickupTableItem
	{
		public DefinitionID ID;
		public int Weightage;
	}
	[Serializable]
	public struct PickupTableRow
	{
		public int MaxDistanceOrPosition;
		public PickupTableItem[] Distribution;
	}
	public class RotationDate
	{
		public int Day;
		public int Month;
		public int Year;
	}
	public class RotationEntry
	{
		public DefinitionRef<SeasonDefinition> SeasonRef;
	}
	public class UpdateMessageData : MetagameData
	{
		private UpdateMessageDefinition _updateMessageDefinition;
		public LocalisationManager LocalisationManager;
		public UpdateMessageDefinition UpdateMessageDefinition { get => default; }
		public override string ID { get => default; }
	}
}
namespace Atlas.FrontEnd
{
	[Serializable]
	public struct FrontEndCameraEntry
	{
		public FrontEndCameraPosition Position;
		public CinemachineVirtualCamera Camera;
	}
	[Serializable]
	public struct FrontEndKartInfo
	{
		public KartComposite Kart;
		public KartPartLoader PartLoader;
		public KartFEAnimator FEAnimator;
		public bool RequestedVisible;
		public bool GreyScaleLockedItems;
		public FrontEndKartPose KartPose;
		public PedestalBehaviour PedestalBehaviour;
		public PortalState PortalState;
		public PortalVFXBehaviour Portal;
		public float PortalTime;
	}
}
namespace Atlas.Gameplay
{
	public class RaceKnot
	{
		private int _id;
		private int _knotBehaviourID;
		private float3 _worldPos;
		private int[] _nextKnotsID;
		private int[] _previousKnotsID;
		private int[] _nextKnotsProbabilityWeight;
		private RacePolyLine[] _polyLinesToNext;
		private bool _isBranchedRoute;
		private float _distToLap;
		private float _distFromStartLap;
		public int PrimaryNext { get => default; }
		public int PrimaryPrev { get => default; }
		public RacePolyLine PrimaryNextPoly { get => default; }
		public bool IsMainRoute { get => default; }
		public bool IsBranchedRoute { get => default; }
		public bool IsStartEnd { get => default; }
		public int ID { get => default; }
		public int KnotBehaviourID { get => default; }
		public float3 WorldPos { get => default; }
		public int[] NextKnots { get => default; }
		public int[] PreviousKnots { get => default; }
		public int[] NextKnotsProbabilityWeight { get => default; }
		public RacePolyLine[] PolyLinesToNext { get => default; }
		public float DistToLap { get => default; }
		public float DistFromStartLap { get => default; }
		public void AddNextKnot(int nextID, int nextProbabilityWeight, RacePolyLine polyLine) { }
		public void AddPreviousKnot(int prevID) { }
		public void DeInit() { }
		public int RandomNextKnotIndex() { return default; }
		public void ComputeDistanceToLap(List<RaceKnot> raceKnots) { }
	}
	[Serializable]
	public struct RaceKnotBurst
	{
		public int Index;
		public float4 WorldPos;
		public int StartNextKnotsIndex;
		public int EndNextKnotsIndex;
		public int StartPrevKnotsIndex;
		public int EndPrevKnotsIndex;
		public bool IsBranchedRoute;
		public float DistToLap;
		public float DistFromStartLap;
		public bool IsStartEnd;
	}
	[Serializable]
	public struct RacePolyLineCache
	{
		public RacePolyLine Polyline;
		public RaceKnot Lower;
		public RaceKnot Upper;
	}
	[Serializable]
	public struct RaceSplineBurstData
	{
		public NativeArray<RaceKnotBurst> RaceKnots;
		public NativeArray<RacePolyLineBurst> RacePolylines;
		public NativeArray<int> NextKnotsID;
		public NativeArray<int> NextKnotsProbabilityWeight;
		public NativeArray<int> PolyLinesToNext;
		public NativeArray<int> PreviousKnotsID;
		public NativeArray<int> PolyLinesFromPrev;
		public NativeArray<PolyLinePointBurst> RacePolyLinePoints;
		public NativeArray<bool> IsSwitchActiveToNext;
		public float TotalLapDist;
		public NativeArray<RaceKnotBurst> RaceKnotsBurst { get => RaceKnots; set => RaceKnots = value; }
	}
	[Serializable]
	public struct RaceSplineBurstJobResult
	{
		public bool Success;
		public float4 TargetWorldCoords;
		public float2 TrackCoords;
		public float4 ClosestPointOnTrack;
		public RaceSplineCacheParams RaceSplineCache;
	}
	[Serializable]
	public struct RaceSplineProbability
	{
		public string Name;
		public int ProbabilityWeight;
	}
	public class RaceSplineSwitchConfig
	{
		public SplineBranchBehaviour BranchBehaviour;
		public float ActiveDuration;
		private int _polyLineBurstIndex;
		public int PolylineBurstIndex { get => default; }
		public void SetPolylineBurstIndex(int index) { }
	}
	public class RaceSplineSwitchLoop
	{
		public RaceSplineSwitchConfig[] RaceSplineSwitchConfigs;
		private float _duration;
		private float _timer;
		public float Duration { get => default; }
		public float Timer { get => default; }
		public void SetDuration(float duration) { }
		public void OnUpdate(float deltaTime) { }
	}
	[Serializable]
	public struct TransformData
	{
		public Vector3 LocalPosition;
		public Quaternion LocalRotation;
		public Vector3 LocalScale;
	}
	[Serializable]
	public struct VFXTriggerSpeedRange
	{
		public bool IsEnabled;
		public float MinSpeed;
		public float MaxSpeed;
	}
}
namespace Atlas.Gameplay.Kart
{
	[Serializable]
	public struct RaceAIRubberBandingRule
	{
		public static readonly RaceAIRubberBandingRule RaceAIRubberBandingRuleInvalid;
		public float RaceProgressApplicable;
		public float CatchupDistanceFromPlayer;
		public float CatchupSpeedFactor;
		public float SlowDownDistanceFromPlayer;
		public float SlowdownSpeedFactor;
		public bool IsValid { get => default; }
	}
}
namespace Atlas.Gameplay.Player
{
	public static class GameContextPlayerEvents
	{
		public delegate void UsablePickedUpDelegate(GameContextPlayer player, int shuffleTimeMs);
		public delegate void PlayerDelegate(GameContextPlayer player);
		public delegate void PlayerDriftButtonStateDelegate(GameContextPlayer player, bool driftButtonState);
		public delegate void UsableActionDelegate(GameContextPlayer player, UsableDefinition usable, int usesRemaining);
		public delegate void UsableActionDetachDelegate(GameContextPlayer player, UsableDefinition usable, int usesRemaining, bool immediate);
		public delegate void UsableHitPlayerDelegate(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition usable);
		public delegate void UsableHitShieldDelegate(GameContextPlayer hitPlayer, GameContextPlayer throwingPlayer, UsableDefinition usable, UsableDefinition shieldDefinition);
		public delegate void UsableHoppedOverDelegate(GameContextPlayer player, UsableType usableType);
		public delegate void SplatDelegate(string id, bool loop);
	}
	[Serializable]
	public struct PlayerRankingPair
	{
		public GameContextPlayer Player;
		public float PlayerRankValue;
		public NetworkSessionTime PlayerRankTimeStamp;
		public static bool ReverseRankingComparison(PlayerRankingPair first, PlayerRankingPair second) { return default; }
	}
}
namespace Atlas.Gameplay.Usables
{
	public static class UsableManagerEvents
	{
		public delegate void UsableSpawned(Usable usable);
		public delegate void UsableDespawned(UsableDefinition usableDefinition, int amountDespawned);
	}
}
namespace Atlas.Helpers
{
	public class ArcadeRewardsData
	{
		public int RewardID;
		public ArcadeEventDefinition.Medal Medal;
		public bool HalfwayReward;
	}
}
namespace Atlas.League
{
	public class LeagueCharacterPosition
	{
		public DefinitionID CharacterID;
		public int RaceAIGroupIndex;
	}
}
namespace Atlas.Maps
{
	[Serializable]
	public struct IntroTimings
	{
		[SerializeField] private float _beginPortalInStartTime;
		[SerializeField] private float _beginPortalInEndTime;
		[SerializeField] private float _countdownTime;
		public float BeginPortalInStartTime { get => default; }
		public float BeginPortalInEndTime { get => default; }
		public float CountdownTime { get => default; }
	}
}
namespace Atlas.Stats
{
	[Serializable]
	public struct ConditionLocKeyPair
	{
		public DailyChallengeConditionType TypeOfCondition;
		public string LocKey;
	}
	[Serializable]
	public struct DailyChallengeDifficultyValue
	{
		public DailyChallengesConfig.ChallengeDifficulty Difficulty;
		public int ComparisonValue;
	}
}
namespace Atlas.UI
{
	public abstract class ModalData
	{
		public int Priority;
		public UnityAction OnDismiss;
		public abstract string ID { get; }
	}
	public abstract class RepresentationViewBehaviour<TDataType> : MonoBehaviour
	{
		protected TDataType _data;
		public virtual TDataType Data { get => default; set { } }
		public void Refresh() { }
	}
}
namespace Atlas.UI.Screens
{
	[Serializable]
	public struct LobbyPlayer
	{
		public uint Id;
		public string Name;
		public bool IsLocalPlayer;
	}
	[Serializable]
	public struct RankColorData
	{
		public Color Bronze;
		public Color Silver;
		public Color Gold;
		public Color Platinum;
		public Color Diamond;
		public Color Master;
	}
	[Serializable]
	public struct RankLocalisationData
	{
		public string BronzeLocKey;
		public string SilverLocKey;
		public string GoldLocKey;
		public string PlatinumLocKey;
		public string DiamondLocKey;
		public string MasterLocKey;
	}
	[Serializable]
	public struct RankSpriteData
	{
		public Sprite Bronze;
		public Sprite Silver;
		public Sprite Gold;
		public Sprite Platinum;
		public Sprite Diamond;
		public Sprite Master;
	}
}
namespace Code.Atlas.Geometry
{
	[Serializable]
	public struct DistanceAlongPolyLineJob : IJob
	{
		[Serializable]
		public struct DistanceAlongPolylineResult
		{
			public float3 Location;
			public int UpperIndex;
			public int LowerIndex;
		}
		public NativeArray<RacePolyLine.BurstCompatiblePoint> Points;
		public int PointCount;
		public int StartIndex;
		public float DistanceAlong;
		public NativeArray<DistanceAlongPolyLineJob.DistanceAlongPolylineResult> Result;
		public void Execute() { }
	}
	[Serializable]
	public struct FindClosestPointOnPolyLineJob : IJob
	{
		[Serializable]
		public struct ClosestPointResult
		{
			public float3 Location;
			public float DistanceSquared;
			public int UpperIndex;
			public int LowerIndex;
		}
		public float4 Location;
		public NativeArray<RacePolyLine.BurstCompatiblePoint> Points;
		public int PointCount;
		public NativeArray<FindClosestPointOnPolyLineJob.ClosestPointResult> Result;
		public void Execute() { }
	}
}
namespace Core.Containers
{
	public interface IPoolableObject
	{
	}
}
namespace Core.Networking
{
	[Serializable]
	public struct MigrationKartData
	{
		public uint SyncId;
		public Vector3 Position;
		public Quaternion Rotation;
		public short UsableType;
		public byte UsableUsesLeft;
		public byte BattleScore;
		public NetworkSessionTime LastHitTime;
		public sbyte LapsCompleted;
		public Vector2 TrackCoords;
		public bool Halfway;
	}
}
