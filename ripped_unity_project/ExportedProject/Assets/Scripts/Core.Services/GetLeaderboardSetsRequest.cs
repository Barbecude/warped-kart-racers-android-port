using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct GetLeaderboardSetsRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static GetLeaderboardSetsRequest GetRootAsGetLeaderboardSetsRequest(ByteBuffer _bb) { return GetRootAsGetLeaderboardSetsRequest(_bb, new GetLeaderboardSetsRequest()); }
		public static GetLeaderboardSetsRequest GetRootAsGetLeaderboardSetsRequest(ByteBuffer _bb, GetLeaderboardSetsRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public GetLeaderboardSetsRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartGetLeaderboardSetsRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<GetLeaderboardSetsRequest> EndGetLeaderboardSetsRequest(FlatBufferBuilder builder) { return new Offset<GetLeaderboardSetsRequest> { Value = builder.EndTable() }; }
	}
}
