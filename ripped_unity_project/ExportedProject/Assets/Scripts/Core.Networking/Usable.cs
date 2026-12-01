using FlatBuffers;

namespace Core.Networking
{
	public struct Usable : IFlatbufferObject
	{
		private Struct __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public Usable __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint SyncId { get { return __p.bb.GetUint(__p.bb_pos + 0); } }
		public UsableBase Base { get { return (new UsableBase()).__assign(__p.bb_pos + 4, __p.bb); } }

		public static Offset<Usable> CreateUsable(FlatBufferBuilder builder, uint SyncId, float base_position_X, float base_position_Y, float base_position_Z, byte base_GroupId, byte base_ChargesRemaining, short base_UsableKey, byte base_Action, int base_Time)
		{
			builder.Prep(4, 28);
			builder.Prep(4, 24);
			builder.PutInt(base_Time);
			builder.Pad(3);
			builder.PutByte(base_Action);
			builder.PutShort(base_UsableKey);
			builder.PutByte(base_ChargesRemaining);
			builder.PutByte(base_GroupId);
			builder.Prep(4, 12);
			builder.PutFloat(base_position_Z);
			builder.PutFloat(base_position_Y);
			builder.PutFloat(base_position_X);
			builder.PutUint(SyncId);
			return new Offset<Usable>(builder.Offset);
		}
	}
}
