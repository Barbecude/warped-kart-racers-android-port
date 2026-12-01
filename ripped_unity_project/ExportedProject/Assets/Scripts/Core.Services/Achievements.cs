using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Achievements : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Achievements GetRootAsAchievements(ByteBuffer _bb) { return GetRootAsAchievements(_bb, new Achievements()); }
		public static Achievements GetRootAsAchievements(ByteBuffer _bb, Achievements obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Achievements __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public Achievement? Data(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? new Achievement().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (Achievement?)null; }
		public int DataLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }

		public static Offset<Achievements> CreateAchievements(FlatBufferBuilder builder, VectorOffset dataOffset = default(VectorOffset))
		{
			StartAchievements(builder);
			AddData(builder, dataOffset);
			return EndAchievements(builder);
		}

		public static void StartAchievements(FlatBufferBuilder builder) { builder.StartTable(1); }
		public static void AddData(FlatBufferBuilder builder, VectorOffset dataOffset) { builder.AddOffset(0, dataOffset.Value, 0); }
		public static VectorOffset CreateDataVector(FlatBufferBuilder builder, Offset<Achievement>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreateDataVectorBlock(FlatBufferBuilder builder, Offset<Achievement>[] data) { return CreateDataVector(builder, data); }
		public static void StartDataVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static Offset<Achievements> EndAchievements(FlatBufferBuilder builder) { return new Offset<Achievements> { Value = builder.EndTable() }; }
	}
}
