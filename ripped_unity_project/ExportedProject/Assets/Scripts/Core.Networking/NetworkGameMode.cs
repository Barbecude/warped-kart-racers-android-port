using System;
using FlatBuffers;
using FlatBufferBuilder = FlatBuffers.FlatBufferBuilder;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkGameMode
	{
		public enum NetworkGameModeState
		{
			None = 0,
			LoadingDone = 1,
			Advance = 2,
			Finished = 3,
			ResultsDone = 4,
			ExitGamePlay = 5,
			HostMigration = 6,
		}

		public uint SyncId;
		public NetworkGameModeState State;
		public NetworkSessionTime StateTime;
		public byte ExtraData;

		public static NetworkGameMode FlatBufferToNetworkGameMode(GameMode gameMode, NetworkSessionTime stateTime)
		{
			return new NetworkGameMode
			{
				SyncId = gameMode.SyncId,
				State = (NetworkGameModeState)gameMode.State,
				StateTime = stateTime,
				ExtraData = gameMode.ExtraData
			};
		}

		public Offset<GameMode> ToFlatBuffer(FlatBufferBuilder builder)
		{
			return GameMode.CreateGameMode(builder, (sbyte)State, StateTime.Value, SyncId, ExtraData);
		}
	}
}
