using FlatBuffers;

namespace Core.Networking
{
	public struct Car : IFlatbufferObject
	{
		private Struct __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public Car __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint SyncId { get { return __p.bb.GetUint(__p.bb_pos + 0); } }
		public CarBase Base { get { return (new CarBase()).__assign(__p.bb_pos + 4, __p.bb); } }

		public static Offset<Car> CreateCar(FlatBufferBuilder builder, uint SyncId, sbyte base_BattleScore, int base_LastHitTime)
		{
			builder.Prep(4, 12);
			builder.Prep(4, 8);
			builder.PutInt(base_LastHitTime);
			builder.Pad(3);
			builder.PutSbyte(base_BattleScore);
			builder.PutUint(SyncId);
			return new Offset<Car>(builder.Offset);
		}
	}
}
