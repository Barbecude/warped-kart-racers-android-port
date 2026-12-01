using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using FlatBuffers;
using UnityEngine;

namespace Core.Services
{
	public struct MatchNetworkInputFuncs
	{
		public IntPtr matchLeaveFunc;
		public IntPtr matchSendDataToHostFunc;
		public IntPtr matchSendDataToPlayerFunc;
		public IntPtr matchPlayerConnectedFunc;
		public IntPtr matchSendAllDataFunc;
		public IntPtr matchReceiveAllDataFunc;
	}

	public class FindPublicMatchParams
	{
		public Dictionary<string, string> Properties;
		public TimeSpan MatchStartTimeout;

		public FindPublicMatchParams()
		{
			Properties = new Dictionary<string, string>();
		}
	}

	public struct ReplicatorUpdateParams
	{
		public float DeltaTime;
		public Vector3 LocalPosition;
		public Vector3 LocalVelocity;
		public Quaternion LocalRotation;
	}

	public struct QuantizedVector3UShort
	{
		public ushort x;
		public ushort y;
		public ushort z;

		public static QuantizedVector3UShort zero
		{
			get { return default(QuantizedVector3UShort); }
		}
	}

	public struct QuantizedQuaternionByte
	{
		public byte x;
		public byte y;
		public byte z;
		public byte w;

