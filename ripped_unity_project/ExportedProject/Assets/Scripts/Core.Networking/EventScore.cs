using FlatBuffers;

namespace Core.Networking
{
	public struct EventScore : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static EventScore GetRootAsEventScore(ByteBuffer _bb) { return GetRootAsEventScore(_bb, new EventScore()); }
		public static EventScore GetRootAsEventScore(ByteBuffer _bb, EventScore obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public EventScore __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint SyncId { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetUint(o + __p.bb_pos) : (uint)0; } }
		public short RoundScore { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public byte Type { get { int o = __p.__offset(8); return o != 0 ? __p.bb.Get(o + __p.bb_pos) : (byte)0; } }

		public static Offset<EventScore> CreateEventScore(FlatBufferBuilder builder, uint syncId = 0, short roundScore = 0, byte type = 0)
		{
			StartEventScore(builder);
			AddSyncId(builder, syncId);
			AddRoundScore(builder, roundScore);
			AddType(builder, type);
			return EndEventScore(builder);
		}

		public static void StartEventScore(FlatBufferBuilder builder) { builder.StartObject(3); }
		public static void AddSyncId(FlatBufferBuilder builder, uint syncId) { builder.AddUint(0, syncId, 0); }
		public static void AddRoundScore(FlatBufferBuilder builder, short roundScore) { builder.AddShort(1, roundScore, 0); }
		public static void AddType(FlatBufferBuilder builder, byte type) { builder.AddByte(2, type, 0); }
		public static Offset<EventScore> EndEventScore(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<EventScore>(o);
		}
	}
}
