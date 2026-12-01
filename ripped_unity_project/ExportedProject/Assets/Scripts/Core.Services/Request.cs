using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Request : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Request GetRootAsRequest(ByteBuffer _bb) { return GetRootAsRequest(_bb, new Request()); }
		public static Request GetRootAsRequest(ByteBuffer _bb, Request obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Request __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public int Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetInt(o + __bb_pos) : 0; } }
		public RequestPayload PayloadType { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? (RequestPayload)__bb.Get(o + __bb_pos) : default(RequestPayload); } }
		public TTable? Payload<TTable>() where TTable : struct
		{
			int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8);
			if (o == 0) return null;
			int pos = ByteBuffer.TableIndirect(__bb, o + __bb_pos);
			if (typeof(TTable) == typeof(Achievements)) return (TTable)(object)new Achievements().__assign(pos, __bb);
			if (typeof(TTable) == typeof(Group)) return (TTable)(object)new Group().__assign(pos, __bb);
			if (typeof(TTable) == typeof(LeaderboardScores)) return (TTable)(object)new LeaderboardScores().__assign(pos, __bb);
			if (typeof(TTable) == typeof(LeaderboardSets)) return (TTable)(object)new LeaderboardSets().__assign(pos, __bb);
			if (typeof(TTable) == typeof(Player)) return (TTable)(object)new Player().__assign(pos, __bb);
			if (typeof(TTable) == typeof(Save)) return (TTable)(object)new Save().__assign(pos, __bb);
			if (typeof(TTable) == typeof(Saves)) return (TTable)(object)new Saves().__assign(pos, __bb);
			if (typeof(TTable) == typeof(ConnectRequest)) return (TTable)(object)new ConnectRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(CreateGroupRequest)) return (TTable)(object)new CreateGroupRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(CreatePrivateMatchRequest)) return (TTable)(object)new CreatePrivateMatchRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(DeleteSaveRequest)) return (TTable)(object)new DeleteSaveRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(FindPublicMatchRequest)) return (TTable)(object)new FindPublicMatchRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(GetAchievementsRequest)) return (TTable)(object)new GetAchievementsRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(GetGroupRequest)) return (TTable)(object)new GetGroupRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(GetLeaderboardScoresRequest)) return (TTable)(object)new GetLeaderboardScoresRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(GetLeaderboardSetsRequest)) return (TTable)(object)new GetLeaderboardSetsRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(GetLocalPlayerRequest)) return (TTable)(object)new GetLocalPlayerRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(GetPlayerRequest)) return (TTable)(object)new GetPlayerRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(GetSavesRequest)) return (TTable)(object)new GetSavesRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(JoinGroupRequest)) return (TTable)(object)new JoinGroupRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(LeaveGroupRequest)) return (TTable)(object)new LeaveGroupRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(LeaveMatchQueueRequest)) return (TTable)(object)new LeaveMatchQueueRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(LoginRequest)) return (TTable)(object)new LoginRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(LogoutRequest)) return (TTable)(object)new LogoutRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(ProgressAchievementsRequest)) return (TTable)(object)new ProgressAchievementsRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(ReadSaveRequest)) return (TTable)(object)new ReadSaveRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(ResetAchievementsRequest)) return (TTable)(object)new ResetAchievementsRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(ResolveSaveRequest)) return (TTable)(object)new ResolveSaveRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(SubmitLeaderboardScoresRequest)) return (TTable)(object)new SubmitLeaderboardScoresRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(SyncSaveRequest)) return (TTable)(object)new SyncSaveRequest().__assign(pos, __bb);
			if (typeof(TTable) == typeof(WriteSaveRequest)) return (TTable)(object)new WriteSaveRequest().__assign(pos, __bb);
			return null;
		}

		public static Offset<Request> CreateRequest(FlatBufferBuilder builder, int id = 0, RequestPayload payload_type = default(RequestPayload), int payloadOffset = 0)
		{
			StartRequest(builder);
			AddPayload(builder, payloadOffset);
			AddPayloadType(builder, payload_type);
			AddId(builder, id);
			return EndRequest(builder);
		}

		public static void StartRequest(FlatBufferBuilder builder) { builder.StartTable(3); }
		public static void AddId(FlatBufferBuilder builder, int id) { builder.AddInt(0, id, 0); }
		public static void AddPayloadType(FlatBufferBuilder builder, RequestPayload payload_type) { builder.AddByte(1, (byte)payload_type, 0); }
		public static void AddPayload(FlatBufferBuilder builder, int payloadOffset) { builder.AddOffset(2, payloadOffset, 0); }
		public static Offset<Request> EndRequest(FlatBufferBuilder builder) { return new Offset<Request> { Value = builder.EndTable() }; }
	}
}
