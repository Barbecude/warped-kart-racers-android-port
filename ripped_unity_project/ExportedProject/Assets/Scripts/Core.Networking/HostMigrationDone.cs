using FlatBuffers;

namespace Core.Networking
{
	public struct HostMigrationDone : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostMigrationDone GetRootAsHostMigrationDone(ByteBuffer _bb) { return GetRootAsHostMigrationDone(_bb, new HostMigrationDone()); }
		public static HostMigrationDone GetRootAsHostMigrationDone(ByteBuffer _bb, HostMigrationDone obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostMigrationDone __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public int ResumeTime { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetInt(o + __p.bb_pos) : 0; } }
		public uint Delta { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetUint(o + __p.bb_pos) : (uint)0; } }

		public static Offset<HostMigrationDone> CreateHostMigrationDone(FlatBufferBuilder builder, int resumeTime = 0, uint delta = 0)
		{
			StartHostMigrationDone(builder);
			AddDelta(builder, delta);
			AddResumeTime(builder, resumeTime);
			return EndHostMigrationDone(builder);
		}

		public static void StartHostMigrationDone(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddResumeTime(FlatBufferBuilder builder, int resumeTime) { builder.AddInt(0, resumeTime, 0); }
		public static void AddDelta(FlatBufferBuilder builder, uint delta) { builder.AddUint(1, delta, 0); }
		public static Offset<HostMigrationDone> EndHostMigrationDone(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostMigrationDone>(o);
		}
	}
}
