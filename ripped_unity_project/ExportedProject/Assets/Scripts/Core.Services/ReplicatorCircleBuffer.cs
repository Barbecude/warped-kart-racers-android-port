using System;

namespace Core.Services
{
	[Serializable]
	public struct ReplicatorCircleBuffer
	{
		private uint[] _buffer;
		private uint _capacity;
		private int _index;
		private uint _capacityUsed;

		public bool IsReady
		{
			get { return _capacityUsed == _capacity; }
		}

		public static ReplicatorCircleBuffer Create(uint capacity)
		{
			ReplicatorCircleBuffer result = default(ReplicatorCircleBuffer);
			result._buffer = new uint[capacity];
			result._capacity = capacity;
			result._index = 0;
			result._capacityUsed = 0;
			return result;
		}

		public void Add(uint value)
		{
			_buffer[_index] = value;
			if (_capacityUsed < _capacity)
			{
				_capacityUsed++;
			}
			_index = (_index + 1 < (int)_capacity) ? _index + 1 : 0;
		}

		public uint Average()
		{
			if (_capacityUsed == 0) return 0u;
			uint sum = 0u;
			for (int i = 0; i < (int)_capacityUsed; i++)
			{
				sum += _buffer[i];
			}
			return sum / _capacityUsed;
		}
	}
}
