using FlatBuffers;

namespace Core.Networking
{
	public struct CarBase : IFlatbufferObject
	{
		private Struct __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public CarBase __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public sbyte BattleScore { get { return __p.bb.GetSbyte(__p.bb_pos + 0); } }
		public int LastHitTime { get { return __p.bb.GetInt(__p.bb_pos + 4); } }

		public static Offset<CarBase> CreateCarBase(FlatBufferBuilder builder, sbyte BattleScore, int LastHitTime)
		{
			builder.Prep(4, 8);
			builder.PutInt(LastHitTime);
			builder.Pad(3);
			builder.PutSbyte(BattleScore);
			return new Offset<CarBase>(builder.Offset);
		}
	}
}
