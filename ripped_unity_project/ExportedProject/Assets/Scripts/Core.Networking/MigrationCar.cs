using FlatBuffers;

namespace Core.Networking
{
	public struct MigrationCar : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static MigrationCar GetRootAsMigrationCar(ByteBuffer _bb) { return GetRootAsMigrationCar(_bb, new MigrationCar()); }
		public static MigrationCar GetRootAsMigrationCar(ByteBuffer _bb, MigrationCar obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public MigrationCar __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint SyncId { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetUint(o + __p.bb_pos) : (uint)0; } }
		public Vec3? Position { get { int o = __p.__offset(6); return o != 0 ? (Vec3?)(new Vec3()).__assign(o + __p.bb_pos, __p.bb) : null; } }
		public Vec4? Rotation { get { int o = __p.__offset(8); return o != 0 ? (Vec4?)(new Vec4()).__assign(o + __p.bb_pos, __p.bb) : null; } }
		public short UsableType { get { int o = __p.__offset(10); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public byte UsableUsesLeft { get { int o = __p.__offset(12); return o != 0 ? __p.bb.Get(o + __p.bb_pos) : (byte)0; } }
		public byte BattleScore { get { int o = __p.__offset(14); return o != 0 ? __p.bb.Get(o + __p.bb_pos) : (byte)0; } }
		public sbyte LapsCompleted { get { int o = __p.__offset(16); return o != 0 ? __p.bb.GetSbyte(o + __p.bb_pos) : (sbyte)0; } }
		public float TrackCoordsX { get { int o = __p.__offset(18); return o != 0 ? __p.bb.GetFloat(o + __p.bb_pos) : 0.0f; } }
		public float TrackCoordsY { get { int o = __p.__offset(20); return o != 0 ? __p.bb.GetFloat(o + __p.bb_pos) : 0.0f; } }
		public bool Halfway { get { int o = __p.__offset(22); return o != 0 ? 0 != __p.bb.Get(o + __p.bb_pos) : false; } }

		public static void StartMigrationCar(FlatBufferBuilder builder) { builder.StartObject(10); }
		public static void AddSyncId(FlatBufferBuilder builder, uint syncId) { builder.AddUint(0, syncId, 0); }
		public static void AddPosition(FlatBufferBuilder builder, Offset<Vec3> positionOffset) { builder.AddStruct(1, positionOffset.Value, 0); }
		public static void AddRotation(FlatBufferBuilder builder, Offset<Vec4> rotationOffset) { builder.AddStruct(2, rotationOffset.Value, 0); }
		public static void AddUsableType(FlatBufferBuilder builder, short usableType) { builder.AddShort(3, usableType, 0); }
		public static void AddUsableUsesLeft(FlatBufferBuilder builder, byte usableUsesLeft) { builder.AddByte(4, usableUsesLeft, 0); }
		public static void AddBattleScore(FlatBufferBuilder builder, byte battleScore) { builder.AddByte(5, battleScore, 0); }
		public static void AddLapsCompleted(FlatBufferBuilder builder, sbyte lapsCompleted) { builder.AddSbyte(6, lapsCompleted, 0); }
		public static void AddTrackCoordsX(FlatBufferBuilder builder, float trackCoordsX) { builder.AddFloat(7, trackCoordsX, 0.0f); }
		public static void AddTrackCoordsY(FlatBufferBuilder builder, float trackCoordsY) { builder.AddFloat(8, trackCoordsY, 0.0f); }
		public static void AddHalfway(FlatBufferBuilder builder, bool halfway) { builder.AddBool(9, halfway, false); }
		public static Offset<MigrationCar> EndMigrationCar(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<MigrationCar>(o);
		}
	}
}
