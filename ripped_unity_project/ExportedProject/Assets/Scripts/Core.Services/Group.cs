using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Group : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Group GetRootAsGroup(ByteBuffer _bb) { return GetRootAsGroup(_bb, new Group()); }
		public static Group GetRootAsGroup(ByteBuffer _bb, Group obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Group __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public Player? Leader { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? new Player().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (Player?)null; } }
		public Player? OtherMembers(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? new Player().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (Player?)null; }
		public int OtherMembersLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }

		public static Offset<Group> CreateGroup(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), Offset<Player> leaderOffset = default(Offset<Player>), VectorOffset otherMembersOffset = default(VectorOffset))
		{
			StartGroup(builder);
			AddOtherMembers(builder, otherMembersOffset);
			AddLeader(builder, leaderOffset);
			AddId(builder, idOffset);
			return EndGroup(builder);
		}

		public static void StartGroup(FlatBufferBuilder builder) { builder.StartTable(3); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddLeader(FlatBufferBuilder builder, Offset<Player> leaderOffset) { builder.AddOffset(1, leaderOffset.Value, 0); }
		public static void AddOtherMembers(FlatBufferBuilder builder, VectorOffset otherMembersOffset) { builder.AddOffset(2, otherMembersOffset.Value, 0); }
		public static VectorOffset CreateOtherMembersVector(FlatBufferBuilder builder, Offset<Player>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateOtherMembersVectorBlock(FlatBufferBuilder builder, Offset<Player>[] data) { return CreateOtherMembersVector(builder, data); }
		public static void StartOtherMembersVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<Group> EndGroup(FlatBufferBuilder builder) { return new Offset<Group> { Value = builder.EndTable() }; }
	}
}
