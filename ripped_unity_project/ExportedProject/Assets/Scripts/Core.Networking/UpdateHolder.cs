using FlatBuffers;

namespace Core.Networking
{
	public struct UpdateHolder : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static UpdateHolder GetRootAsUpdateHolder(ByteBuffer _bb) { return GetRootAsUpdateHolder(_bb, new UpdateHolder()); }
		public static UpdateHolder GetRootAsUpdateHolder(ByteBuffer _bb, UpdateHolder obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public UpdateHolder __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public HostUpdateHolder? Host { get { int o = __p.__offset(4); return o != 0 ? (HostUpdateHolder?)(new HostUpdateHolder()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }
		public ClientUpdateHolder? Client { get { int o = __p.__offset(6); return o != 0 ? (ClientUpdateHolder?)(new ClientUpdateHolder()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }

		public static Offset<UpdateHolder> CreateUpdateHolder(FlatBufferBuilder builder, Offset<HostUpdateHolder> hostOffset = default(Offset<HostUpdateHolder>), Offset<ClientUpdateHolder> clientOffset = default(Offset<ClientUpdateHolder>))
		{
			StartUpdateHolder(builder);
			AddClient(builder, clientOffset);
			AddHost(builder, hostOffset);
			return EndUpdateHolder(builder);
		}

		public static void StartUpdateHolder(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddHost(FlatBufferBuilder builder, Offset<HostUpdateHolder> hostOffset) { builder.AddOffset(0, hostOffset.Value, 0); }
		public static void AddClient(FlatBufferBuilder builder, Offset<ClientUpdateHolder> clientOffset) { builder.AddOffset(1, clientOffset.Value, 0); }
		public static Offset<UpdateHolder> EndUpdateHolder(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<UpdateHolder>(o);
		}
	}
}
