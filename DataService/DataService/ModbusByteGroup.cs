using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SYC.LogToFile;

namespace DataService;

public sealed class ModbusByteGroup : PLCGroup
{
	private const int max = 1920;

	public ModbusByteGroup(Guid id, string name, int updateRate, bool active, IPLCDriver plcReader)
	{
		_id = id;
		_name = name;
		_updateRate = updateRate;
		_isActive = active;
		_plcReader = plcReader;
		_server = _plcReader.Parent;
		_cacheReader = new ModbusCacheReader();
	}

	protected override void UpdatePDUArea()
	{
		if (_items.Count > 0)
		{
			List<RegisterHelper> bitList = new List<RegisterHelper>();
			List<RegisterHelper> wordList = new List<RegisterHelper>();
			for (int i = 0; i < _items.Count; i++)
			{
				DeviceAddress address = _items[i].Address;
				if (address.VarType == DataType.BOOL && (address.DBNumber == 0 || address.DBNumber == 1))
				{
					bitList.Add(new RegisterHelper
					{
						Tag = _items[i],
						OldIndex = i
					});
				}
				else
				{
					wordList.Add(new RegisterHelper
					{
						Tag = _items[i],
						OldIndex = i
					});
				}
			}
			int cacheOffset = 0;
			UpdateBitPDUArea(bitList, ref cacheOffset);
			UpdateWordPDUArea(wordList, ref cacheOffset);
			_cacheReader.Size = cacheOffset;
		}
		int offset = 0;
		int num = 0;
		foreach (PDUArea area in _rangeList)
		{
			area.Number = num++;
			area.Offset = offset;
			area.Cache = new byte[area.Len];
			if (area.Start.DBNumber == 0 || area.Start.DBNumber == 1)
			{
				area.Command = _plcReader.GetReadBytesCommand(area.Start, (ushort)area.BitCount);
			}
			else
			{
				area.Command = _plcReader.GetReadBytesCommand(area.Start, (ushort)area.Len);
			}
			offset += area.Len;
		}
	}

	private void UpdateBitPDUArea(List<RegisterHelper> list, ref int cacheOffset)
	{
		if (list.Count <= 0)
		{
			return;
		}
		int startVariableIndex = list[0].OldIndex;
		DeviceAddress start = list[0].Tag.Address;
		start.CacheIndex = (ushort)cacheOffset;
		start.Bit = 0;
		_items[list[0].OldIndex].Address = start;
		DeviceAddress end = start;
		int variableCount = 1;
		for (int i = 1; i < list.Count; i++)
		{
			DeviceAddress address = list[i].Tag.Address;
			int offset = _cacheReader.GetOffset(start, address);
			if (offset >= 1920)
			{
				int bitTotal = end.Start - start.Start + 1;
				int byteTotal = ((bitTotal % 8 != 0) ? (bitTotal / 8 + 1) : (bitTotal / 8));
				PDUArea pdu = new PDUArea(start, byteTotal, startVariableIndex, variableCount);
				pdu.BitCount = bitTotal;
				_rangeList.Add(pdu);
				cacheOffset += byteTotal;
				startVariableIndex = list[i].OldIndex;
				start = address;
				start.CacheIndex = (ushort)cacheOffset;
				start.Bit = 0;
				_items[list[i].OldIndex].Address = start;
				end = start;
				variableCount = 1;
			}
			else
			{
				address.CacheIndex = (ushort)(offset / 8 + cacheOffset);
				address.Bit = (byte)(offset % 8);
				_items[list[i].OldIndex].Address = address;
				end = address;
				variableCount++;
			}
		}
		int bitTotal_ = end.Start - start.Start + 1;
		int byteTotal_ = ((bitTotal_ % 8 != 0) ? (bitTotal_ / 8 + 1) : (bitTotal_ / 8));
		PDUArea pdu_ = new PDUArea(start, byteTotal_, startVariableIndex, variableCount);
		pdu_.BitCount = bitTotal_;
		_rangeList.Add(pdu_);
		cacheOffset += byteTotal_;
	}

