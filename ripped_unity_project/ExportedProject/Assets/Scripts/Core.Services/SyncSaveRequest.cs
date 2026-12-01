using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct SyncSaveRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static SyncSaveRequest GetRootAsSyncSaveRequest(ByteBuffer _bb) { return GetRootAsSyncSaveRequest(_bb, new SyncSaveRequest()); }
		public static SyncSaveRequest GetRootAsSyncSaveRequest(ByteBuffer _bb, SyncSaveRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public SyncSaveRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint Index { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }

		public static Offset<SyncSaveRequest> CreateSyncSaveRequest(FlatBufferBuilder builder, uint index = 0)
		{
			StartSyncSaveRequest(builder);
			AddIndex(builder, index);
			return EndSyncSaveRequest(builder);
		}

		public static void StartSyncSaveRequest(FlatBufferBuilder builder) { builder.StartTable(1); }
		public static void AddIndex(FlatBufferBuilder builder, uint index) { builder.AddUint(0, index, 0); }
		public static Offset<SyncSaveRequest> EndSyncSaveRequest(FlatBufferBuilder builder) { return new Offset<SyncSaveRequest> { Value = builder.EndTable() }; }
	}
}
