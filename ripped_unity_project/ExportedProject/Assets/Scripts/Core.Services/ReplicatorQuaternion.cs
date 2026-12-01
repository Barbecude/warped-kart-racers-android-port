using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ReplicatorQuaternion : IFlatbufferObject
	{
		private Struct __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ReplicatorQuaternion __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public byte X { get { return __bb != null ? __bb.Get(__bb_pos + 0) : (byte)0; } }
		public byte Y { get { return __bb != null ? __bb.Get(__bb_pos + 1) : (byte)0; } }
		public byte Z { get { return __bb != null ? __bb.Get(__bb_pos + 2) : (byte)0; } }
		public byte W { get { return __bb != null ? __bb.Get(__bb_pos + 3) : (byte)0; } }

		public static Offset<ReplicatorQuaternion> CreateReplicatorQuaternion(FlatBufferBuilder builder, byte X, byte Y, byte Z, byte W)
		{
			builder.Prep(1, 4);
			builder.PutByte(W);
			builder.PutByte(Z);
			builder.PutByte(Y);
			builder.PutByte(X);
			return new Offset<ReplicatorQuaternion> { Value = builder.Offset };
		}
	}
}
