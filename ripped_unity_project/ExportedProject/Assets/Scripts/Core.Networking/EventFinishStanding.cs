using FlatBuffers;

namespace Core.Networking
{
	public struct EventFinishStanding : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static EventFinishStanding GetRootAsEventFinishStanding(ByteBuffer _bb) { return GetRootAsEventFinishStanding(_bb, new EventFinishStanding()); }
		public static EventFinishStanding GetRootAsEventFinishStanding(ByteBuffer _bb, EventFinishStanding obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public EventFinishStanding __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public EventStanding? Standing { get { int o = __p.__offset(4); return o != 0 ? (EventStanding?)(new EventStanding()).__assign(__p.__indirect(o + __p.bb_pos), __p.bb) : null; } }
		public short TotalScore { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }

		public static Offset<EventFinishStanding> CreateEventFinishStanding(FlatBufferBuilder builder, Offset<EventStanding> standingOffset = default(Offset<EventStanding>), short totalScore = 0)
		{
			StartEventFinishStanding(builder);
			AddTotalScore(builder, totalScore);
			AddStanding(builder, standingOffset);
			return EndEventFinishStanding(builder);
		}

		public static void StartEventFinishStanding(FlatBufferBuilder builder) { builder.StartObject(2); }
		public static void AddStanding(FlatBufferBuilder builder, Offset<EventStanding> standingOffset) { builder.AddOffset(0, standingOffset.Value, 0); }
		public static void AddTotalScore(FlatBufferBuilder builder, short totalScore) { builder.AddShort(1, totalScore, 0); }
		public static Offset<EventFinishStanding> EndEventFinishStanding(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<EventFinishStanding>(o);
		}
	}
}
