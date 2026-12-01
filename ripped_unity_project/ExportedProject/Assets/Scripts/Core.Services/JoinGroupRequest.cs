using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct JoinGroupRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static JoinGroupRequest GetRootAsJoinGroupRequest(ByteBuffer _bb) { return GetRootAsJoinGroupRequest(_bb, new JoinGroupRequest()); }
		public static JoinGroupRequest GetRootAsJoinGroupRequest(ByteBuffer _bb, JoinGroupRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public JoinGroupRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }

		public static Offset<JoinGroupRequest> CreateJoinGroupRequest(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset))
		{
			StartJoinGroupRequest(builder);
			AddId(builder, idOffset);
			return EndJoinGroupRequest(builder);
		}

		public static void StartJoinGroupRequest(FlatBufferBuilder builder) { builder.StartTable(1); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static Offset<JoinGroupRequest> EndJoinGroupRequest(FlatBufferBuilder builder) { return new Offset<JoinGroupRequest> { Value = builder.EndTable() }; }
	}
}
