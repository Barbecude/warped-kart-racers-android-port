using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct ProgressAchievementRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static ProgressAchievementRequest GetRootAsProgressAchievementRequest(ByteBuffer _bb) { return GetRootAsProgressAchievementRequest(_bb, new ProgressAchievementRequest()); }
		public static ProgressAchievementRequest GetRootAsProgressAchievementRequest(ByteBuffer _bb, ProgressAchievementRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public ProgressAchievementRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public string Id { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetIdBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 4, 1); }
		public byte[] GetIdArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 4, 1); }
		public float Progress { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.GetFloat(o + __bb_pos) : 0; } }

		public static Offset<ProgressAchievementRequest> CreateProgressAchievementRequest(FlatBufferBuilder builder, StringOffset idOffset = default(StringOffset), float progress = 0)
		{
			StartProgressAchievementRequest(builder);
			AddProgress(builder, progress);
			AddId(builder, idOffset);
			return EndProgressAchievementRequest(builder);
		}

		public static void StartProgressAchievementRequest(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddId(FlatBufferBuilder builder, StringOffset idOffset) { builder.AddOffset(0, idOffset.Value, 0); }
		public static void AddProgress(FlatBufferBuilder builder, float progress) { builder.AddFloat(1, progress, 0); }
		public static Offset<ProgressAchievementRequest> EndProgressAchievementRequest(FlatBufferBuilder builder) { return new Offset<ProgressAchievementRequest> { Value = builder.EndTable() }; }
	}
}
