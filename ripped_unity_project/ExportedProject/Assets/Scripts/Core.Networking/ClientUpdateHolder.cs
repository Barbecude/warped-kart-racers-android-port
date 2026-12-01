using FlatBuffers;

namespace Core.Networking
{
	public struct ClientUpdateHolder : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static ClientUpdateHolder GetRootAsClientUpdateHolder(ByteBuffer _bb) { return GetRootAsClientUpdateHolder(_bb, new ClientUpdateHolder()); }
		public static ClientUpdateHolder GetRootAsClientUpdateHolder(ByteBuffer _bb, ClientUpdateHolder obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public ClientUpdateHolder __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public ClientUpdates UpdateType { get { int o = __p.__offset(4); return o != 0 ? (ClientUpdates)__p.bb.Get(o + __p.bb_pos) : ClientUpdates.NONE; } }
		public TTable? Update<TTable>() where TTable : struct, IFlatbufferObject { int o = __p.__offset(6); return o != 0 ? (TTable?)__p.__union<TTable>(o) : null; }

		public static Offset<ClientUpdateHolder> CreateClientUpdateHolder(FlatBufferBuilder builder, ClientUpdates update_type = ClientUpdates.NONE, int updateOffset = 0)
		{
			StartClientUpdateHolder(builder);
			AddUpdate(builder, updateOffset);
			AddUpdateType(builder, update_type);
			return EndClientUpdateHolder(builder);
		}

		public static void StartClientUpdateHolder(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddUpdateType(FlatBufferBuilder builder, ClientUpdates updateType) { builder.AddByte(0, (byte)updateType, 0); }
		public static void AddUpdate(FlatBufferBuilder builder, int updateOffset) { builder.AddOffset(1, updateOffset, 0); }
		public static Offset<ClientUpdateHolder> EndClientUpdateHolder(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<ClientUpdateHolder>(o);
		}
	}
}
