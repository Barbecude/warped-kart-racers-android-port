namespace Core.Services
{
	public static class ReplicatorViewId
	{
		private const byte unsetReplicatorSyncId = 0;
		private const byte streamSyncIdBitMask = 15;
		private const byte streamSyncCategoryBitOffset = 4;

		public static ulong Create(uint syncId, short syncInstanceId, SyncCategory syncCategory)
		{
			return (ulong)syncId
				| ((ulong)(ushort)syncInstanceId << 32)
				| ((ulong)(byte)syncCategory << 48);
		}

		public static ulong Create(ReplicatorData data, ReplicatorStream stream)
		{
			byte sac = stream.SyncIdAndCategory;
			uint syncId = (uint)(sac & streamSyncIdBitMask);
			if (syncId == unsetReplicatorSyncId)
			{
				syncId = data.SyncId;
			}
			SyncCategory category = (SyncCategory)(sac >> streamSyncCategoryBitOffset);
			return Create(syncId, stream.SyncInstanceId, category);
		}

		public static byte CreateSyncIdAndCategory(uint playerSyncId, uint syncId, SyncCategory syncCategory)
		{
			uint idPart = syncId == playerSyncId ? unsetReplicatorSyncId : (syncId & streamSyncIdBitMask);
			uint catPart = ((uint)syncCategory & streamSyncIdBitMask) << streamSyncCategoryBitOffset;
			return (byte)(idPart | catPart);
		}
	}
}
