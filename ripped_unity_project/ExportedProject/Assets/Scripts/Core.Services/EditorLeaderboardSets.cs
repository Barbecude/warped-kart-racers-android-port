using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct EditorLeaderboardSets : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static EditorLeaderboardSets GetRootAsEditorLeaderboardSets(ByteBuffer _bb) { return GetRootAsEditorLeaderboardSets(_bb, new EditorLeaderboardSets()); }
		public static EditorLeaderboardSets GetRootAsEditorLeaderboardSets(ByteBuffer _bb, EditorLeaderboardSets obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public EditorLeaderboardSets __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public EditorLeaderboardSet? Data(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? new EditorLeaderboardSet().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (EditorLeaderboardSet?)null; }
		public int DataLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }

		public static Offset<EditorLeaderboardSets> CreateEditorLeaderboardSets(FlatBufferBuilder builder, VectorOffset dataOffset = default(VectorOffset))
		{
			StartEditorLeaderboardSets(builder);
			AddData(builder, dataOffset);
			return EndEditorLeaderboardSets(builder);
		}

		public static void StartEditorLeaderboardSets(FlatBufferBuilder builder) { builder.StartTable(1); }
		public static void AddData(FlatBufferBuilder builder, VectorOffset dataOffset) { builder.AddOffset(0, dataOffset.Value, 0); }
		public static VectorOffset CreateDataVector(FlatBufferBuilder builder, Offset<EditorLeaderboardSet>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateDataVectorBlock(FlatBufferBuilder builder, Offset<EditorLeaderboardSet>[] data) { return CreateDataVector(builder, data); }
		public static void StartDataVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<EditorLeaderboardSets> EndEditorLeaderboardSets(FlatBufferBuilder builder) { return new Offset<EditorLeaderboardSets> { Value = builder.EndTable() }; }
	}
}
