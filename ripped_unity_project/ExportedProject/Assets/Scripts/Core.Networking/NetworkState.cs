using System;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkState
	{
		public NetworkStateType Type;
		public NetworkSessionTime TimeStamp;

		public NetworkState(NetworkStateType type, NetworkSessionTime timeStamp)
		{
			Type = type;
			TimeStamp = timeStamp;
		}
	}
}
