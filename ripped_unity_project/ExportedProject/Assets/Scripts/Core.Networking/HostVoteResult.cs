using FlatBuffers;

namespace Core.Networking
{
	public struct HostVoteResult : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostVoteResult GetRootAsHostVoteResult(ByteBuffer _bb) { return GetRootAsHostVoteResult(_bb, new HostVoteResult()); }
		public static HostVoteResult GetRootAsHostVoteResult(ByteBuffer _bb, HostVoteResult obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostVoteResult __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public short Map { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public short Type { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }

		public static Offset<HostVoteResult> CreateHostVoteResult(FlatBufferBuilder builder, short map = 0, short type = 0)
		{
			StartHostVoteResult(builder);
			AddType(builder, type);
			AddMap(builder, map);
			return EndHostVoteResult(builder);
		}

		public static void StartHostVoteResult(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddMap(FlatBufferBuilder builder, short map) { builder.AddShort(0, map, 0); }
		public static void AddType(FlatBufferBuilder builder, short type) { builder.AddShort(1, type, 0); }
		public static Offset<HostVoteResult> EndHostVoteResult(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostVoteResult>(o);
		}
	}
}
