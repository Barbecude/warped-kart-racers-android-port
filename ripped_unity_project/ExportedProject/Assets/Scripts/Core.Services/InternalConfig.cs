using System;
using System.Collections.Generic;

namespace Core.Services
{
	public partial class Internal : Client
	{
		private delegate ErrorCode NativeFunc(IntPtr buffer);
		public delegate void ManagedHandler(IntPtr buffer, int size);
		public delegate string ManagedHandlerString(IntPtr buffer, int size);
		public delegate byte ManagedHandlerBool(IntPtr buffer, int size);
		public delegate int ManagedHandlerInt(IntPtr buffer, int size);

		private class NativeRequest
		{
			public int Id;
			public float StartTime;
			public RequestPayload RequestType;
			public object Result;
			public bool Completed;
			public Action<object> CompletionCallback;
			public ErrorCode CreationErrorCode;
		}

		private class BuilderBuffer : ByteBuffer.IArrayAllocator
		{
			private readonly byte[] data;

			public BuilderBuffer(int size)
			{
				data = new byte[size];
			}

			public object AllocateArray()
			{
				return data;
			}
		}

		private class XLIndexSetRequest
		{
			public string id;
			public Dictionary<string, object> properties;
			public object payload;
		}

		public struct NativeConfig
		{
			public ManagedHandler responseHandler;
			public ManagedHandler localPlayerAuthenicatedHandler;
			public ManagedHandler localPlayerUnauthenicatedHandler;
			public ManagedHandler groupJoinedHandler;
			public ManagedHandler groupJoinedUpdateHandler;
			public ManagedHandler groupLeftHandler;
			public ManagedHandler groupMemberJoinedHandler;
			public ManagedHandler groupMemberLeftHandlerHandler;
			public ManagedHandler groupLeaderChangedHandler;
			public ManagedHandler connectedHandler;
			public ManagedHandler disconnectedHandler;
			public ManagedHandler matchStartedHandler;
			public ManagedHandler matchLeftHandler;
			public ManagedHandler matchQueueJoinedHandler;
			public ManagedHandler matchQueueUpdatedHandler;
			public ManagedHandler matchQueueLeftHandler;
			public IntPtr matchDataHandler;
			public ManagedHandler playerAuthenticatedHandler;
			public ManagedHandler playerUnauthenticatedHandler;
			public ManagedHandler achievementsUpdatedHandler;
			public ManagedHandler leaderboardSetsUpdatedHandler;
			public ManagedHandler leaderboardScoresUpdatedHandler;
			public ManagedHandler logHandler;
			public int logLevel;
			public ManagedHandler saveUpdatedHandler;
			public ManagedHandler saveRecommendedHandler;
			public ManagedHandler saveAccountStatusUpdatedHandler;
			public ManagedHandler saveAccountAuthenticatedHandler;
			public ManagedHandler saveAccountUnauthenticatedHandler;
			public ManagedHandler saveAccountStorageFullHandler;
			public ManagedHandler keySetHandler;
			public ManagedHandlerString keyGetHandler;
			public ManagedHandler keyDeleteHandler;
			public ManagedHandlerBool keyExistsHandler;
			public ManagedHandler keyDeleteAllHandler;
			public ManagedHandlerInt networkReachabilityHandler;
			public ManagedHandler sessionOtherPlayerDataUpdatedHandler;
			public ManagedHandler sessionOwnDataUpdatedHandler;
			public ManagedHandler sessionPlayerConnectedHandler;
			public ManagedHandler sessionPlayerDisconnectedHandler;
			public ManagedHandler sessionPlayerActiveHandler;
			public ManagedHandler sessionPlayerInactiveHandler;
			public ManagedHandler sessionJoinedHandler;
			public ManagedHandler sessionLeftHandler;
			public ManagedHandler sessionHostChangedHandler;
			public ManagedHandler replicatorDataHandler;
			public ManagedHandler linkedHandler;
			public IntPtr matchLeaveFuncOut;
			public IntPtr matchSendDataToHostFuncOut;
			public IntPtr matchSendDataToPlayersFuncOut;
			public IntPtr matchSendDataToPlayerFuncOut;
			public IntPtr matchPlayerConnectedFuncOut;
			public IntPtr matchSendAllData;
			public IntPtr matchReceiveAllData;
			public string guestName;
			public int photonLogLevel;
			public int photonRegion;
			public byte photonRelayOnly;
			public byte photonUseTCP;
			public byte photonCompression;
			public byte photonTrafficStats;
			public string photonAppId;
			public string photonAppVersion;
			public string photonMatchmakingId;
			public int photonMatchTTLMs;
			public int photonGroupTTLMs;
			public int photonMatchmakingTimeoutMs;
			public int photonMatchmakingMatchStartTimeoutMs;
			public int photonIncomingUnreliableCommandLimit;
			public int photonOutgoingCommandLimit;
			public int photonDisconnectTimeoutMs;
			public int photonQuickResendAttempts;
			public byte photonUseAlternativePorts;
			public string editorHost;
			public IntPtr editorLeaderboardSets;
			public int saveCount;
			public int saveStorageSize;
			public string iCloudContainer;
			public byte useApplePlatform;
			public byte editorPersistLocalPlayerId;
			public string createGroupCode;
			public int groupIdLength;
			public int sessionDataMaxSize;
			public int sessionFailedSendLogErrorThreshold;
			public int sessionTimeQueryIntervalMs;
			public int sessionTimeBroadcastIntervalMs;
			public string defaultLocale;
			public string defaultLanguage;
		}
	}
}
