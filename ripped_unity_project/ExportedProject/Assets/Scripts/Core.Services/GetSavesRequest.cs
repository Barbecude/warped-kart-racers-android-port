using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct GetSavesRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static GetSavesRequest GetRootAsGetSavesRequest(ByteBuffer _bb) { return GetRootAsGetSavesRequest(_bb, new GetSavesRequest()); }
		public static GetSavesRequest GetRootAsGetSavesRequest(ByteBuffer _bb, GetSavesRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public GetSavesRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartGetSavesRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<GetSavesRequest> EndGetSavesRequest(FlatBufferBuilder builder) { return new Offset<GetSavesRequest> { Value = builder.EndTable() }; }
	}
}
