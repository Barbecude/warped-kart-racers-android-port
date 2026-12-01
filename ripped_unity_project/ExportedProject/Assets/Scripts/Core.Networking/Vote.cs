using FlatBuffers;

namespace Core.Networking
{
	public struct Vote : IFlatbufferObject
	{
		private Struct __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public Vote __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint SyncId { get { return __p.bb.GetUint(__p.bb_pos + 0); } }
		public short Data { get { return __p.bb.GetShort(__p.bb_pos + 4); } }
		public sbyte Type { get { return __p.bb.GetSbyte(__p.bb_pos + 6); } }

		public static Offset<Vote> CreateVote(FlatBufferBuilder builder, uint SyncId, short Data, sbyte Type)
		{
			builder.Prep(4, 8);
			builder.Pad(1);
			builder.PutSbyte(Type);
			builder.PutShort(Data);
			builder.PutUint(SyncId);
			return new Offset<Vote>(builder.Offset);
		}
	}
}
