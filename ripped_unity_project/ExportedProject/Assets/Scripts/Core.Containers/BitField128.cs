using System;

namespace Core.Containers
{
	public struct Bits128
	{
		public ulong Higher;
		public ulong Lower;

		public static readonly Bits128 One = new Bits128 { Higher = 0UL, Lower = 1UL };

		public static Bits128 operator >>(Bits128 x, int n)
		{
			if (n == 0)
			{
				return x;
			}
			if (n < 0 || n >= 128)
			{
				return default;
			}
			if (n >= 64)
			{
				return new Bits128
				{
					Higher = 0UL,
					Lower = x.Higher >> (n - 64)
				};
			}
			return new Bits128
			{
				Higher = x.Higher >> n,
				Lower = (x.Lower >> n) | (x.Higher << (64 - n))
			};
		}

		public static Bits128 operator <<(Bits128 x, int n)
		{
			if (n == 0)
			{
				return x;
			}
			if (n < 0 || n >= 128)
			{
				return default;
			}
			if (n >= 64)
			{
				return new Bits128
				{
					Higher = x.Lower << (n - 64),
					Lower = 0UL
				};
			}
			return new Bits128
			{
				Higher = (x.Higher << n) | (x.Lower >> (64 - n)),
				Lower = x.Lower << n
			};
		}

		public static Bits128 operator &(Bits128 x, Bits128 y)
		{
			return new Bits128 { Higher = x.Higher & y.Higher, Lower = x.Lower & y.Lower };
		}

		public static Bits128 operator |(Bits128 x, Bits128 y)
		{
			return new Bits128 { Higher = x.Higher | y.Higher, Lower = x.Lower | y.Lower };
		}

		public static Bits128 operator ^(Bits128 x, Bits128 y)
		{
			return new Bits128 { Higher = x.Higher ^ y.Higher, Lower = x.Lower ^ y.Lower };
		}

		public static bool operator ==(Bits128 x, Bits128 y)
		{
			return x.Higher == y.Higher && x.Lower == y.Lower;
		}

		public static bool operator !=(Bits128 x, Bits128 y)
		{
			return !(x == y);
		}

		public static Bits128 operator ~(Bits128 x)
		{
			return new Bits128 { Higher = ~x.Higher, Lower = ~x.Lower };
		}

		public static bool operator >(Bits128 x, ulong y)
		{
			return x.Higher != 0UL || x.Lower > y;
		}

		public static bool operator <(Bits128 x, ulong y)
		{
			return x.Higher == 0UL && x.Lower < y;
		}

		public static bool operator ==(Bits128 x, ulong y)
		{
			return x.Higher == 0UL && x.Lower == y;
		}

		public static bool operator !=(Bits128 x, ulong y)
		{
			return !(x == y);
		}

		public override bool Equals(object obj)
		{
			return obj is Bits128 other && this == other;
		}

		public override int GetHashCode()
		{
			return Higher.GetHashCode() ^ Lower.GetHashCode();
		}
	}

	[Serializable]
	public struct BitField128 : IEquatable<BitField128>
	{
		public unsafe ref struct Enumerator
		{
			private readonly Bits128* m_Bits;
			private int m_Index;

			public Enumerator(Bits128* bits)
			{
				m_Bits = bits;
				m_Index = -1;
			}

			public bool MoveNext()
			{
				m_Index++;
				return m_Index < 128;
			}

			public bool Current => ((Bits128.One << m_Index) & ~(*m_Bits)) == 0UL;
		}

		public Bits128 Bits;

		public bool this[int index]
		{
			get => (Bits & (Bits128.One << (index & 0x7F))) != 0UL;
			set
			{
				Bits128 mask = Bits128.One << (index & 0x7F);
				Bits = value ? (Bits | mask) : (Bits & ~mask);
			}
		}

		public int Length => 128;

		public BitField128(Bits128 bits)
		{
			Bits = bits;
		}

		public void SetBit(int index)
		{
			Bits |= Bits128.One << (index & 0x7F);
		}

		public void UnsetBit(int index)
		{
			Bits &= ~(Bits128.One << (index & 0x7F));
		}

		public Bits128 GetBits(Bits128 mask)
		{
			return Bits & mask;
		}

		public void SetBits(Bits128 mask)
		{
			Bits |= mask;
		}

		public void UnsetBits(Bits128 mask)
		{
			Bits &= ~mask;
		}

		public override bool Equals(object obj)
		{
			return obj is BitField128 other && Equals(other);
		}

		public bool Equals(BitField128 arr)
		{
			return Bits == arr.Bits;
		}

		public override int GetHashCode()
		{
			return Bits.GetHashCode();
		}

		public override string ToString()
		{
			const string prefix = "BitArray128{";
			char[] chars = new char[prefix.Length + 128 + 1];
			for (int i = 0; i < prefix.Length; i++)
			{
				chars[i] = prefix[i];
			}

			for (int i = 0; i < 128; i++)
			{
				Bits128 mask = Bits128.One << (127 - i);
				chars[prefix.Length + i] = (Bits & mask) != 0UL ? '1' : '0';
			}

			chars[chars.Length - 1] = '}';
			return new string(chars);
		}

		public unsafe Enumerator GetEnumerator()
		{
			fixed (Bits128* ptr = &Bits)
			{
				return new Enumerator(ptr);
			}
		}
	}
}
