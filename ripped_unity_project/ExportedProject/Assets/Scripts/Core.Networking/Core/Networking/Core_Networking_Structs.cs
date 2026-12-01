using System;
using System.Collections.Generic;
using FlatBuffers;
using FlatBufferBuilder = FlatBuffers.FlatBufferBuilder;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkVoteHistory
	{
		public int Round;
		public short Map1;
		public short Type1;
		public short Map2;
		public short Type2;
		public short WinningMap;
		public short WinningType;
		public List<NetworkVote> Votes;
	}

	[Serializable]
	public struct NetworkScore
	{
		public enum ScoreType
		{
			Position = 0,
			MostHit = 1,
		}

		public uint SyncId;
		public uint Score;
		public ScoreType Type;

		public Offset<EventScore> ToFlatBuffer(FlatBufferBuilder builder)
		{
			return EventScore.CreateEventScore(builder, SyncId, (short)Score, (byte)Type);
		}
	}

	[Serializable]
	public struct NetworkEventStanding
	{
		public uint SyncId;
		public uint BattleScore;
		public NetworkSessionTime TimeStamp;
		public float SplinePosition;
		public bool Dnf;

		public Offset<EventStanding> ToFlatBuffer(FlatBufferBuilder builder)
		{
			return EventStanding.CreateEventStanding(builder, SyncId, (byte)BattleScore, TimeStamp.Value, SplinePosition, Dnf);
		}
	}

	[Serializable]
	public struct NetworkEventFinishStanding
	{
		public NetworkEventStanding Standing;
		public uint TotalScore;
	}
}
