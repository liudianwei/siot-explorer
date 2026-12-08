using System;

namespace DataService;

[Flags]
public enum ByteOrder : byte
{
	None = 0,
	BigEndian = 1,
	LittleEndian = 2,
	BigEndianByteSwap = 5,
	LittleEndianByteSwap = 0xA,
	Network = 0x10,
	Host = 0x20
}
