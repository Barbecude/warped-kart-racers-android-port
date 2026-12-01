using FlatBuffers;

namespace Core.Networking
{
	public struct ClientSessionInfo : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static ClientSessionInfo GetRootAsClientSessionInfo(ByteBuffer _bb) { return GetRootAsClientSessionInfo(_bb, new ClientSessionInfo()); }
		public static ClientSessionInfo GetRootAsClientSessionInfo(ByteBuffer _bb, ClientSessionInfo obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public ClientSessionInfo __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public bool IsInLobby { get { int o = __p.__offset(4); return o != 0 ? 0 != __p.bb.Get(o + __p.bb_pos) : false; } }
		public bool IsReady { get { int o = __p.__offset(6); return o != 0 ? 0 != __p.bb.Get(o + __p.bb_pos) : false; } }
		public SessionKartVisuals? Visuals { get { int o = __p.__offset(8); return o != 0 ? (SessionKartVisuals?)(new SessionKartVisuals()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }

		public static Offset<ClientSessionInfo> CreateClientSessionInfo(FlatBufferBuilder builder, bool isInLobby = false, bool isReady = false, Offset<SessionKartVisuals> visualsOffset = default(Offset<SessionKartVisuals>))
		{
			StartClientSessionInfo(builder);
			AddVisuals(builder, visualsOffset);
			AddIsReady(builder, isReady);
			AddIsInLobby(builder, isInLobby);
			return EndClientSessionInfo(builder);
		}

		public static void StartClientSessionInfo(FlatBufferBuilder builder) { builder.StartObject(3); }
		public static void AddIsInLobby(FlatBufferBuilder builder, bool isInLobby) { builder.AddBool(0, isInLobby, false); }
		public static void AddIsReady(FlatBufferBuilder builder, bool isReady) { builder.AddBool(1, isReady, false); }
		public static void AddVisuals(FlatBufferBuilder builder, Offset<SessionKartVisuals> visualsOffset) { builder.AddOffset(2, visualsOffset.Value, 0); }
		public static Offset<ClientSessionInfo> EndClientSessionInfo(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<ClientSessionInfo>(o);
		}
	}
}
