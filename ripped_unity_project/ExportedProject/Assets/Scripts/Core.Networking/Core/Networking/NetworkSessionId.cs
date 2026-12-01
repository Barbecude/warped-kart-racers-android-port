namespace Core.Networking
{
	public class NetworkSessionId
	{
		private readonly string _id;
		private readonly int _hash;

		public NetworkSessionId(string id)
		{
			_id = id;
			_hash = id != null ? id.GetHashCode() : 0;
		}

		public override string ToString()
		{
			return _id;
		}

		public override bool Equals(object obj)
		{
			return obj != null && _hash == obj.GetHashCode();
		}

		public override int GetHashCode()
		{
			return _hash;
		}

		public static bool operator ==(NetworkSessionId a, NetworkSessionId b)
		{
			if (ReferenceEquals(a, b))
			{
				return true;
			}
			if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
			{
				return false;
			}
			return a._hash == b._hash;
		}

		public static bool operator !=(NetworkSessionId a, NetworkSessionId b)
		{
			return !(a == b);
		}
	}
}
