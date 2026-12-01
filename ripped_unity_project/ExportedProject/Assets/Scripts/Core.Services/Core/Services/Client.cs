using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

namespace Core.Services
{
	public class ServicesException : Exception
	{
		public ErrorCode Code { get; protected set; }

		public ServicesException() { }

		public ServicesException(string message) : base(message) { }

		public ServicesException(ErrorCode code) : base(GetMessage(code))
		{
			Code = code;
		}

		public override string ToString()
		{
			return GetMessage(Code);
		}

		private static string GetMessage(ErrorCode code)
		{
			return string.Format("Services error: {0}", code);
		}
	}

	public delegate void MatchReceiveDataFunc(string fromPlayerId, uint fromPlayerSyncId, IntPtr buffer, uint size, byte reliable);

	public abstract class Client
	{
		public struct ConfigLeaderboard
		{
			public string Id;
			public TimeSpan Duration;
			public bool Empty;
			public bool SortAscending;
			public int RandomScoreMin;
			public int RandomScoreMax;
			public int RandomScoreEntryCountMin;
			public int RandomScoreEntryCountMax;
		}

		public struct ConfigLeaderboardSet
		{
			public string Id;
			public List<ConfigLeaderboard> Leaderboards;
		}

		public struct Config
		{
			public string EditorHost;
			public List<ConfigLeaderboardSet> EditorLeaderboardSets;
			public string GuestName;
			public string iCloudContainer;
			public int SaveCount;
			public int SaveStorageSize;
			public int MaxAsyncRequests;
			public TimeSpan Timeout;
			public LogLevel PhotonLogLevel;
			public string PhotonAppId;
			public string PhotonAppVersion;
			public string PhotonMatchmakingId;
			public PhotonRegion PhotonRegion;
			public TimeSpan PhotonMatchTTL;
			public TimeSpan PhotonGroupTTL;
			public TimeSpan PhotonMatchmakingTimeout;
			public TimeSpan PhotonMatchmakingMatchStartTimeout;
			public TimeSpan PhotonTimeResyncInterval;
			public TimeSpan PhotonDisconnectTimeout;
			public int PhotonIncomingUnreliableCommandLimit;
			public int PhotonOutgoingCommandLimit;
			public int PhotonQuickResentAttempts;
			public bool PhotonRelayOnly;
			public bool PhotonUseTCP;
			public bool PhotonUseAlternativePorts;
			public bool PhotonCompression;
			public bool PhotonTrafficStats;
			public bool UseApplePlatform;
			public bool LogConsole;
			public bool LogConsoleVariants;
			public bool LogConsoleErrorsAsWarninings;
			public Action<object> LogConsoleInfoFunc;
			public Action<object> LogConsoleWarningFunc;
			public Action<object> LogConsoleErrorFunc;
			public bool LogTruncation;
			public bool LogFormatted;
			public bool EditorPersistLocalPlayerId;
			public bool IgnoreNetworkRechability;
			public IntPtr OnMatchDataNative;
			public MatchReceiveDataFunc OnMatchDataManaged;
			public string CreateGroupCode;
			public int GroupIdLength;
			public string DefaultLocale;
			public string DefaultLanguage;
			public string XLKey;
			public string XLSecret;
			public int ReplicatorSerializationRate;
		}

		public struct ScoreInput
		{
			public long Value;
			public long OccurenceStartDate;
		}

		public struct ReplicationStats
		{
			public int UpdateCount;
			public int SendCount;
			public int RecvCount;
			public int StreamsIn;
			public int StreamsOut;
			public TimeSpan RecvDeltaSum;
			public TimeSpan RecvDeltaMin;
			public TimeSpan RecvDeltaMax;
			public TimeSpan SendDeltaSum;
			public TimeSpan SendDeltaMin;
			public TimeSpan SendDeltaMax;

			public void Reset()
			{
				UpdateCount = 0;
				SendCount = 0;
				RecvCount = 0;
				StreamsIn = 0;
				StreamsOut = 0;
				RecvDeltaSum = TimeSpan.Zero;
				RecvDeltaMin = TimeSpan.MaxValue;
				RecvDeltaMax = TimeSpan.MinValue;
				SendDeltaSum = TimeSpan.Zero;
				SendDeltaMin = TimeSpan.MaxValue;
				SendDeltaMax = TimeSpan.MinValue;
			}
		}

