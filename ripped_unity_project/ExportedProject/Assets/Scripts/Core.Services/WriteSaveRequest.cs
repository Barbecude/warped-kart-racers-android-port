using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct WriteSaveRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static WriteSaveRequest GetRootAsWriteSaveRequest(ByteBuffer _bb) { return GetRootAsWriteSaveRequest(_bb, new WriteSaveRequest()); }
		public static WriteSaveRequest GetRootAsWriteSaveRequest(ByteBuffer _bb, WriteSaveRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public WriteSaveRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint Index { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }
		public long FromAddress { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }
		public uint Size { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }
		public bool TryResolve { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }

		public static Offset<WriteSaveRequest> CreateWriteSaveRequest(FlatBufferBuilder builder, uint index = 0, long fromAddress = 0, uint size = 0, bool tryResolve = false)
		{
			StartWriteSaveRequest(builder);
			AddTryResolve(builder, tryResolve);
			AddSize(builder, size);
			AddFromAddress(builder, fromAddress);
			AddIndex(builder, index);
			return EndWriteSaveRequest(builder);
		}

		public static void StartWriteSaveRequest(FlatBufferBuilder builder) { builder.StartTable(4); }
		public static void AddIndex(FlatBufferBuilder builder, uint index) { builder.AddUint(0, index, 0); }
		public static void AddFromAddress(FlatBufferBuilder builder, long fromAddress) { builder.AddLong(1, fromAddress, 0); }
		public static void AddSize(FlatBufferBuilder builder, uint size) { builder.AddUint(2, size, 0); }
		public static void AddTryResolve(FlatBufferBuilder builder, bool tryResolve) { builder.AddBool(3, tryResolve, false); }
		public static Offset<WriteSaveRequest> EndWriteSaveRequest(FlatBufferBuilder builder) { return new Offset<WriteSaveRequest> { Value = builder.EndTable() }; }
	}
}
