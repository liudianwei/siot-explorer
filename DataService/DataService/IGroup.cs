using System;
using System.Collections.Generic;

namespace DataService;

public interface IGroup : IDisposable
{
	bool IsActive { get; set; }

	bool IsReConnectedFirstConnected { get; set; }

	Guid ID { get; }

	int UpdateRate { get; set; }

	float DeadBand { get; set; }

	string Name { get; set; }

	IDriver Parent { get; }

	IDataServer Server { get; }

	IEnumerable<ITag> Items { get; }

	bool AddItems(IList<TagMetaData> items);

	bool AddTags(IEnumerable<ITag> tags);

	bool RemoveItems(params ITag[] items);

	bool SetActiveState(bool active, params Guid[] items);

	ITag FindItemByAddress(DeviceAddress addr);

	HistoryData[] BatchRead(DataSource source, bool isSync, params ITag[] itemArray);

	int BatchWrite(SortedDictionary<ITag, object> items, bool isSync = true);

	ItemData<int> ReadInt32(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<uint> ReadUInt32(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<long> ReadInt64(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<ulong> ReadUInt64(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<short> ReadInt16(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<ushort> ReadUInt16(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<byte> ReadByte(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<float> ReadFloat(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<bool> ReadBool(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<sbyte> ReadSByte(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<double> ReadDouble(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<string> ReadString(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<string> ReadWString(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<string> ReadCharas(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<string> ReadWCharas(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<DateTime> ReadDate(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<DateTime> ReadTime(DeviceAddress address, DataSource source = DataSource.Cache);

	ItemData<DateTime> ReadDateTime(DeviceAddress address, DataSource source = DataSource.Cache);

	int WriteInt32(DeviceAddress address, int value);

	int WriteUInt32(DeviceAddress address, uint value);

	int WriteInt64(DeviceAddress address, long value);

	int WriteUInt64(DeviceAddress address, ulong value);

	int WriteInt16(DeviceAddress address, short value);

	int WriteUInt16(DeviceAddress address, ushort value);

	int WriteFloat(DeviceAddress address, float value);

	int WriteBit(DeviceAddress address, bool value);

	int WriteBits(DeviceAddress address, byte value);

	int WriteByte(DeviceAddress address, byte value);

	int WriteSByte(DeviceAddress address, sbyte value);

	int WriteDouble(DeviceAddress address, double value);

	int WriteString(DeviceAddress address, string value);

	int WriteWString(DeviceAddress address, string value);

	int WriteCharas(DeviceAddress address, string value);

	int WriteWCharas(DeviceAddress address, string value);

	int WriteDate(DeviceAddress address, DateTime value);

	int WriteTime(DeviceAddress address, DateTime value);

	int WriteDateTime(DeviceAddress address, DateTime value);

	bool DeviceStatError();
}
