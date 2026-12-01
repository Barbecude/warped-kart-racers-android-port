using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ReadSaveRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static ReadSaveRequest GetRootAsReadSaveRequest(ByteBuffer _bb) { return GetRootAsReadSaveRequest(_bb, new ReadSaveRequest()); }
		public static ReadSaveRequest GetRootAsReadSaveRequest(ByteBuffer _bb, ReadSaveRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ReadSaveRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint Index { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }
		public bool Conflict { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }
		public long ToAddress { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }
		public uint Size { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }

		public static Offset<ReadSaveRequest> CreateReadSaveRequest(FlatBufferBuilder builder, uint index = 0, bool conflict = false, long toAddress = 0, uint size = 0)
		{
			StartReadSaveRequest(builder);
			AddSize(builder, size);
			AddToAddress(builder, toAddress);
			AddConflict(builder, conflict);
			AddIndex(builder, index);
			return EndReadSaveRequest(builder);
		}

		public static void StartReadSaveRequest(FlatBufferBuilder builder) { builder.StartTable(4); }
		public static void AddIndex(FlatBufferBuilder builder, uint index) { builder.AddUint(0, index, 0); }
		public static void AddConflict(FlatBufferBuilder builder, bool conflict) { builder.AddBool(1, conflict, false); }
		public static void AddToAddress(FlatBufferBuilder builder, long toAddress) { builder.AddLong(2, toAddress, 0); }
		public static void AddSize(FlatBufferBuilder builder, uint size) { builder.AddUint(3, size, 0); }
		public static Offset<ReadSaveRequest> EndReadSaveRequest(FlatBufferBuilder builder) { return new Offset<ReadSaveRequest> { Value = builder.EndTable() }; }
	}
}
