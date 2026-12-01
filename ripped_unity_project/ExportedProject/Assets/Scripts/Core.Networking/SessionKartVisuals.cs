using FlatBuffers;

namespace Core.Networking
{
	public struct SessionKartVisuals : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static SessionKartVisuals GetRootAsSessionKartVisuals(ByteBuffer _bb) { return GetRootAsSessionKartVisuals(_bb, new SessionKartVisuals()); }
		public static SessionKartVisuals GetRootAsSessionKartVisuals(ByteBuffer _bb, SessionKartVisuals obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public SessionKartVisuals __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public short Character { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Kart { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Glider { get { int o = __p.__offset(8); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Antenna { get { int o = __p.__offset(10); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Wheels { get { int o = __p.__offset(12); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Extra1 { get { int o = __p.__offset(14); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Extra2 { get { int o = __p.__offset(16); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Extra3 { get { int o = __p.__offset(18); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }

		public static Offset<SessionKartVisuals> CreateSessionKartVisuals(FlatBufferBuilder builder, short character = 0, short kart = 0, short glider = 0, short antenna = 0, short wheels = 0, short extra1 = 0, short extra2 = 0, short extra3 = 0)
		{
			StartSessionKartVisuals(builder);
			AddExtra3(builder, extra3);
			AddExtra2(builder, extra2);
			AddExtra1(builder, extra1);
			AddWheels(builder, wheels);
			AddAntenna(builder, antenna);
			AddGlider(builder, glider);
			AddKart(builder, kart);
			AddCharacter(builder, character);
			return EndSessionKartVisuals(builder);
		}

		public static void StartSessionKartVisuals(FlatBufferBuilder builder) { builder.StartObject(8); }
		public static void AddCharacter(FlatBufferBuilder builder, short character) { builder.AddShort(0, character, 0); }
		public static void AddKart(FlatBufferBuilder builder, short kart) { builder.AddShort(1, kart, 0); }
		public static void AddGlider(FlatBufferBuilder builder, short glider) { builder.AddShort(2, glider, 0); }
		public static void AddAntenna(FlatBufferBuilder builder, short antenna) { builder.AddShort(3, antenna, 0); }
		public static void AddWheels(FlatBufferBuilder builder, short wheels) { builder.AddShort(4, wheels, 0); }
		public static void AddExtra1(FlatBufferBuilder builder, short extra1) { builder.AddShort(5, extra1, 0); }
		public static void AddExtra2(FlatBufferBuilder builder, short extra2) { builder.AddShort(6, extra2, 0); }
		public static void AddExtra3(FlatBufferBuilder builder, short extra3) { builder.AddShort(7, extra3, 0); }
		public static Offset<SessionKartVisuals> EndSessionKartVisuals(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<SessionKartVisuals>(o);
		}
	}
}
