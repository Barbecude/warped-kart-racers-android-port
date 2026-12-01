using FlatBuffers;

namespace Core.Networking
{
	public struct HostUsableResponse : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostUsableResponse GetRootAsHostUsableResponse(ByteBuffer _bb) { return GetRootAsHostUsableResponse(_bb, new HostUsableResponse()); }
		public static HostUsableResponse GetRootAsHostUsableResponse(ByteBuffer _bb, HostUsableResponse obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostUsableResponse __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public short UsableDefinition { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }

		public static Offset<HostUsableResponse> CreateHostUsableResponse(FlatBufferBuilder builder, short usableDefinition = 0)
		{
			StartHostUsableResponse(builder);
			AddUsableDefinition(builder, usableDefinition);
			return EndHostUsableResponse(builder);
		}

		public static void StartHostUsableResponse(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddUsableDefinition(FlatBufferBuilder builder, short usableDefinition) { builder.AddShort(0, usableDefinition, 0); }
		public static Offset<HostUsableResponse> EndHostUsableResponse(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostUsableResponse>(o);
		}
	}
}
