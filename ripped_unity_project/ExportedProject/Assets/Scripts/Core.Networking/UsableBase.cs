using FlatBuffers;

namespace Core.Networking
{
	public struct UsableBase : IFlatbufferObject
	{
		private Struct __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public UsableBase __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public Vec3 Position { get { return (new Vec3()).__assign(__p.bb_pos + 0, __p.bb); } }
		public byte GroupId { get { return __p.bb.Get(__p.bb_pos + 12); } }
		public byte ChargesRemaining { get { return __p.bb.Get(__p.bb_pos + 13); } }
		public short UsableKey { get { return __p.bb.GetShort(__p.bb_pos + 14); } }
		public byte Action { get { return __p.bb.Get(__p.bb_pos + 16); } }
		public int Time { get { return __p.bb.GetInt(__p.bb_pos + 20); } }

		public static Offset<UsableBase> CreateUsableBase(FlatBufferBuilder builder, float position_X, float position_Y, float position_Z, byte GroupId, byte ChargesRemaining, short UsableKey, byte Action, int Time)
		{
			builder.Prep(4, 24);
			builder.PutInt(Time);
			builder.Pad(3);
			builder.PutByte(Action);
			builder.PutShort(UsableKey);
			builder.PutByte(ChargesRemaining);
			builder.PutByte(GroupId);
			builder.Prep(4, 12);
			builder.PutFloat(position_Z);
			builder.PutFloat(position_Y);
			builder.PutFloat(position_X);
			return new Offset<UsableBase>(builder.Offset);
		}
	}
}
