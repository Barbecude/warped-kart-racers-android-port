using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Log : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Log GetRootAsLog(ByteBuffer _bb) { return GetRootAsLog(_bb, new Log()); }
		public static Log GetRootAsLog(ByteBuffer _bb, Log obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Log __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Message { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetMessageBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetMessageArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public LogLevel Level { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? (LogLevel)__bb.GetInt(o + __bb_pos) : default(LogLevel); } }

		public static Offset<Log> CreateLog(FlatBufferBuilder builder, StringOffset messageOffset = default(StringOffset), LogLevel level = default(LogLevel))
		{
			StartLog(builder);
			AddLevel(builder, level);
			AddMessage(builder, messageOffset);
			return EndLog(builder);
		}

		public static void StartLog(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddMessage(FlatBufferBuilder builder, StringOffset messageOffset) { builder.AddOffset(0, messageOffset.Value, 0); }
		public static void AddLevel(FlatBufferBuilder builder, LogLevel level) { builder.AddInt(1, (int)level, 0); }
		public static Offset<Log> EndLog(FlatBufferBuilder builder) { return new Offset<Log> { Value = builder.EndTable() }; }
	}
}
