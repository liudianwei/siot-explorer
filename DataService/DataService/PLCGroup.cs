using System;
using System.Collections.Generic;
using System.Threading;
using SYC.Common;
using SYC.LogToFile;

namespace DataService;

public class PLCGroup : IGroup, IDisposable
{
	protected bool IsLogAll;

	protected int ScanPeriod = 100;

	protected bool _isActive;

	protected Guid _id;

	protected int _updateRate;

	protected string _name;

	protected float _deadband;

	protected ICache _cacheReader;

	protected IPLCDriver _plcReader;

	protected List<ITag> _items;

	protected IDataServer _server;

	protected List<PDUArea> _rangeList = new List<PDUArea>();

	public virtual bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			_isActive = value;
			if (value)
			{
				Thread thread = new Thread(timer_Timer);
				thread.IsBackground = true;
				thread.Start();
			}
		}
	}

	public bool IsReConnectedFirstConnected { get; set; }

	public Guid ID => _id;

	public int UpdateRate
	{
		get
		{
			return _updateRate;
		}
		set
		{
			_updateRate = value;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public float DeadBand
	{
		get
		{
			return _deadband;
		}
		set
		{
			_deadband = value;
		}
	}

	public IDriver Parent => _plcReader;

	public IEnumerable<ITag> Items => _items;

	public IDataServer Server => _server;

	public event DataChangeEventHandler DataChange;

	public bool DeviceStatError()
	{
		return _plcReader.IsClosed;
	}

	public PLCGroup()
	{
		string LogAll = ConfigurationManagerHelper.Read("LogAll");
		if (!string.IsNullOrEmpty(LogAll) && LogAll == "1")
		{
			IsLogAll = true;
		}
		string strScanPeriod = ConfigurationManagerHelper.Read("ScanPeriod");
		if (!int.TryParse(strScanPeriod, out ScanPeriod) || ScanPeriod < 1)
		{
			ScanPeriod = 1;
			SYCLog.ErrorFormatted("扫描读取底层设备数据周期配置有误或周期小于1，当前配置值为<{0}>", strScanPeriod);
		}
	}

	public PLCGroup(Guid id, string name, int updateRate, bool active, IPLCDriver plcReader)
	{
		_id = id;
		_name = name;
		_updateRate = updateRate;
		_isActive = active;
		_plcReader = plcReader;
		_server = _plcReader.Parent;
		_cacheReader = new ByteCacheReader();
	}

	public bool AddItems(IList<TagMetaData> items)
	{
		int count = items.Count;
		if (_items == null)
		{
			_items = new List<ITag>(count);
		}
		lock (_server.SyncRoot)
		{
			for (int i = 0; i < count; i++)
			{
				ITag dataItem = null;
				TagMetaData meta = items[i];
				try
				{
					if (meta.GroupID == _id)
					{
						DeviceAddress addr = _plcReader.GetDeviceAddress(meta.Address, meta.DataType);
						if (addr.DataSize == 0)
						{
							addr.DataSize = meta.Size;
						}
						if (addr.VarType == DataType.NONE)
						{
							addr.VarType = meta.DataType;
						}
						if (addr.VarType != DataType.BOOL)
						{
							addr.Bit = 0;
						}
						switch (meta.DataType)
						{
						case DataType.BOOL:
							dataItem = new BoolTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.SBYTE:
							dataItem = new SByteTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.BYTE:
							dataItem = new ByteTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.INT16:
							dataItem = new ShortTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.UINT16:
							dataItem = new UShortTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.INT32:
							dataItem = new IntTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.UINT32:
							dataItem = new UIntTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.INT64:
							dataItem = new LongTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.UINT64:
							dataItem = new ULongTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.FLOAT:
							dataItem = new FloatTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.DOUBLE:
							dataItem = new DoubleTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.STR:
							dataItem = new StringTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.WSTR:
							dataItem = new WStringTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.CHARAS:
							dataItem = new CharasTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.WCHARAS:
							dataItem = new WCharasTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.DATE:
							dataItem = new DateTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.TIME:
							dataItem = new TimeTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.DATETIME:
							dataItem = new DateTimeTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.TIMER:
							dataItem = new TimerTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						}
						if (dataItem != null)
						{
							_items.Add(dataItem);
							_server.AddItemIndex(meta.Name, dataItem);
						}
					}
				}
				catch (Exception exception)
				{
					SYCLog.Error("设备" + Name + "第" + i + "行变量地址格式出错！地址值" + meta.Address, exception);
				}
			}
		}
		_items.TrimExcess();
		_items.Sort();
		UpdatePDUArea();
		return true;
	}

	public bool AddTags(IEnumerable<ITag> tags)
	{
		if (_items == null)
		{
			_items = new List<ITag>();
		}
		foreach (ITag tag in tags)
		{
			if (tag != null)
			{
				_items.Add(tag);
			}
		}
		_items.TrimExcess();
		_items.Sort();
		UpdatePDUArea();
		return true;
	}

	public bool RemoveItems(params ITag[] items)
	{
		foreach (ITag item in items)
		{
			_server.RemoveItemIndex(item.GetTagName());
			_items.Remove(item);
		}
		UpdatePDUArea();
		return true;
	}

	protected virtual void UpdatePDUArea()
	{
		int count = _items.Count;
		if (count <= 0)
		{
			return;
		}
		DeviceAddress _start = _items[0].Address;
		_start.Bit = 0;
		int bitCount = _cacheReader.ByteCount;
		if (count > 1)
		{
			int cacheLength = 0;
			int cacheIndexStart = 0;
			int startIndex = 0;
			DeviceAddress segmentEnd = DeviceAddress.Empty;
			DeviceAddress tagAddress = DeviceAddress.Empty;
			DeviceAddress segmentStart = _start;
			int j = 1;
			int i = 1;
			while (i < count)
			{
				bool EndTag = false;
				tagAddress = _items[i].Address;
				int offset1 = _cacheReader.GetOffset(tagAddress, segmentStart);
				if (offset1 > (_plcReader.PDU - tagAddress.DataSize) / bitCount)
				{
					segmentEnd = _items[i - 1].Address;
					int len = _cacheReader.GetOffset(segmentEnd, segmentStart);
					len += ((segmentEnd.DataSize <= bitCount) ? 1 : (segmentEnd.DataSize / bitCount));
					tagAddress.CacheIndex = (ushort)(cacheIndexStart + len);
					_items[i].Address = tagAddress;
					_rangeList.Add(new PDUArea(segmentStart, len, startIndex, j));
					startIndex += j;
					j = 0;
					cacheLength += len;
					cacheIndexStart = cacheLength;
					segmentStart = tagAddress;
					if (i == count - 1)
					{
						EndTag = true;
					}
				}
				else
				{
					tagAddress.CacheIndex = (ushort)(cacheIndexStart + offset1);
					_items[i].Address = tagAddress;
				}
				if (i == count - 1)
				{
					segmentEnd = _items[i].Address;
					int segmentLength = _cacheReader.GetOffset(segmentEnd, segmentStart);
					if (EndTag)
					{
						segmentLength = ((segmentEnd.DataSize <= bitCount) ? 1 : (segmentEnd.DataSize / bitCount));
						tagAddress.CacheIndex = (ushort)cacheIndexStart;
					}
					else
					{
						segmentLength += ((tagAddress.DataSize <= bitCount) ? 1 : (tagAddress.DataSize / bitCount));
					}
					_items[i].Address = tagAddress;
					_rangeList.Add(new PDUArea(segmentStart, segmentLength, startIndex, j + 1));
					cacheLength += segmentLength;
				}
				i++;
				j++;
			}
			_cacheReader.Size = cacheLength;
		}
		else
		{
			int size = ((_start.DataSize <= bitCount) ? 1 : ((int)Math.Ceiling((decimal)_start.DataSize / (decimal)bitCount)));
			_rangeList.Add(new PDUArea(_start, size, 0, 1));
			_cacheReader.Size = size;
		}
	}

	public ITag FindItemByAddress(DeviceAddress addr)
	{
		int index = _items.BinarySearch(new BoolTag(Guid.Empty, addr, null, ""));
		if (index >= 0)
		{
			return _items[index];
		}
		return null;
	}

	public bool SetActiveState(bool active, params Guid[] items)
	{
		return false;
	}

	protected virtual void timer_Timer(object para)
	{
	}

	protected virtual void Poll()
	{
	}

	protected void Update(List<int> changeList, DateTime time)
	{
		TimeOldData timeData = new TimeOldData
		{
			Time = time,
			Datas = new List<OldData>()
		};
		checked
		{
			foreach (int index in changeList)
			{
				ITag item = _items[index];
				OldData od = default;
				double zoom = item.Vzoom;
				try
				{
					Storage itemData = item.Read();
					object value = null;
					switch (item.Address.VarType)
					{
					case DataType.BOOL:
						value = itemData.Boolean;
						break;
					case DataType.SBYTE:
						if (zoom == 1.0)
						{
							value = itemData.SByte;
							break;
						}
						try
						{
							value = (sbyte)((double)itemData.SByte * zoom);
						}
						catch (OverflowException)
						{
							value = ((itemData.SByte <= 0) ? ((object)sbyte.MinValue) : ((object)sbyte.MaxValue));
						}
						break;
					case DataType.BYTE:
						if (zoom == 1.0)
						{
							value = itemData.Byte;
							break;
						}
						try
						{
							value = (byte)((double)unchecked((int)itemData.Byte) * zoom);
						}
						catch (OverflowException)
						{
							value = byte.MaxValue;
						}
						break;
					case DataType.INT16:
						if (zoom == 1.0)
						{
							value = itemData.Int16;
							break;
						}
						try
						{
							value = (short)((double)itemData.Int16 * zoom);
						}
						catch (OverflowException)
						{
							value = ((itemData.Int16 <= 0) ? ((object)short.MinValue) : ((object)short.MaxValue));
						}
						break;
					case DataType.UINT16:
						if (zoom == 1.0)
						{
							value = itemData.UInt16;
							break;
						}
						try
						{
							value = (ushort)((double)unchecked((int)itemData.UInt16) * zoom);
						}
						catch (OverflowException)
						{
							value = ushort.MaxValue;
						}
						break;
					case DataType.INT32:
					case DataType.TIMER:
						if (zoom == 1.0)
						{
							value = itemData.Int32;
							break;
						}
						try
						{
							value = (int)((double)itemData.Int32 * zoom);
						}
						catch (OverflowException)
						{
							value = ((itemData.Int32 <= 0) ? ((object)int.MinValue) : ((object)int.MaxValue));
						}
						break;
					case DataType.UINT32:
						if (zoom == 1.0)
						{
							value = itemData.UInt32;
							break;
						}
						try
						{
							value = (uint)((double)itemData.UInt32 * zoom);
						}
						catch (OverflowException)
						{
							value = uint.MaxValue;
						}
						break;
					case DataType.INT64:
						if (zoom == 1.0)
						{
							value = itemData.Int64;
							break;
						}
						try
						{
							value = (long)((double)itemData.Int64 * zoom);
						}
						catch (OverflowException)
						{
							value = ((itemData.Int64 <= 0) ? ((object)long.MinValue) : ((object)long.MaxValue));
						}
						break;
					case DataType.UINT64:
						if (zoom == 1.0)
						{
							value = itemData.UInt64;
							break;
						}
						try
						{
							value = (ulong)((double)itemData.UInt64 * zoom);
						}
						catch (OverflowException)
						{
							value = ulong.MaxValue;
						}
						break;
					case DataType.FLOAT:
					{
						if (zoom == 1.0)
						{
							value = itemData.Float;
							break;
						}
						float res2 = (float)((double)itemData.Float * zoom);
						if (res2 != float.PositiveInfinity)
						{
							value = ((res2 != float.NegativeInfinity) ? ((object)res2) : ((object)float.MinValue));
						}
						else
						{
							value = float.MaxValue;
						}
						break;
					}
					case DataType.DOUBLE:
					{
						if (zoom == 1.0)
						{
							value = itemData.Double;
							break;
						}
						double res = itemData.Double * zoom;
						if (res != double.PositiveInfinity)
						{
							value = ((res != double.NegativeInfinity) ? ((object)res) : ((object)double.MinValue));
						}
						else
						{
							value = double.MaxValue;
						}
						break;
					}
					case DataType.DATE:
					case DataType.DATETIME:
					case DataType.TIME:
						value = itemData.DateTime;
						break;
					case DataType.CHARAS:
						value = (item as CharasTag).String;
						break;
					case DataType.STR:
						value = (item as StringTag).String;
						break;
					case DataType.WSTR:
						value = (item as WStringTag).String;
						break;
					case DataType.WCHARAS:
						value = (item as WCharasTag).String;
						break;
					}
					od.ID = item.ID;
					od.TagName = item.Name;
					od.Value = value;
					timeData.Datas.Add(od);
				}
				catch (Exception exception)
				{
					SYCLog.Error("设备" + Name + "中变量点" + item.PLCAddress, exception);
				}
			}
			_server.DataChangeFunc(timeData);
		}
	}

	public void Dispose()
	{
	}

	public virtual HistoryData[] BatchRead(DataSource source, bool isSync, params ITag[] itemArray)
	{
		throw new NotImplementedException();
	}

	public virtual int BatchWrite(SortedDictionary<ITag, object> items, bool isSync = true)
	{
		int len = items.Count;
		int rev = 0;
		if (_plcReader is IMultiReadWrite multi)
		{
			DeviceAddress[] addrs = new DeviceAddress[len];
			object[] objs = new object[len];
			int i = 0;
			foreach (KeyValuePair<ITag, object> item in items)
			{
				addrs[i] = item.Key.Address;
				objs[i] = item.Value;
				i++;
			}
			rev = multi.WriteMultiple(addrs, objs);
		}
		else
		{
			foreach (KeyValuePair<ITag, object> tag in items)
			{
				if (tag.Key.Write(tag.Value) < 0)
				{
					rev = -1;
				}
			}
		}
		return rev;
	}

	public ItemData<int> ReadInt32(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadInt32(address);
		}
		return _cacheReader.ReadInt32(address);
	}

	public ItemData<uint> ReadUInt32(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadUInt32(address);
		}
		return _cacheReader.ReadUInt32(address);
	}

	public ItemData<long> ReadInt64(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadInt64(address);
		}
		return _cacheReader.ReadInt64(address);
	}

	public ItemData<ulong> ReadUInt64(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadUInt64(address);
		}
		return _cacheReader.ReadUInt64(address);
	}

	public ItemData<ushort> ReadUInt16(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadUInt16(address);
		}
		return _cacheReader.ReadUInt16(address);
	}

	public ItemData<short> ReadInt16(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadInt16(address);
		}
		return _cacheReader.ReadInt16(address);
	}

	public ItemData<byte> ReadByte(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadByte(address);
		}
		return _cacheReader.ReadByte(address);
	}

	public ItemData<float> ReadFloat(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadFloat(address);
		}
		return _cacheReader.ReadFloat(address);
	}

	public ItemData<bool> ReadBool(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadBit(address);
		}
		return _cacheReader.ReadBit(address);
	}

	public ItemData<sbyte> ReadSByte(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadSByte(address);
		}
		return _cacheReader.ReadSByte(address);
	}

	public ItemData<double> ReadDouble(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadDouble(address);
		}
		return _cacheReader.ReadDouble(address);
	}

	public ItemData<string> ReadString(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ushort siz = address.DataSize;
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadString(address, siz);
		}
		return _cacheReader.ReadString(address, siz);
	}

	public ItemData<string> ReadWString(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ushort siz = address.DataSize;
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadWString(address, siz);
		}
		return _cacheReader.ReadWString(address, siz);
	}

	public ItemData<string> ReadCharas(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ushort siz = address.DataSize;
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadCharas(address, siz);
		}
		return _cacheReader.ReadCharas(address, siz);
	}

	public ItemData<string> ReadWCharas(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ushort siz = address.DataSize;
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadWCharas(address, siz);
		}
		return _cacheReader.ReadWCharas(address, siz);
	}

	public ItemData<DateTime> ReadDate(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ushort siz = address.DataSize;
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadDate(address, siz);
		}
		return _cacheReader.ReadDate(address, siz);
	}

	public ItemData<DateTime> ReadTime(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ushort siz = address.DataSize;
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadTime(address, siz);
		}
		return _cacheReader.ReadTime(address, siz);
	}

	public ItemData<DateTime> ReadDateTime(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ushort siz = address.DataSize;
		if (source != DataSource.Cache)
		{
			return _plcReader.ReadDateTime(address, siz);
		}
		return _cacheReader.ReadDateTime(address, siz);
	}

	public virtual int WriteInt32(DeviceAddress address, int value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteInt32(address, value);
	}

	public virtual int WriteUInt32(DeviceAddress address, uint value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteUInt32(address, value);
	}

	public virtual int WriteInt64(DeviceAddress address, long value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteInt64(address, value);
	}

	public virtual int WriteUInt64(DeviceAddress address, ulong value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteUInt64(address, value);
	}

	public virtual int WriteUInt16(DeviceAddress address, ushort value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteUInt16(address, value);
	}

	public virtual int WriteInt16(DeviceAddress address, short value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteInt16(address, value);
	}

	public virtual int WriteFloat(DeviceAddress address, float value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteFloat(address, value);
	}

	public virtual int WriteBit(DeviceAddress address, bool value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteBit(address, value);
	}

	public virtual int WriteBits(DeviceAddress address, byte value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteBits(address, value);
	}

	public virtual int WriteByte(DeviceAddress address, byte value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteByte(address, value);
	}

	public virtual int WriteSByte(DeviceAddress address, sbyte value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteSByte(address, value);
	}

	public virtual int WriteDouble(DeviceAddress address, double value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteDouble(address, value);
	}

	public virtual int WriteString(DeviceAddress address, string value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteString(address, value);
	}

	public virtual int WriteWString(DeviceAddress address, string value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteWString(address, value);
	}

	public virtual int WriteCharas(DeviceAddress address, string value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteCharas(address, value);
	}

	public virtual int WriteWCharas(DeviceAddress address, string value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteWCharas(address, value);
	}

	public virtual int WriteDate(DeviceAddress address, DateTime value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteDate(address, value);
	}

	public virtual int WriteTime(DeviceAddress address, DateTime value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteTime(address, value);
	}

	public virtual int WriteDateTime(DeviceAddress address, DateTime value)
	{
		if (_plcReader.IsClosed)
		{
			return -2;
		}
		return _plcReader.WriteDateTime(address, value);
	}
}
