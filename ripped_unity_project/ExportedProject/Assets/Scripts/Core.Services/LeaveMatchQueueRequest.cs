using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct LeaveMatchQueueRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static LeaveMatchQueueRequest GetRootAsLeaveMatchQueueRequest(ByteBuffer _bb) { return GetRootAsLeaveMatchQueueRequest(_bb, new LeaveMatchQueueRequest()); }
		public static LeaveMatchQueueRequest GetRootAsLeaveMatchQueueRequest(ByteBuffer _bb, LeaveMatchQueueRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public LeaveMatchQueueRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartLeaveMatchQueueRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<LeaveMatchQueueRequest> EndLeaveMatchQueueRequest(FlatBufferBuilder builder) { return new Offset<LeaveMatchQueueRequest> { Value = builder.EndTable() }; }
	}
}
