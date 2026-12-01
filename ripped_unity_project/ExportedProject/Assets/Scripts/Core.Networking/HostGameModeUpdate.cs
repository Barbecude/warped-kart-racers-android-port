using FlatBuffers;

namespace Core.Networking
{
	public struct HostGameModeUpdate : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostGameModeUpdate GetRootAsHostGameModeUpdate(ByteBuffer _bb) { return GetRootAsHostGameModeUpdate(_bb, new HostGameModeUpdate()); }
		public static HostGameModeUpdate GetRootAsHostGameModeUpdate(ByteBuffer _bb, HostGameModeUpdate obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostGameModeUpdate __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public GameMode? GameMode { get { int o = __p.__offset(4); return o != 0 ? (GameMode?)(new GameMode()).__assign(o + __p.bb_pos, __p.bb) : null; } }

		public static void StartHostGameModeUpdate(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddGameMode(FlatBufferBuilder builder, Offset<GameMode> gameModeOffset) { builder.AddStruct(0, gameModeOffset.Value, 0); }
		public static Offset<HostGameModeUpdate> EndHostGameModeUpdate(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostGameModeUpdate>(o);
		}
	}
}