		public static QuantizedQuaternionByte zero
		{
			get { return default(QuantizedQuaternionByte); }
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe struct FixedString64Bytes : IEquatable<FixedString64Bytes>
	{
		public const int UTF8MaxLengthInBytes = 61;
		private ushort utf8LengthInBytes;
		private fixed byte bytes[62];

		public int Length
		{
			get { return utf8LengthInBytes <= UTF8MaxLengthInBytes ? utf8LengthInBytes : UTF8MaxLengthInBytes; }
			set
			{
				int clamped = value < 0 ? 0 : (value > UTF8MaxLengthInBytes ? UTF8MaxLengthInBytes : value);
				utf8LengthInBytes = (ushort)clamped;
				bytes[clamped] = 0;
			}
		}

		public FixedString64Bytes(string source)
		{
			utf8LengthInBytes = 0;
			fixed (byte* ptr = bytes)
			{
				for (int i = 0; i < 62; i++) ptr[i] = 0;
			}
			CopyFrom(source);
		}

		public void CopyFrom(string source)
		{
			if (string.IsNullOrEmpty(source))
			{
				utf8LengthInBytes = 0;
				bytes[0] = 0;
				return;
			}
			byte[] encoded = Encoding.UTF8.GetBytes(source);
			int len = encoded.Length > UTF8MaxLengthInBytes ? UTF8MaxLengthInBytes : encoded.Length;
			fixed (byte* ptr = bytes)
			{
				for (int i = 0; i < len; i++) ptr[i] = encoded[i];
				ptr[len] = 0;
			}
			utf8LengthInBytes = (ushort)len;
		}

		public byte* GetUnsafePtr()
		{
			fixed (byte* ptr = bytes)
			{
				return ptr;
			}
		}

		public static implicit operator FixedString64Bytes(string source)
		{
			return new FixedString64Bytes(source);
		}

		public override string ToString()
		{
			int len = Length;
			if (len == 0) return string.Empty;
			byte[] tmp = new byte[len];
			fixed (byte* ptr = bytes)
			{
				for (int i = 0; i < len; i++) tmp[i] = ptr[i];
			}
			return Encoding.UTF8.GetString(tmp);
		}

		public bool Equals(FixedString64Bytes other)
		{
			int len = Length;
			if (len != other.Length) return false;
			fixed (byte* a = bytes)
			{
				for (int i = 0; i < len; i++)
				{
					if (a[i] != other.bytes[i]) return false;
				}
			}
			return true;
		}

		public override bool Equals(object obj)
		{
			return obj is FixedString64Bytes other && Equals(other);
		}

		public override int GetHashCode()
		{
			int len = Length;
			unchecked
			{
				int hash = 17;
				fixed (byte* a = bytes)
				{
					for (int i = 0; i < len; i++)
						hash = hash * 31 + a[i];
				}
				return hash;
			}
		}

		public static bool operator ==(FixedString64Bytes a, FixedString64Bytes b) => a.Equals(b);
		public static bool operator !=(FixedString64Bytes a, FixedString64Bytes b) => !a.Equals(b);
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe struct FixedString512Bytes : IEquatable<FixedString512Bytes>
	{
		public const int UTF8MaxLengthInBytes = 509;
		private ushort utf8LengthInBytes;
		private fixed byte bytes[510];

		public int Length
		{
			get { return utf8LengthInBytes <= UTF8MaxLengthInBytes ? utf8LengthInBytes : UTF8MaxLengthInBytes; }
			set
			{
				int clamped = value < 0 ? 0 : (value > UTF8MaxLengthInBytes ? UTF8MaxLengthInBytes : value);
				utf8LengthInBytes = (ushort)clamped;
				bytes[clamped] = 0;
			}
		}

		public FixedString512Bytes(string source)
		{
			utf8LengthInBytes = 0;
			fixed (byte* ptr = bytes)
			{
				for (int i = 0; i < 510; i++) ptr[i] = 0;
			}
			CopyFrom(source);
		}

		public void CopyFrom(string source)
		{
			if (string.IsNullOrEmpty(source))
			{
				utf8LengthInBytes = 0;
				bytes[0] = 0;
				return;
			}
			byte[] encoded = Encoding.UTF8.GetBytes(source);
			int len = encoded.Length > UTF8MaxLengthInBytes ? UTF8MaxLengthInBytes : encoded.Length;
			fixed (byte* ptr = bytes)
			{
				for (int i = 0; i < len; i++) ptr[i] = encoded[i];
				ptr[len] = 0;
			}
			utf8LengthInBytes = (ushort)len;
		}

		public byte* GetUnsafePtr()
		{
			fixed (byte* ptr = bytes)
			{
				return ptr;
			}
		}

		public static implicit operator FixedString512Bytes(string source)
		{
			return new FixedString512Bytes(source);
		}

		public override string ToString()
		{
			int len = Length;
			if (len == 0) return string.Empty;
			byte[] tmp = new byte[len];
			fixed (byte* ptr = bytes)
			{
				for (int i = 0; i < len; i++) tmp[i] = ptr[i];
			}
			return Encoding.UTF8.GetString(tmp);
		}

		public bool Equals(FixedString512Bytes other)
		{
			int len = Length;
			if (len != other.Length) return false;
			fixed (byte* a = bytes)
			{
				for (int i = 0; i < len; i++)
				{
					if (a[i] != other.bytes[i]) return false;
				}
			}
			return true;
		}

		public override bool Equals(object obj)
		{
			return obj is FixedString512Bytes other && Equals(other);
		}

		public override int GetHashCode()
		{
			int len = Length;
			unchecked
			{
				int hash = 17;
				fixed (byte* a = bytes)
				{
					for (int i = 0; i < len; i++)
						hash = hash * 31 + a[i];
				}
				return hash;
			}
		}

		public static bool operator ==(FixedString512Bytes a, FixedString512Bytes b) => a.Equals(b);
		public static bool operator !=(FixedString512Bytes a, FixedString512Bytes b) => !a.Equals(b);
	}

	public class ByteBuffer
	{
		public interface IArrayAllocator
		{
			object AllocateArray();
		}

		private byte[] _buffer;
		private int _pos;

		public byte[] Data => _buffer;
		public IArrayAllocator Allocator { get; set; }
		public int Length => _buffer != null ? _buffer.Length : 0;
		public int Position { get => _pos; set => _pos = value; }

		public ByteBuffer(int size) : this(new byte[size], 0) { }
		public ByteBuffer(byte[] buffer) : this(buffer, 0) { }
		public ByteBuffer(byte[] buffer, int pos)
		{
			_buffer = buffer ?? Array.Empty<byte>();
			_pos = pos;
		}

		public ByteBuffer(IArrayAllocator allocator, int position)
		{
			Allocator = allocator;
			object arr = allocator != null ? allocator.AllocateArray() : null;
			_buffer = arr as byte[] ?? new byte[position];
			_pos = position;
		}

		public void Reset()
		{
			_pos = 0;
		}

		public void PutByteArray(int count, byte[] src)
		{
			if (src == null) return;
			int len = count < src.Length ? count : src.Length;
			if (_buffer == null || _buffer.Length < len)
			{
				_buffer = new byte[len];
			}
			Buffer.BlockCopy(src, 0, _buffer, 0, len);
			_pos = 0;
		}

		public byte[] ToSizedArray()
		{
			return ToArray(_pos, Length - _pos);
		}

		public byte[] ToFullArray()
		{
			return _buffer;
		}

		public byte[] ToArray(int pos, int len)
		{
			byte[] dst = new byte[len];
			if (len > 0 && _buffer != null)
			{
				Buffer.BlockCopy(_buffer, pos, dst, 0, len);
			}
			return dst;
		}

		public void PutByte(int offset, byte value) { _buffer[offset] = value; }
		public void PutSbyte(int offset, sbyte value) { _buffer[offset] = (byte)value; }

		public void PutShort(int offset, short value) { PutUshort(offset, (ushort)value); }
		public void PutUshort(int offset, ushort value)
		{
			_buffer[offset] = (byte)value;
			_buffer[offset + 1] = (byte)(value >> 8);
		}

		public void PutInt(int offset, int value) { PutUint(offset, (uint)value); }
		public void PutUint(int offset, uint value)
		{
			_buffer[offset] = (byte)value;
			_buffer[offset + 1] = (byte)(value >> 8);
			_buffer[offset + 2] = (byte)(value >> 16);
			_buffer[offset + 3] = (byte)(value >> 24);
		}

		public void PutLong(int offset, long value) { PutUlong(offset, (ulong)value); }
		public void PutUlong(int offset, ulong value)
		{
			for (int i = 0; i < 8; i++)
				_buffer[offset + i] = (byte)(value >> (8 * i));
		}

		public unsafe void PutFloat(int offset, float value)
		{
			PutUint(offset, *(uint*)&value);
		}

		public unsafe void PutDouble(int offset, double value)
		{
			PutUlong(offset, *(ulong*)&value);
		}

		public void PutStringUTF8(int offset, string value)
		{
			Encoding.UTF8.GetBytes(value, 0, value.Length, _buffer, offset);
		}

		public byte Get(int index) { return _buffer[index]; }
		public sbyte GetSbyte(int index) { return (sbyte)_buffer[index]; }

		public short GetShort(int index) { return (short)GetUshort(index); }
		public ushort GetUshort(int index)
		{
			return (ushort)(_buffer[index] | (_buffer[index + 1] << 8));
		}

		public int GetInt(int index) { return (int)GetUint(index); }
		public uint GetUint(int index)
		{
			return (uint)_buffer[index]
				| ((uint)_buffer[index + 1] << 8)
				| ((uint)_buffer[index + 2] << 16)
				| ((uint)_buffer[index + 3] << 24);
		}

		public long GetLong(int index) { return (long)GetUlong(index); }
		public ulong GetUlong(int index)
		{
			ulong val = 0;
			for (int i = 0; i < 8; i++)
				val |= (ulong)_buffer[index + i] << (8 * i);
			return val;
		}

		public unsafe float GetFloat(int index)
		{
			uint v = GetUint(index);
			return *(float*)&v;
		}

		public unsafe double GetDouble(int index)
		{
			ulong v = GetUlong(index);
			return *(double*)&v;
		}

		public string GetStringUTF8(int startPos, int len)
		{
			return Encoding.UTF8.GetString(_buffer, startPos, len);
		}

		public void GrowFront(int newSize)
		{
			if (_buffer == null)
			{
				_buffer = new byte[newSize];
				return;
			}
			if ((_buffer.Length & 0xC0000000) != 0)
				throw new Exception("ByteBuffer: cannot grow buffer beyond 2 gigabytes.");
			if (newSize < _buffer.Length)
				return;
			byte[] newBuf = new byte[newSize];
			Buffer.BlockCopy(_buffer, 0, newBuf, newSize - _buffer.Length, _buffer.Length);
			_buffer = newBuf;
		}

		internal static int TableOffset(ByteBuffer bb, int bb_pos, int vtable_offset)
		{
			if (bb == null) return 0;
			int vtable = bb_pos - bb.GetInt(bb_pos);
			return vtable_offset < bb.GetShort(vtable) ? (int)bb.GetShort(vtable + vtable_offset) : 0;
		}

		internal static int TableIndirect(ByteBuffer bb, int offset)
		{
			return offset + bb.GetInt(offset);
		}

		internal static string TableString(ByteBuffer bb, int offset)
		{
			offset += bb.GetInt(offset);
			int len = bb.GetInt(offset);
			return bb.GetStringUTF8(offset + 4, len);
		}

		internal static ArraySegment<byte>? TableVectorAsBytes(ByteBuffer bb, int bb_pos, int voffset, int elemSize)
		{
			int o = TableOffset(bb, bb_pos, voffset);
			if (o == 0) return null;
			int start = TableVector(bb, bb_pos, o);
			int len = TableVectorLen(bb, bb_pos, o);
			return new ArraySegment<byte>(bb._buffer, start, len * elemSize);
		}

		internal static byte[] TableVectorAsArray(ByteBuffer bb, int bb_pos, int voffset, int elemSize)
		{
			var seg = TableVectorAsBytes(bb, bb_pos, voffset, elemSize);
			if (!seg.HasValue) return null;
			byte[] dst = new byte[seg.Value.Count];
			Buffer.BlockCopy(seg.Value.Array, seg.Value.Offset, dst, 0, seg.Value.Count);
			return dst;
		}

		internal static int TableVectorLen(ByteBuffer bb, int bb_pos, int offset)
		{
			offset += bb_pos;
			offset += bb.GetInt(offset);
			return bb.GetInt(offset);
		}

		internal static int TableVector(ByteBuffer bb, int bb_pos, int offset)
		{
			offset += bb_pos;
			return offset + bb.GetInt(offset) + 4;
		}
	}

	public class FlatBufferBuilder
	{
		private ByteBuffer _bb;
		private int _space;
		private int _minalign = 1;
		private int[] _vtable;
		private int _vtableSize = -1;
		private int _objectStart;
		private int[] _vtables = new int[16];
		private int _numVtables = 0;
		private int _vectorNumElems = 0;

		public bool ForceDefaults { get; set; }
		public int Offset => _bb.Length - _space;
		public ByteBuffer DataBuffer => _bb;

		public FlatBufferBuilder(int initialSize)
		{
			if (initialSize <= 0)
				throw new ArgumentOutOfRangeException("initialSize", "Must be greater than zero");
			_space = initialSize;
			_bb = new ByteBuffer(initialSize);
		}

		public FlatBufferBuilder(ByteBuffer buffer)
		{
			_bb = buffer;
			_space = buffer.Length;
			_minalign = 1;
			_vtable = null;
			_vtableSize = -1;
			_objectStart = 0;
			_numVtables = 0;
			_vectorNumElems = 0;
		}

		public void Clear()
		{
			_space = _bb.Length;
			_bb.Reset();
			_minalign = 1;
			if (_vtable != null)
			{
				for (int i = 0; i < _vtable.Length; i++) _vtable[i] = 0;
			}
			_vtableSize = -1;
			_objectStart = 0;
			_numVtables = 0;
			_vectorNumElems = 0;
		}

		public void Pad(int size)
		{
			for (int i = 0; i < size; i++)
			{
				_bb.PutByte(--_space, 0);
			}
		}

		public void Prep(int size, int additionalBytes)
		{
			if (size > _minalign) _minalign = size;
			int alignSize = ((~(_bb.Length - _space + additionalBytes)) + 1) & (size - 1);
			while (_space < alignSize + size + additionalBytes)
			{
				int oldBufSize = _bb.Length;
				_bb.GrowFront(oldBufSize * 2);
				_space += _bb.Length - oldBufSize;
			}
			if (alignSize > 0) Pad(alignSize);
		}

		public void PutBool(bool x) { _bb.PutByte(--_space, (byte)(x ? 1 : 0)); }
		public void PutSbyte(sbyte x) { _bb.PutSbyte(--_space, x); }
		public void PutByte(byte x) { _bb.PutByte(--_space, x); }
		public void PutShort(short x) { _bb.PutShort(_space -= 2, x); }
		public void PutUshort(ushort x) { _bb.PutUshort(_space -= 2, x); }
		public void PutInt(int x) { _bb.PutInt(_space -= 4, x); }
		public void PutUint(uint x) { _bb.PutUint(_space -= 4, x); }
		public void PutLong(long x) { _bb.PutLong(_space -= 8, x); }
		public void PutUlong(ulong x) { _bb.PutUlong(_space -= 8, x); }
		public void PutFloat(float x) { _bb.PutFloat(_space -= 4, x); }
		public void PutDouble(double x) { _bb.PutDouble(_space -= 8, x); }

		public void AddBool(bool x) { Prep(1, 0); PutBool(x); }
		public void AddSbyte(sbyte x) { Prep(1, 0); PutSbyte(x); }
		public void AddByte(byte x) { Prep(1, 0); PutByte(x); }
		public void AddShort(short x) { Prep(2, 0); PutShort(x); }
		public void AddUshort(ushort x) { Prep(2, 0); PutUshort(x); }
		public void AddInt(int x) { Prep(4, 0); PutInt(x); }
		public void AddUint(uint x) { Prep(4, 0); PutUint(x); }
		public void AddLong(long x) { Prep(8, 0); PutLong(x); }
		public void AddUlong(ulong x) { Prep(8, 0); PutUlong(x); }
		public void AddFloat(float x) { Prep(4, 0); PutFloat(x); }
		public void AddDouble(double x) { Prep(8, 0); PutDouble(x); }

		public void AddOffset(int off)
		{
			Prep(4, 0);
			if (off > Offset) throw new ArgumentException();
			off = Offset - off + 4;
			PutInt(off);
		}

		public void NotNested()
		{
			if (_vtableSize >= 0)
				throw new Exception("FlatBuffers: object serialization must not be nested.");
		}

		public void Nested(int obj)
		{
			if (obj != Offset)
				throw new Exception("FlatBuffers: struct must be serialized inline.");
		}

		public void StartTable(int numfields)
		{
			NotNested();
			if (_vtable == null || _vtable.Length < numfields) _vtable = new int[numfields];
			_vtableSize = numfields;
			for (int i = 0; i < _vtableSize; i++) _vtable[i] = 0;
			_objectStart = Offset;
		}

		public void StartObject(int numfields) { StartTable(numfields); }

		public void Slot(int voffset)
		{
			if (voffset >= _vtableSize)
				throw new IndexOutOfRangeException("FlatBuffers: invalid voffset");
			_vtable[voffset] = Offset;
		}

		public void AddBool(int o, bool x, bool d) { if (ForceDefaults || x != d) { AddBool(x); Slot(o); } }
		public void AddSbyte(int o, sbyte x, sbyte d) { if (ForceDefaults || x != d) { AddSbyte(x); Slot(o); } }
		public void AddByte(int o, byte x, byte d) { if (ForceDefaults || x != d) { AddByte(x); Slot(o); } }
		public void AddShort(int o, short x, int d) { if (ForceDefaults || x != d) { AddShort(x); Slot(o); } }
		public void AddUshort(int o, ushort x, ushort d) { if (ForceDefaults || x != d) { AddUshort(x); Slot(o); } }
		public void AddInt(int o, int x, int d) { if (ForceDefaults || x != d) { AddInt(x); Slot(o); } }
		public void AddUint(int o, uint x, uint d) { if (ForceDefaults || x != d) { AddUint(x); Slot(o); } }
		public void AddLong(int o, long x, long d) { if (ForceDefaults || x != d) { AddLong(x); Slot(o); } }
		public void AddUlong(int o, ulong x, ulong d) { if (ForceDefaults || x != d) { AddUlong(x); Slot(o); } }
		public void AddFloat(int o, float x, double d) { if (ForceDefaults || x != d) { AddFloat(x); Slot(o); } }
		public void AddDouble(int o, double x, double d) { if (ForceDefaults || x != d) { AddDouble(x); Slot(o); } }
		public void AddOffset(int o, int x, int d) { if (x != d) { AddOffset(x); Slot(o); } }
		public void AddStruct(int voffset, int x, int d) { if (x != d) { Nested(x); Slot(voffset); } }

		public int EndTable()
		{
			if (_vtable == null || _vtableSize < 0)
				throw new InvalidOperationException("FlatBuffers: calling EndTable without a StartTable");
			AddInt(0);
			int vtableloc = Offset;
			int i = _vtableSize - 1;
			while (i >= 0 && _vtable[i] == 0) i--;
			int trimmedSize = i + 1;
			for (int j = trimmedSize - 1; j >= 0; j--)
			{
				short off = (short)(_vtable[j] != 0 ? vtableloc - _vtable[j] : 0);
				AddShort(off);
			}
			const int standardFields = 2;
			AddShort((short)(vtableloc - _objectStart));
			AddShort((short)((trimmedSize + standardFields) * 2));

			int existingVtable = 0;
			for (int k = 0; k < _numVtables; k++)
			{
				int vt1 = _bb.Length - _vtables[k];
				int vt2 = _space;
				short len = _bb.GetShort(vt1);
				if (len == _bb.GetShort(vt2))
				{
					bool match = true;
					for (int m = 2; m < len; m += 2)
					{
						if (_bb.GetShort(vt1 + m) != _bb.GetShort(vt2 + m))
						{
							match = false;
							break;
						}
					}
					if (match)
					{
						existingVtable = _vtables[k];
						break;
					}
				}
			}

			if (existingVtable != 0)
			{
				_space = _bb.Length - vtableloc;
				_bb.PutInt(_space, existingVtable - vtableloc);
			}
			else
			{
				if (_numVtables == _vtables.Length)
				{
					int[] newvt = new int[_numVtables * 2];
					Array.Copy(_vtables, 0, newvt, 0, _numVtables);
					_vtables = newvt;
				}
				_vtables[_numVtables++] = Offset;
				_bb.PutInt(_bb.Length - vtableloc, Offset - vtableloc);
			}

			_vtableSize = -1;
			return vtableloc;
		}

		public int EndObject() { return EndTable(); }

		public void StartVector(int elemSize, int count, int alignment)
		{
			NotNested();
			_vectorNumElems = count;
			Prep(4, elemSize * count);
			Prep(alignment, elemSize * count);
		}

		public VectorOffset EndVector()
		{
			PutInt(_vectorNumElems);
			return new VectorOffset { Value = Offset };
		}

		public VectorOffset CreateVectorOfTables<T>(Offset<T>[] offsets) where T : struct
		{
			NotNested();
			StartVector(4, offsets.Length, 4);
			for (int i = offsets.Length - 1; i >= 0; i--)
				AddOffset(offsets[i].Value);
			return EndVector();
		}

		public StringOffset CreateString(string s)
		{
			if (s == null) return new StringOffset { Value = 0 };
			NotNested();
			AddByte(0);
			int utf8StringLen = Encoding.UTF8.GetByteCount(s);
			StartVector(1, utf8StringLen, 1);
			_space -= utf8StringLen;
			_bb.PutStringUTF8(_space, s);
			VectorOffset v = EndVector();
			return new StringOffset { Value = v.Value };
		}

		public void Finish(int rootTable)
		{
			Prep(_minalign, 4);
			AddOffset(rootTable);
			_bb.Position = _space;
		}

		public byte[] SizedByteArray()
		{
			return _bb.ToArray(_space, _bb.Length - _space);
		}
	}
}
