using FlatBuffers;

namespace Core.Networking
{
	public struct ClientRequestUsable : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static ClientRequestUsable GetRootAsClientRequestUsable(ByteBuffer _bb) { return GetRootAsClientRequestUsable(_bb, new ClientRequestUsable()); }
		public static ClientRequestUsable GetRootAsClientRequestUsable(ByteBuffer _bb, ClientRequestUsable obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public ClientRequestUsable __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public short UsableTable { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }

		public static Offset<ClientRequestUsable> CreateClientRequestUsable(FlatBufferBuilder builder, short usableTable = 0)
		{
			StartClientRequestUsable(builder);
			AddUsableTable(builder, usableTable);
			return EndClientRequestUsable(builder);
		}

		public static void StartClientRequestUsable(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddUsableTable(FlatBufferBuilder builder, short usableTable) { builder.AddShort(0, usableTable, 0); }
		public static Offset<ClientRequestUsable> EndClientRequestUsable(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<ClientRequestUsable>(o);
		}
	}
}
