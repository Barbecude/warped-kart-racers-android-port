using FlatBuffers;

namespace Core.Networking
{
	public struct GameMode : IFlatbufferObject
	{
		private Struct __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public GameMode __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public sbyte State { get { return __p.bb.GetSbyte(__p.bb_pos + 0); } }
		public int StateTime { get { return __p.bb.GetInt(__p.bb_pos + 4); } }
		public uint SyncId { get { return __p.bb.GetUint(__p.bb_pos + 8); } }
		public byte ExtraData { get { return __p.bb.Get(__p.bb_pos + 12); } }

		public static Offset<GameMode> CreateGameMode(FlatBufferBuilder builder, sbyte State, int StateTime, uint SyncId, byte ExtraData)
		{
			builder.Prep(4, 16);
			builder.Pad(3);
			builder.PutByte(ExtraData);
			builder.PutUint(SyncId);
			builder.PutInt(StateTime);
			builder.Pad(3);
			builder.PutSbyte(State);
			return new Offset<GameMode>(builder.Offset);
		}
	}
}
