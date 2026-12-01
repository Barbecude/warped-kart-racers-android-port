using UnityEngine;

namespace Core.Services
{
	public static class ReplicatorFloatCompression
	{
		private const int MaxValueUnsignedByte = 255;
		private const int MaxValueUnsignedShort = 65535;

		public static byte QuantizeToByte(float value, float minMax)
		{
			return (byte)QuantizeInternal(value, minMax, MaxValueUnsignedByte);
		}

		public static float DeQuantize(byte value, float minMax)
		{
			return DeQuantizeInternal(value, minMax, MaxValueUnsignedByte);
		}

		public static ushort QuantizeToUShort(float value, float minMax)
		{
			return (ushort)QuantizeInternal(value, minMax, MaxValueUnsignedShort);
		}

		public static float DeQuantize(ushort value, float minMax)
		{
			return DeQuantizeInternal(value, minMax, MaxValueUnsignedShort);
		}

		public static QuantizedVector3UShort QuantizeToUShort(Vector3 value, float minMax)
		{
			QuantizedVector3UShort result;
			result.x = QuantizeToUShort(value.x, minMax);
			result.y = QuantizeToUShort(value.y, minMax);
			result.z = QuantizeToUShort(value.z, minMax);
			return result;
		}

		public static Vector3 DeQuantize(QuantizedVector3UShort value, float minMax)
		{
			return new Vector3(
				DeQuantize(value.x, minMax),
				DeQuantize(value.y, minMax),
				DeQuantize(value.z, minMax)
			);
		}

		public static QuantizedQuaternionByte QuantizeToUShort(Quaternion value, float minMax)
		{
			QuantizedQuaternionByte result;
			result.x = QuantizeToByte(value.x, minMax);
			result.y = QuantizeToByte(value.y, minMax);
			result.z = QuantizeToByte(value.z, minMax);
			result.w = QuantizeToByte(value.w, minMax);
			return result;
		}

		public static Quaternion DeQuantize(QuantizedQuaternionByte value, float minMax)
		{
			return new Quaternion(
				DeQuantize(value.x, minMax),
				DeQuantize(value.y, minMax),
				DeQuantize(value.z, minMax),
				DeQuantize(value.w, minMax)
			);
		}

		private static uint QuantizeInternal(float value, float minMax, int maxValue)
		{
			if (minMax <= 0f)
			{
				return 0u;
			}
			float clamped = Mathf.Clamp(value, -minMax, minMax);
			float range = minMax + minMax;
			float step = range / (float)maxValue;
			return (uint)(int)((clamped + minMax) / step);
		}

		private static float DeQuantizeInternal(uint value, float minMax, int maxValue)
		{
			if (minMax < 0f || value == (uint)(maxValue / 2))
			{
				return 0f;
			}
			float range = minMax + minMax;
			return (range / (float)maxValue) * (float)value - minMax;
		}
	}
}
