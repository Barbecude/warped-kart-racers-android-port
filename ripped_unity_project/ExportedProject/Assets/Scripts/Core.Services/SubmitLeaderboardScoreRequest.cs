using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct SubmitLeaderboardScoreRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static SubmitLeaderboardScoreRequest GetRootAsSubmitLeaderboardScoreRequest(ByteBuffer _bb) { return GetRootAsSubmitLeaderboardScoreRequest(_bb, new SubmitLeaderboardScoreRequest()); }
		public static SubmitLeaderboardScoreRequest GetRootAsSubmitLeaderboardScoreRequest(ByteBuffer _bb, SubmitLeaderboardScoreRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public SubmitLeaderboardScoreRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public long Score { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }
		public long OccurrenceStartDate { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }

		public static Offset<SubmitLeaderboardScoreRequest> CreateSubmitLeaderboardScoreRequest(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), long score = 0, long occurrenceStartDate = 0)
		{
			StartSubmitLeaderboardScoreRequest(builder);
			AddOccurrenceStartDate(builder, occurrenceStartDate);
			AddScore(builder, score);
			AddId(builder, idOffset);
			return EndSubmitLeaderboardScoreRequest(builder);
		}

		public static void StartSubmitLeaderboardScoreRequest(FlatBufferBuilder builder) { builder.StartTable(3); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddScore(FlatBufferBuilder builder, long score) { builder.AddLong(1, score, 0); }
		public static void AddOccurrenceStartDate(FlatBufferBuilder builder, long occurrenceStartDate) { builder.AddLong(2, occurrenceStartDate, 0); }
		public static Offset<SubmitLeaderboardScoreRequest> EndSubmitLeaderboardScoreRequest(FlatBufferBuilder builder) { return new Offset<SubmitLeaderboardScoreRequest> { Value = builder.EndTable() }; }
	}
}
