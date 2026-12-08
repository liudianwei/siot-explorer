using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using DataService;

namespace ClientDriver;

public class ClientGroup : IGroup, IDisposable
{
	private bool _active;

	private Thread workItem;

	protected Guid _id;

	protected int _updateRate;

	protected DeviceAddress _start;

	protected string _name;

	protected float _deadband;

	protected ClientReader _plcReader;

	protected Dictionary<Guid, ITag> _items;

	private IDataServer _server;

	private Socket _tcpSend;

	private Socket _tcpRecive;

	private byte[] tcpBuffer;

	private IPAddress _addr;

	private object sendasync = new object();

	public bool IsActive
	{
		get
		{
			return _active;
		}
		set
		{
			_active = value;
			if (value && _plcReader != null && _plcReader.tcpSend != null)
			{
				_tcpRecive = _plcReader.tcpRecive;
				_tcpSend = _plcReader.tcpSend;
				try
				{
					_addr = (_tcpSend.RemoteEndPoint as IPEndPoint).Address;
				}
				catch
				{
				}
				if (workItem == null)
				{
					workItem = new Thread(HeartBeat);
					workItem.IsBackground = true;
					workItem.Start();
				}
			}
		}
	}

	public bool IsReConnectedFirstConnected { get; set; } = true;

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

	public DeviceAddress Start => _start;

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

	public IEnumerable<ITag> Items => _items.Values;

	public IDataServer Server => _server;

	public IPAddress RemoteAddress => _addr;

	public event IOErrorEventHandler OnError;

	public event DataChangeEventHandler DataChange;

	public bool DeviceStatError()
	{
		return false;
	}

	public ClientGroup(Guid id, string name, int updateRate, bool active, ClientReader plcReader)
	{
		_id = id;
		_name = name;
		_updateRate = updateRate;
		_active = active;
		_plcReader = plcReader;
		_server = plcReader.Parent;
		tcpBuffer = new byte[8192];
	}

