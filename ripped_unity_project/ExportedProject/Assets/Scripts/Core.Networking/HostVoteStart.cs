using FlatBuffers;

namespace Core.Networking
{
	public struct HostVoteStart : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostVoteStart GetRootAsHostVoteStart(ByteBuffer _bb) { return GetRootAsHostVoteStart(_bb, new HostVoteStart()); }
		public static HostVoteStart GetRootAsHostVoteStart(ByteBuffer _bb, HostVoteStart obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostVoteStart __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public short Map1 { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Type1 { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Map2 { get { int o = __p.__offset(8); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Type2 { get { int o = __p.__offset(10); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public int CompleteTimeStamp { get { int o = __p.__offset(12); return o != 0 ? __p.bb.GetInt(o + __p.bb_pos) : 0; } }

		public static Offset<HostVoteStart> CreateHostVoteStart(FlatBufferBuilder builder, short map1 = 0, short type1 = 0, short map2 = 0, short type2 = 0, int completeTimeStamp = 0)
		{
			StartHostVoteStart(builder);
			AddCompleteTimeStamp(builder, completeTimeStamp);
			AddType2(builder, type2);
			AddMap2(builder, map2);
			AddType1(builder, type1);
			AddMap1(builder, map1);
			return EndHostVoteStart(builder);
		}

		public static void StartHostVoteStart(FlatBufferBuilder builder) { builder.StartObject(5); }
		public static void AddMap1(FlatBufferBuilder builder, short map1) { builder.AddShort(0, map1, 0); }
		public static void AddType1(FlatBufferBuilder builder, short type1) { builder.AddShort(1, type1, 0); }
		public static void AddMap2(FlatBufferBuilder builder, short map2) { builder.AddShort(2, map2, 0); }
		public static void AddType2(FlatBufferBuilder builder, short type2) { builder.AddShort(3, type2, 0); }
		public static void AddCompleteTimeStamp(FlatBufferBuilder builder, int completeTimeStamp) { builder.AddInt(4, completeTimeStamp, 0); }
		public static Offset<HostVoteStart> EndHostVoteStart(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostVoteStart>(o);
		}
	}
}
