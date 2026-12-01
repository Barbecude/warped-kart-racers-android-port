using System;
using FlatBuffers;

namespace Core.Networking
{
	public struct HostConfig : IFlatbufferObject
	{
		private Table __p;
		public ByteBuffer ByteBuffer { get { return __p.bb; } }
		public static HostConfig GetRootAsHostConfig(ByteBuffer _bb) { return GetRootAsHostConfig(_bb, new HostConfig()); }
		public static HostConfig GetRootAsHostConfig(ByteBuffer _bb, HostConfig obj) { return (obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb)); }
		public void __init(int _i, ByteBuffer _bb) { __p.bb_pos = _i; __p.bb = _bb; }
		public HostConfig __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string SessionId { get { int o = __p.__offset(4); return o != 0 ? __p.__string(o + __p.bb_pos) : null; } }
		public ArraySegment<byte>? GetSessionIdBytes() { return __p.__vector_as_arraysegment(4); }
		public byte[] GetSessionIdArray() { return __p.__vector_as_array<byte>(4); }
		public short MapKey { get { int o = __p.__offset(6); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public int TimeLimit { get { int o = __p.__offset(8); return o != 0 ? __p.bb.GetInt(o + __p.bb_pos) : 0; } }
		public short NumberOfLaps { get { int o = __p.__offset(10); return o != 0 ? __p.bb.GetShort(o + __p.bb_pos) : (short)0; } }
		public sbyte NumberOfAi { get { int o = __p.__offset(12); return o != 0 ? __p.bb.GetSbyte(o + __p.bb_pos) : (sbyte)0; } }

		public static Offset<HostConfig> CreateHostConfig(FlatBufferBuilder builder, StringOffset sessionIdOffset = default(StringOffset), short mapKey = 0, int timeLimit = 0, short numberOfLaps = 0, sbyte numberOfAi = 0)
		{
			StartHostConfig(builder);
			AddTimeLimit(builder, timeLimit);
			AddSessionId(builder, sessionIdOffset);
			AddNumberOfLaps(builder, numberOfLaps);
			AddMapKey(builder, mapKey);
			AddNumberOfAi(builder, numberOfAi);
			return EndHostConfig(builder);
		}

		public static void StartHostConfig(FlatBufferBuilder builder) { builder.StartObject(5); }
		public static void AddSessionId(FlatBufferBuilder builder, StringOffset sessionIdOffset) { builder.AddOffset(0, sessionIdOffset.Value, 0); }
		public static void AddMapKey(FlatBufferBuilder builder, short mapKey) { builder.AddShort(1, mapKey, 0); }
		public static void AddTimeLimit(FlatBufferBuilder builder, int timeLimit) { builder.AddInt(2, timeLimit, 0); }
		public static void AddNumberOfLaps(FlatBufferBuilder builder, short numberOfLaps) { builder.AddShort(3, numberOfLaps, 0); }
		public static void AddNumberOfAi(FlatBufferBuilder builder, sbyte numberOfAi) { builder.AddSbyte(4, numberOfAi, 0); }
		public static Offset<HostConfig> EndHostConfig(FlatBufferBuilder builder)
		{
			int o = builder.EndObject();
			return new Offset<HostConfig>(o);
		}
	}
}
