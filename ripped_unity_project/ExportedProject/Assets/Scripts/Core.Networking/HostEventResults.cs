using FlatBuffers;

namespace Core.Networking
{
	public struct HostEventResults : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostEventResults GetRootAsHostEventResults(ByteBuffer _bb) { return GetRootAsHostEventResults(_bb, new HostEventResults()); }
		public static HostEventResults GetRootAsHostEventResults(ByteBuffer _bb, HostEventResults obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostEventResults __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public EventScore? RoundScores(int j) { int o = __p.__offset(4); return o != 0 ? (EventScore?)(new EventScore()).__assign(__p.__indirect(__p.__vector(o) + j * 4), __p.bb) : null; }
		public int RoundScoresLength { get { int o = __p.__offset(4); return o != 0 ? __p.__vector_len(o) : 0; } }
		public EventFinishStanding? Standings(int j) { int o = __p.__offset(6); return o != 0 ? (EventFinishStanding?)(new EventFinishStanding()).__assign(__p.__indirect(__p.__vector(o) + j * 4), __p.bb) : null; }
		public int StandingsLength { get { int o = __p.__offset(6); return o != 0 ? __p.__vector_len(o) : 0; } }

		public static Offset<HostEventResults> CreateHostEventResults(FlatBufferBuilder builder, VectorOffset roundScoresOffset = default(VectorOffset), VectorOffset standingsOffset = default(VectorOffset))
		{
			StartHostEventResults(builder);
			AddStandings(builder, standingsOffset);
			AddRoundScores(builder, roundScoresOffset);
			return EndHostEventResults(builder);
		}

		public static void StartHostEventResults(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddRoundScores(FlatBufferBuilder builder, VectorOffset roundScoresOffset) { builder.AddOffset(0, roundScoresOffset.Value, 0); }
		public static VectorOffset CreateRoundScoresVector(FlatBufferBuilder builder, Offset<EventScore>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateRoundScoresVectorBlock(FlatBufferBuilder builder, Offset<EventScore>[] data) { builder.StartVector(4, data.Length, 4); builder.Add(data); return builder.EndVector(); }
		public static void StartRoundScoresVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static void AddStandings(FlatBufferBuilder builder, VectorOffset standingsOffset) { builder.AddOffset(1, standingsOffset.Value, 0); }
		public static VectorOffset CreateStandingsVector(FlatBufferBuilder builder, Offset<EventFinishStanding>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateStandingsVectorBlock(FlatBufferBuilder builder, Offset<EventFinishStanding>[] data) { builder.StartVector(4, data.Length, 4); builder.Add(data); return builder.EndVector(); }
		public static void StartStandingsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<HostEventResults> EndHostEventResults(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostEventResults>(o);
		}
	}
}
