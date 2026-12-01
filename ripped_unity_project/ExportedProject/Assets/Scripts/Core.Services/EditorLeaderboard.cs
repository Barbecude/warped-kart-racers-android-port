using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct EditorLeaderboard : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static EditorLeaderboard GetRootAsEditorLeaderboard(ByteBuffer _bb) { return GetRootAsEditorLeaderboard(_bb, new EditorLeaderboard()); }
		public static EditorLeaderboard GetRootAsEditorLeaderboard(ByteBuffer _bb, EditorLeaderboard obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public EditorLeaderboard __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public long Duration { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }
		public bool Empty { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }
		public bool SortAscending { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }
		public int RandomScoreMin { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 12); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public int RandomScoreMax { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 14); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public int RandomScoreEnrtryCountMin { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 16); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public int RandomScoreEnrtryCountMax { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 18); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }

		public static Offset<EditorLeaderboard> CreateEditorLeaderboard(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), long duration = 0, bool empty = false, bool sortAscending = false, int randomScoreMin = 0, int randomScoreMax = 0, int randomScoreEnrtryCountMin = 0, int randomScoreEnrtryCountMax = 0)
		{
			StartEditorLeaderboard(builder);
			AddRandomScoreEnrtryCountMax(builder, randomScoreEnrtryCountMax);
			AddRandomScoreEnrtryCountMin(builder, randomScoreEnrtryCountMin);
			AddRandomScoreMax(builder, randomScoreMax);
			AddRandomScoreMin(builder, randomScoreMin);
			AddSortAscending(builder, sortAscending);
			AddEmpty(builder, empty);
			AddDuration(builder, duration);
			AddId(builder, idOffset);
			return EndEditorLeaderboard(builder);
		}

		public static void StartEditorLeaderboard(FlatBufferBuilder builder) { builder.StartTable(8); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddDuration(FlatBufferBuilder builder, long duration) { builder.AddLong(1, duration, 0); }
		public static void AddEmpty(FlatBufferBuilder builder, bool empty) { builder.AddBool(2, empty, false); }
		public static void AddSortAscending(FlatBufferBuilder builder, bool sortAscending) { builder.AddBool(3, sortAscending, false); }
		public static void AddRandomScoreMin(FlatBufferBuilder builder, int randomScoreMin) { builder.AddInt(4, randomScoreMin, 0); }
		public static void AddRandomScoreMax(FlatBufferBuilder builder, int randomScoreMax) { builder.AddInt(5, randomScoreMax, 0); }
		public static void AddRandomScoreEnrtryCountMin(FlatBufferBuilder builder, int randomScoreEnrtryCountMin) { builder.AddInt(6, randomScoreEnrtryCountMin, 0); }
		public static void AddRandomScoreEnrtryCountMax(FlatBufferBuilder builder, int randomScoreEnrtryCountMax) { builder.AddInt(7, randomScoreEnrtryCountMax, 0); }
		public static Offset<EditorLeaderboard> EndEditorLeaderboard(FlatBufferBuilder builder) { return new Offset<EditorLeaderboard> { Value = builder.EndTable() }; }
	}
}
