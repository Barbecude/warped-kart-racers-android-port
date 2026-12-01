using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Saves : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Saves GetRootAsSaves(ByteBuffer _bb) { return GetRootAsSaves(_bb, new Saves()); }
		public static Saves GetRootAsSaves(ByteBuffer _bb, Saves obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Saves __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public Save? Data(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? new Save().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (Save?)null; }
		public int DataLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }

		public static Offset<Saves> CreateSaves(FlatBufferBuilder builder, VectorOffset dataOffset = default(VectorOffset))
		{
			StartSaves(builder);
			AddData(builder, dataOffset);
			return EndSaves(builder);
		}

		public static void StartSaves(FlatBufferBuilder builder) { builder.StartTable(1); }
		public static void AddData(FlatBufferBuilder builder, VectorOffset dataOffset) { builder.AddOffset(0, dataOffset.Value, 0); }
		public static VectorOffset CreateDataVector(FlatBufferBuilder builder, Offset<Save>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateDataVectorBlock(FlatBufferBuilder builder, Offset<Save>[] data) { return CreateDataVector(builder, data); }
		public static void StartDataVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<Saves> EndSaves(FlatBufferBuilder builder) { return new Offset<Saves> { Value = builder.EndTable() }; }
	}
}
