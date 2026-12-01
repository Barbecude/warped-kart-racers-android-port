using FlatBuffers;

namespace Core.Networking
{
	public struct ClientUsable : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static ClientUsable GetRootAsClientUsable(ByteBuffer _bb) { return GetRootAsClientUsable(_bb, new ClientUsable()); }
		public static ClientUsable GetRootAsClientUsable(ByteBuffer _bb, ClientUsable obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public ClientUsable __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public UsableBase? Usables(int j) { int o = __p.__offset(4); return o != 0 ? (UsableBase?)(new UsableBase()).__assign(__p.__vector(o) + j * 24, __p.bb) : null; }
		public int UsablesLength { get { int o = __p.__offset(4); return o != 0 ? __p.__vector_len(o) : 0; } }

		public static Offset<ClientUsable> CreateClientUsable(FlatBufferBuilder builder, VectorOffset usablesOffset = default(VectorOffset))
		{
			StartClientUsable(builder);
			AddUsables(builder, usablesOffset);
			return EndClientUsable(builder);
		}

		public static void StartClientUsable(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddUsables(FlatBufferBuilder builder, VectorOffset usablesOffset) { builder.AddOffset(0, usablesOffset.Value, 0); }
		public static void StartUsablesVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(24, numElems, 4); }
		public static Offset<ClientUsable> EndClientUsable(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<ClientUsable>(o);
		}
	}
}
