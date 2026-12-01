using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ReplicatorData : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static ReplicatorData GetRootAsReplicatorData(ByteBuffer _bb) { return GetRootAsReplicatorData(_bb, new ReplicatorData()); }
		public static ReplicatorData GetRootAsReplicatorData(ByteBuffer _bb, ReplicatorData obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ReplicatorData __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint SyncId { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }
		public byte Envelope(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.Get(ByteBuffer.TableVector(__bb, __bb_pos, o) + j) : (byte)0; }
		public int EnvelopeLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }
		public ArraySegment<byte>? GetEnvelopeBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 6, 1); }
		public byte[] GetEnvelopeArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 6, 1); }

		public static Offset<ReplicatorData> CreateReplicatorData(FlatBufferBuilder builder, uint syncId = 0, VectorOffset envelopeOffset = default(VectorOffset))
		{
			StartReplicatorData(builder);
			AddEnvelope(builder, envelopeOffset);
			AddSyncId(builder, syncId);
			return EndReplicatorData(builder);
		}

		public static void StartReplicatorData(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddSyncId(FlatBufferBuilder builder, uint syncId) { builder.AddUint(0, syncId, 0); }
		public static void AddEnvelope(FlatBufferBuilder builder, VectorOffset envelopeOffset) { builder.AddOffset(1, envelopeOffset.Value, 0); }
		public static VectorOffset CreateEnvelopeVector(FlatBufferBuilder builder, byte[] data) { builder.StartVector(1, data.Length, 1); for (int i = data.Length - 1; i >= 0; i--) builder.AddByte(data[i]); return builder.EndVector(); }
		public static VectorOffset CreateEnvelopeVectorBlock(FlatBufferBuilder builder, byte[] data) { return CreateEnvelopeVector(builder, data); }
		public static void StartEnvelopeVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(1, numElems, 1); }
		public static Offset<ReplicatorData> EndReplicatorData(FlatBufferBuilder builder) { return new Offset<ReplicatorData> { Value = builder.EndTable() }; }
	}
}
