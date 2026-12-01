namespace Core.Assets
{
	public struct AssetManagerHandle
	{
		public static readonly AssetManagerHandle Invalid = new AssetManagerHandle(uint.MaxValue);

		private uint _value;

		public AssetManagerHandle(uint value)
		{
			_value = value;
		}

		public static bool operator ==(AssetManagerHandle A, AssetManagerHandle B)
		{
			return A._value == B._value;
		}

		public static bool operator !=(AssetManagerHandle A, AssetManagerHandle B)
		{
			return A._value != B._value;
		}

		public override int GetHashCode()
		{
			return (int)_value;
		}

		public override bool Equals(object obj)
		{
			if (obj is AssetManagerHandle other)
			{
				return _value == other._value;
			}

			if (obj is int intVal)
			{
				return (long)intVal == (long)_value;
			}

			return false;
		}

		public bool IsValid()
		{
			return _value != Invalid._value;
		}
	}
}
