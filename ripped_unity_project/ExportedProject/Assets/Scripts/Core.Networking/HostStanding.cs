using FlatBuffers;

namespace Core.Networking
{
	public struct HostStanding : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostStanding GetRootAsHostStanding(ByteBuffer _bb) { return GetRootAsHostStanding(_bb, new HostStanding()); }
		public static HostStanding GetRootAsHostStanding(ByteBuffer _bb, HostStanding obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostStanding __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public EventStanding? Standings(int j) { int o = __p.__offset(4); return o != 0 ? (EventStanding?)(new EventStanding()).__assign(__p.__indirect(__p.__vector(o) + j * 4), __p.bb) : null; }
		public int StandingsLength { get { int o = __p.__offset(4); return o != 0 ? __p.__vector_len(o) : 0; } }
		public int ForceEventEndTimeStamp { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetInt(o + __p.bb_pos) : 0; } }
		public bool HasEventEndTimeStamp { get { int o = __p.__offset(8); return o != 0 ? 0 != __p.bb.Get(o + __p.bb_pos) : false; } }

		public static Offset<HostStanding> CreateHostStanding(FlatBufferBuilder builder, VectorOffset standingsOffset = default(VectorOffset), int forceEventEndTimeStamp = 0, bool hasEventEndTimeStamp = false)
		{
			StartHostStanding(builder);
			AddForceEventEndTimeStamp(builder, forceEventEndTimeStamp);
			AddStandings(builder, standingsOffset);
			AddHasEventEndTimeStamp(builder, hasEventEndTimeStamp);
			return EndHostStanding(builder);
		}

		public static void StartHostStanding(FlatBufferBuilder builder) { builder.StartObject(3); }
		public static void AddStandings(FlatBufferBuilder builder, VectorOffset standingsOffset) { builder.AddOffset(0, standingsOffset.Value, 0); }
		public static VectorOffset CreateStandingsVector(FlatBufferBuilder builder, Offset<EventStanding>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateStandingsVectorBlock(FlatBufferBuilder builder, Offset<EventStanding>[] data) { builder.StartVector(4, data.Length, 4); builder.Add(data); return builder.EndVector(); }
		public static void StartStandingsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static void AddForceEventEndTimeStamp(FlatBufferBuilder builder, int forceEventEndTimeStamp) { builder.AddInt(1, forceEventEndTimeStamp, 0); }
		public static void AddHasEventEndTimeStamp(FlatBufferBuilder builder, bool hasEventEndTimeStamp) { builder.AddBool(2, hasEventEndTimeStamp, false); }
		public static Offset<HostStanding> EndHostStanding(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostStanding>(o);
		}
	}
}
