using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SYC.LogToFile;

namespace DataService;

public sealed class NetBytePLCGroup : PLCGroup
{
	public NetBytePLCGroup(Guid id, string name, int updateRate, bool active, IPLCDriver plcReader)
	{
		_id = id;
		_name = name;
		_updateRate = updateRate;
		_isActive = active;
		_plcReader = plcReader;
		_server = _plcReader.Parent;
		_cacheReader = new NetByteCacheReader();
	}

	protected override void UpdatePDUArea()
	{
		base.UpdatePDUArea();
		int offset = 0;
		int num = 0;
		foreach (PDUArea area in _rangeList)
		{
			area.Number = num++;
			area.Offset = offset;
			area.Cache = new byte[area.Len];
			offset += area.Len;
		}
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

	protected void FirstPoll()
	{
		int errorNum = 0;
		for (int i = 0; i < _rangeList.Count; i++)
		{
			try
			{
				PDUArea area = _rangeList[i];
				byte[] rcvBytes = _plcReader.ReadBytes(area.Start, (ushort)area.Len);
				if (rcvBytes == null)
				{
					if (!_plcReader.IsClosed)
					{
						_plcReader.IsClosed = true;
						if (IsLogAll)
						{
							SYCLog.Error($"设备【{Name}】读取PLC数值出错！区{GetArea(area.Start.Area)} DB块{area.Start.DBNumber} 起始地址{area.Start.Start} 长度{area.Len}");
						}
					}
					area.LastError = true;
					errorNum++;
					if (errorNum == _rangeList.Count)
					{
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
				if (!_plcReader.IsClosed)
				{
					_plcReader.IsClosed = true;
					if (IsLogAll)
					{
						SYCLog.Error($"设备【{Name}】读取PLC数值出错！区{GetArea(_rangeList[i].Start.Area)} DB块{_rangeList[i].Start.DBNumber} 起始地址{_rangeList[i].Start.Start} 长度{_rangeList[i].Len}", exception);
					}
				}
				errorNum++;
			}
		}
	}

	protected void OncePoll()
	{
		int errorNum = 0;
		for (int i = 0; i < _rangeList.Count; i++)
		{
			try
			{
				PDUArea area = _rangeList[i];
				byte[] rcvBytes = _plcReader.ReadBytes(area.Start, (ushort)area.Len);
				if (rcvBytes == null)
				{
					if (!_plcReader.IsClosed)
					{
						_plcReader.IsClosed = true;
						if (IsLogAll)
						{
							SYCLog.Error($"设备【{Name}】读取PLC数值出错！区{GetArea(area.Start.Area)} DB块{area.Start.DBNumber} 起始地址{area.Start.Start} 长度{area.Len}");
						}
					}
					area.LastError = true;
					errorNum++;
					if (errorNum == _rangeList.Count)
					{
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
				if (!_plcReader.IsClosed)
				{
					_plcReader.IsClosed = true;
					if (IsLogAll)
					{
						SYCLog.Error($"设备【{Name}】读取PLC数值出错！区{GetArea(_rangeList[i].Start.Area)} DB块{_rangeList[i].Start.DBNumber} 起始地址{_rangeList[i].Start.Start} 长度{_rangeList[i].Len}", exception);
					}
				}
				errorNum++;
			}
		}
	}

	protected void FirstCompare()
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

	protected void OnceCompare()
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
						try
						{
							_ = data[iByte2];
							_ = cache[iByte];
						}
						catch (Exception exception)
						{
							SYCLog.Error(Name + "设备：读取BOOL数值异常！地址值：" + _items[index2].PLCAddress, exception);
						}
						int tmp = data[iByte2] ^ cache[iByte];
						DeviceAddress next = addr;
						if (tmp != 0)
						{
							while (addr.Start == next.Start)
							{
								if ((tmp & (1 << (int)next.Bit)) > 0)
								{
									changeList2.Add(index2);
								}
								if (++index2 >= count2)
								{
									break;
								}
								next = _items[index2].Address;
							}
						}
						else
						{
							while (addr.Start == next.Start && ++index2 < count2)
							{
								next = _items[index2].Address;
							}
						}
						continue;
					}
					ushort size = addr.DataSize;
					for (int j = 0; j < size; j++)
					{
						if (iByte2 + j < data.Length && data[iByte2 + j] != cache[iByte + j])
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
			catch (Exception exception2)
			{
				if (IsLogAll)
				{
					SYCLog.Error(Name + "设备：读取PLC数值出错！起始地址" + area.Start.Start + "地址长度" + area.Len, exception2);
				}
			}
		}
	}

	private string GetArea(int area)
	{
		return area switch
		{
			129 => "I", 
			130 => "Q", 
			131 => "M", 
			132 => "DB", 
			_ => "", 
		};
	}
}
