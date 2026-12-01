using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct EditorLeaderboardSet : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static EditorLeaderboardSet GetRootAsEditorLeaderboardSet(ByteBuffer _bb) { return GetRootAsEditorLeaderboardSet(_bb, new EditorLeaderboardSet()); }
		public static EditorLeaderboardSet GetRootAsEditorLeaderboardSet(ByteBuffer _bb, EditorLeaderboardSet obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public EditorLeaderboardSet __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public EditorLeaderboard? Leaderboards(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? new EditorLeaderboard().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (EditorLeaderboard?)null; }
		public int LeaderboardsLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }

		public static Offset<EditorLeaderboardSet> CreateEditorLeaderboardSet(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), VectorOffset leaderboardsOffset = default(VectorOffset))
		{
			StartEditorLeaderboardSet(builder);
			AddLeaderboards(builder, leaderboardsOffset);
			AddId(builder, idOffset);
			return EndEditorLeaderboardSet(builder);
		}

		public static void StartEditorLeaderboardSet(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddLeaderboards(FlatBufferBuilder builder, VectorOffset leaderboardsOffset) { builder.AddOffset(1, leaderboardsOffset.Value, 0); }
		public static VectorOffset CreateLeaderboardsVector(FlatBufferBuilder builder, Offset<EditorLeaderboard>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateLeaderboardsVectorBlock(FlatBufferBuilder builder, Offset<EditorLeaderboard>[] data) { return CreateLeaderboardsVector(builder, data); }
		public static void StartLeaderboardsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<EditorLeaderboardSet> EndEditorLeaderboardSet(FlatBufferBuilder builder) { return new Offset<EditorLeaderboardSet> { Value = builder.EndTable() }; }
	}
}
