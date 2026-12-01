using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct Achievement : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static Achievement GetRootAsAchievement(ByteBuffer _bb) { return GetRootAsAchievement(_bb, new Achievement()); }
		public static Achievement GetRootAsAchievement(ByteBuffer _bb, Achievement obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public Achievement __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public string Title { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetTitleBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 6, 1); }
		public byte[] GetTitleArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 6, 1); }
		public float PercentComplete { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? __bb.GetFloat(o + __bb_pos) : 0; } }
		public bool Completed { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? (__bb.Get(o + __bb_pos) != 0) : false; } }

		public static Offset<Achievement> CreateAchievement(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), StringOffset titleOffset = default(StringOffset), float percentComplete = 0, bool completed = false)
		{
			StartAchievement(builder);
			AddCompleted(builder, completed);
			AddPercentComplete(builder, percentComplete);
			AddTitle(builder, titleOffset);
			AddId(builder, idOffset);
			return EndAchievement(builder);
		}

		public static void StartAchievement(FlatBufferBuilder builder) { builder.StartTable(4); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddTitle(FlatBufferBuilder builder, StringOffset titleOffset) { builder.AddOffset(1, titleOffset.Value, 0); }
		public static void AddPercentComplete(FlatBufferBuilder builder, float percentComplete) { builder.AddFloat(2, percentComplete, 0); }
		public static void AddCompleted(FlatBufferBuilder builder, bool completed) { builder.AddBool(3, completed, false); }
		public static Offset<Achievement> EndAchievement(FlatBufferBuilder builder) { return new Offset<Achievement> { Value = builder.EndTable() }; }
	}
}
