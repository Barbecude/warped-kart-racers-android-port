using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Leaderboard : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Leaderboard GetRootAsLeaderboard(ByteBuffer _bb) { return GetRootAsLeaderboard(_bb, new Leaderboard()); }
		public static Leaderboard GetRootAsLeaderboard(ByteBuffer _bb, Leaderboard obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Leaderboard __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public string Title { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetTitleBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 6, 1); }
		public byte[] GetTitleArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 6, 1); }
		public LeaderboardOccurrence? CurrentOccurrence { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? new LeaderboardOccurrence().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (LeaderboardOccurrence?)null; } }
		public LeaderboardOccurrence? PreviousOccurrence { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? new LeaderboardOccurrence().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (LeaderboardOccurrence?)null; } }

		public static Offset<Leaderboard> CreateLeaderboard(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), StringOffset titleOffset = default(StringOffset), Offset<LeaderboardOccurrence> currentOccurrenceOffset = default(Offset<LeaderboardOccurrence>), Offset<LeaderboardOccurrence> previousOccurrenceOffset = default(Offset<LeaderboardOccurrence>))
		{
			StartLeaderboard(builder);
			AddPreviousOccurrence(builder, previousOccurrenceOffset);
			AddCurrentOccurrence(builder, currentOccurrenceOffset);
			AddTitle(builder, titleOffset);
			AddId(builder, idOffset);
			return EndLeaderboard(builder);
		}

		public static void StartLeaderboard(FlatBufferBuilder builder) { builder.StartTable(4); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddTitle(FlatBufferBuilder builder, StringOffset titleOffset) { builder.AddOffset(1, titleOffset.Value, 0); }
		public static void AddCurrentOccurrence(FlatBufferBuilder builder, Offset<LeaderboardOccurrence> currentOccurrenceOffset) { builder.AddOffset(2, currentOccurrenceOffset.Value, 0); }
		public static void AddPreviousOccurrence(FlatBufferBuilder builder, Offset<LeaderboardOccurrence> previousOccurrenceOffset) { builder.AddOffset(3, previousOccurrenceOffset.Value, 0); }
		public static Offset<Leaderboard> EndLeaderboard(FlatBufferBuilder builder) { return new Offset<Leaderboard> { Value = builder.EndTable() }; }
	}
}