		public Action<Player> OnPlayerAuthenticated;
		public Action OnPlayerUnauthenticated;
		public Action OnLocalPlayerUnauthenticated;
		public Action<Player> OnLocalPlayerAuthenticated;
		public Action<Group> OnGroupJoined;
		public Action<GroupJoinedUpdateReason> OnGroupJoinedUpdate;
		public Action<GroupLeftReason> OnGroupLeft;
		public Action<Player> OnGroupMemberJoined;
		public Action<Player> OnGroupMemberLeft;
		public Action<Player> OnGroupLeaderChanged;
		public Action<Achievements> OnAchievementsUpdated;
		public Action<Match> OnMatchStarted;
		public Action OnMatchLeft;
		public Action OnMatchQueueJoined;
		public Action<MatchQueueUpdateReason> OnMatchQueueUpdate;
		public Action<MatchQueueLeftReason> OnMatchQueueLeft;
		public Action OnConnected;
		public Action<DisconnectCause> OnDisconnected;
		public Action<Save> OnSaveUpdated;
		public Action<SaveRecommendedReason> OnSaveRecommended;
		public Action<SaveAccountStatus> OnSaveAccountStatusUpdated;
		public Action OnSaveAccountAuthenticated;
		public Action OnSaveAccountUnauthenticated;
		public Action OnSaveAccountStorageFull;
		public Action<LeaderboardSets> OnLeaderboardSetsUpdated;
		public Action<LeaderboardScores> OnLeaderboardScoresUpdated;
		public Action<Player> OnSessionOtherPlayerDataUpdated;
		public Action OnSessionOwnDataUpdated;
		public Action<Player> OnSessionPlayerConnected;
		public Action<Player> OnSessionPlayerDisconnected;
		public Action<Player> OnSessionPlayerActive;
		public Action<Player> OnSessionPlayerInactive;
		public Action OnSessionJoined;
		public Action OnSessionLeft;
		public Action<Player> OnSessionHostChanged;
		public Action<string> OnLog;
		public Action<bool> OnReplicatorDataUpdateEnabled;
		public Action<string> OnLinked;

		public static Client Create()
		{
			return new Internal();
		}

		protected Client()
		{
			OnPlayerAuthenticated = delegate { };
			OnPlayerUnauthenticated = delegate { };
			OnLocalPlayerUnauthenticated = delegate { };
			OnLocalPlayerAuthenticated = delegate { };
			OnGroupJoined = delegate { };
			OnGroupJoinedUpdate = delegate { };
			OnGroupLeft = delegate { };
			OnGroupMemberJoined = delegate { };
			OnGroupMemberLeft = delegate { };
			OnGroupLeaderChanged = delegate { };
			OnAchievementsUpdated = delegate { };
			OnMatchStarted = delegate { };
			OnMatchLeft = delegate { };
			OnMatchQueueJoined = delegate { };
			OnMatchQueueUpdate = delegate { };
			OnMatchQueueLeft = delegate { };
			OnConnected = delegate { };
			OnDisconnected = delegate { };
			OnSaveUpdated = delegate { };
			OnSaveRecommended = delegate { };
			OnSaveAccountStatusUpdated = delegate { };
			OnSaveAccountAuthenticated = delegate { };
			OnSaveAccountUnauthenticated = delegate { };
			OnSaveAccountStorageFull = delegate { };
			OnLeaderboardSetsUpdated = delegate { };
			OnLeaderboardScoresUpdated = delegate { };
			OnSessionOtherPlayerDataUpdated = delegate { };
			OnSessionOwnDataUpdated = delegate { };
			OnSessionPlayerConnected = delegate { };
			OnSessionPlayerDisconnected = delegate { };
			OnSessionPlayerActive = delegate { };
			OnSessionPlayerInactive = delegate { };
			OnSessionJoined = delegate { };
			OnSessionLeft = delegate { };
			OnSessionHostChanged = delegate { };
			OnLog = delegate { };
			OnReplicatorDataUpdateEnabled = delegate { };
			OnLinked = delegate { };
		}

