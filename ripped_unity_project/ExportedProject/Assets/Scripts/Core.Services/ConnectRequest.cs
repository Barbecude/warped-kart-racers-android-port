using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ConnectRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static ConnectRequest GetRootAsConnectRequest(ByteBuffer _bb) { return GetRootAsConnectRequest(_bb, new ConnectRequest()); }
		public static ConnectRequest GetRootAsConnectRequest(ByteBuffer _bb, ConnectRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ConnectRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartConnectRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<ConnectRequest> EndConnectRequest(FlatBufferBuilder builder) { return new Offset<ConnectRequest> { Value = builder.EndTable() }; }
	}
}
