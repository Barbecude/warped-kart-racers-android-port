using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct GetAchievementsRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static GetAchievementsRequest GetRootAsGetAchievementsRequest(ByteBuffer _bb) { return GetRootAsGetAchievementsRequest(_bb, new GetAchievementsRequest()); }
		public static GetAchievementsRequest GetRootAsGetAchievementsRequest(ByteBuffer _bb, GetAchievementsRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public GetAchievementsRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartGetAchievementsRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<GetAchievementsRequest> EndGetAchievementsRequest(FlatBufferBuilder builder) { return new Offset<GetAchievementsRequest> { Value = builder.EndTable() }; }
	}
}
