using System;

namespace DataService;

public interface IReaderWriter
{
	byte[] ReadBytes(DeviceAddress address, ushort size);

	byte[] ReadBytes(DeviceAddress address, ushort size, byte[] command);

	ItemData<bool> ReadBit(DeviceAddress address);

	ItemData<sbyte> ReadSByte(DeviceAddress address);

	ItemData<byte> ReadByte(DeviceAddress address);

	ItemData<short> ReadInt16(DeviceAddress address);

	ItemData<ushort> ReadUInt16(DeviceAddress address);

	ItemData<int> ReadInt32(DeviceAddress address);

	ItemData<uint> ReadUInt32(DeviceAddress address);

	ItemData<long> ReadInt64(DeviceAddress address);

	ItemData<ulong> ReadUInt64(DeviceAddress address);

	ItemData<float> ReadFloat(DeviceAddress address);

	ItemData<double> ReadDouble(DeviceAddress address);

	ItemData<string> ReadString(DeviceAddress address, ushort size);

	ItemData<string> ReadWString(DeviceAddress address, ushort size);

	ItemData<string> ReadCharas(DeviceAddress address, ushort size);

	ItemData<string> ReadWCharas(DeviceAddress address, ushort size);

	ItemData<DateTime> ReadDate(DeviceAddress address, ushort size);

	ItemData<DateTime> ReadTime(DeviceAddress address, ushort size);

	ItemData<DateTime> ReadDateTime(DeviceAddress address, ushort size);

	ItemData<object> ReadValue(DeviceAddress address);

	int WriteSByte(DeviceAddress address, sbyte value);

	int WriteByte(DeviceAddress address, byte value);

	int WriteBytes(DeviceAddress address, byte[] bit);

	int WriteBit(DeviceAddress address, bool bit);

	int WriteBits(DeviceAddress address, byte bits);

	int WriteInt16(DeviceAddress address, short value);

	int WriteUInt16(DeviceAddress address, ushort value);

	int WriteInt32(DeviceAddress address, int value);

	int WriteUInt32(DeviceAddress address, uint value);

	int WriteInt64(DeviceAddress address, long value);

	int WriteUInt64(DeviceAddress address, ulong value);

	int WriteFloat(DeviceAddress address, float value);

	int WriteDouble(DeviceAddress address, double value);

	int WriteString(DeviceAddress address, string str);

	int WriteWString(DeviceAddress address, string value);

	int WriteCharas(DeviceAddress address, string str);

	int WriteWCharas(DeviceAddress address, string value);

	int WriteDate(DeviceAddress address, DateTime value);

	int WriteTime(DeviceAddress address, DateTime value);

	int WriteDateTime(DeviceAddress address, DateTime value);

	int WriteValue(DeviceAddress address, object value);
}
