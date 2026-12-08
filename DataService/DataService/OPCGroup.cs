using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SYC.LogToFile;

namespace DataService;

public class OPCGroup : IGroup, IDisposable
{
	protected bool _isActive;

	protected Guid _Id;

	protected int _updateRate;

	protected string _name;

	protected float _deadband;

	protected IOPCDriver _opcReader;

	protected IDataServer _server;

	protected List<ITag> _items;

	private object changeValues_lock = new object();

	private Dictionary<string, TimeOldData> ChangeValues = new Dictionary<string, TimeOldData>();

	private object sync = new object();

	public bool IsActive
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
				if (_updateRate <= 0)
				{
					_updateRate = 100;
				}
				object[] paras = new object[1] { _updateRate };
				Thread thread = new Thread(timer_Timer);
				thread.IsBackground = true;
				thread.Start(paras);
			}
		}
	}

	public bool IsReConnectedFirstConnected { get; set; } = true;

	public Guid ID => _Id;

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

	public IDriver Parent => _opcReader;

	public IDataServer Server => _server;

	public IEnumerable<ITag> Items => _items;

	public event IOErrorEventHandler OnError;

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
					if (meta.GroupID == _Id)
					{
						switch (meta.DataType)
						{
						case DataType.BOOL:
							dataItem = new BoolTag(meta.ID, new DeviceAddress(meta.ID, DataType.BOOL, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.SBYTE:
							dataItem = new SByteTag(meta.ID, new DeviceAddress(meta.ID, DataType.SBYTE, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.BYTE:
							dataItem = new ByteTag(meta.ID, new DeviceAddress(meta.ID, DataType.BYTE, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.INT16:
							dataItem = new ShortTag(meta.ID, new DeviceAddress(meta.ID, DataType.INT16, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.UINT16:
							dataItem = new UShortTag(meta.ID, new DeviceAddress(meta.ID, DataType.UINT16, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.INT32:
							dataItem = new IntTag(meta.ID, new DeviceAddress(meta.ID, DataType.INT32, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.UINT32:
							dataItem = new UIntTag(meta.ID, new DeviceAddress(meta.ID, DataType.UINT32, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.INT64:
							dataItem = new LongTag(meta.ID, new DeviceAddress(meta.ID, DataType.INT64, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.UINT64:
							dataItem = new ULongTag(meta.ID, new DeviceAddress(meta.ID, DataType.UINT64, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.FLOAT:
							dataItem = new FloatTag(meta.ID, new DeviceAddress(meta.ID, DataType.FLOAT, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.SYS:
						case DataType.STR:
							dataItem = new StringTag(meta.ID, new DeviceAddress(meta.ID, DataType.STR, meta.Size, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.WSTR:
							dataItem = new StringTag(meta.ID, new DeviceAddress(meta.ID, DataType.WSTR, meta.Size, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.CHARAS:
							dataItem = new CharasTag(meta.ID, new DeviceAddress(meta.ID, DataType.CHARAS, meta.Size, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.WCHARAS:
							dataItem = new CharasTag(meta.ID, new DeviceAddress(meta.ID, DataType.WCHARAS, meta.Size, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.DOUBLE:
							dataItem = new DoubleTag(meta.ID, new DeviceAddress(meta.ID, DataType.DOUBLE, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.TIME:
							dataItem = new TimeTag(meta.ID, new DeviceAddress(meta.ID, DataType.TIME, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.DATE:
							dataItem = new DateTag(meta.ID, new DeviceAddress(meta.ID, DataType.DATE, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
							break;
						case DataType.DATETIME:
							dataItem = new DateTimeTag(meta.ID, new DeviceAddress(meta.ID, DataType.DATETIME, meta.Address), this, meta.Address, meta.Name, meta.Vzoom, meta.IsProcessData);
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
					OnError(this, new IOErrorEventArgs("设备" + Name + "第" + i + "行变量地址格式出错！地址值" + meta.Address));
					SYCLog.Error("设备" + Name + "第" + i + "行变量地址格式出错！地址值" + meta.Address, exception);
				}
			}
		}
		_items.TrimExcess();
		_items.Sort();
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
		return true;
	}

	public bool RemoveItems(params ITag[] items)
	{
		int count = items.Length;
		for (int i = 0; i < count; i++)
		{
			ITag item = items[i];
			_server.RemoveItemIndex(item.GetTagName());
			_items.Remove(item);
		}
		return true;
	}

	public bool SetActiveState(bool active, params Guid[] items)
	{
		return false;
	}

	public ITag FindItemByAddress(DeviceAddress addr)
	{
		return null;
	}

	public HistoryData[] BatchRead(DataSource source, bool isSync, params ITag[] itemArray)
	{
		throw new NotImplementedException();
	}

	public int BatchWrite(SortedDictionary<ITag, object> items, bool isSync = true)
	{
		throw new NotImplementedException();
	}

	public ItemData<int> ReadInt32(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<int>(address.LabelName);
	}

	public ItemData<uint> ReadUInt32(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<uint>(address.LabelName);
	}

	public ItemData<long> ReadInt64(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<long>(address.LabelName);
	}

	public ItemData<ulong> ReadUInt64(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<ulong>(address.LabelName);
	}

	public ItemData<ushort> ReadUInt16(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<ushort>(address.LabelName);
	}

	public ItemData<short> ReadInt16(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<short>(address.LabelName);
	}

	public ItemData<byte> ReadByte(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<byte>(address.LabelName);
	}

	public ItemData<float> ReadFloat(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<float>(address.LabelName);
	}

	public ItemData<bool> ReadBool(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<bool>(address.LabelName);
	}

	public ItemData<sbyte> ReadSByte(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<sbyte>(address.LabelName);
	}

	public ItemData<double> ReadDouble(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<double>(address.LabelName);
	}

	public ItemData<string> ReadString(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<string>(address.LabelName);
	}

	public ItemData<string> ReadWString(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<string>(address.LabelName);
	}

	public ItemData<string> ReadCharas(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<string>(address.LabelName);
	}

	public ItemData<string> ReadWCharas(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<string>(address.LabelName);
	}

	public ItemData<DateTime> ReadDate(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ItemData<ushort> read = _opcReader.Read<ushort>(address.LabelName);
		DateTime date = new DateTime(1990, 1, 1).AddDays((int)read.Value);
		return new ItemData<DateTime>
		{
			Quality = read.Quality,
			Value = date,
			TimeStamp = read.TimeStamp
		};
	}

	public ItemData<DateTime> ReadTime(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		ItemData<uint> read = _opcReader.Read<uint>(address.LabelName);
		DateTime time = new DateTime(1990, 1, 1).AddMilliseconds(read.Value);
		return new ItemData<DateTime>
		{
			Quality = read.Quality,
			Value = time,
			TimeStamp = read.TimeStamp
		};
	}

	public ItemData<DateTime> ReadDateTime(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		return _opcReader.Read<DateTime>(address.LabelName);
	}

	public byte[] ReadBytes(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public int WriteInt32(DeviceAddress address, int value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteUInt32(DeviceAddress address, uint value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteInt64(DeviceAddress address, long value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteUInt64(DeviceAddress address, ulong value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteUInt16(DeviceAddress address, ushort value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteInt16(DeviceAddress address, short value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteFloat(DeviceAddress address, float value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteBit(DeviceAddress address, bool value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteBits(DeviceAddress address, byte value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteByte(DeviceAddress address, byte value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteSByte(DeviceAddress address, sbyte value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteDouble(DeviceAddress address, double value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteString(DeviceAddress address, string value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteWString(DeviceAddress address, string value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteCharas(DeviceAddress address, string value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteWCharas(DeviceAddress address, string value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public int WriteDate(DeviceAddress address, DateTime value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		DateTime start = new DateTime(1990, 1, 1);
		ushort date = (ushort)(new DateTime(value.Year, value.Month, value.Day) - start).TotalDays;
		return _opcReader.Write(address.LabelName, date);
	}

	public int WriteTime(DeviceAddress address, DateTime value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		DateTime start = new DateTime(1990, 1, 1);
		uint time = (uint)(new DateTime(1990, 1, 1, value.Hour, value.Minute, value.Second) - start).TotalMilliseconds;
		return _opcReader.Write(address.LabelName, time);
	}

	public int WriteDateTime(DeviceAddress address, DateTime value)
	{
		if (_opcReader.IsClosed)
		{
			return -2;
		}
		if (value.Kind != DateTimeKind.Utc)
		{
			value = value.ToUniversalTime();
		}
		return _opcReader.Write(address.LabelName, value);
	}

	public void Dispose()
	{
		int count = _items.Count;
		int[] arrSvr = new int[count];
		for (int i = 0; i < count; i++)
		{
			arrSvr[i] = _items[i].Address.Start;
		}
		_items.Clear();
	}

	public OPCGroup(string name, Guid Id, int updateRate, bool active, IOPCDriver reader)
	{
		_name = name;
		_Id = Id;
		_updateRate = updateRate;
		_isActive = active;
		_opcReader = reader;
		_server = reader.Parent;
	}

	public bool DeviceStatError()
	{
		return _opcReader.IsClosed;
	}

	protected void timer_Timer(object para)
	{
		while (_isActive)
		{
			lock (sync)
			{
				if (IsReConnectedFirstConnected)
				{
					Init();
					IsReConnectedFirstConnected = false;
				}
				Update();
			}
			Thread.Sleep(100);
		}
	}

	private void Init()
	{
		SubDataChange();
		InitRead();
	}

	protected void InitRead()
	{
		if (_opcReader != null && Items != null)
		{
			List<string> list = Items.Select((ITag l) => l.PLCAddress).ToList();
			_opcReader.Init(list);
		}
	}

	private void SubDataChange()
	{
		if (_opcReader == null || Items == null)
		{
			return;
		}
		Dictionary<string, int> dic = new Dictionary<string, int>();
		foreach (ITag item in Items)
		{
			dic[item.PLCAddress] = item.Address.DataSize;
		}
		Action<string, object, QUALITIES> action = (string tagName, object tagValue, QUALITIES tagQualities) =>
		{
			Update(tagName, tagValue, tagQualities);
		};
		_opcReader.AddMonitor(dic, action);
	}

	protected void Update(string tagName, object tagValue, QUALITIES tagQuality)
	{
		checked
		{
			foreach (ITag item in Items.Where((ITag l) => l.PLCAddress == tagName).ToList())
			{
				object value = null;
				if (tagQuality == QUALITIES.QUALITY_GOOD)
				{
					switch (item.Address.VarType)
					{
					case DataType.BOOL:
						value = tagValue;
						break;
					case DataType.SBYTE:
					{
						sbyte res6;
						try
						{
							res6 = (sbyte)tagValue;
						}
						catch (Exception)
						{
							res6 = 0;
						}
						if (item.Vzoom == 1.0)
						{
							value = res6;
							break;
						}
						try
						{
							value = (sbyte)((double)res6 * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res6 <= 0) ? ((object)sbyte.MinValue) : ((object)sbyte.MaxValue));
						}
						break;
					}
					case DataType.BYTE:
					{
						byte res2;
						try
						{
							res2 = (byte)tagValue;
						}
						catch (Exception)
						{
							res2 = 0;
						}
						if (item.Vzoom == 1.0)
						{
							value = res2;
							break;
						}
						try
						{
							value = (byte)((double)unchecked((int)res2) * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res2 <= 0) ? ((object)(byte)0) : ((object)byte.MaxValue));
						}
						break;
					}
					case DataType.INT16:
					{
						short res9;
						try
						{
							res9 = (short)tagValue;
						}
						catch (Exception)
						{
							res9 = 0;
						}
						if (item.Vzoom == 1.0)
						{
							value = res9;
							break;
						}
						try
						{
							value = (short)((double)res9 * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res9 <= 0) ? ((object)short.MinValue) : ((object)short.MaxValue));
						}
						break;
					}
					case DataType.UINT16:
					{
						ushort res10;
						try
						{
							res10 = (ushort)tagValue;
						}
						catch (Exception)
						{
							res10 = 0;
						}
						if (item.Vzoom == 1.0)
						{
							value = res10;
							break;
						}
						try
						{
							value = (ushort)((double)unchecked((int)res10) * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res10 <= 0) ? ((object)(ushort)0) : ((object)ushort.MaxValue));
						}
						break;
					}
					case DataType.UINT32:
					{
						uint res4;
						try
						{
							res4 = (uint)tagValue;
						}
						catch (Exception)
						{
							res4 = 0u;
						}
						if (item.Vzoom == 1.0)
						{
							value = res4;
							break;
						}
						try
						{
							value = (uint)((double)res4 * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res4 == 0) ? ((object)0u) : ((object)uint.MaxValue));
						}
						break;
					}
					case DataType.INT32:
					{
						int res7;
						try
						{
							res7 = (int)tagValue;
						}
						catch (Exception)
						{
							res7 = 0;
						}
						if (item.Vzoom == 1.0)
						{
							value = res7;
							break;
						}
						try
						{
							value = (int)((double)res7 * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res7 <= 0) ? ((object)int.MinValue) : ((object)int.MaxValue));
						}
						break;
					}
					case DataType.UINT64:
					{
						ulong res3;
						try
						{
							res3 = (ulong)tagValue;
						}
						catch (Exception)
						{
							res3 = 0uL;
						}
						if (item.Vzoom == 1.0)
						{
							value = res3;
							break;
						}
						try
						{
							value = (ulong)((double)res3 * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res3 == 0) ? ((object)0uL) : ((object)ulong.MaxValue));
						}
						break;
					}
					case DataType.INT64:
					{
						long res8;
						try
						{
							res8 = (long)tagValue;
						}
						catch (Exception)
						{
							res8 = 0L;
						}
						if (item.Vzoom == 1.0)
						{
							value = res8;
							break;
						}
						try
						{
							value = (long)((double)res8 * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((res8 <= 0) ? ((object)long.MinValue) : ((object)long.MaxValue));
						}
						break;
					}
					case DataType.FLOAT:
					{
						float res5;
						try
						{
							res5 = (float)tagValue;
						}
						catch (Exception)
						{
							res5 = 0f;
						}
						if (item.Vzoom == 1.0)
						{
							value = res5;
							break;
						}
						try
						{
							value = (float)((double)res5 * item.Vzoom);
						}
						catch (OverflowException)
						{
							value = ((!(res5 > 0f)) ? ((object)float.MinValue) : ((object)float.MaxValue));
						}
						break;
					}
					case DataType.DOUBLE:
					{
						double res;
						try
						{
							res = (double)tagValue;
						}
						catch (Exception)
						{
							res = 0.0;
						}
						if (item.Vzoom == 1.0)
						{
							value = res;
							break;
						}
						try
						{
							value = res * item.Vzoom;
						}
						catch (OverflowException)
						{
							value = ((!(res > 0.0)) ? ((object)double.MinValue) : ((object)double.MaxValue));
						}
						break;
					}
					case DataType.SYS:
					case DataType.STR:
					case DataType.CHARAS:
					case DataType.WCHARAS:
						value = tagValue;
						break;
					case DataType.DATE:
						value = new DateTime(1990, 1, 1).AddDays(unchecked((int)(ushort)tagValue));
						break;
					case DataType.TIME:
						value = new DateTime(1990, 1, 1).AddMilliseconds((uint)tagValue);
						break;
					case DataType.DATETIME:
						value = tagValue;
						break;
					default:
						value = tagValue;
						break;
					case DataType.NONE:
						break;
					}
				}
				else
				{
					switch (item.Address.VarType)
					{
					case DataType.BOOL:
						value = false;
						break;
					case DataType.SBYTE:
						value = (sbyte)0;
						break;
					case DataType.BYTE:
						value = (byte)0;
						break;
					case DataType.INT16:
						value = (short)0;
						break;
					case DataType.UINT16:
						value = (ushort)0;
						break;
					case DataType.UINT32:
						value = 0u;
						break;
					case DataType.INT32:
						value = 0;
						break;
					case DataType.UINT64:
						value = 0uL;
						break;
					case DataType.INT64:
						value = 0L;
						break;
					case DataType.FLOAT:
						value = 0f;
						break;
					case DataType.DOUBLE:
						value = 0.0;
						break;
					case DataType.SYS:
					case DataType.STR:
					case DataType.CHARAS:
					case DataType.WCHARAS:
						value = null;
						break;
					case DataType.DATE:
					case DataType.DATETIME:
					case DataType.TIME:
						value = default(DateTime);
						break;
					default:
						value = tagValue;
						break;
					case DataType.NONE:
						break;
					}
				}
				OldData od = new OldData
				{
					ID = item.ID,
					TagName = item.Name,
					Value = value
				};
				lock (changeValues_lock)
				{
					ChangeValues[item.Name] = new TimeOldData
					{
						Time = DateTime.Now,
						Datas = new List<OldData> { od }
					};
				}
			}
		}
	}

	protected void Update()
	{
		List<TimeOldData> list = new List<TimeOldData>();
		lock (changeValues_lock)
		{
			ChangeValues.Values.ToList().ForEach((TimeOldData i) =>
			{
				list.Add(i);
			});
			ChangeValues.Clear();
		}
		_ = list.Count;
		if (list.Count <= 0 || _server == null)
		{
			return;
		}
		foreach (TimeOldData item in list)
		{
			try
			{
				_server.DataChangeFunc(item);
			}
			catch (Exception exception)
			{
				SYCLog.Error("opc更新数据错误", exception);
			}
		}
	}
}
