using FlatBuffers;

namespace Core.Networking
{
	public struct ClientVote : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static ClientVote GetRootAsClientVote(ByteBuffer _bb) { return GetRootAsClientVote(_bb, new ClientVote()); }
		public static ClientVote GetRootAsClientVote(ByteBuffer _bb, ClientVote obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public ClientVote __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public Vote? Vote { get { int o = __p.__offset(4); return o != 0 ? (Vote?)(new Vote()).__assign(o + __p.bb_pos, __p.bb) : null; } }

		public static void StartClientVote(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddVote(FlatBufferBuilder builder, Offset<Vote> voteOffset) { builder.AddStruct(0, voteOffset.Value, 0); }
		public static Offset<ClientVote> EndClientVote(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<ClientVote>(o);
		}
	}
}
