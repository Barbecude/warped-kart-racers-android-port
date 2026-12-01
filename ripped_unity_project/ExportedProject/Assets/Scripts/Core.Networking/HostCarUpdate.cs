using FlatBuffers;

namespace Core.Networking
{
	public struct HostCarUpdate : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostCarUpdate GetRootAsHostCarUpdate(ByteBuffer _bb) { return GetRootAsHostCarUpdate(_bb, new HostCarUpdate()); }
		public static HostCarUpdate GetRootAsHostCarUpdate(ByteBuffer _bb, HostCarUpdate obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostCarUpdate __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public Car? Cars(int j) { int o = __p.__offset(4); return o != 0 ? (Car?)(new Car()).__assign(__p.__vector(o) + j * 12, __p.bb) : null; }
		public int CarsLength { get { int o = __p.__offset(4); return o != 0 ? __p.__vector_len(o) : 0; } }

		public static Offset<HostCarUpdate> CreateHostCarUpdate(FlatBufferBuilder builder, VectorOffset carsOffset = default(VectorOffset))
		{
			StartHostCarUpdate(builder);
			AddCars(builder, carsOffset);
			return EndHostCarUpdate(builder);
		}

		public static void StartHostCarUpdate(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddCars(FlatBufferBuilder builder, VectorOffset carsOffset) { builder.AddOffset(0, carsOffset.Value, 0); }
		public static void StartCarsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(12, numElems, 4); }
		public static Offset<HostCarUpdate> EndHostCarUpdate(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostCarUpdate>(o);
		}
	}
}
