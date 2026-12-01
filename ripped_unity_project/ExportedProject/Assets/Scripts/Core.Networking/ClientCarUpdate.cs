using FlatBuffers;

namespace Core.Networking
{
	public struct ClientCarUpdate : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static ClientCarUpdate GetRootAsClientCarUpdate(ByteBuffer _bb) { return GetRootAsClientCarUpdate(_bb, new ClientCarUpdate()); }
		public static ClientCarUpdate GetRootAsClientCarUpdate(ByteBuffer _bb, ClientCarUpdate obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public ClientCarUpdate __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public CarBase? Car { get { int o = __p.__offset(4); return o != 0 ? (CarBase?)(new CarBase()).__assign(o + __p.bb_pos, __p.bb) : null; } }

		public static void StartClientCarUpdate(FlatBufferBuilder builder) { builder.StartObject(1); }
		public static void AddCar(FlatBufferBuilder builder, Offset<CarBase> carOffset) { builder.AddStruct(0, carOffset.Value, 0); }
		public static Offset<ClientCarUpdate> EndClientCarUpdate(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<ClientCarUpdate>(o);
		}
	}
}
