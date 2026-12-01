using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Save : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Save GetRootAsSave(ByteBuffer _bb) { return GetRootAsSave(_bb, new Save()); }
		public static Save GetRootAsSave(ByteBuffer _bb, Save obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Save __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public uint Index { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }
		public SaveFile? Local { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? new SaveFile().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (SaveFile?)null; } }
		public SaveFile? RemoteConflict { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? new SaveFile().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (SaveFile?)null; } }

		public static Offset<Save> CreateSave(FlatBufferBuilder builder, uint index = 0, Offset<SaveFile> localOffset = default(Offset<SaveFile>), Offset<SaveFile> remoteConflictOffset = default(Offset<SaveFile>))
		{
			StartSave(builder);
			AddRemoteConflict(builder, remoteConflictOffset);
			AddLocal(builder, localOffset);
			AddIndex(builder, index);
			return EndSave(builder);
		}

		public static void StartSave(FlatBufferBuilder builder) { builder.StartTable(3); }
		public static void AddIndex(FlatBufferBuilder builder, uint index) { builder.AddUint(0, index, 0); }
		public static void AddLocal(FlatBufferBuilder builder, Offset<SaveFile> localOffset) { builder.AddOffset(1, localOffset.Value, 0); }
		public static void AddRemoteConflict(FlatBufferBuilder builder, Offset<SaveFile> remoteConflictOffset) { builder.AddOffset(2, remoteConflictOffset.Value, 0); }
		public static Offset<Save> EndSave(FlatBufferBuilder builder) { return new Offset<Save> { Value = builder.EndTable() }; }
	}
}
