using FlatBuffers;

namespace Core.Networking
{
	public struct SessionInfo : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static SessionInfo GetRootAsSessionInfo(ByteBuffer _bb) { return GetRootAsSessionInfo(_bb, new SessionInfo()); }
		public static SessionInfo GetRootAsSessionInfo(ByteBuffer _bb, SessionInfo obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public SessionInfo __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public byte GameType { get { int o = __p.__offset(4); return o != 0 ? __p.bb.Get(o + __p.bb_pos) : (byte)0; } }
		public ClientSessionInfo? ClientInfo { get { int o = __p.__offset(6); return o != 0 ? (ClientSessionInfo?)(new ClientSessionInfo()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }
		public HostSessionInfo? HostInfo { get { int o = __p.__offset(8); return o != 0 ? (HostSessionInfo?)(new HostSessionInfo()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }

		public static Offset<SessionInfo> CreateSessionInfo(FlatBufferBuilder builder, byte gameType = 0, Offset<ClientSessionInfo> clientInfoOffset = default(Offset<ClientSessionInfo>), Offset<HostSessionInfo> hostInfoOffset = default(Offset<HostSessionInfo>))
		{
			StartSessionInfo(builder);
			AddHostInfo(builder, hostInfoOffset);
			AddClientInfo(builder, clientInfoOffset);
			AddGameType(builder, gameType);
			return EndSessionInfo(builder);
		}

		public static void StartSessionInfo(FlatBufferBuilder builder) { builder.StartObject(3); }
		public static void AddGameType(FlatBufferBuilder builder, byte gameType) { builder.AddByte(0, gameType, 0); }
		public static void AddClientInfo(FlatBufferBuilder builder, Offset<ClientSessionInfo> clientInfoOffset) { builder.AddOffset(1, clientInfoOffset.Value, 0); }
		public static void AddHostInfo(FlatBufferBuilder builder, Offset<HostSessionInfo> hostInfoOffset) { builder.AddOffset(2, hostInfoOffset.Value, 0); }
		public static Offset<SessionInfo> EndSessionInfo(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<SessionInfo>(o);
		}
	}
}
