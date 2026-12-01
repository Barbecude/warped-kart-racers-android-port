using FlatBuffers;

namespace Core.Networking
{
	public struct HostSessionInfo : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostSessionInfo GetRootAsHostSessionInfo(ByteBuffer _bb) { return GetRootAsHostSessionInfo(_bb, new HostSessionInfo()); }
		public static HostSessionInfo GetRootAsHostSessionInfo(ByteBuffer _bb, HostSessionInfo obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostSessionInfo __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public HostConfig? HostConfig { get { int o = __p.__offset(4); return o != 0 ? (HostConfig?)(new HostConfig()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }
		public SessionKartVisuals? AiVisuals(int j) { int o = __p.__offset(6); return o != 0 ? (SessionKartVisuals?)(new SessionKartVisuals()).__assign(__p.__indirect(__p.__vector(o) + j * 4), __p.bb) : null; }
		public int AiVisualsLength { get { int o = __p.__offset(6); return o != 0 ? __p.__vector_len(o) : 0; } }

		public static Offset<HostSessionInfo> CreateHostSessionInfo(FlatBufferBuilder builder, Offset<HostConfig> hostConfigOffset = default(Offset<HostConfig>), VectorOffset aiVisualsOffset = default(VectorOffset))
		{
			StartHostSessionInfo(builder);
			AddAiVisuals(builder, aiVisualsOffset);
			AddHostConfig(builder, hostConfigOffset);
			return EndHostSessionInfo(builder);
		}

		public static void StartHostSessionInfo(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddHostConfig(FlatBufferBuilder builder, Offset<HostConfig> hostConfigOffset) { builder.AddOffset(0, hostConfigOffset.Value, 0); }
		public static void AddAiVisuals(FlatBufferBuilder builder, VectorOffset aiVisualsOffset) { builder.AddOffset(1, aiVisualsOffset.Value, 0); }
		public static VectorOffset CreateAiVisualsVector(FlatBufferBuilder builder, Offset<SessionKartVisuals>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateAiVisualsVectorBlock(FlatBufferBuilder builder, Offset<SessionKartVisuals>[] data) { builder.StartVector(4, data.Length, 4); builder.Add(data); return builder.EndVector(); }
		public static void StartAiVisualsVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<HostSessionInfo> EndHostSessionInfo(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostSessionInfo>(o);
		}
	}
}
