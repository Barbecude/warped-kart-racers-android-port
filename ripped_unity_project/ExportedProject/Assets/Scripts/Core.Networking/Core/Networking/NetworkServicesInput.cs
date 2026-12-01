using System;
using System.Collections.Generic;
using Core.Services;
using ByteBuffer = FlatBuffers.ByteBuffer;

namespace Core.Networking
{
	public class NetworkServicesInput
	{
		public struct NetworkData
		{
			public uint Size;
			public uint FromSyncId;
			public ByteBuffer DataBuffer;

			public void Init()
			{
				Size = 0u;
				FromSyncId = 0u;
				DataBuffer = new ByteBuffer(NetworkConstants.MaxNetworkMessageSizeInBytes);
			}

			public void Clear()
			{
				Size = 0u;
				FromSyncId = 0u;
				DataBuffer?.Reset();
			}

			public void PopulateData(IntPtr ptr, uint size, uint fromSyncId)
			{
				if (DataBuffer == null)
				{
					Init();
				}
				DataBuffer.Reset();
				Size = size;
				FromSyncId = fromSyncId;
				DataBuffer.PutIntPtr((int)size, ptr);
			}

			public void PopulateData(byte[] bytes, uint size, uint fromSyncId)
			{
				if (DataBuffer == null)
				{
					Init();
				}
				DataBuffer.Reset();
				Size = size;
				FromSyncId = fromSyncId;
				DataBuffer.PutByteArray((int)size, bytes);
			}
		}

		private List<NetworkData> _networkDataList;
		private int _atIndex;
		private ServicesManager _services;

		public NetworkServicesInput()
		{
			_atIndex = -1;
		}

		public List<NetworkData> Read()
		{
			return _networkDataList;
		}

		public void Clear()
		{
			_atIndex = -1;
			if (_networkDataList == null)
			{
				return;
			}
			for (int i = 0; i < _networkDataList.Count; i++)
			{
				NetworkData data = _networkDataList[i];
				data.Clear();
				_networkDataList[i] = data;
			}
		}

		public void Init(ServicesManager services)
		{
			if (services != null)
			{
				services.AddMatchDataFunc(OnReceive);
			}
			_services = services;
			InitList();
		}

		public void DeInit()
		{
			Clear();
			if (_services != null)
			{
				_services.RemoveMatchDataFunc(OnReceive);
			}
		}

		public void OnReceive(string fromPlayerId, uint fromPlayerSyncId, IntPtr buffer, uint size, bool reliable)
		{
			_atIndex++;
			if (_networkDataList == null || _atIndex >= _networkDataList.Count)
			{
				return;
			}
			NetworkData data = _networkDataList[_atIndex];
			data.PopulateData(buffer, size, fromPlayerSyncId);
			_networkDataList[_atIndex] = data;
		}

		private void InitList()
		{
			_networkDataList = new List<NetworkData>(NetworkConstants.MaxNetworkBufferMessages);
			for (int i = 0; i < NetworkConstants.MaxNetworkBufferMessages; i++)
			{
				NetworkData item = default(NetworkData);
				item.Init();
				_networkDataList.Add(item);
			}
		}
	}
}
