using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Player : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Player GetRootAsPlayer(ByteBuffer _bb) { return GetRootAsPlayer(_bb, new Player()); }
		public static Player GetRootAsPlayer(ByteBuffer _bb, Player obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Player __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string DisplayName { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetDisplayNameBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetDisplayNameArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 6, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 6, 1); }
		public uint SyncId { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }

		public static Offset<Player> CreatePlayer(FlatBufferBuilder builder, StringOffset displayNameOffset = default(StringOffset), StringOffset idOffset = default(StringOffset), uint syncId = 0)
		{
			StartPlayer(builder);
			AddSyncId(builder, syncId);
			AddId(builder, idOffset);
			AddDisplayName(builder, displayNameOffset);
			return EndPlayer(builder);
		}

		public static void StartPlayer(FlatBufferBuilder builder) { builder.StartTable(3); }
		public static void AddDisplayName(FlatBufferBuilder builder, StringOffset displayNameOffset) { builder.AddOffset(0, displayNameOffset.Value, 0); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(1, idOffset.Value, 0); }
		public static void AddSyncId(FlatBufferBuilder builder, uint syncId) { builder.AddUint(2, syncId, 0); }
		public static Offset<Player> EndPlayer(FlatBufferBuilder builder) { return new Offset<Player> { Value = builder.EndTable() }; }
	}
}