	private void UpdateWordPDUArea(List<RegisterHelper> list, ref int cacheOffset)
	{
		if (list.Count <= 0)
		{
			return;
		}
		int byteCount = _cacheReader.ByteCount;
		int startVariableIndex = list[0].OldIndex;
		DeviceAddress start = list[0].Tag.Address;
		if (start.Bit < 8)
		{
			start.CacheIndex = (ushort)cacheOffset;
		}
		else
		{
			start.CacheIndex = (ushort)(cacheOffset + 1);
		}
		_items[list[0].OldIndex].Address = start;
		DeviceAddress end = start;
		int variableCount = 1;
		for (int i = 1; i < list.Count; i++)
		{
			DeviceAddress address = list[i].Tag.Address;
			int offset = _cacheReader.GetOffset(start, address);
			if (offset * byteCount + address.DataSize > _plcReader.PDU)
			{
				int byteTotal = _cacheReader.GetOffset(start, end) * byteCount + end.DataSize;
				if (byteTotal % 2 != 0)
				{
					byteTotal++;
				}
				_rangeList.Add(new PDUArea(start, byteTotal, startVariableIndex, variableCount));
				cacheOffset += byteTotal;
				startVariableIndex = list[i].OldIndex;
				start = address;
				if (start.Bit < 8)
				{
					start.CacheIndex = (ushort)cacheOffset;
				}
				else
				{
					start.CacheIndex = (ushort)(cacheOffset + 1);
				}
				_items[list[i].OldIndex].Address = start;
				end = start;
				variableCount = 1;
			}
			else
			{
				if (address.Bit < 8)
				{
					address.CacheIndex = (ushort)(cacheOffset + offset * byteCount);
				}
				else
				{
					address.CacheIndex = (ushort)(cacheOffset + offset * byteCount + 1);
				}
				_items[list[i].OldIndex].Address = address;
				end = address;
				variableCount++;
			}
		}
		int byteTotal_ = _cacheReader.GetOffset(start, end) * byteCount + end.DataSize;
		if (byteTotal_ % 2 != 0)
		{
			byteTotal_++;
		}
		cacheOffset += byteTotal_;
		_rangeList.Add(new PDUArea(start, byteTotal_, startVariableIndex, variableCount));
	}

	protected override void timer_Timer(object para)
	{
		if (_rangeList.Count == 0)
		{
			SYCLog.InfoFormatted("设备【{0}】不进行第一次轮询！", Name);
			return;
		}
		FirstPoll();
		Task.Factory.StartNew(() =>
		{
			FirstCompare();
			Thread.Sleep(1);
			while (true)
			{
				OnceCompare();
				Thread.Sleep(1);
			}
		});
		while (true)
		{
			OncePoll();
			Thread.Sleep(ScanPeriod);
		}
	}

	private void FirstPoll()
	{
		int errorNum = 0;
		for (int i = 0; i < _rangeList.Count; i++)
		{
			try
			{
				PDUArea area = _rangeList[i];
				byte[] rcvBytes = _plcReader.ReadBytes(area.Start, (ushort)area.Len, area.Command);
				if (rcvBytes == null || rcvBytes.Length == 0)
				{
					if (IsLogAll)
					{
						SYCLog.Error($"设备【{Name}】读取PLC数值出错！起始地址{area.Start.Start} 长度{area.Len}");
					}
					area.LastError = true;
					errorNum++;
					if (errorNum == _rangeList.Count)
					{
						if (!_plcReader.IsClosed)
						{
							_plcReader.IsClosed = true;
						}
						Thread.Sleep(2000);
					}
				}
				else
				{
					area.Reconnect = true;
					area.UpdateTime = DateTime.Now;
					Array.Copy(rcvBytes, area.Cache, rcvBytes.Length);
				}
			}
			catch (Exception exception)
			{
				if (IsLogAll)
				{
					SYCLog.Error($"设备【{Name}】读取PLC数值出错！起始地址{_rangeList[i].Start.Start} 长度{_rangeList[i].Len}", exception);
				}
				errorNum++;
				if (errorNum == _rangeList.Count)
				{
					if (!_plcReader.IsClosed)
					{
						_plcReader.IsClosed = true;
					}
					Thread.Sleep(2000);
				}
			}
		}
	}

