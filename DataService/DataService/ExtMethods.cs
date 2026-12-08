using System;
using System.Collections.Generic;
using System.Text;

namespace DataService;

public static class ExtMethods
{
	public static string GetExceptionMsg(this Exception e)
	{
		string err = string.Empty;
		for (Exception exp = e; exp != null; exp = exp.InnerException)
		{
			err += $"\n {exp.Message}";
		}
		return err + $"\n {e.StackTrace}";
	}

	public static bool ModifyItemName(this ITag tag, string name)
	{
		IDataServer server = tag.Parent.Server;
		lock (server.SyncRoot)
		{
			int index = server.GetItemProperties(tag.ID);
			if (index < 0)
			{
				return false;
			}
			TagMetaData meta = server.MetaDataList[index];
			if (meta.Name == name)
			{
				return true;
			}
			server.MetaDataList[index] = new TagMetaData(meta.ID, meta.GroupID, name, meta.Address, meta.DataType, meta.Size, meta.Archive, meta.Maximum, meta.Minimum, meta.Cycle);
			server.RemoveItemIndex(meta.Name);
			server.AddItemIndex(name, tag);
			return true;
		}
	}

	public static SubCondition FindSubConditon(this IAlarmServer server, string sourceName, SubAlarmType alarmType)
	{
		IList<ICondition> conds = server.QueryConditions(sourceName);
		if (conds == null)
		{
			return SubCondition.Empty;
		}
		foreach (ICondition item in conds)
		{
			SubCondition sub = item.FindSubConditon(alarmType);
			if (sub.SubAlarmType == alarmType)
			{
				return sub;
			}
		}
		return SubCondition.Empty;
	}

	public static SubCondition FindSubConditon(this ICondition cond, SubAlarmType alarmType)
	{
		IList<SubCondition> subs = cond.SubConditions;
		if (subs != null && subs.Count > 0)
		{
			foreach (SubCondition sub in subs)
			{
				if (sub.SubAlarmType == alarmType)
				{
					return sub;
				}
			}
		}
		return SubCondition.Empty;
	}

	public static bool HasScaling(this IDataServer server, string tagName)
	{
		ITag tag = server[tagName];
		if (tag == null)
		{
			return false;
		}
		return server.GetScaleByID(tag.ID) >= 0;
	}

	public static bool HasAlarm(this IDataServer dserver, string sourceName)
	{
		if (!(dserver is IAlarmServer server))
		{
			return false;
		}
		if (server.ConditionList is List<ICondition> { Count: not 0 } conds)
		{
			return conds.BinarySearch(new DigitAlarm(0, sourceName)) >= 0;
		}
		return false;
	}

