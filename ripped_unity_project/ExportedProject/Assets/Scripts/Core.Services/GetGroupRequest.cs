using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct GetGroupRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static GetGroupRequest GetRootAsGetGroupRequest(ByteBuffer _bb) { return GetRootAsGetGroupRequest(_bb, new GetGroupRequest()); }
		public static GetGroupRequest GetRootAsGetGroupRequest(ByteBuffer _bb, GetGroupRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public GetGroupRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartGetGroupRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<GetGroupRequest> EndGetGroupRequest(FlatBufferBuilder builder) { return new Offset<GetGroupRequest> { Value = builder.EndTable() }; }
	}
}