		public abstract void Initialise(Config userConfigIn);
		public abstract void Finalise();
		public abstract void Update();
		public abstract string GetLastLog();
		public abstract ErrorCode GetLastErrorCode();
		public abstract DisconnectCause GetLastDisconnectCause();
		public abstract MatchQueueLeftReason GetLastMatchQueueLeftReason();
		public abstract void SetLogLevel(LogLevel logLevel);
		public abstract void SetErrorAsyncRequests(bool error);
		public abstract string GetProtocolVersion();
		public abstract bool IsBlockingNetworkTaskPending();
		public abstract bool IsBlockingSaveTaskPending();
		public abstract MatchNetworkInputFuncs GetMatchNetworkInputFuncs();
		public abstract bool SendMatchDataToPlayers(IntPtr data, uint size, bool reliable);
		public abstract bool SendMatchDataToPlayer(IntPtr data, uint size, FixedString64Bytes playerId, bool reliable);
		public abstract bool SendMatchDataToPlayer(NativeArray<byte> data, FixedString64Bytes playerId, bool reliable);
		public abstract bool SendMatchDataToHost(IntPtr data, uint size, bool reliable);
		public abstract bool SendMatchDataToHost(NativeArray<byte> data, bool reliable);
		public abstract bool SendAllData();
		public abstract bool ReceiveAllData();
		public abstract ReplicationStats GetReplicationStats();
		public abstract void UpdateReplicatorData();
		public abstract void SetReplicatorDataUpdateEnabled(bool enabled);
		public abstract bool GetReplicatorDataUpdateEnabled();
		public abstract int GetReplicatorSerializationRate();
		public abstract int GetReplicatorMaxOutputStreamCount();
		public abstract int GetReplicatorMaxInputStreamCount();
		public abstract void SetReplicatorSerializationRate(int rate);
		public abstract bool IsMatchPlayerConnected(FixedString64Bytes playerId);
		public abstract bool IsMatchStarted();
		public abstract ErrorCode ShowLeaderboards();

		// Note: UniTask<T> generic async signatures from dump.cs (GetLeaderboardSets, GetLeaderboardScores,
		// ReadSave, WriteSave, GetSaves, ResolveSave, DeleteSave, SyncSave, GetAchievements, ResetAchievements,
		// ProgressAchievements, Login, GetPlayer, GetLocalPlayer, GetGroup, CreateGroup, JoinGroup,
		// SyncNetworkTime) are omitted because UniRx.Async/UniTask.cs currently defines only non-generic
		// UniTask : MonoBehaviour. Synchronous offline equivalents live on Core.Services.Internal.

