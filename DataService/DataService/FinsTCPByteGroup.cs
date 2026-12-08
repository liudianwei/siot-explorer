using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SYC.LogToFile;

namespace DataService;

public sealed class FinsTCPByteGroup : PLCGroup
{
	public enum FinsTCPArea
	{
		CIO = 176,
		WR = 177,
		HR = 178,
		AR = 179,
		TIM = 137,
		DM = 130,
		EM = 152,
		EM00 = 80,
		EM01 = 81,
		EM02 = 82,
		EM03 = 83,
		EM04 = 84,
		EM05 = 85,
		EM06 = 86,
		EM07 = 87,
		EM08 = 88,
		EM09 = 89,
		EM0A = 90,
		EM0B = 91,
		EM0C = 92,
		EM0D = 93,
		EM0E = 94,
		EM0F = 95,
		EM10 = 96,
		EM11 = 97,
		EM12 = 98,
		EM13 = 99,
		EM14 = 100,
		EM15 = 101,
		EM16 = 102,
		EM17 = 103,
		EM18 = 104,
		CIO_Bit = 48,
		WR_Bit = 49,
		HR_Bit = 50,
		AR_Bit = 51,
		TIM_Bit = 9,
		DM_Bit = 2,
		EM_Bit = 10,
		EM00_Bit = 32,
		EM01_Bit = 33,
		EM02_Bit = 34,
		EM03_Bit = 35,
		EM04_Bit = 36,
		EM05_Bit = 37,
		EM06_Bit = 38,
		EM07_Bit = 39,
		EM08_Bit = 40,
		EM09_Bit = 41,
		EM0A_Bit = 42,
		EM0B_Bit = 43,
		EM0C_Bit = 44,
		EM0D_Bit = 45,
		EM0E_Bit = 46,
		EM0F_Bit = 47,
		EM10_Bit = 224,
		EM11_Bit = 225,
		EM12_Bit = 226,
		EM13_Bit = 227,
		EM14_Bit = 228,
		EM15_Bit = 229,
		EM16_Bit = 230,
		EM17_Bit = 231,
		EM18_Bit = 232
	}

	private const int maxCount = 995;

	private int CommonByteCount = 2;

	private int TimFlagByteCount = 1;

	public FinsTCPByteGroup(Guid id, string name, int updateRate, bool active, IPLCDriver plcReader)
	{
		_id = id;
		_name = name;
		_updateRate = updateRate;
		_isActive = active;
		_plcReader = plcReader;
		_server = _plcReader.Parent;
		_cacheReader = new FinsTCPCacheReader();
	}

	protected override void UpdatePDUArea()
	{
		if (_items.Count > 0)
		{
			int cacheOffset = 0;
			int startVariableIndex = 0;
			DeviceAddress start = _items[0].Address;
			if (start.Bit < 8)
			{
				start.CacheIndex = (ushort)cacheOffset;
			}
			else
			{
				start.CacheIndex = (ushort)(cacheOffset + 1);
			}
			DeviceAddress end = start;
			int variableCount = 1;
			for (int i = 1; i < _items.Count; i++)
			{
				DeviceAddress address = _items[i].Address;
				int offset = _cacheReader.GetOffset(start, address);
				int byteCount = ((start.Area != 9) ? CommonByteCount : TimFlagByteCount);
				if (offset * byteCount + address.DataSize > _plcReader.PDU)
				{
					int byteTotal = _cacheReader.GetOffset(start, end) * byteCount + end.DataSize;
					if (byteTotal % 2 != 0)
					{
						byteTotal++;
					}
					_rangeList.Add(new PDUArea(start, byteTotal, startVariableIndex, variableCount));
					cacheOffset += byteTotal;
					startVariableIndex = i;
					start = address;
					if (start.Bit < 8)
					{
						start.CacheIndex = (ushort)cacheOffset;
					}
					else
					{
						start.CacheIndex = (ushort)(cacheOffset + 1);
					}
					_items[i].Address = start;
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
					_items[i].Address = address;
					end = address;
					variableCount++;
				}
			}
			int offset2 = _cacheReader.GetOffset(start, end);
			int byteCount_ = ((start.Area != 9) ? CommonByteCount : TimFlagByteCount);
			int byteTotal_ = offset2 * byteCount_ + end.DataSize;
			if (byteTotal_ % 2 != 0)
			{
				byteTotal_++;
			}
			cacheOffset += byteTotal_;
			_rangeList.Add(new PDUArea(start, byteTotal_, startVariableIndex, variableCount));
			_cacheReader.Size = cacheOffset;
		}
		int num = 0;
		foreach (PDUArea range in _rangeList)
		{
			range.Number = num++;
			range.Offset = range.Start.CacheIndex;
			range.Cache = new byte[range.Len];
		}
	}

	protected override void timer_Timer(object par)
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
				byte[] rcvBytes = _plcReader.ReadBytes(area.Start, (ushort)area.Len);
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
				byte[] rcvBytes = _plcReader.ReadBytes(area.Start, (ushort)area.Len);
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
