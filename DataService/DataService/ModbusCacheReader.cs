using System;
using System.Text;

namespace DataService;

public sealed class ModbusCacheReader : ICache, IReaderWriter
{
	private byte[] _cache;

	private int _size;

	public Array Cache => _cache;

	public int ByteCount => 2;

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

	public int GetOffset(DeviceAddress start, DeviceAddress end)
	{
		if (start.Area != end.Area || start.DBNumber != end.DBNumber)
		{
			return 65535;
		}
		return end.Start - start.Start;
	}

	public ItemData<bool> ReadBit(DeviceAddress address)
	{
		byte bit = (byte)((address.Bit < 8) ? address.Bit : (address.Bit - 8));
		return new ItemData<bool>((_cache[address.CacheIndex] & (1 << (int)bit)) != 0, 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<sbyte> ReadSByte(DeviceAddress address)
	{
		return new ItemData<sbyte>((sbyte)_cache[address.CacheIndex], 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<byte> ReadByte(DeviceAddress address)
	{
		return new ItemData<byte>(_cache[address.CacheIndex], 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<short> ReadInt16(DeviceAddress address)
	{
		return new ItemData<short>(BitConverter.ToInt16(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<ushort> ReadUInt16(DeviceAddress address)
	{
		return new ItemData<ushort>(BitConverter.ToUInt16(_cache, address.CacheIndex), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<int> ReadInt32(DeviceAddress address)
	{
		int byteLength = 4;
		byte[] tmp = new byte[byteLength];
		Array.Copy(_cache, address.CacheIndex, tmp, 0, byteLength);
		CacheByteOrderChange(tmp, address.ByteOrder);
		return new ItemData<int>(BitConverter.ToInt32(tmp, 0), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<uint> ReadUInt32(DeviceAddress address)
	{
		int byteLength = 4;
		byte[] tmp = new byte[byteLength];
		Array.Copy(_cache, address.CacheIndex, tmp, 0, byteLength);
		CacheByteOrderChange(tmp, address.ByteOrder);
		return new ItemData<uint>(BitConverter.ToUInt32(tmp, 0), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<long> ReadInt64(DeviceAddress address)
	{
		int byteLength = 8;
		byte[] tmp = new byte[byteLength];
		Array.Copy(_cache, address.CacheIndex, tmp, 0, byteLength);
		CacheByteOrderChange(tmp, address.ByteOrder);
		return new ItemData<long>(BitConverter.ToInt64(tmp, 0), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<ulong> ReadUInt64(DeviceAddress address)
	{
		int byteLength = 8;
		byte[] tmp = new byte[byteLength];
		Array.Copy(_cache, address.CacheIndex, tmp, 0, byteLength);
		CacheByteOrderChange(tmp, address.ByteOrder);
		return new ItemData<ulong>(BitConverter.ToUInt64(tmp, 0), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<float> ReadFloat(DeviceAddress address)
	{
		int byteLength = 4;
		byte[] tmp = new byte[byteLength];
		Array.Copy(_cache, address.CacheIndex, tmp, 0, byteLength);
		CacheByteOrderChange(tmp, address.ByteOrder);
		return new ItemData<float>(BitConverter.ToSingle(tmp, 0), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<double> ReadDouble(DeviceAddress address)
	{
		int byteLength = 8;
		byte[] tmp = new byte[byteLength];
		Array.Copy(_cache, address.CacheIndex, tmp, 0, byteLength);
		CacheByteOrderChange(tmp, address.ByteOrder);
		return new ItemData<double>(BitConverter.ToDouble(tmp, 0), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<string> ReadString(DeviceAddress address, ushort size = 255)
	{
		int length = ((size % 2 != 0) ? (size + 1) : size);
		byte[] tmp = new byte[length];
		Array.Copy(_cache, address.CacheIndex, tmp, 0, length);
		CacheByteOrderChange(tmp, address.StrByteOrder);
		return new ItemData<string>(Encoding.Default.GetString(tmp, 0, size).Trim(default(char)), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<object> ReadValue(DeviceAddress address)
	{
		return this.ReadValueEx(address);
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

	public ItemData<string> ReadWString(DeviceAddress address, ushort size = 255)
	{
		throw new NotImplementedException();
	}

	public ItemData<string> ReadCharas(DeviceAddress address, ushort size = 255)
	{
		throw new NotImplementedException();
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

	public int WriteBytes(DeviceAddress address, byte[] bit)
	{
		if (bit != null && bit.Length != 0)
		{
			Array.Copy(bit, 0, _cache, address.CacheIndex, bit.Length);
			return 0;
		}
		return -1;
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

	public int WriteSByte(DeviceAddress address, sbyte value)
	{
		_cache[address.CacheIndex] = (byte)value;
		return 0;
	}

	public int WriteByte(DeviceAddress address, byte value)
	{
		_cache[address.CacheIndex] = value;
		return 0;
	}

	public int WriteInt16(DeviceAddress address, short value)
	{
		byte[] data = BitConverter.GetBytes(value);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteUInt16(DeviceAddress address, ushort value)
	{
		byte[] data = BitConverter.GetBytes(value);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteInt32(DeviceAddress address, int value)
	{
		byte[] data = BitConverter.GetBytes(value);
		CacheByteOrderChange(data, address.ByteOrder);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteUInt32(DeviceAddress address, uint value)
	{
		byte[] data = BitConverter.GetBytes(value);
		CacheByteOrderChange(data, address.ByteOrder);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteInt64(DeviceAddress address, long value)
	{
		byte[] data = BitConverter.GetBytes(value);
		CacheByteOrderChange(data, address.ByteOrder);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteUInt64(DeviceAddress address, ulong value)
	{
		byte[] data = BitConverter.GetBytes(value);
		CacheByteOrderChange(data, address.ByteOrder);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteFloat(DeviceAddress address, float value)
	{
		byte[] data = BitConverter.GetBytes(value);
		CacheByteOrderChange(data, address.ByteOrder);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteDouble(DeviceAddress address, double value)
	{
		byte[] data = BitConverter.GetBytes(value);
		CacheByteOrderChange(data, address.ByteOrder);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteString(DeviceAddress address, string str)
	{
		byte[] data = Encoding.Default.GetBytes(str);
		Array.Copy(data, 0, _cache, address.CacheIndex, data.Length);
		return 0;
	}

	public int WriteValue(DeviceAddress address, object value)
	{
		return this.WriteValueEx(address, value);
	}

	public int WriteWString(DeviceAddress address, string value)
	{
		throw new NotImplementedException();
	}

	public int WriteCharas(DeviceAddress address, string str)
	{
		throw new NotImplementedException();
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

	private void CacheByteOrderChange(byte[] data, ByteOrder order)
	{
		if (data.Length <= 2)
		{
			if (order == ByteOrder.BigEndian || order == ByteOrder.LittleEndian)
			{
				Array.Reverse(data);
			}
			return;
		}
		switch (order)
		{
		case ByteOrder.LittleEndian:
			ArrayOddEvenSwap(data);
			break;
		case ByteOrder.BigEndian:
			Array.Reverse(data);
			ArrayOddEvenSwap(data);
			break;
		case ByteOrder.BigEndianByteSwap:
			Array.Reverse(data);
			break;
		}
	}

	private void ArrayOddEvenSwap(byte[] array)
	{
		for (int i = 0; i < array.Length - 1; i += 2)
		{
			byte tmp = array[i];
			array[i] = array[i + 1];
			array[i + 1] = tmp;
		}
	}
}