	private void OncePoll()
	{
		int errorNum = 0;
		for (int i = 0; i < _rangeList.Count; i++)
		{
			try
			{
				PDUArea area = _rangeList[i];
				byte[] rcvBytes = _plcReader.ReadBytes(area.Start, (ushort)area.Len, area.Command);
				if (rcvBytes == null || rcvBytes.Length == 0)
				{
					if (IsLogAll)
					{
						SYCLog.Error($"设备【{Name}】读取PLC数值出错！起始地址{area.Start.Start} 长度{area.Len}");
					}
					area.LastError = true;
					errorNum++;
					if (errorNum == _rangeList.Count)
					{
						if (!_plcReader.IsClosed)
						{
							_plcReader.IsClosed = true;
						}
						Thread.Sleep(2000);
					}
					continue;
				}
				lock (area.LockCache)
				{
					if (area.LastError)
					{
						area.LastError = false;
						area.Reconnect = true;
						area.UpdateTime = DateTime.Now;
						Array.Copy(rcvBytes, area.Cache, rcvBytes.Length);
					}
					else if (!area.Cache.SequenceEqual(rcvBytes))
					{
						area.IsChange = true;
						area.UpdateTime = DateTime.Now;
						Array.Copy(rcvBytes, area.Cache, rcvBytes.Length);
					}
				}
			}
			catch (Exception exception)
			{
				if (IsLogAll)
				{
					SYCLog.Error($"设备【{Name}】读取PLC数值出错！起始地址{_rangeList[i].Start.Start} 长度{_rangeList[i].Len}", exception);
				}
				errorNum++;
				if (errorNum == _rangeList.Count)
				{
					if (!_plcReader.IsClosed)
					{
						_plcReader.IsClosed = true;
					}
					Thread.Sleep(2000);
				}
			}
		}
	}

	private void FirstCompare()
	{
		byte[] cache = (byte[])_cacheReader.Cache;
		foreach (PDUArea area in _rangeList)
		{
			byte[] data;
			lock (area.LockCache)
			{
				if (!area.Reconnect)
				{
					continue;
				}
				data = new byte[area.Cache.Length];
				Array.Copy(area.Cache, data, data.Length);
				area.Reconnect = false;
				goto IL_007e;
			}
			IL_007e:
			try
			{
				List<int> changeList = new List<int>();
				int offset = area.Offset;
				int index = area.StartIndex;
				for (int count = index + area.Count; index < count; index++)
				{
					changeList.Add(index);
				}
				for (int j = 0; j < data.Length; j++)
				{
					cache[j + offset] = data[j];
				}
				Update(changeList, area.UpdateTime);
			}
			catch (Exception exception)
			{
				SYCLog.Error("第一次比较出错", exception);
			}
		}
	}

	private void OnceCompare()
	{
		byte[] cache = (byte[])_cacheReader.Cache;
		foreach (PDUArea area in _rangeList)
		{
			byte[] data;
			bool reconnect;
			DateTime updateTime;
			lock (area.LockCache)
			{
				if (!area.IsChange && !area.Reconnect)
				{
					continue;
				}
				data = new byte[area.Cache.Length];
				Array.Copy(area.Cache, data, data.Length);
				reconnect = area.Reconnect;
				updateTime = area.UpdateTime;
				area.IsChange = false;
				area.Reconnect = false;
				goto IL_009d;
			}
			IL_009d:
			try
			{
				if (reconnect)
				{
					List<int> changeList = new List<int>();
					int offset = area.Offset;
					int index = area.StartIndex;
					for (int count = index + area.Count; index < count; index++)
					{
						changeList.Add(index);
					}
					for (int i = 0; i < data.Length; i++)
					{
						cache[i + offset] = data[i];
					}
					Update(changeList, updateTime);
					continue;
				}
				List<int> changeList2 = new List<int>();
				int offset2 = area.Offset;
				int index2 = area.StartIndex;
				int count2 = index2 + area.Count;
				while (index2 < count2)
				{
					DeviceAddress addr = _items[index2].Address;
					int iByte = addr.CacheIndex;
					int iByte2 = iByte - offset2;
					if (addr.VarType == DataType.BOOL)
					{
						int tmp = data[iByte2] ^ cache[iByte];
						if (tmp != 0)
						{
							byte bit = (byte)((addr.Bit < 8) ? addr.Bit : (addr.Bit - 8));
							if ((tmp & (1 << (int)bit)) > 0)
							{
								changeList2.Add(index2);
							}
						}
						index2++;
						continue;
					}
					int datasize = ((addr.DataSize % 2 != 0) ? (addr.DataSize + 1) : addr.DataSize);
					for (int j = 0; j < datasize && iByte2 + j < data.Length && iByte + j < cache.Length; j++)
					{
						if (data[iByte2 + j] != cache[iByte + j])
						{
							changeList2.Add(index2);
							break;
						}
					}
					index2++;
				}
				for (int k = 0; k < data.Length; k++)
				{
					cache[k + offset2] = data[k];
				}
				if (changeList2.Count > 0)
				{
					Update(changeList2, updateTime);
				}
			}
			catch (Exception exception)
			{
				if (IsLogAll)
				{
					SYCLog.Error(Name + "设备：读取PLC数值出错！起始地址" + area.Start.Start + "地址长度" + area.Len, exception);
				}
			}
		}
	}
}
