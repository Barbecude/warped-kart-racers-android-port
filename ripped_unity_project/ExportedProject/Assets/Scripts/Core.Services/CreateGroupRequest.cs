using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct CreateGroupRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static CreateGroupRequest GetRootAsCreateGroupRequest(ByteBuffer _bb) { return GetRootAsCreateGroupRequest(_bb, new CreateGroupRequest()); }
		public static CreateGroupRequest GetRootAsCreateGroupRequest(ByteBuffer _bb, CreateGroupRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public CreateGroupRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartCreateGroupRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<CreateGroupRequest> EndCreateGroupRequest(FlatBufferBuilder builder) { return new Offset<CreateGroupRequest> { Value = builder.EndTable() }; }
	}
}
