using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ReplicatorEnvelope : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static ReplicatorEnvelope GetRootAsReplicatorEnvelope(ByteBuffer _bb) { return GetRootAsReplicatorEnvelope(_bb, new ReplicatorEnvelope()); }
		public static ReplicatorEnvelope GetRootAsReplicatorEnvelope(ByteBuffer _bb, ReplicatorEnvelope obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ReplicatorEnvelope __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public int Time { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public ReplicatorStream? Streams(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? new ReplicatorStream().__assign(ByteBuffer.TableVector(__bb, __bb_pos, o) + j * ReplicatorStream.Size, __bb) : (ReplicatorStream?)null; }
		public int StreamsLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }

		public static Offset<ReplicatorEnvelope> CreateReplicatorEnvelope(FlatBufferBuilder builder, int time = 0, VectorOffset streamsOffset = default(VectorOffset))
		{
			StartReplicatorEnvelope(builder);
			AddStreams(builder, streamsOffset);
			AddTime(builder, time);
			return EndReplicatorEnvelope(builder);
		}

		public static void StartReplicatorEnvelope(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddTime(FlatBufferBuilder builder, int time) { builder.AddInt(0, time, 0); }
		public static void AddStreams(FlatBufferBuilder builder, VectorOffset streamsOffset) { builder.AddOffset(1, streamsOffset.Value, 0); }
		public static void StartStreamsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(ReplicatorStream.Size, numElems, 8); }
		public static Offset<ReplicatorEnvelope> EndReplicatorEnvelope(FlatBufferBuilder builder) { return new Offset<ReplicatorEnvelope> { Value = builder.EndTable() }; }
	}
}
