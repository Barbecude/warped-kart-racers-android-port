using System;

namespace Core.Containers
{
	[Serializable]
	public struct BitField64 : IEquatable<BitField64>
	{
		public unsafe ref struct Enumerator
		{
			private readonly ulong* m_Bits;
			private int m_Index;

			public Enumerator(ulong* bits)
			{
				m_Bits = bits;
				m_Index = -1;
			}

			public bool MoveNext()
			{
				m_Index++;
				return m_Index < 64;
			}

			public bool Current => ((*m_Bits >> (m_Index & 0x3F)) & 1UL) != 0UL;
		}

		public ulong Bits;

		public bool this[int index]
		{
			get => ((Bits >> (index & 0x3F)) & 1UL) != 0UL;
			set
			{
				ulong mask = 1UL << (index & 0x3F);
				Bits = value ? (Bits | mask) : (Bits & ~mask);
			}
		}

		public int Length => 64;

		public BitField64(ulong bits)
		{
			Bits = bits;
		}

		public void SetBit(int index)
		{
			Bits |= 1UL << (index & 0x3F);
		}

		public void UnsetBit(int index)
		{
			Bits &= ~(1UL << (index & 0x3F));
		}

		public ulong GetBits(ulong mask)
		{
			return Bits & mask;
		}

		public void SetBits(ulong mask)
		{
			Bits |= mask;
		}

		public void UnsetBits(ulong mask)
		{
			Bits &= ~mask;
		}

		public override bool Equals(object obj)
		{
			return obj is BitField64 other && Equals(other);
		}

		public bool Equals(BitField64 arr)
		{
			return Bits == arr.Bits;
		}

		public override int GetHashCode()
		{
			return (int)((uint)Bits ^ (uint)(Bits >> 32));
		}

		public override string ToString()
		{
			const string prefix = "BitArray64{";
			char[] chars = new char[prefix.Length + 64 + 1];
			for (int i = 0; i < prefix.Length; i++)
			{
				chars[i] = prefix[i];
			}

			ulong mask = 0x8000000000000000UL;
			for (int i = 0; i < 64; i++)
			{
				chars[prefix.Length + i] = (Bits & mask) != 0UL ? '1' : '0';
				mask >>= 1;
			}

			chars[chars.Length - 1] = '}';
			return new string(chars);
		}

		public unsafe Enumerator GetEnumerator()
		{
			fixed (ulong* ptr = &Bits)
			{
				return new Enumerator(ptr);
			}
		}
	}
}
