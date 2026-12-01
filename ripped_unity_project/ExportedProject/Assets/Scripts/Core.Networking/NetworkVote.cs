using System;
using FlatBuffers;
using FlatBufferBuilder = FlatBuffers.FlatBufferBuilder;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkVote
	{
		public enum VoteType
		{
			Valid = 0,
			Discarded = 1,
		}

		public uint SyncId;
		public short Data;
		public VoteType Type;

		public Offset<Vote> ToFlatBuffer(FlatBufferBuilder builder)
		{
			return Vote.CreateVote(builder, SyncId, Data, (sbyte)Type);
		}
	}
}
