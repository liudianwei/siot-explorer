using System;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace DataService;

public sealed class NetByteCacheReader : ICache, IReaderWriter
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

	public NetByteCacheReader()
	{
	}

	public NetByteCacheReader(int size)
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
		return new ItemData<int>(Utility.NetToInt32(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<uint> ReadUInt32(DeviceAddress address)
	{
		return new ItemData<uint>((uint)Utility.NetToInt32(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<ushort> ReadUInt16(DeviceAddress address)
	{
		return new ItemData<ushort>((ushort)Utility.NetToInt16(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<short> ReadInt16(DeviceAddress address)
	{
		return new ItemData<short>(Utility.NetToInt16(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<byte> ReadByte(DeviceAddress address)
	{
		return new ItemData<byte>(_cache[address.CacheIndex], 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<float> ReadFloat(DeviceAddress address)
	{
		return new ItemData<float>(Utility.NetToSingle(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<object> ReadValue(DeviceAddress address)
	{
		return this.ReadValueEx(address);
	}

	public ItemData<sbyte> ReadSByte(DeviceAddress address)
	{
		return new ItemData<sbyte>((sbyte)_cache[address.CacheIndex], 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<double> ReadDouble(DeviceAddress address)
	{
		return new ItemData<double>(Utility.NetToDouble(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<string> ReadString(DeviceAddress address, ushort size = 255)
	{
		bool is200Smart = false;
		if (address.ProtocolType == DataProtocol.S7_TCP_200Smart)
		{
			is200Smart = true;
		}
		return new ItemData<string>(Utility.ConvertToString(_cache, address.CacheIndex, size, is200Smart), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<string> ReadWString(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<string>(Utility.ConvertToWString(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<string> ReadCharas(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<string>(Utility.ConvertToCharas(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<string> ReadWCharas(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<string>(Utility.ConvertToWCharas(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<DateTime> ReadDate(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<DateTime>(Utility.ConvertToDate(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<DateTime> ReadTime(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<DateTime>(Utility.ConvertToTime(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<DateTime> ReadDateTime(DeviceAddress address, ushort size = 255)
	{
		return new ItemData<DateTime>(Utility.ConvertToDateTime(_cache, address.CacheIndex, size), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<long> ReadInt64(DeviceAddress address)
	{
		return new ItemData<long>(Utility.NetToInt64(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<ulong> ReadUInt64(DeviceAddress address)
	{
		return new ItemData<ulong>((ulong)Utility.NetToInt64(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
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
			Marshal.WriteInt16((IntPtr)(p1 + (int)address.CacheIndex), IPAddress.HostToNetworkOrder(value));
		}
		return 0;
	}

	public unsafe int WriteUInt16(DeviceAddress address, ushort value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt16((IntPtr)(p1 + (int)address.CacheIndex), IPAddress.HostToNetworkOrder((short)value));
		}
		return 0;
	}

	public unsafe int WriteUInt32(DeviceAddress address, uint value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt32((IntPtr)(p1 + (int)address.CacheIndex), IPAddress.HostToNetworkOrder((int)value));
		}
		return 0;
	}

	public unsafe int WriteInt32(DeviceAddress address, int value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt32((IntPtr)(p1 + (int)address.CacheIndex), IPAddress.HostToNetworkOrder(value));
		}
		return 0;
	}

	public unsafe int WriteFloat(DeviceAddress address, float value)
	{
		fixed (byte* p1 = _cache)
		{
			Marshal.WriteInt32((IntPtr)(p1 + (int)address.CacheIndex), IPAddress.HostToNetworkOrder(*(int*)(&value)));
		}
		return 0;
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

	public int WriteSByte(DeviceAddress address, sbyte value)
	{
		throw new NotImplementedException();
	}

	public int WriteDouble(DeviceAddress address, double value)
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

	public int WriteInt64(DeviceAddress address, long value)
	{
		throw new NotImplementedException();
	}

	public int WriteUInt64(DeviceAddress address, ulong value)
	{
		throw new NotImplementedException();
	}
}
