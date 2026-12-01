using System;
using System.Collections.Generic;

namespace Core.Networking
{
	public class NetworkDelegates
	{
		public Action<NetworkPlayer, uint> OnRemotePlayerDisconnected;
		public Action<NetworkGameMode> OnGameModeStarted;
		public Action<NetworkGameMode> OnGameModeUpdated;
		public Action<NetworkEventResult> OnEventResults;
		public Action<short, NetworkPlayer> OnUsableRequested;
		public Action<short> OnUsableResponse;
		public Action<NetworkVoteStart> OnVoteStarted;
		public Action<NetworkVoteUpdate> OnVoteUpdate;
		public Action<NetworkVoteUpdate, VoteEndReason> OnAllPlayersVoted;
		public Action<NetworkVoteResult> OnVoteFinished;
		public Action OnHostAllFinishDataReceived;
		public Action<List<NetworkEventStanding>> OnLocalPlayerFinished;
		public Action<List<NetworkEventStanding>> OnRemotePlayerFinished;
		public Action<List<NetworkEventStanding>> OnLocalPlayerFinishTimeUpdated;
		public Action OnEventTimeExceeded;
		public Action OnResultsFinished;
		public Action<bool> OnHostMigrationStarted;
		public Action<NetworkMigrationState> OnHostMigrationStateReceived;
		public Action<NetworkSessionTime, uint> OnHostMigrationSynced;
		public Action OnHostMigrationCompleted;

		public NetworkDelegates()
		{
			OnRemotePlayerDisconnected = delegate { };
			OnGameModeStarted = delegate { };
			OnGameModeUpdated = delegate { };
			OnEventResults = delegate { };
			OnUsableRequested = delegate { };
			OnUsableResponse = delegate { };
			OnVoteStarted = delegate { };
			OnVoteUpdate = delegate { };
			OnAllPlayersVoted = delegate { };
			OnVoteFinished = delegate { };
			OnHostAllFinishDataReceived = delegate { };
			OnLocalPlayerFinished = delegate { };
			OnRemotePlayerFinished = delegate { };
			OnLocalPlayerFinishTimeUpdated = delegate { };
			OnEventTimeExceeded = delegate { };
			OnResultsFinished = delegate { };
			OnHostMigrationStarted = delegate { };
			OnHostMigrationStateReceived = delegate { };
			OnHostMigrationSynced = delegate { };
			OnHostMigrationCompleted = delegate { };
		}
	}
}
