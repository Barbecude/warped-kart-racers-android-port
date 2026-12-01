using FlatBuffers;

namespace Core.Networking
{
	public struct HostMigration : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostMigration GetRootAsHostMigration(ByteBuffer _bb) { return GetRootAsHostMigration(_bb, new HostMigration()); }
		public static HostMigration GetRootAsHostMigration(ByteBuffer _bb, HostMigration obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostMigration __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public byte State { get { int o = __p.__offset(4); return o != 0 ? __p.bb.Get(o + __p.bb_pos) : (byte)0; } }
		public int TimeStamp { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetInt(o + __p.bb_pos) : 0; } }
		public MigrationCar? Cars(int j) { int o = __p.__offset(8); return o != 0 ? (MigrationCar?)(new MigrationCar()).__assign(__p.__indirect(__p.__vector(o) + j * 4), __p.bb) : null; }
		public int CarsLength { get { int o = __p.__offset(8); return o != 0 ? __p.__vector_len(o) : 0; } }

		public static Offset<HostMigration> CreateHostMigration(FlatBufferBuilder builder, byte state = 0, int timeStamp = 0, VectorOffset carsOffset = default(VectorOffset))
		{
			StartHostMigration(builder);
			AddCars(builder, carsOffset);
			AddTimeStamp(builder, timeStamp);
			AddState(builder, state);
			return EndHostMigration(builder);
		}

		public static void StartHostMigration(FlatBufferBuilder builder) { builder.StartObject(3); }
		public static void AddState(FlatBufferBuilder builder, byte state) { builder.AddByte(0, state, 0); }
		public static void AddTimeStamp(FlatBufferBuilder builder, int timeStamp) { builder.AddInt(1, timeStamp, 0); }
		public static void AddCars(FlatBufferBuilder builder, VectorOffset carsOffset) { builder.AddOffset(2, carsOffset.Value, 0); }
		public static VectorOffset CreateCarsVector(FlatBufferBuilder builder, Offset<MigrationCar>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateCarsVectorBlock(FlatBufferBuilder builder, Offset<MigrationCar>[] data) { builder.StartVector(4, data.Length, 4); builder.Add(data); return builder.EndVector(); }
		public static void StartCarsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<HostMigration> EndHostMigration(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostMigration>(o);
		}
	}
}
