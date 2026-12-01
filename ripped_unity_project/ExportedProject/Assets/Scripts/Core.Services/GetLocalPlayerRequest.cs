using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct GetLocalPlayerRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static GetLocalPlayerRequest GetRootAsGetLocalPlayerRequest(ByteBuffer _bb) { return GetRootAsGetLocalPlayerRequest(_bb, new GetLocalPlayerRequest()); }
		public static GetLocalPlayerRequest GetRootAsGetLocalPlayerRequest(ByteBuffer _bb, GetLocalPlayerRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public GetLocalPlayerRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartGetLocalPlayerRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<GetLocalPlayerRequest> EndGetLocalPlayerRequest(FlatBufferBuilder builder) { return new Offset<GetLocalPlayerRequest> { Value = builder.EndTable() }; }
	}
}
