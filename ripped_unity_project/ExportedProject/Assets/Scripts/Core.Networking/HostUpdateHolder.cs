using FlatBuffers;

namespace Core.Networking
{
	public struct HostUpdateHolder : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostUpdateHolder GetRootAsHostUpdateHolder(ByteBuffer _bb) { return GetRootAsHostUpdateHolder(_bb, new HostUpdateHolder()); }
		public static HostUpdateHolder GetRootAsHostUpdateHolder(ByteBuffer _bb, HostUpdateHolder obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostUpdateHolder __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public HostUpdates UpdateType { get { int o = __p.__offset(4); return o != 0 ? (HostUpdates)__p.bb.Get(o + __p.bb_pos) : HostUpdates.NONE; } }
		public TTable? Update<TTable>() where TTable : struct, IFlatbufferObject { int o = __p.__offset(6); return o != 0 ? (TTable?)__p.__union<TTable>(o) : null; }

		public static Offset<HostUpdateHolder> CreateHostUpdateHolder(FlatBufferBuilder builder, HostUpdates update_type = HostUpdates.NONE, int updateOffset = 0)
		{
			StartHostUpdateHolder(builder);
			AddUpdate(builder, updateOffset);
			AddUpdateType(builder, update_type);
			return EndHostUpdateHolder(builder);
		}

		public static void StartHostUpdateHolder(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddUpdateType(FlatBufferBuilder builder, HostUpdates updateType) { builder.AddByte(0, (byte)updateType, 0); }
		public static void AddUpdate(FlatBufferBuilder builder, int updateOffset) { builder.AddOffset(1, updateOffset, 0); }
		public static Offset<HostUpdateHolder> EndHostUpdateHolder(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostUpdateHolder>(o);
		}
	}
}
