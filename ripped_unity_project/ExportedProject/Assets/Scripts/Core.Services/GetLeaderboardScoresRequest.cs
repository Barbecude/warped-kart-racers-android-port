using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct GetLeaderboardScoresRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static GetLeaderboardScoresRequest GetRootAsGetLeaderboardScoresRequest(ByteBuffer _bb) { return GetRootAsGetLeaderboardScoresRequest(_bb, new GetLeaderboardScoresRequest()); }
		public static GetLeaderboardScoresRequest GetRootAsGetLeaderboardScoresRequest(ByteBuffer _bb, GetLeaderboardScoresRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public GetLeaderboardScoresRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public int RangeMin { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public int RangeMax { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public LeaderboardPlayerScope PlayerScope { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? (LeaderboardPlayerScope)__bb.GetInt(o + __bb_pos) : default(LeaderboardPlayerScope); } }
		public LeaderboardTimeScope TimeScope { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 12); return o != 0 ? (LeaderboardTimeScope)__bb.GetInt(o + __bb_pos) : default(LeaderboardTimeScope); } }
		public bool PreviousOccurrence { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 14); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }

		public static Offset<GetLeaderboardScoresRequest> CreateGetLeaderboardScoresRequest(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), int rangeMin = 0, int rangeMax = 0, LeaderboardPlayerScope playerScope = default(LeaderboardPlayerScope), LeaderboardTimeScope timeScope = default(LeaderboardTimeScope), bool previousOccurrence = false)
		{
			StartGetLeaderboardScoresRequest(builder);
			AddPreviousOccurrence(builder, previousOccurrence);
			AddTimeScope(builder, timeScope);
			AddPlayerScope(builder, playerScope);
			AddRangeMax(builder, rangeMax);
			AddRangeMin(builder, rangeMin);
			AddId(builder, idOffset);
			return EndGetLeaderboardScoresRequest(builder);
		}

		public static void StartGetLeaderboardScoresRequest(FlatBufferBuilder builder) { builder.StartTable(6); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddRangeMin(FlatBufferBuilder builder, int rangeMin) { builder.AddInt(1, rangeMin, 0); }
		public static void AddRangeMax(FlatBufferBuilder builder, int rangeMax) { builder.AddInt(2, rangeMax, 0); }
		public static void AddPlayerScope(FlatBufferBuilder builder, LeaderboardPlayerScope playerScope) { builder.AddInt(3, (int)playerScope, 0); }
		public static void AddTimeScope(FlatBufferBuilder builder, LeaderboardTimeScope timeScope) { builder.AddInt(4, (int)timeScope, 0); }
		public static void AddPreviousOccurrence(FlatBufferBuilder builder, bool previousOccurrence) { builder.AddBool(5, previousOccurrence, false); }
		public static Offset<GetLeaderboardScoresRequest> EndGetLeaderboardScoresRequest(FlatBufferBuilder builder) { return new Offset<GetLeaderboardScoresRequest> { Value = builder.EndTable() }; }
	}
}
