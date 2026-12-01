using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ResetAchievementsRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static ResetAchievementsRequest GetRootAsResetAchievementsRequest(ByteBuffer _bb) { return GetRootAsResetAchievementsRequest(_bb, new ResetAchievementsRequest()); }
		public static ResetAchievementsRequest GetRootAsResetAchievementsRequest(ByteBuffer _bb, ResetAchievementsRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ResetAchievementsRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }


		public static void StartResetAchievementsRequest(FlatBufferBuilder builder) { builder.StartTable(0); }
		public static Offset<ResetAchievementsRequest> EndResetAchievementsRequest(FlatBufferBuilder builder) { return new Offset<ResetAchievementsRequest> { Value = builder.EndTable() }; }
	}
}
