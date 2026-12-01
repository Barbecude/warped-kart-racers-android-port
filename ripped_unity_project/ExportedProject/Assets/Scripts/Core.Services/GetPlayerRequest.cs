using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct GetPlayerRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static GetPlayerRequest GetRootAsGetPlayerRequest(ByteBuffer _bb) { return GetRootAsGetPlayerRequest(_bb, new GetPlayerRequest()); }
		public static GetPlayerRequest GetRootAsGetPlayerRequest(ByteBuffer _bb, GetPlayerRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public GetPlayerRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartGetPlayerRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<GetPlayerRequest> EndGetPlayerRequest(FlatBufferBuilder builder) { return new Offset<GetPlayerRequest> { Value = builder.EndTable() }; }
	}
}
