using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ReplicatorVector3 : IFlatbufferObject
	{
		private Struct __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ReplicatorVector3 __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public ushort X { get { return __bb != null ? __bb.GetUshort(__bb_pos + 0) : (ushort)0; } }
		public ushort Y { get { return __bb != null ? __bb.GetUshort(__bb_pos + 2) : (ushort)0; } }
		public ushort Z { get { return __bb != null ? __bb.GetUshort(__bb_pos + 4) : (ushort)0; } }

		public static Offset<ReplicatorVector3> CreateReplicatorVector3(FlatBufferBuilder builder, ushort X, ushort Y, ushort Z)
		{
			builder.Prep(2, 6);
			builder.PutUshort(Z);
			builder.PutUshort(Y);
			builder.PutUshort(X);
			return new Offset<ReplicatorVector3> { Value = builder.Offset };
		}
	}
}
