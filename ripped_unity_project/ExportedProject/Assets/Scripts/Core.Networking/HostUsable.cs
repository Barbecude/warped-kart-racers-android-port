using FlatBuffers;

namespace Core.Networking
{
	public struct HostUsable : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostUsable GetRootAsHostUsable(ByteBuffer _bb) { return GetRootAsHostUsable(_bb, new HostUsable()); }
		public static HostUsable GetRootAsHostUsable(ByteBuffer _bb, HostUsable obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostUsable __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public Usable? Usables(int j) { int o = __p.__offset(4); return o != 0 ? (Usable?)(new Usable()).__assign(__p.__vector(o) + j * 28, __p.bb) : null; }
		public int UsablesLength { get { int o = __p.__offset(4); return o != 0 ? __p.__vector_len(o) : 0; } }

		public static Offset<HostUsable> CreateHostUsable(FlatBufferBuilder builder, VectorOffset usablesOffset = default(VectorOffset))
		{
			StartHostUsable(builder);
			AddUsables(builder, usablesOffset);
			return EndHostUsable(builder);
		}

		public static void StartHostUsable(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddUsables(FlatBufferBuilder builder, VectorOffset usablesOffset) { builder.AddOffset(0, usablesOffset.Value, 0); }
		public static void StartUsablesVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(28, numElems, 4); }
		public static Offset<HostUsable> EndHostUsable(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostUsable>(o);
		}
	}
}
