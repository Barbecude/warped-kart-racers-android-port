using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Match : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Match GetRootAsMatch(ByteBuffer _bb) { return GetRootAsMatch(_bb, new Match()); }
		public static Match GetRootAsMatch(ByteBuffer _bb, Match obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Match __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public MatchType MatchType { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? (MatchType)__bb.GetInt(o + __bb_pos) : default(MatchType); } }
		public Player? OtherPlayers(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? new Player().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (Player?)null; }
		public int OtherPlayersLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }
		public bool Host { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }

		public static Offset<Match> CreateMatch(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), MatchType matchType = default(MatchType), VectorOffset otherPlayersOffset = default(VectorOffset), bool host = false)
		{
			StartMatch(builder);
			AddHost(builder, host);
			AddOtherPlayers(builder, otherPlayersOffset);
			AddMatchType(builder, matchType);
			AddId(builder, idOffset);
			return EndMatch(builder);
		}

		public static void StartMatch(FlatBufferBuilder builder) { builder.StartTable(4); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddMatchType(FlatBufferBuilder builder, MatchType matchType) { builder.AddInt(1, (int)matchType, 0); }
		public static void AddOtherPlayers(FlatBufferBuilder builder, VectorOffset otherPlayersOffset) { builder.AddOffset(2, otherPlayersOffset.Value, 0); }
		public static VectorOffset CreateOtherPlayersVector(FlatBufferBuilder builder, Offset<Player>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateOtherPlayersVectorBlock(FlatBufferBuilder builder, Offset<Player>[] data) { return CreateOtherPlayersVector(builder, data); }
		public static void StartOtherPlayersVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static void AddHost(FlatBufferBuilder builder, bool host) { builder.AddBool(3, host, false); }
		public static Offset<Match> EndMatch(FlatBufferBuilder builder) { return new Offset<Match> { Value = builder.EndTable() }; }
	}
}