		public abstract global::UniTask SubmitLeaderboardScores(Dictionary<string, long> scores);
		public abstract global::UniTask SubmitLeaderboardScores(Dictionary<string, ScoreInput> scores);
		public abstract ErrorCode AdvanceRecurringLeadeboards();
		public abstract ErrorCode AddLeaderboardScores(FixedString64Bytes leaderboardId);
		public abstract ErrorCode ClearLeaderboardScores(FixedString64Bytes leaderboardId);
		public abstract FixedString64Bytes GetLocale();
		public abstract FixedString64Bytes GetLanguage();
		public abstract bool GetConnectionUseAlternativePorts();
		public abstract void SetConnectionUseAlternativePorts(bool enabled);
		public abstract DisconnectCause GetPreviousDisconnectCause();
		public abstract FixedString64Bytes GetConnectionRegion();
		public abstract FixedString64Bytes GetConnectionProtocol();
		public abstract int GetConnectionRTT();
		public abstract int GetConnectionRTTVariance();
		public abstract int GetConnectionErrorCount();
		public abstract int GetConnectionWarningCount();
		public abstract int GetConnectionId();
		public abstract FixedString512Bytes GetConnectionStats();
		public abstract FixedString512Bytes GetConnectionTrafficStatsInbound();
		public abstract FixedString512Bytes GetConnectionTrafficStatsOutbound();
		public abstract FixedString512Bytes GetConnectionTrafficStats();
		public abstract FixedString64Bytes GetEncodedRegionCode(int region);
		public abstract bool IsConnected();
		public abstract bool IsConnecting();
		public abstract bool IsGenuine();
		public abstract bool HasFeature(OptionalFeature feature);
		public abstract void RequestReview();
		public abstract void Share(FixedString512Bytes content, int x, int y);
		public abstract void ClearLocalSaveStorage();
		public abstract uint GetMaxSaveSize();
		public abstract bool AreRemoteSavesReachable();
		public abstract bool AreRemoteSavesBackgroundSyncing();
		public abstract string GetSaveAccountId();
		public abstract SaveAccountStatus GetSaveAccountStatus();
		public abstract SaveEnvironment GetSaveEnvironment();
		public abstract ErrorCode DeleteRemoteSave(uint index);
		public abstract ErrorCode WriteRemoteSave(uint index, long fromAddress, uint size);
		public abstract global::UniTask Connect();
		public abstract void Disconnect();
		public abstract bool IsMatchQueued();
		public abstract TimeSpan GetMatchQueueMatchStartCountdown();
		public abstract bool LeaveMatch();
		public abstract global::UniTask LeaveMatchQueue();
		public abstract global::UniTask FindPublicMatch();
		public abstract global::UniTask FindPublicMatch(FindPublicMatchParams args);
		public abstract global::UniTask CreatePrivateMatch();
		public abstract ErrorCode ShowAchievements();
		public abstract global::UniTask Logout();
		public abstract uint GetPlayerSyncId();
		public abstract ErrorCode AuthenticateLocalPlayer();
		public abstract ErrorCode UnAuthenticateLocalPlayer();
		public abstract ErrorCode SetLocalPlayerUnderAge(bool underAge);
		public abstract ErrorCode SetLocalPlayerMultiplayerRestricted(bool restricted);
		public abstract bool IsLocalPlayerAuthenticated();
		public abstract bool IsLocalPlayerUnderAge();
		public abstract bool IsLocalPlayerMultiplayerRestricted();
		public abstract global::UniTask LeaveGroup();
		public abstract ErrorCode CancelJoinGroup();
		public abstract ErrorCode GetGroupLeaveMatchQueueError();
		public abstract bool CanGroupLeaveMatchQueue();
		public abstract bool IsInGroup();
		public abstract bool IsGroupLeader();
		public abstract bool IsPlayerGroupLeader(FixedString64Bytes playerId);
		public abstract bool IsPlayerGroupMember(FixedString64Bytes playerId);
		public abstract FixedString64Bytes GetSessionId();
		public abstract int GetSessionTime();
		public abstract int GetSessionLocalTime();
		public abstract int GetSessionTimeOffset();
		public abstract uint GetMaxSessionDataSize();
		public abstract ErrorCode SetOwnSessionData(IntPtr data, uint size, bool force = false);
		public abstract void GetOwnSessionData(IntPtr targetBuffer, IntPtr outSize);
		public abstract ErrorCode ClearOwnSessionData();
		public abstract ErrorCode RequestOtherPlayersSessionData();
		public abstract ErrorCode ReadOtherPlayerSessionData(FixedString64Bytes playerId, IntPtr targetBuffer, IntPtr outSize);
		public abstract bool IsInSession();
		public abstract bool IsSessionHost();
		public abstract bool IsSessionPlayerHost(FixedString64Bytes playerId);
		public abstract bool IsSessionPlayerConnected(FixedString64Bytes playerId);
		public abstract bool KickOtherSessionPlayer(FixedString64Bytes playerId);
		public abstract DateTime GetNetworkTime();
		public abstract bool HasSyncedNetworkTime();
		public abstract ErrorCode ShowGameCenterAccessPoint(GameCenterAccessPointLocation location, bool localeIndependant, bool showHighlights);
		public abstract ErrorCode HideGameCenterAccessPoint();
		public abstract ErrorCode SetGameCenterAccessPointFocused(bool focused);
		public abstract ErrorCode SelectGameCenterAccessPoint();
		public abstract global::UniTask SetIndex(string name, string id, Dictionary<string, object> properties, object payload);
		public abstract NetworkReachability GetNetworkReachability();

		public static uint Hash(FixedString64Bytes str)
		{
			return Internal.HashImpl(str);
		}
	}
}
