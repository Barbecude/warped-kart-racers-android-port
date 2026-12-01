using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ReplicatorStream : IFlatbufferObject
	{
		public const int Size = 32;
		public Struct __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ReplicatorStream __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public ulong Cookie { get { return __bb != null ? __bb.GetUlong(__bb_pos + 0) : 0UL; } }
		public byte SyncIdAndCategory { get { return __bb != null ? __bb.Get(__bb_pos + 8) : (byte)0; } }
		public short SyncInstanceId { get { return __bb != null ? __bb.GetShort(__bb_pos + 10) : (short)0; } }
		public ReplicatorVector3 Position { get { return new ReplicatorVector3().__assign(__bb_pos + 12, __bb); } }
		public ReplicatorQuaternion Rotation { get { return new ReplicatorQuaternion().__assign(__bb_pos + 18, __bb); } }
		public ReplicatorVector3 Velocity { get { return new ReplicatorVector3().__assign(__bb_pos + 22, __bb); } }

		public static Offset<ReplicatorStream> CreateReplicatorStream(
			FlatBufferBuilder builder,
			ulong Cookie,
			byte SyncIdAndCategory,
			short SyncInstanceId,
			ushort position_X,
			ushort position_Y,
			ushort position_Z,
			byte rotation_X,
			byte rotation_Y,
			byte rotation_Z,
			byte rotation_W,
			ushort velocity_X,
			ushort velocity_Y,
			ushort velocity_Z)
		{
			builder.Prep(8, 32);
			builder.Pad(4);
			builder.Prep(2, 6);
			builder.PutUshort(velocity_Z);
			builder.PutUshort(velocity_Y);
			builder.PutUshort(velocity_X);
			builder.Prep(1, 4);
			builder.PutByte(rotation_W);
			builder.PutByte(rotation_Z);
			builder.PutByte(rotation_Y);
			builder.PutByte(rotation_X);
			builder.Prep(2, 6);
			builder.PutUshort(position_Z);
			builder.PutUshort(position_Y);
			builder.PutUshort(position_X);
			builder.PutShort(SyncInstanceId);
			builder.Pad(1);
			builder.PutByte(SyncIdAndCategory);
			builder.PutUlong(Cookie);
			return new Offset<ReplicatorStream> { Value = builder.Offset };
		}
	}
}