	private byte[] ReadSingleData(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		if (_tcpSend == null)
		{
			return null;
		}
		Guid ID = address.ID;
		byte len = (byte)address.DataSize;
		byte[] idArr = ID.ToByteArray();
		byte[] write_data = new byte[20]
		{
			171,
			1,
			(source != DataSource.Cache) ? ((byte)1) : ((byte)0),
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
		Array.Copy(idArr, 0, write_data, 3, idArr.Length);
		write_data[19] = len;
		byte[] data = new byte[len];
		SocketError error;
		lock (sendasync)
		{
			_tcpSend.Send(write_data, 0, write_data.Length, SocketFlags.None, out error);
			_tcpSend.Receive(tcpBuffer, 0, write_data.Length + 1 + len, SocketFlags.None, out error);
		}
		if (error == SocketError.Success && tcpBuffer[20] == 0)
		{
			Array.Copy(tcpBuffer, 21, data, 0, len);
			return data;
		}
		return null;
	}

	private int WriteSingleData(DeviceAddress address, byte[] value)
	{
		if (_tcpSend == null || !_tcpSend.Connected)
		{
			return -1;
		}
		Guid ID = address.ID;
		byte[] idArr = ID.ToByteArray();
		byte[] write_data = new byte[20]
		{
			171, 5, 1, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0
		};
		Array.Copy(idArr, 0, write_data, 3, idArr.Length);
		write_data[19] = (byte)value.Length;
		byte[] data = new byte[write_data.Length + value.Length];
		write_data.CopyTo(data, 0);
		value.CopyTo(data, write_data.Length);
		SocketError error;
		lock (sendasync)
		{
			_tcpSend.Send(data, 0, data.Length, SocketFlags.None, out error);
			_tcpSend.Receive(tcpBuffer, 0, 2, SocketFlags.None, out error);
		}
		if (error == SocketError.Success)
		{
			return tcpBuffer[1];
		}
		return (int)error;
	}

	public void Init()
	{
		if (_items == null || _tcpSend == null)
		{
			return;
		}
		int len = 0;
		List<ITag> tags = new List<ITag>();
		foreach (ITag tag in _items.Values)
		{
			len += 3 + tag.Address.DataSize;
			if (len >= tcpBuffer.Length - 10)
			{
				len = 0;
				BatchRead(DataSource.Cache, isSync: true, tags.ToArray());
				tags.Clear();
			}
			tags.Add(tag);
		}
		BatchRead(DataSource.Cache, isSync: true, tags.ToArray());
	}

	private void HeartBeat()
	{
		ManualResetEvent mer = new ManualResetEvent(initialState: false);
		while (true)
		{
			byte heart = 99;
			byte[] write_data = new byte[2] { 171, heart };
			if (_tcpRecive != null && _tcpRecive.Connected)
			{
				_tcpRecive.Send(write_data, 0, 2, SocketFlags.None, out var error);
				_tcpRecive.Receive(tcpBuffer, 0, 1, SocketFlags.None, out error);
			}
			mer.WaitOne(10000);
		}
	}

	public void OnUpdate(object stateInfo)
	{
		while (true)
		{
			Thread.Sleep(_updateRate);
			lock (this)
			{
				if (!_active)
				{
					break;
				}
				Init();
			}
		}
	}

	public bool AddItems(IList<TagMetaData> items)
	{
		int count = items.Count;
		if (_items == null)
		{
			_items = new Dictionary<Guid, ITag>(count);
		}
		lock (_server.SyncRoot)
		{
			for (int i = 0; i < count; i++)
			{
				ITag dataItem = null;
				TagMetaData meta = items[i];
				DeviceAddress addr = new DeviceAddress(meta.ID, meta.DataType, meta.Address);
				switch (meta.DataType)
				{
				case DataType.BOOL:
					dataItem = new BoolTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.SBYTE:
					dataItem = new SByteTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.BYTE:
					dataItem = new ByteTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.INT16:
					dataItem = new ShortTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.UINT16:
					dataItem = new UShortTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.INT32:
					dataItem = new IntTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.UINT32:
					dataItem = new UIntTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.INT64:
					dataItem = new LongTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.UINT64:
					dataItem = new ULongTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.FLOAT:
					dataItem = new FloatTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.DOUBLE:
					dataItem = new DoubleTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.STR:
					dataItem = new StringTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.WSTR:
					dataItem = new WStringTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.CHARAS:
					dataItem = new CharasTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.WCHARAS:
					dataItem = new WCharasTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.DATE:
					dataItem = new DateTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.TIME:
					dataItem = new TimeTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.DATETIME:
					dataItem = new DateTimeTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				case DataType.TIMER:
					dataItem = new TimerTag(meta.ID, addr, this, meta.Address, meta.Name, meta.Vzoom);
					break;
				}
				_items.Add(meta.ID, dataItem);
				_server.AddItemIndex(meta.Name, dataItem);
			}
		}
		return true;
	}

	public bool AddTags(IEnumerable<ITag> tags)
	{
		if (_items == null)
		{
			_items = new Dictionary<Guid, ITag>();
		}
		foreach (ITag tag in tags)
		{
			if (tag != null)
			{
				_items.Add(tag.ID, tag);
			}
		}
		return true;
	}

	public bool RemoveItems(params ITag[] items)
	{
		foreach (ITag item in items)
		{
			_server.RemoveItemIndex(item.GetTagName());
			_items.Remove(item.ID);
		}
		return true;
	}

	public bool SetActiveState(bool active, params Guid[] items)
	{
		return true;
	}

	public ITag FindItemByAddress(DeviceAddress addr)
	{
		if (_items.TryGetValue(addr.ID, out var tag))
		{
			return tag;
		}
		return _server[addr.ID];
	}

	public HistoryData[] BatchRead(DataSource source, bool isSync, params ITag[] itemArray)
	{
		if (itemArray.Length == 0 || _tcpSend == null || !_tcpSend.Connected)
		{
			return null;
		}
		short len = (short)itemArray.Length;
		byte[] bt = new byte[2];
		byte[] data = new byte[5 + len * 2];
		int j = 0;
		data[j++] = 171;
		data[j++] = 2;
		data[j++] = ((source != DataSource.Cache) ? ((byte)1) : ((byte)0));
		bt = BitConverter.GetBytes(len);
		data[j++] = bt[0];
		data[j++] = bt[1];
		for (int i = 0; i < len; i++)
		{
			bt = itemArray[i].ID.ToByteArray();
			data[j++] = bt[0];
			data[j++] = bt[1];
		}
		SocketError error;
		lock (sendasync)
		{
			_tcpSend.Send(data, 0, data.Length, SocketFlags.None, out error);
			_tcpSend.Receive(tcpBuffer, 0, tcpBuffer.Length, SocketFlags.None, out error);
		}
		j = 5;
		if (error == SocketError.Success)
		{
			DateTime time = DateTime.Now;
			HistoryData[] values = new HistoryData[len];
			for (int k = 0; k < len; k++)
			{
				Guid id = Guid.Empty;
				j += 2;
				ITag tag = _server[id];
				byte length = tcpBuffer[j++];
				if (tag != null && length > 0)
				{
					switch (tag.Address.VarType)
					{
					case DataType.BOOL:
						values[k].Value.Boolean = BitConverter.ToBoolean(tcpBuffer, j);
						break;
					case DataType.BYTE:
						values[k].Value.Byte = tcpBuffer[j];
						break;
					case DataType.SBYTE:
						values[k].Value.SByte = (sbyte)tcpBuffer[j];
						break;
					case DataType.INT16:
						values[k].Value.Int16 = BitConverter.ToInt16(tcpBuffer, j);
						break;
					case DataType.UINT16:
						values[k].Value.UInt16 = BitConverter.ToUInt16(tcpBuffer, j);
						break;
					case DataType.INT32:
						values[k].Value.Int32 = BitConverter.ToInt32(tcpBuffer, j);
						break;
					case DataType.UINT32:
						values[k].Value.UInt32 = BitConverter.ToUInt32(tcpBuffer, j);
						break;
					case DataType.FLOAT:
						values[k].Value.Float = BitConverter.ToSingle(tcpBuffer, j);
						break;
					case DataType.STR:
					case DataType.CHARAS:
						if (tag is StringTag strTag2)
						{
							strTag2.String = Encoding.ASCII.GetString(tcpBuffer, j, length).Trim();
						}
						break;
					case DataType.WSTR:
					case DataType.WCHARAS:
						if (tag is StringTag strTag)
						{
							strTag.String = Encoding.Unicode.GetString(tcpBuffer, j, length).Trim();
						}
						break;
					}
					if (values[k].Value != tag.Value)
					{
						tag.Update(values[k].Value, time, QUALITIES.QUALITY_GOOD);
					}
				}
				j += length;
			}
			return values;
		}
		return null;
	}

	public int BatchWrite(SortedDictionary<ITag, object> items, bool isSync = true)
	{
		if (_tcpSend == null || !_tcpSend.Connected)
		{
			return -1;
		}
		List<byte> list = new List<byte>(new byte[2] { 171, 15 });
		list.AddRange(BitConverter.GetBytes((short)items.Count));
		foreach (KeyValuePair<ITag, object> item in items)
		{
			ITag tag = item.Key;
			list.AddRange(tag.ID.ToByteArray());
			DeviceAddress addr = tag.Address;
			if (addr.VarType != DataType.STR)
			{
				list.Add((byte)addr.DataSize);
			}
			switch (addr.VarType)
			{
			case DataType.BOOL:
				list.Add((byte)(Convert.ToBoolean(item.Value) ? 1 : 0));
				break;
			case DataType.BYTE:
				list.Add(Convert.ToByte(item.Value));
				break;
			case DataType.SBYTE:
				list.Add((byte)Convert.ToSByte(item.Value));
				break;
			case DataType.UINT16:
				list.AddRange(BitConverter.GetBytes(Convert.ToUInt16(item.Value)));
				break;
			case DataType.INT16:
				list.AddRange(BitConverter.GetBytes(Convert.ToInt16(item.Value)));
				break;
			case DataType.UINT32:
				list.AddRange(BitConverter.GetBytes(Convert.ToUInt32(item.Value)));
				break;
			case DataType.INT32:
				list.AddRange(BitConverter.GetBytes(Convert.ToInt32(item.Value)));
				break;
			case DataType.FLOAT:
				list.AddRange(BitConverter.GetBytes(Convert.ToSingle(item.Value)));
				break;
			case DataType.STR:
			case DataType.CHARAS:
			{
				byte[] bts2 = Encoding.ASCII.GetBytes(Convert.ToString(item.Value));
				list.Add((byte)bts2.Length);
				list.AddRange(bts2);
				break;
			}
			case DataType.WSTR:
			case DataType.WCHARAS:
			{
				byte[] bts = Encoding.Unicode.GetBytes(Convert.ToString(item.Value));
				list.Add((byte)bts.Length);
				list.AddRange(bts);
				break;
			}
			}
		}
		SocketError error;
		lock (sendasync)
		{
			_tcpSend.Send(list.ToArray(), 0, list.Count, SocketFlags.None, out error);
			_tcpSend.Receive(tcpBuffer, 0, 2, SocketFlags.None, out error);
		}
		if (error == SocketError.Success)
		{
			return tcpBuffer[1];
		}
		return (int)error;
	}

	public IEnumerable<HistoryData> SendHdaRequest(DateTime start, DateTime end)
	{
		yield break;
	}

	public IEnumerable<HistoryData> SendHdaRequest(DateTime start, DateTime end, Guid id)
	{
		yield break;
	}

	public int SendResetRequest()
	{
		if (_tcpSend != null && _tcpSend.Connected)
		{
			IPAddress address = (_tcpSend.LocalEndPoint as IPEndPoint).Address;
			byte[] resetReq = new byte[6] { 171, 34, 0, 0, 0, 0 };
			address.GetAddressBytes().CopyTo(resetReq, 2);
			lock (sendasync)
			{
				SocketError error;
				if (_tcpSend.Connected)
				{
					return _tcpSend.Send(resetReq, 0, resetReq.Length, SocketFlags.None, out error);
				}
			}
		}
		return -1;
	}

	public int SendAlarmRequest(DateTime? start, DateTime? end)
	{
		return -1;
	}

	public ItemData<int> ReadInt32(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<int>(BitConverter.ToInt32(data, 0), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<int>(0, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<uint> ReadUInt32(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<uint>(BitConverter.ToUInt32(data, 0), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<uint>(0u, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<long> ReadInt64(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<long>(BitConverter.ToInt64(data, 0), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<long>(0L, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<ulong> ReadUInt64(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<ulong>(BitConverter.ToUInt64(data, 0), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<ulong>(0uL, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<ushort> ReadUInt16(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<ushort>(BitConverter.ToUInt16(data, 0), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<ushort>(0, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<short> ReadInt16(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<short>(BitConverter.ToInt16(data, 0), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<short>(0, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<byte> ReadByte(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<byte>(data[0], 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<byte>(0, 0L, QUALITIES.QUALITY_BAD);
	}

	public unsafe ItemData<float> ReadFloat(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data == null)
		{
			return new ItemData<float>(0f, 0L, QUALITIES.QUALITY_BAD);
		}
		int value = BitConverter.ToInt32(data, 0);
		return new ItemData<float>(*(float*)(&value), 0L, QUALITIES.QUALITY_GOOD);
	}

	public ItemData<bool> ReadBool(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<bool>(BitConverter.ToBoolean(data, address.Bit), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<bool>(value: false, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<sbyte> ReadSByte(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public ItemData<double> ReadDouble(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public ItemData<string> ReadString(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<string>(Encoding.ASCII.GetString(data, 0, Math.Min((int)address.DataSize, 254)).Trim(default(char)), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<string>(string.Empty, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<string> ReadWString(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public ItemData<string> ReadCharas(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		byte[] data = ReadSingleData(address, source);
		if (data != null)
		{
			return new ItemData<string>(Encoding.ASCII.GetString(data, 0, Math.Min((int)address.DataSize, 254)).Trim(default(char)), 0L, QUALITIES.QUALITY_GOOD);
		}
		return new ItemData<string>(string.Empty, 0L, QUALITIES.QUALITY_BAD);
	}

	public ItemData<string> ReadWCharas(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public ItemData<DateTime> ReadDate(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public ItemData<DateTime> ReadTime(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public ItemData<DateTime> ReadDateTime(DeviceAddress address, DataSource source = DataSource.Cache)
	{
		throw new NotImplementedException();
	}

	public int WriteInt32(DeviceAddress address, int value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteUInt32(DeviceAddress address, uint value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteInt64(DeviceAddress address, long value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteUInt64(DeviceAddress address, ulong value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteUInt16(DeviceAddress address, ushort value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteInt16(DeviceAddress address, short value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteFloat(DeviceAddress address, float value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteBit(DeviceAddress address, bool value)
	{
		return WriteSingleData(address, new byte[1] { (byte)(value ? 1u : 0u) });
	}

	public int WriteBits(DeviceAddress address, byte value)
	{
		return WriteSingleData(address, new byte[1] { value });
	}

	public int WriteByte(DeviceAddress address, byte value)
	{
		return WriteSingleData(address, new byte[1] { value });
	}

	public int WriteSByte(DeviceAddress address, sbyte value)
	{
		return WriteSingleData(address, new byte[1] { (byte)value });
	}

	public int WriteDouble(DeviceAddress address, double value)
	{
		return WriteSingleData(address, BitConverter.GetBytes(value));
	}

	public int WriteString(DeviceAddress address, string value)
	{
		byte[] data = Encoding.Unicode.GetBytes(value);
		return WriteSingleData(address, data);
	}

	public int WriteWString(DeviceAddress address, string value)
	{
		byte[] data = Encoding.Unicode.GetBytes(value);
		return WriteSingleData(address, data);
	}

	public int WriteCharas(DeviceAddress address, string value)
	{
		byte[] data = Encoding.Unicode.GetBytes(value);
		return WriteSingleData(address, data);
	}

	public int WriteWCharas(DeviceAddress address, string value)
	{
		byte[] data = Encoding.Unicode.GetBytes(value);
		return WriteSingleData(address, data);
	}

	public int WriteDate(DeviceAddress address, DateTime value)
	{
		byte[] data = Encoding.Unicode.GetBytes(value.ToString());
		return WriteSingleData(address, data);
	}

	public int WriteTime(DeviceAddress address, DateTime value)
	{
		byte[] data = Encoding.Unicode.GetBytes(value.ToString());
		return WriteSingleData(address, data);
	}

	public int WriteDateTime(DeviceAddress address, DateTime value)
	{
		byte[] data = Encoding.Unicode.GetBytes(value.ToString());
		return WriteSingleData(address, data);
	}

	public void Dispose()
	{
		if (_items != null)
		{
			_items.Clear();
		}
		_items = null;
	}
}
