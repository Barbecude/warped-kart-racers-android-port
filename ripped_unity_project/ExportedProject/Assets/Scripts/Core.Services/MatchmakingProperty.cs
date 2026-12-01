using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct MatchmakingProperty : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static MatchmakingProperty GetRootAsMatchmakingProperty(ByteBuffer _bb) { return GetRootAsMatchmakingProperty(_bb, new MatchmakingProperty()); }
		public static MatchmakingProperty GetRootAsMatchmakingProperty(ByteBuffer _bb, MatchmakingProperty obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public MatchmakingProperty __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Key { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetKeyBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetKeyArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public string Value { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetValueBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 6, 1); }
		public byte[] GetValueArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 6, 1); }

		public static Offset<MatchmakingProperty> CreateMatchmakingProperty(FlatBufferBuilder builder, StringOffset keyOffset = default(StringOffset), StringOffset valueOffset = default(StringOffset))
		{
			StartMatchmakingProperty(builder);
			AddValue(builder, valueOffset);
			AddKey(builder, keyOffset);
			return EndMatchmakingProperty(builder);
		}

		public static void StartMatchmakingProperty(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset) { builder.AddOffset(0, keyOffset.Value, 0); }
		public static void AddValue(FlatBufferBuilder builder, StringOffset valueOffset) { builder.AddOffset(1, valueOffset.Value, 0); }
		public static Offset<MatchmakingProperty> EndMatchmakingProperty(FlatBufferBuilder builder) { return new Offset<MatchmakingProperty> { Value = builder.EndTable() }; }
	}
}
