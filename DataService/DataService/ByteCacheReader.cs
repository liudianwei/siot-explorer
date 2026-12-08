using System;
using System.Runtime.InteropServices;
using System.Text;

namespace DataService;

public sealed class ByteCacheReader : ICache, IReaderWriter
{
	private byte[] _cache;

	private int _size;

	public Array Cache => _cache;

	public int ByteCount => 1;

	public int Size
	{
		get
		{
			return _size;
		}
		set
		{
			_size = value;
			_cache = new byte[_size];
		}
	}

	public ByteCacheReader()
	{
	}

	public ByteCacheReader(int size)
	{
		Size = size;
	}

	public int GetOffset(DeviceAddress start, DeviceAddress end)
	{
		if (start.Area != end.Area || start.DBNumber != end.DBNumber)
		{
			return 65535;
		}
		return start.Start - end.Start;
	}

	public ItemData<bool> ReadBit(DeviceAddress address)
	{
		return new ItemData<bool>((_cache[address.CacheIndex] & (1 << (int)address.Bit)) != 0, 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<int> ReadInt32(DeviceAddress address)
	{
		return new ItemData<int>(BitConverter.ToInt32(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<uint> ReadUInt32(DeviceAddress address)
	{
		return new ItemData<uint>(BitConverter.ToUInt32(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<ushort> ReadUInt16(DeviceAddress address)
	{
		return new ItemData<ushort>(BitConverter.ToUInt16(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<short> ReadInt16(DeviceAddress address)
	{
		return new ItemData<short>(BitConverter.ToInt16(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<byte> ReadByte(DeviceAddress address)
	{
		return new ItemData<byte>(_cache[address.CacheIndex], 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<float> ReadFloat(DeviceAddress address)
	{
		return new ItemData<float>(BitConverter.ToSingle(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<object> ReadValue(DeviceAddress address)
	{
		return this.ReadValueEx(address);
	}

	public ItemData<sbyte> ReadSByte(DeviceAddress address)
	{
		throw new NotImplementedException();
	}

	public ItemData<double> ReadDouble(DeviceAddress address)
	{
		throw new NotImplementedException();
	}

	public ItemData<string> ReadString(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<string>(Encoding.ASCII.GetString(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<string> ReadWString(DeviceAddress address, ushort size = 255)
	{
		throw new NotImplementedException();
	}

	public ItemData<string> ReadCharas(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<string>(Encoding.ASCII.GetString(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<string> ReadWCharas(DeviceAddress address, ushort size = 255)
	{
		throw new NotImplementedException();
	}

	public ItemData<DateTime> ReadDate(DeviceAddress address, ushort size = 255)
	{
		throw new NotImplementedException();
	}

	public ItemData<DateTime> ReadTime(DeviceAddress address, ushort size = 255)
	{
		throw new NotImplementedException();
	}

	public ItemData<DateTime> ReadDateTime(DeviceAddress address, ushort size = 255)
	{
		throw new NotImplementedException();
	}

	public ItemData<long> ReadInt64(DeviceAddress address)
	{
		throw new NotImplementedException();
	}

	public ItemData<ulong> ReadUInt64(DeviceAddress address)
	{
		throw new NotImplementedException();
	}

	public int WriteBit(DeviceAddress address, bool bit)
	{
		_cache[address.CacheIndex] |= (byte)(1 << (int)address.Bit);
		return 0;
	}

	public int WriteBits(DeviceAddress address, byte bits)
	{
		_cache[address.CacheIndex] = bits;
		return 0;
	}

	public int WriteByte(DeviceAddress address, byte value)
	{
		_cache[address.CacheIndex] = value;
		return 0;
	}

	public unsafe int WriteInt16(DeviceAddress address, short value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt16((IntPtr)(p1 + (int)address.CacheIndex), value);
		}
		return 0;
	}

	public unsafe int WriteUInt16(DeviceAddress address, ushort value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt16((IntPtr)(p1 + (int)address.CacheIndex), (short)value);
		}
		return 0;
	}

	public unsafe int WriteUInt32(DeviceAddress address, uint value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt32((IntPtr)(p1 + (int)address.CacheIndex), (int)value);
		}
		return 0;
	}

	public unsafe int WriteInt32(DeviceAddress address, int value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt32((IntPtr)(p1 + (int)address.CacheIndex), value);
		}
		return 0;
	}

	public unsafe int WriteFloat(DeviceAddress address, float value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt32((IntPtr)(p1 + (int)address.CacheIndex), *(int*)(&value));
		}
		return 0;
	}

	public int WriteSByte(DeviceAddress address, sbyte value)
	{
		throw new NotImplementedException();
	}

	public int WriteDouble(DeviceAddress address, double value)
	{
		throw new NotImplementedException();
	}

	public int WriteString(DeviceAddress address, string str)
	{
		byte[] b = Encoding.ASCII.GetBytes(str);
		int index = address.CacheIndex;
		Array.Copy(_cache, index, b, 0, b.Length);
		return 0;
	}

	public int WriteWString(DeviceAddress address, string value)
	{
		throw new NotImplementedException();
	}

	public int WriteCharas(DeviceAddress address, string str)
	{
		byte[] b = Encoding.ASCII.GetBytes(str);
		int index = address.CacheIndex;
		Array.Copy(_cache, index, b, 0, b.Length);
		return 0;
	}

	public int WriteWCharas(DeviceAddress address, string value)
	{
		throw new NotImplementedException();
	}

	public int WriteDate(DeviceAddress address, DateTime value)
	{
		throw new NotImplementedException();
	}

	public int WriteTime(DeviceAddress address, DateTime value)
	{
		throw new NotImplementedException();
	}

	public int WriteDateTime(DeviceAddress address, DateTime value)
	{
		throw new NotImplementedException();
	}

	public int WriteValue(DeviceAddress address, object value)
	{
		return this.WriteValueEx(address, value);
	}

	public byte[] ReadBytes(DeviceAddress address, ushort size)
	{
		byte[] bytes = new byte[size];
		Array.Copy(_cache, address.CacheIndex, bytes, 0, size);
		return bytes;
	}

	public byte[] ReadBytes(DeviceAddress address, ushort size, byte[] command)
	{
		throw new NotImplementedException();
	}

	public int WriteBytes(DeviceAddress address, byte[] bit)
	{
		if (bit != null && bit.Length != 0)
		{
			Array.Copy(bit, 0, _cache, address.CacheIndex, bit.Length);
			return 0;
		}
		return -1;
	}

	public int WriteInt64(DeviceAddress address, long value)
	{
		throw new NotImplementedException();
	}

	public int WriteUInt64(DeviceAddress address, ulong value)
	{
		throw new NotImplementedException();
	}
}
