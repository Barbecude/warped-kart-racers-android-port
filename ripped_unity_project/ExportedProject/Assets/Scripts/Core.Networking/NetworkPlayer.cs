using System;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkPlayer
	{
		public enum NetworkPlayerType
		{
			Local = 0,
			Remote = 1,
			LocalAi = 2,
			RemoteAi = 3,
		}

		public string Id;
		public NetworkPlayerType Type;
		public uint SyncId;
		public string DisplayName;
		public uint FallbackSyncId;

		// Compat aliases preserved for Atlas callers
		public uint OriginalSyncId => FallbackSyncId;
		public string Name => DisplayName;

		public bool IsLocal()
		{
			return ((uint)Type & 0xFFFFFFFDu) == 0u;
		}

		public bool IsRemote()
		{
			return ((uint)Type & 0xFFFFFFFDu) == 1u;
		}

		public bool IsAI()
		{
			return ((uint)Type & 0xFFFFFFFEu) == 2u;
		}
	}
}