	public static bool HasSubCondition(this IDataServer dserver, string sourceName, SubAlarmType alarmType)
	{
		if (!(dserver is IAlarmServer server))
		{
			return false;
		}
		IList<ICondition> conds = server.QueryConditions(sourceName);
		if (conds == null)
		{
			return false;
		}
		foreach (ICondition item in conds)
		{
			IList<SubCondition> subs = item.SubConditions;
			if (subs == null || subs.Count <= 0)
			{
				continue;
			}
			foreach (SubCondition item2 in subs)
			{
				if (item2.SubAlarmType == alarmType)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static ItemData<object> ReadValueEx(this IReaderWriter reader, DeviceAddress address)
	{
		switch (address.VarType)
		{
		case DataType.BOOL:
		{
			ItemData<bool> bit = reader.ReadBit(address);
			return new ItemData<object>(bit.Value, bit.TimeStamp, bit.Quality);
		}
		case DataType.BYTE:
		{
			ItemData<byte> bt = reader.ReadByte(address);
			return new ItemData<object>(bt.Value, bt.TimeStamp, bt.Quality);
		}
		case DataType.UINT16:
		{
			ItemData<ushort> ush = reader.ReadUInt16(address);
			return new ItemData<object>(ush.Value, ush.TimeStamp, ush.Quality);
		}
		case DataType.INT16:
		{
			ItemData<short> sh = reader.ReadInt16(address);
			return new ItemData<object>(sh.Value, sh.TimeStamp, sh.Quality);
		}
		case DataType.UINT32:
		{
			ItemData<uint> dw = reader.ReadUInt32(address);
			return new ItemData<object>(dw.Value, dw.TimeStamp, dw.Quality);
		}
		case DataType.INT32:
		{
			ItemData<int> it = reader.ReadInt32(address);
			return new ItemData<object>(it.Value, it.TimeStamp, it.Quality);
		}
		case DataType.FLOAT:
		{
			ItemData<float> fl = reader.ReadFloat(address);
			return new ItemData<object>(fl.Value, fl.TimeStamp, fl.Quality);
		}
		case DataType.STR:
		{
			ItemData<string> str = reader.ReadString(address, address.DataSize);
			return new ItemData<object>(str.Value, str.TimeStamp, str.Quality);
		}
		default:
			return new ItemData<object>(null, 0L, QUALITIES.QUALITY_BAD);
		}
	}

	public static int WriteValueEx(this IReaderWriter writer, DeviceAddress address, object value)
	{
		return address.VarType switch
		{
			DataType.BOOL => writer.WriteBit(address, Convert.ToBoolean(value)), 
			DataType.BYTE => writer.WriteByte(address, Convert.ToByte(value)), 
			DataType.UINT16 => writer.WriteUInt16(address, Convert.ToUInt16(value)), 
			DataType.INT16 => writer.WriteInt16(address, Convert.ToInt16(value)), 
			DataType.UINT32 => writer.WriteUInt32(address, Convert.ToUInt32(value)), 
			DataType.INT32 => writer.WriteInt32(address, Convert.ToInt32(value)), 
			DataType.FLOAT => writer.WriteFloat(address, Convert.ToSingle(value)), 
			DataType.STR => writer.WriteString(address, value.ToString()), 
			_ => -1, 
		};
	}

	public static int BatchWrite(IDictionary<ITag, object> items)
	{
		int rev = 0;
		foreach (KeyValuePair<ITag, object> tag in items)
		{
			if (tag.Key.Write(tag.Value) < 0)
			{
				rev = -1;
			}
		}
		return rev;
	}

	public static List<PDUArea> AssignFromPDU(this ICache cacheReader, int PDU, params DeviceAddress[] addrsArr)
	{
		List<PDUArea> rangeList = new List<PDUArea>();
		int count = addrsArr.Length;
		if (count > 0)
		{
			DeviceAddress start = addrsArr[0];
			start.Bit = 0;
			int bitCount = cacheReader.ByteCount;
			if (count > 1)
			{
				int cacheLength = 0;
				int cacheIndexStart = 0;
				int startIndex = 0;
				DeviceAddress segmentStart = start;
				int j = 1;
				int i = 1;
				while (i < count)
				{
					DeviceAddress tagAddress = addrsArr[i];
					int offset1 = cacheReader.GetOffset(tagAddress, segmentStart);
					if (offset1 > PDU / cacheReader.ByteCount)
					{
						DeviceAddress segmentEnd = addrsArr[i - 1];
						int len = cacheReader.GetOffset(segmentEnd, segmentStart);
						len += ((segmentEnd.DataSize <= bitCount) ? 1 : (segmentEnd.DataSize / bitCount));
						tagAddress.CacheIndex = (ushort)(cacheIndexStart + len);
						addrsArr[i] = tagAddress;
						rangeList.Add(new PDUArea(segmentStart, len, startIndex, j));
						startIndex += j;
						j = 0;
						cacheLength += len;
						cacheIndexStart = cacheLength;
						segmentStart = tagAddress;
					}
					else
					{
						tagAddress.CacheIndex = (ushort)(cacheIndexStart + offset1);
						addrsArr[i] = tagAddress;
					}
					if (i == count - 1)
					{
						DeviceAddress segmentEnd = addrsArr[i];
						int segmentLength = cacheReader.GetOffset(segmentEnd, segmentStart);
						if (segmentLength > PDU / cacheReader.ByteCount)
						{
							segmentEnd = addrsArr[i - 1];
							segmentLength = ((segmentEnd.DataSize <= bitCount) ? 1 : (segmentEnd.DataSize / bitCount));
						}
						tagAddress.CacheIndex = (ushort)(cacheIndexStart + segmentLength);
						addrsArr[i] = tagAddress;
						segmentLength += ((segmentEnd.DataSize <= bitCount) ? 1 : (segmentEnd.DataSize / bitCount));
						rangeList.Add(new PDUArea(segmentStart, segmentLength, startIndex, j + 1));
						cacheLength += segmentLength;
					}
					i++;
					j++;
				}
				cacheReader.Size = cacheLength;
			}
			else
			{
				cacheReader.Size = ((start.DataSize <= bitCount) ? 1 : (start.DataSize / bitCount));
			}
		}
		return rangeList;
	}

	public static ItemData<Storage>[] PLCReadMultiple(this IPLCDriver plc, ICache cache, DeviceAddress[] addrsArr)
	{
		if (addrsArr == null || cache == null || addrsArr.Length == 0)
		{
			return null;
		}
		int len = addrsArr.Length;
		ItemData<Storage>[] items = new ItemData<Storage>[len];
		int offset = 0;
		long now = DateTime.Now.ToFileTime();
		foreach (PDUArea area in cache.AssignFromPDU(plc.PDU, addrsArr))
		{
			byte[] rcvBytes = plc.ReadBytes(area.Start, (ushort)area.Len);
			Buffer.BlockCopy(rcvBytes, 0, cache.Cache, offset, rcvBytes.Length);
			offset += rcvBytes.Length / cache.ByteCount;
		}
		for (int i = 0; i < len; i++)
		{
			switch (addrsArr[i].VarType)
			{
			case DataType.BOOL:
				items[i].Value.Boolean = cache.ReadBit(addrsArr[i]).Value;
				break;
			case DataType.BYTE:
				items[i].Value.Byte = cache.ReadByte(addrsArr[i]).Value;
				break;
			case DataType.UINT16:
				items[i].Value.UInt16 = cache.ReadUInt16(addrsArr[i]).Value;
				break;
			case DataType.INT16:
				items[i].Value.Int16 = cache.ReadInt16(addrsArr[i]).Value;
				break;
			case DataType.UINT32:
				items[i].Value.UInt32 = cache.ReadUInt32(addrsArr[i]).Value;
				break;
			case DataType.INT32:
				items[i].Value.Int32 = cache.ReadInt32(addrsArr[i]).Value;
				break;
			case DataType.FLOAT:
				items[i].Value.Float = cache.ReadFloat(addrsArr[i]).Value;
				break;
			case DataType.STR:
				cache.ReadString(addrsArr[i], addrsArr[i].DataSize);
				break;
			}
			items[i].Quality = QUALITIES.QUALITY_GOOD;
			items[i].TimeStamp = now;
		}
		return items;
	}

	public static int PLCWriteMultiple(this IPLCDriver plc, ICache cache, DeviceAddress[] addrArr, object[] buffer, int limit)
	{
		if (cache == null || addrArr == null || buffer == null || addrArr.Length != buffer.Length)
		{
			return -1;
		}
		if (addrArr.Length == 1)
		{
			return plc.WriteValue(addrArr[0], buffer[0]);
		}
		lock (plc)
		{
			List<PDUArea> list = cache.AssignFromPDU(plc.PDU, addrArr);
			int offset = 0;
			foreach (PDUArea area in list)
			{
				byte[] rcvBytes = plc.ReadBytes(area.Start, (ushort)area.Len);
				if (rcvBytes == null)
				{
					return -1;
				}
				Buffer.BlockCopy(rcvBytes, 0, cache.Cache, offset, rcvBytes.Length);
				offset += rcvBytes.Length / cache.ByteCount;
			}
			DeviceAddress start = addrArr[0];
			int startIndex = 0;
			for (int endIndex = 0; endIndex < addrArr.Length; endIndex++)
			{
				if (start.Area != addrArr[endIndex].Area || start.DBNumber != addrArr[endIndex].DBNumber || endIndex - startIndex >= limit)
				{
					for (int i = startIndex; i < endIndex; i++)
					{
						cache.WriteValue(addrArr[i], buffer[i]);
					}
					int c1 = start.CacheIndex;
					int c2 = addrArr[endIndex - 1].CacheIndex;
					byte[] bytes = new byte[cache.ByteCount * (c2 - c1 + 1)];
					Buffer.BlockCopy(cache.Cache, c1, bytes, 0, bytes.Length);
					if (plc.WriteBytes(start, bytes) < 0)
					{
						return -1;
					}
					start = addrArr[endIndex];
					startIndex = endIndex;
				}
			}
		}
		return 0;
	}

	public static string RightFrom(this string text, int index)
	{
		return text.Substring(index + 1, text.Length - index - 1);
	}

	public static string Right(this string text, int length)
	{
		return text.Substring(text.Length - length, length);
	}

	public static DateTime ToDateTime(this long filetime)
	{
		if (filetime != 0L)
		{
			return DateTime.FromFileTime(filetime);
		}
		return DateTime.Now;
	}

	public static Type ToType(this DataType dataType)
	{
		return dataType switch
		{
			DataType.BOOL => typeof(bool), 
			DataType.BYTE => typeof(byte), 
			DataType.UINT16 => typeof(ushort), 
			DataType.INT16 => typeof(short), 
			DataType.INT32 => typeof(int), 
			DataType.UINT32 => typeof(uint), 
			DataType.FLOAT => typeof(float), 
			DataType.STR => typeof(string), 
			_ => typeof(object), 
		};
	}

	public static string ToFormatString(this int num, int len)
	{
		string str = num.ToString();
		int off = len - str.Length;
		if (off <= 0)
		{
			return str;
		}
		return new string('0', off) + str;
	}

	public static bool IsEquals(this byte[] b1, byte[] b2)
	{
		if (b1 == null || b2 == null)
		{
			return false;
		}
		if (b1.Length != b2.Length)
		{
			return false;
		}
		for (int i = 0; i < b1.Length; i++)
		{
			if (b1[i] != b2[i])
			{
				return false;
			}
		}
		return true;
	}

	public static string ConvertToString(this byte[] bits)
	{
		char[] chars = new char[bits.Length];
		for (int i = 0; i < bits.Length; i++)
		{
			chars[i] = (char)bits[i];
		}
		return new string(chars);
	}

	public static byte[] ConvertToArray(this string bits)
	{
		char[] chars = bits.ToCharArray();
		byte[] arr = new byte[chars.Length];
		for (int i = 0; i < chars.Length; i++)
		{
			arr[i] = (byte)chars[i];
		}
		return arr;
	}

	public static int BitSwap(this byte bit)
	{
		if (bit >= 8)
		{
			return bit - 8;
		}
		return bit + 8;
	}

	[Obsolete]
	public static Storage ToStorage(this ITag tag, object obj)
	{
		Storage value = Storage.Empty;
		string str = obj as string;
		switch (tag.Address.VarType)
		{
		case DataType.BOOL:
			value.Boolean = str switch
			{
				"1" => true, 
				"0" => false, 
				null => Convert.ToBoolean(obj), 
				_ => bool.Parse(str), 
			};
			break;
		case DataType.BYTE:
			value.Byte = Convert.ToByte(obj);
			break;
		case DataType.UINT16:
			value.UInt16 = Convert.ToUInt16(obj);
			break;
		case DataType.INT16:
			value.Int16 = Convert.ToInt16(obj);
			break;
		case DataType.UINT32:
			value.UInt32 = Convert.ToUInt32(obj);
			break;
		case DataType.INT32:
			value.Int32 = Convert.ToInt32(obj);
			break;
		case DataType.FLOAT:
			value.Float = Convert.ToSingle(obj);
			break;
		}
		return value;
	}

	public static byte[] ToByteArray(this ITag tag)
	{
		return tag.Address.VarType switch
		{
			DataType.BOOL => new byte[1] { (byte)(tag.Value.Boolean ? 1 : 0) }, 
			DataType.BYTE => new byte[1] { tag.Value.Byte }, 
			DataType.SBYTE => BitConverter.GetBytes(tag.Value.SByte), 
			DataType.INT16 => BitConverter.GetBytes(tag.Value.Int16), 
			DataType.UINT16 => BitConverter.GetBytes(tag.Value.UInt16), 
			DataType.INT32 => BitConverter.GetBytes(tag.Value.Int32), 
			DataType.UINT32 => BitConverter.GetBytes(tag.Value.UInt32), 
			DataType.INT64 => BitConverter.GetBytes(tag.Value.Int64), 
			DataType.UINT64 => BitConverter.GetBytes(tag.Value.UInt64), 
			DataType.FLOAT => BitConverter.GetBytes(tag.Value.Float), 
			DataType.DOUBLE => BitConverter.GetBytes(tag.Value.Double), 
			DataType.STR => Encoding.ASCII.GetBytes(tag.ToString()), 
			_ => new byte[0], 
		};
	}

	public static byte[] ToByteArray(this ITag tag, Storage value)
	{
		switch (tag.Address.VarType)
		{
		case DataType.BOOL:
			return new byte[1] { (byte)(value.Boolean ? 1 : 0) };
		case DataType.SBYTE:
			return new byte[1] { (byte)value.SByte };
		case DataType.BYTE:
			return new byte[1] { value.Byte };
		case DataType.INT16:
			return BitConverter.GetBytes(value.Int16);
		case DataType.UINT16:
			return BitConverter.GetBytes(value.UInt16);
		case DataType.INT32:
			return BitConverter.GetBytes(value.Int32);
		case DataType.UINT32:
			return BitConverter.GetBytes(value.UInt32);
		case DataType.FLOAT:
			return BitConverter.GetBytes(value.Float);
		case DataType.STR:
			return Encoding.ASCII.GetBytes(tag.ToString());
		case DataType.WSTR:
			return Encoding.Unicode.GetBytes(tag.ToString());
		case DataType.CHARAS:
			return Encoding.ASCII.GetBytes(tag.ToString());
		case DataType.WCHARAS:
			return Encoding.Unicode.GetBytes(tag.ToString());
		case DataType.DATE:
		case DataType.DATETIME:
		case DataType.TIME:
			return BitConverter.GetBytes(value.DateTime.Ticks);
		case DataType.TIMER:
			return BitConverter.GetBytes(value.UInt32);
		default:
			return new byte[0];
		}
	}

	public static object GetValue(this ITag tag, Storage value)
	{
		switch (tag.Address.VarType)
		{
		case DataType.BOOL:
			return value.Boolean;
		case DataType.BYTE:
			return value.Byte;
		case DataType.SBYTE:
			return value.SByte;
		case DataType.INT16:
			return value.Int16;
		case DataType.UINT16:
			return value.UInt16;
		case DataType.INT32:
			return value.Int32;
		case DataType.UINT32:
			return value.UInt32;
		case DataType.FLOAT:
			return value.Float;
		case DataType.DOUBLE:
			return value.Double;
		case DataType.STR:
		case DataType.WSTR:
		case DataType.CHARAS:
		case DataType.WCHARAS:
			return tag.ToString();
		case DataType.DATE:
		case DataType.DATETIME:
		case DataType.TIME:
			return value.DateTime;
		case DataType.TIMER:
			return value.UInt32;
		default:
			return null;
		}
	}

	public static float ValueToScale(this ITag tag, float value)
	{
		IDataServer srv = tag.Parent.Server;
		int ind = srv.GetScaleByID(tag.ID);
		Scaling meta = ((ind < 0) ? Scaling.Empty : srv.ScalingList[ind]);
		if (meta.ScaleType == ScaleType.None)
		{
			return value;
		}
		double temp = (value - meta.EULo) / (meta.EUHi - meta.EULo);
		if (meta.ScaleType == ScaleType.SquareRoot)
		{
			temp *= temp;
		}
		return (meta.RawHi - meta.RawLo) * (float)temp + meta.RawLo;
	}

	public static float ScaleToValue(this ITag tag, Storage value)
	{
		DataType type = tag.Address.VarType;
		if (type == DataType.BOOL)
		{
			if (!value.Boolean)
			{
				return 0f;
			}
			return 1f;
		}
		IDataServer srv = tag.Parent.Server;
		int ind = srv.GetScaleByID(tag.ID);
		Scaling meta = ((ind < 0) ? Scaling.Empty : srv.ScalingList[ind]);
		if (meta.ScaleType == ScaleType.None)
		{
			switch (type)
			{
			case DataType.BYTE:
				return (int)value.Byte;
			case DataType.SBYTE:
				return value.SByte;
			case DataType.INT16:
				return value.Int16;
			case DataType.UINT16:
				return (int)value.UInt16;
			case DataType.INT32:
				return value.Int32;
			case DataType.UINT32:
				return value.UInt32;
			case DataType.FLOAT:
				return value.Float;
			case DataType.STR:
			case DataType.WSTR:
			case DataType.CHARAS:
			case DataType.WCHARAS:
				return float.Parse(tag.ToString());
			default:
				return 0f;
			}
		}
		double temp;
		switch (type)
		{
		case DataType.BYTE:
			temp = ((float)(int)value.Byte - meta.RawLo) / (meta.RawHi - meta.RawLo);
			break;
		case DataType.SBYTE:
			temp = ((float)value.SByte - meta.RawLo) / (meta.RawHi - meta.RawLo);
			break;
		case DataType.INT16:
			temp = ((float)value.Int16 - meta.RawLo) / (meta.RawHi - meta.RawLo);
			break;
		case DataType.UINT16:
			temp = ((float)(int)value.UInt16 - meta.RawLo) / (meta.RawHi - meta.RawLo);
			break;
		case DataType.INT32:
			temp = ((float)value.Int32 - meta.RawLo) / (meta.RawHi - meta.RawLo);
			break;
		case DataType.UINT32:
			temp = ((float)value.UInt32 - meta.RawLo) / (meta.RawHi - meta.RawLo);
			break;
		case DataType.FLOAT:
			temp = (value.Float - meta.RawLo) / (meta.RawHi - meta.RawLo);
			break;
		default:
			return 0f;
		}
		if (meta.ScaleType == ScaleType.SquareRoot)
		{
			temp = Math.Sqrt(temp);
		}
		return (meta.EUHi - meta.EULo) * (float)temp + meta.EULo;
	}

	public static float ScaleToValue(this ITag tag)
	{
		return tag.ScaleToValue(tag.Value);
	}

	public static string GetTagName(this ITag tag)
	{
		IDataServer srv = tag.Parent.Server;
		int ind = srv.GetItemProperties(tag.ID);
		if (ind >= 0)
		{
			return srv.MetaDataList[ind].Name;
		}
		return null;
	}

	public static string GetTagName(this IDataServer srv, Guid id)
	{
		int ind = srv.GetItemProperties(id);
		if (ind >= 0)
		{
			return srv.MetaDataList[ind].Name;
		}
		return null;
	}

	public static TagMetaData GetMetaData(this ITag tag)
	{
		IDataServer srv = tag.Parent.Server;
		int index = srv.GetItemProperties(tag.ID);
		if (index >= 0)
		{
			return srv.MetaDataList[index];
		}
		return default;
	}
}
