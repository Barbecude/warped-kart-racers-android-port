using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct FindPublicMatchRequest : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static FindPublicMatchRequest GetRootAsFindPublicMatchRequest(ByteBuffer _bb) { return GetRootAsFindPublicMatchRequest(_bb, new FindPublicMatchRequest()); }
		public static FindPublicMatchRequest GetRootAsFindPublicMatchRequest(ByteBuffer _bb, FindPublicMatchRequest obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public FindPublicMatchRequest __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public MatchmakingProperty? Properties(int j) { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? new MatchmakingProperty().__assign(ByteBuffer.TableIndirect(__bb, ByteBuffer.TableVector(__bb, __bb_pos, o) + j * 4), __bb) : (MatchmakingProperty?)null; }
		public int PropertiesLength { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? ByteBuffer.TableVectorLen(__bb, __bb_pos, o) : 0; } }
		public long MatchStartTimeout { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? __bb.GetLong(o + __bb_pos) : 0; } }

		public static Offset<FindPublicMatchRequest> CreateFindPublicMatchRequest(FlatBufferBuilder builder, VectorOffset propertiesOffset = default(VectorOffset), long matchStartTimeout = 0)
		{
			StartFindPublicMatchRequest(builder);
			AddMatchStartTimeout(builder, matchStartTimeout);
			AddProperties(builder, propertiesOffset);
			return EndFindPublicMatchRequest(builder);
		}

		public static void StartFindPublicMatchRequest(FlatBufferBuilder builder) { builder.StartTable(2); }
		public static void AddProperties(FlatBufferBuilder builder, VectorOffset propertiesOffset) { builder.AddOffset(0, propertiesOffset.Value, 0); }
		public static VectorOffset CreatePropertiesVector(FlatBufferBuilder builder, Offset<MatchmakingProperty>[] data) { builder.StartVector(4, data.Length, 4); for (int i = data.Length - 1; i >= 0; i--) builder.AddOffset(data[i].Value); return builder.EndVector(); }
		public static VectorOffset CreatePropertiesVectorBlock(FlatBufferBuilder builder, Offset<MatchmakingProperty>[] data) { return CreatePropertiesVector(builder, data); }
		public static void StartPropertiesVector(FlatBufferBuilder builder, int numElems) { builder.StartVector(4, numElems, 4); }
		public static void AddMatchStartTimeout(FlatBufferBuilder builder, long matchStartTimeout) { builder.AddLong(1, matchStartTimeout, 0); }
		public static Offset<FindPublicMatchRequest> EndFindPublicMatchRequest(FlatBufferBuilder builder) { return new Offset<FindPublicMatchRequest> { Value = builder.EndTable() }; }
	}
}
