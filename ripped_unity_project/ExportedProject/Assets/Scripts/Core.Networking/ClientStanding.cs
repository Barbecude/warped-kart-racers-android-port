using FlatBuffers;

namespace Core.Networking
{
	public struct ClientStanding : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static ClientStanding GetRootAsClientStanding(ByteBuffer _bb) { return GetRootAsClientStanding(_bb, new ClientStanding()); }
		public static ClientStanding GetRootAsClientStanding(ByteBuffer _bb, ClientStanding obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public ClientStanding __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public EventStanding? Standing { get { int o = __p.__offset(4); return o != 0 ? (EventStanding?)(new EventStanding()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }

		public static Offset<ClientStanding> CreateClientStanding(FlatBufferBuilder builder, Offset<EventStanding> standingOffset = default(Offset<EventStanding>))
		{
			StartClientStanding(builder);
			AddStanding(builder, standingOffset);
			return EndClientStanding(builder);
		}

		public static void StartClientStanding(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddStanding(FlatBufferBuilder builder, Offset<EventStanding> standingOffset) { builder.AddOffset(0, standingOffset.Value, 0); }
		public static Offset<ClientStanding> EndClientStanding(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<ClientStanding>(o);
		}
	}
}
