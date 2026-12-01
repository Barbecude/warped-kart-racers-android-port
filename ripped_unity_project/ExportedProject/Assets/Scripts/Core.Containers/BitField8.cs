using System;
using UnityEngine;

namespace Core.Containers
{
	[Serializable]
	public struct BitField8
	{
		[SerializeField]
		public byte Bits;

		public bool this[int index]
		{
			get => (Bits & (1 << (index & 0x1F))) != 0;
			set
			{
				byte mask = (byte)(1 << (index & 0x1F));
				Bits = value ? (byte)(Bits | mask) : (byte)(Bits & (mask ^ 0xFF));
			}
		}

		public int Length => 8;

		public BitField8(byte bits)
		{
			Bits = bits;
		}

		public void SetBit(int index)
		{
			Bits |= (byte)(1 << (index & 0x1F));
		}

		public void UnsetBit(int index)
		{
			Bits &= (byte)((1 << (index & 0x1F)) ^ 0xFF);
		}

		public uint GetBits(uint mask)
		{
			return Bits & mask;
		}

		public void SetBits(uint mask)
		{
			Bits = (byte)(Bits | mask);
		}

		public BitField8 CombineBits(uint mask)
		{
			return new BitField8((byte)(Bits | mask));
		}

		public BitField8 CombineBits(BitField8 mask)
		{
			return new BitField8((byte)(Bits | mask.Bits));
		}

		public override bool Equals(object obj)
		{
			return obj is BitField8 other && Equals(other);
		}

		public bool Equals(BitField8 arr)
		{
			return Bits == arr.Bits;
		}

		public override int GetHashCode()
		{
			return Bits;
		}

		public void RequireIndexInBounds(int index)
		{
		}

		public int CountBits()
		{
			uint v = Bits;
			v = v - ((v >> 1) & 0x55555555u);
			v = ((v >> 2) & 0x33333333u) + (v & 0x33333333u);
			return (int)((((v + (v >> 4)) & 0x0F0F0F0Fu) * 0x01010101u) >> 24);
		}
	}
}
