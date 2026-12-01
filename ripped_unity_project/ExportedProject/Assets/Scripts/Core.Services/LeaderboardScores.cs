using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct LeaderboardScores : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static LeaderboardScores GetRootAsLeaderboardScores(ByteBuffer _bb) { return GetRootAsLeaderboardScores(_bb, new LeaderboardScores()); }
		public static LeaderboardScores GetRootAsLeaderboardScores(ByteBuffer _bb, LeaderboardScores obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public LeaderboardScores __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public int MaxRange { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public LeaderboardScore? Data(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? new LeaderboardScore().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (LeaderboardScore?)null; }
		public int DataLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }
		public LeaderboardScore? LocalPlayerScore { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? new LeaderboardScore().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (LeaderboardScore?)null; } }
		public LeaderboardOccurrence? CurrentOccurrence { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? new LeaderboardOccurrence().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (LeaderboardOccurrence?)null; } }
		public LeaderboardOccurrence? PreviousOccurrence { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 12); return o != 0 ? new LeaderboardOccurrence().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (LeaderboardOccurrence?)null; } }

		public static Offset<LeaderboardScores> CreateLeaderboardScores(FlatBufferBuilder builder, int maxRange = 0, VectorOffset dataOffset = default(VectorOffset), Offset<LeaderboardScore> localPlayerScoreOffset = default(Offset<LeaderboardScore>), Offset<LeaderboardOccurrence> currentOccurrenceOffset = default(Offset<LeaderboardOccurrence>), Offset<LeaderboardOccurrence> previousOccurrenceOffset = default(Offset<LeaderboardOccurrence>))
		{
			StartLeaderboardScores(builder);
			AddPreviousOccurrence(builder, previousOccurrenceOffset);
			AddCurrentOccurrence(builder, currentOccurrenceOffset);
			AddLocalPlayerScore(builder, localPlayerScoreOffset);
			AddData(builder, dataOffset);
			AddMaxRange(builder, maxRange);
			return EndLeaderboardScores(builder);
		}

		public static void StartLeaderboardScores(FlatBufferBuilder builder) { builder.StartTable(5); }
		public static void AddMaxRange(FlatBufferBuilder builder, int maxRange) { builder.AddInt(0, maxRange, 0); }
		public static void AddData(FlatBufferBuilder builder, VectorOffset dataOffset) { builder.AddOffset(1, dataOffset.Value, 0); }
		public static VectorOffset CreateDataVector(FlatBufferBuilder builder, Offset<LeaderboardScore>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateDataVectorBlock(FlatBufferBuilder builder, Offset<LeaderboardScore>[] data) { return CreateDataVector(builder, data); }
		public static void StartDataVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static void AddLocalPlayerScore(FlatBufferBuilder builder, Offset<LeaderboardScore> localPlayerScoreOffset) { builder.AddOffset(2, localPlayerScoreOffset.Value, 0); }
		public static void AddCurrentOccurrence(FlatBufferBuilder builder, Offset<LeaderboardOccurrence> currentOccurrenceOffset) { builder.AddOffset(3, currentOccurrenceOffset.Value, 0); }
		public static void AddPreviousOccurrence(FlatBufferBuilder builder, Offset<LeaderboardOccurrence> previousOccurrenceOffset) { builder.AddOffset(4, previousOccurrenceOffset.Value, 0); }
		public static Offset<LeaderboardScores> EndLeaderboardScores(FlatBufferBuilder builder) { return new Offset<LeaderboardScores> { Value = builder.EndTable() }; }
	}
}
