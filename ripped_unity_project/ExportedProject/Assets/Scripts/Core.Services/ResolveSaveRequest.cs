using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ResolveSaveRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static ResolveSaveRequest GetRootAsResolveSaveRequest(ByteBuffer _bb) { return GetRootAsResolveSaveRequest(_bb, new ResolveSaveRequest()); }
		public static ResolveSaveRequest GetRootAsResolveSaveRequest(ByteBuffer _bb, ResolveSaveRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ResolveSaveRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint Index { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }
		public bool KeepLocal { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }

		public static Offset<ResolveSaveRequest> CreateResolveSaveRequest(FlatBufferBuilder builder, uint index = 0, bool keepLocal = false)
		{
			StartResolveSaveRequest(builder);
			AddKeepLocal(builder, keepLocal);
			AddIndex(builder, index);
			return EndResolveSaveRequest(builder);
		}

		public static void StartResolveSaveRequest(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddIndex(FlatBufferBuilder builder, uint index) { builder.AddUint(0, index, 0); }
		public static void AddKeepLocal(FlatBufferBuilder builder, bool keepLocal) { builder.AddBool(1, keepLocal, false); }
		public static Offset<ResolveSaveRequest> EndResolveSaveRequest(FlatBufferBuilder builder) { return new Offset<ResolveSaveRequest> { Value = builder.EndTable() }; }
	}
}
