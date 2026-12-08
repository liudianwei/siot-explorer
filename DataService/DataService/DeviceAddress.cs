using System;

namespace DataService;

public struct DeviceAddress(Guid id, int area, ushort dbnumber, ushort cIndex, int start, ushort size, byte bit, DataType type, string labelName, ByteOrder order = ByteOrder.None) : IComparable<DeviceAddress>
{
	public Guid ID = id;

	public int Area = area;

	public int Start = start;

	public ushort DBNumber = dbnumber;

	public ushort DataSize = size;

	public ushort CacheIndex = cIndex;

	public byte Bit = bit;

	public DataType VarType = type;

	public DataProtocol ProtocolType = DataProtocol.NONE;

	public ByteOrder ByteOrder = order;

	public string LabelName = labelName;

	public int BitArea = 0;

	public ByteOrder StrByteOrder = ByteOrder.None;

	public static readonly DeviceAddress Empty = new DeviceAddress(Guid.Empty, 0, 0, 0, 0, 0, 0, DataType.NONE, null);

	public DeviceAddress(Guid id, DataType type, ushort size, string labelName)
		: this(id, 0, 0, 0, 0, size, 0, type, labelName)
	{
	}

	public DeviceAddress(Guid id, DataType type, string labelName)
		: this(id, type, 0, labelName)
	{
	}

	public int CompareTo(DeviceAddress other)
	{
		if (Area <= other.Area)
		{
			if (Area >= other.Area)
			{
				if (DBNumber <= other.DBNumber)
				{
					if (DBNumber >= other.DBNumber)
					{
						if (Start <= other.Start)
						{
							if (Start >= other.Start)
							{
								if (Bit <= other.Bit)
								{
									if (Bit >= other.Bit)
									{
										return 0;
									}
									return -1;
								}
								return 1;
							}
							return -1;
						}
						return 1;
					}
					return -1;
				}
				return 1;
			}
			return -1;
		}
		return 1;
	}
}
