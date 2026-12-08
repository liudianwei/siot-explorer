using System;
using System.Runtime.InteropServices;

namespace DataService;

[StructLayout(LayoutKind.Explicit, Size = 8)]
public struct Storage
{
	[FieldOffset(0)]
	public bool Boolean;

	[FieldOffset(0)]
	public sbyte SByte;

	[FieldOffset(0)]
	public byte Byte;

	[FieldOffset(0)]
	public short Int16;

	[FieldOffset(0)]
	public ushort UInt16;

	[FieldOffset(0)]
	public int Int32;

	[FieldOffset(0)]
	public uint UInt32;

	[FieldOffset(0)]
	public long Int64;

	[FieldOffset(0)]
	public ulong UInt64;

	[FieldOffset(0)]
	public float Float;

	[FieldOffset(0)]
	public double Double;

	[FieldOffset(0)]
	public DateTime DateTime;

	public static readonly Storage Empty;

	static Storage()
	{
		Empty = default;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Type type = obj.GetType();
		if (type == typeof(Storage))
		{
			return Int32 == ((Storage)obj).Int32;
		}
		if (type == typeof(long))
		{
			return Int64 == (long)obj;
		}
		if (type == typeof(int))
		{
			return Int32 == (int)obj;
		}
		if (type == typeof(short))
		{
			return Int16 == (short)obj;
		}
		if (type == typeof(byte))
		{
			return Byte == (byte)obj;
		}
		if (type == typeof(bool))
		{
			return Boolean == (bool)obj;
		}
		if (type == typeof(float))
		{
			return Float == (float)obj;
		}
		if (type == typeof(ushort))
		{
			return UInt16 == (ushort)obj;
		}
		if (type == typeof(uint))
		{
			return UInt32 == (uint)obj;
		}
		if (type == typeof(ulong))
		{
			return UInt64 == (ulong)obj;
		}
		if (type == typeof(string))
		{
			return ToString() == obj.ToString();
		}
		if (type == typeof(DateTime))
		{
			return ToString() == obj.ToString();
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Int32.GetHashCode();
	}

	public static bool operator ==(Storage x, Storage y)
	{
		return x.Int32 == y.Int32;
	}

	public static bool operator !=(Storage x, Storage y)
	{
		return x.Int32 != y.Int32;
	}
}
