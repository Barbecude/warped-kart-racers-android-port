using FlatBuffers;
using System;

namespace Core.Services
{
	[Serializable]
	public struct LeaderboardScore : IFlatbufferObject
	{
		private Table __p;
		private int __bb_pos;
		private ByteBuffer __bb;

		public ByteBuffer ByteBuffer { get { return __bb; } }
		public static LeaderboardScore GetRootAsLeaderboardScore(ByteBuffer _bb) { return GetRootAsLeaderboardScore(_bb, new LeaderboardScore()); }
		public static LeaderboardScore GetRootAsLeaderboardScore(ByteBuffer _bb, LeaderboardScore obj) { return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb); }
		public void __init(int _i, ByteBuffer _bb) { __bb_pos = _i; this.__bb = _bb; }
		public LeaderboardScore __assign(int _i, ByteBuffer _bb) { __init(_i, _bb); return this; }

		public ulong Context { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 4); return o != 0 ? __bb.GetUlong(o + __bb_pos) : 0; } }
		public string FormattedValue { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 6); return o != 0 ? ByteBuffer.TableString(__bb, o + __bb_pos) : null; } }
		public ArraySegment<byte>? GetFormattedValueBytes() { return ByteBuffer.TableVectorAsBytes(__bb, __bb_pos, 6, 1); }
		public byte[] GetFormattedValueArray() { return ByteBuffer.TableVectorAsArray(__bb, __bb_pos, 6, 1); }
		public Player? Player { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 8); return o != 0 ? new Player().__assign(ByteBuffer.TableIndirect(__bb, o + __bb_pos), __bb) : (Player?)null; } }
		public uint Rank { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 10); return o != 0 ? __bb.GetUint(o + __bb_pos) : 0; } }
		public ulong Value { get { int o = ByteBuffer.TableOffset(__bb, __bb_pos, 12); return o != 0 ? __bb.GetUlong(o + __bb_pos) : 0; } }

		public static Offset<LeaderboardScore> CreateLeaderboardScore(FlatBufferBuilder builder, ulong context = 0, StringOffset formattedValueOffset = default(StringOffset), Offset<Player> playerOffset = default(Offset<Player>), uint rank = 0, ulong value = 0)
		{
			StartLeaderboardScore(builder);
			AddValue(builder, value);
			AddRank(builder, rank);
			AddPlayer(builder, playerOffset);
			AddFormattedValue(builder, formattedValueOffset);
			AddContext(builder, context);
			return EndLeaderboardScore(builder);
		}

		public static void StartLeaderboardScore(FlatBufferBuilder builder) { builder.StartTable(5); }
		public static void AddContext(FlatBufferBuilder builder, ulong context) { builder.AddUlong(0, context, 0); }
		public static void AddFormattedValue(FlatBufferBuilder builder, StringOffset formattedValueOffset) { builder.AddOffset(1, formattedValueOffset.Value, 0); }
		public static void AddPlayer(FlatBufferBuilder builder, Offset<Player> playerOffset) { builder.AddOffset(2, playerOffset.Value, 0); }
		public static void AddRank(FlatBufferBuilder builder, uint rank) { builder.AddUint(3, rank, 0); }
		public static void AddValue(FlatBufferBuilder builder, ulong value) { builder.AddUlong(4, value, 0); }
		public static Offset<LeaderboardScore> EndLeaderboardScore(FlatBufferBuilder builder) { return new Offset<LeaderboardScore> { Value = builder.EndTable() }; }
	}
}
