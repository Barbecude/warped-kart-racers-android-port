using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct LeaderboardSet : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static LeaderboardSet GetRootAsLeaderboardSet(ByteBuffer _bb) { return GetRootAsLeaderboardSet(_bb, new LeaderboardSet()); }
		public static LeaderboardSet GetRootAsLeaderboardSet(ByteBuffer _bb, LeaderboardSet obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public LeaderboardSet __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public string Title { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetTitleBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 6, 1); }
		public byte[] GetTitleArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 6, 1); }
		public Leaderboard? Leaderboards(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? new Leaderboard().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (Leaderboard?)null; }
		public int LeaderboardsLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }

		public static Offset<LeaderboardSet> CreateLeaderboardSet(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), StringOffset titleOffset = default(StringOffset), VectorOffset leaderboardsOffset = default(VectorOffset))
		{
			StartLeaderboardSet(builder);
			AddLeaderboards(builder, leaderboardsOffset);
			AddTitle(builder, titleOffset);
			AddId(builder, idOffset);
			return EndLeaderboardSet(builder);
		}

		public static void StartLeaderboardSet(FlatBufferBuilder builder) { builder.StartTable(3); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddTitle(FlatBufferBuilder builder, StringOffset titleOffset) { builder.AddOffset(1, titleOffset.Value, 0); }
		public static void AddLeaderboards(FlatBufferBuilder builder, VectorOffset leaderboardsOffset) { builder.AddOffset(2, leaderboardsOffset.Value, 0); }
		public static VectorOffset CreateLeaderboardsVector(FlatBufferBuilder builder, Offset<Leaderboard>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateLeaderboardsVectorBlock(FlatBufferBuilder builder, Offset<Leaderboard>[] data) { return CreateLeaderboardsVector(builder, data); }
		public static void StartLeaderboardsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<LeaderboardSet> EndLeaderboardSet(FlatBufferBuilder builder) { return new Offset<LeaderboardSet> { Value = builder.EndTable() }; }
	}
}
