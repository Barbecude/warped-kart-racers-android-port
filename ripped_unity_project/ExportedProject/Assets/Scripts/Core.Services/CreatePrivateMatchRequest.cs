using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct CreatePrivateMatchRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static CreatePrivateMatchRequest GetRootAsCreatePrivateMatchRequest(ByteBuffer _bb) { return GetRootAsCreatePrivateMatchRequest(_bb, new CreatePrivateMatchRequest()); }
		public static CreatePrivateMatchRequest GetRootAsCreatePrivateMatchRequest(ByteBuffer _bb, CreatePrivateMatchRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public CreatePrivateMatchRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartCreatePrivateMatchRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<CreatePrivateMatchRequest> EndCreatePrivateMatchRequest(FlatBufferBuilder builder) { return new Offset<CreatePrivateMatchRequest> { Value = builder.EndTable() }; }
	}
}
