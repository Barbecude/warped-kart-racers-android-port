using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct DeleteSaveRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static DeleteSaveRequest GetRootAsDeleteSaveRequest(ByteBuffer _bb) { return GetRootAsDeleteSaveRequest(_bb, new DeleteSaveRequest()); }
		public static DeleteSaveRequest GetRootAsDeleteSaveRequest(ByteBuffer _bb, DeleteSaveRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public DeleteSaveRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint Index { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }

		public static Offset<DeleteSaveRequest> CreateDeleteSaveRequest(FlatBufferBuilder builder, uint index = 0)
		{
			StartDeleteSaveRequest(builder);
			AddIndex(builder, index);
			return EndDeleteSaveRequest(builder);
		}

		public static void StartDeleteSaveRequest(FlatBufferBuilder builder) { builder.StartTable(1); }
		public static void AddIndex(FlatBufferBuilder builder, uint index) { builder.AddUint(0, index, 0); }
		public static Offset<DeleteSaveRequest> EndDeleteSaveRequest(FlatBufferBuilder builder) { return new Offset<DeleteSaveRequest> { Value = builder.EndTable() }; }
	}
}
