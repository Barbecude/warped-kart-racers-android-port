using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct LeaveGroupRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static LeaveGroupRequest GetRootAsLeaveGroupRequest(ByteBuffer _bb) { return GetRootAsLeaveGroupRequest(_bb, new LeaveGroupRequest()); }
		public static LeaveGroupRequest GetRootAsLeaveGroupRequest(ByteBuffer _bb, LeaveGroupRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public LeaveGroupRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartLeaveGroupRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<LeaveGroupRequest> EndLeaveGroupRequest(FlatBufferBuilder builder) { return new Offset<LeaveGroupRequest> { Value = builder.EndTable() }; }
	}
}
