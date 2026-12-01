using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct LeaderboardOccurrence : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static LeaderboardOccurrence GetRootAsLeaderboardOccurrence(ByteBuffer _bb) { return GetRootAsLeaderboardOccurrence(_bb, new LeaderboardOccurrence()); }
		public static LeaderboardOccurrence GetRootAsLeaderboardOccurrence(ByteBuffer _bb, LeaderboardOccurrence obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public LeaderboardOccurrence __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public long StartDate { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }
		public long NextStartDate { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }

		public static Offset<LeaderboardOccurrence> CreateLeaderboardOccurrence(FlatBufferBuilder builder, long startDate = 0, long nextStartDate = 0)
		{
			StartLeaderboardOccurrence(builder);
			AddNextStartDate(builder, nextStartDate);
			AddStartDate(builder, startDate);
			return EndLeaderboardOccurrence(builder);
		}

		public static void StartLeaderboardOccurrence(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddStartDate(FlatBufferBuilder builder, long startDate) { builder.AddLong(0, startDate, 0); }
		public static void AddNextStartDate(FlatBufferBuilder builder, long nextStartDate) { builder.AddLong(1, nextStartDate, 0); }
		public static Offset<LeaderboardOccurrence> EndLeaderboardOccurrence(FlatBufferBuilder builder) { return new Offset<LeaderboardOccurrence> { Value = builder.EndTable() }; }
	}
}
