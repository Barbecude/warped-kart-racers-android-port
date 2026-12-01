using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct SaveFile : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static SaveFile GetRootAsSaveFile(ByteBuffer _bb) { return GetRootAsSaveFile(_bb, new SaveFile()); }
		public static SaveFile GetRootAsSaveFile(ByteBuffer _bb, SaveFile obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public SaveFile __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public bool Dirty { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }
		public bool Deleted { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }
		public long LastUpdatedAt { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }
		public string DeviceName { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetDeviceNameBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 10, 1); }
		public byte[] GetDeviceNameArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 10, 1); }
		public uint Size { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 12); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }

		public static Offset<SaveFile> CreateSaveFile(FlatBufferBuilder builder, bool dirty = false, bool deleted = false, long lastUpdatedAt = 0, StringOffset deviceNameOffset = default(StringOffset), uint size = 0)
		{
			StartSaveFile(builder);
			AddSize(builder, size);
			AddDeviceName(builder, deviceNameOffset);
			AddLastUpdatedAt(builder, lastUpdatedAt);
			AddDeleted(builder, deleted);
			AddDirty(builder, dirty);
			return EndSaveFile(builder);
		}

		public static void StartSaveFile(FlatBufferBuilder builder) { builder.StartTable(5); }
		public static void AddDirty(FlatBufferBuilder builder, bool dirty) { builder.AddBool(0, dirty, false); }
		public static void AddDeleted(FlatBufferBuilder builder, bool deleted) { builder.AddBool(1, deleted, false); }
		public static void AddLastUpdatedAt(FlatBufferBuilder builder, long lastUpdatedAt) { builder.AddLong(2, lastUpdatedAt, 0); }
		public static void AddDeviceName(FlatBufferBuilder builder, StringOffset deviceNameOffset) { builder.AddOffset(3, deviceNameOffset.Value, 0); }
		public static void AddSize(FlatBufferBuilder builder, uint size) { builder.AddUint(4, size, 0); }
		public static Offset<SaveFile> EndSaveFile(FlatBufferBuilder builder) { return new Offset<SaveFile> { Value = builder.EndTable() }; }
	}
}
