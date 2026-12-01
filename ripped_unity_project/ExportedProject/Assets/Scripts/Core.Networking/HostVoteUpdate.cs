using FlatBuffers;

namespace Core.Networking
{
	public struct HostVoteUpdate : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostVoteUpdate GetRootAsHostVoteUpdate(ByteBuffer _bb) { return GetRootAsHostVoteUpdate(_bb, new HostVoteUpdate()); }
		public static HostVoteUpdate GetRootAsHostVoteUpdate(ByteBuffer _bb, HostVoteUpdate obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostVoteUpdate __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public Vote? Votes(int j) { int o = __p.__offset(4); return o != 0 ? (Vote?)(new Vote()).__assign(__p.__vector(o) + j * 8, __p.bb) : null; }
		public int VotesLength { get { int o = __p.__offset(4); return o != 0 ? __p.__vector_len(o) : 0; } }

		public static Offset<HostVoteUpdate> CreateHostVoteUpdate(FlatBufferBuilder builder, VectorOffset votesOffset = default(VectorOffset))
		{
			StartHostVoteUpdate(builder);
			AddVotes(builder, votesOffset);
			return EndHostVoteUpdate(builder);
		}

		public static void StartHostVoteUpdate(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddVotes(FlatBufferBuilder builder, VectorOffset votesOffset) { builder.AddOffset(0, votesOffset.Value, 0); }
		public static void StartVotesVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(8, numElems, 4); }
		public static Offset<HostVoteUpdate> EndHostVoteUpdate(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostVoteUpdate>(o);
		}
	}
}
