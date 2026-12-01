using FlatBuffers;

namespace Core.Networking
{
	public struct EventStanding : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static EventStanding GetRootAsEventStanding(ByteBuffer _bb) { return GetRootAsEventStanding(_bb, new EventStanding()); }
		public static EventStanding GetRootAsEventStanding(ByteBuffer _bb, EventStanding obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public EventStanding __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint SyncId { get { int o = __p.__offset(4); return o != 0 ? __p.bb.GetUint(o + __p.bb_pos) : (uint)0; } }
		public byte BattleScore { get { int o = __p.__offset(6); return o != 0 ? __p.bb.Get(o + __p.bb_pos) : (byte)0; } }
		public int TimeStamp { get { int o = __p.__offset(8); return o != 0 ? __p.bb.GetInt(o + __p.bb_pos) : 0; } }
		public float SplinePosition { get { int o = __p.__offset(10); return o != 0 ? __p.bb.GetFloat(o + __p.bb_pos) : 0.0f; } }
		public bool Dnf { get { int o = __p.__offset(12); return o != 0 ? 0 != __p.bb.Get(o + __p.bb_pos) : false; } }

		public static Offset<EventStanding> CreateEventStanding(FlatBufferBuilder builder, uint syncId = 0, byte battleScore = 0, int timeStamp = 0, float splinePosition = 0.0f, bool dnf = false)
		{
			StartEventStanding(builder);
			AddSplinePosition(builder, splinePosition);
			AddTimeStamp(builder, timeStamp);
			AddSyncId(builder, syncId);
			AddDnf(builder, dnf);
			AddBattleScore(builder, battleScore);
			return EndEventStanding(builder);
		}

		public static void StartEventStanding(FlatBufferBuilder builder) { builder.StartObject(5); }
		public static void AddSyncId(FlatBufferBuilder builder, uint syncId) { builder.AddUint(0, syncId, 0); }
		public static void AddBattleScore(FlatBufferBuilder builder, byte battleScore) { builder.AddByte(1, battleScore, 0); }
		public static void AddTimeStamp(FlatBufferBuilder builder, int timeStamp) { builder.AddInt(2, timeStamp, 0); }
		public static void AddSplinePosition(FlatBufferBuilder builder, float splinePosition) { builder.AddFloat(3, splinePosition, 0.0f); }
		public static void AddDnf(FlatBufferBuilder builder, bool dnf) { builder.AddBool(4, dnf, false); }
		public static Offset<EventStanding> EndEventStanding(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<EventStanding>(o);
		}
	}
}
