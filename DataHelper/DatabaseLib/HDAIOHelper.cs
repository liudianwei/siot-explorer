using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Text;
using DataService;

namespace DatabaseLib;

public class HDAIOHelper
{
	private static int[] dataLen;

	private static string m_Path;

	static HDAIOHelper()
	{
		dataLen = new int[12]
		{
			5, 5, 5, 5, 6, 6, 8, 8, 8, 8,
			8, 8
		};
		m_Path = "D:\\HDA";
		m_Path = DataHelper.HdaPath;
	}

	public static bool FindFile(DateTime date)
	{
		if (Directory.Exists(m_Path))
		{
			return File.Exists(m_Path + "\\" + date.Year + "-" + date.Month + ".bin");
		}
		return false;
	}

	public static bool CreateFile(int year, int month)
	{
		string path = m_Path + "\\" + year + "-" + month + ".bin";
		try
		{
			if (Directory.Exists(m_Path))
			{
				if (File.Exists(path))
				{
					return true;
				}
			}
			else
			{
				Directory.CreateDirectory(m_Path);
			}
			using FileStream stream = File.Create(path, 256);
			stream.Write(new byte[256], 0, 256);
			return true;
		}
		catch (Exception e)
		{
			DataHelper.AddErrorLog(e);
			return false;
		}
	}

	public static bool GetRangeFromDatabase(short? ID, ref DateTime start, ref DateTime end)
	{
		using (DbDataReader reader = DataHelper.Instance.ExecuteReader("SELECT MIN(TIMESTAMP),MAX(TIMESTAMP) FROM LOG_HDATA" + (ID.HasValue ? (" WHERE ID=" + ID.Value) : "")))
		{
			if (reader != null && reader.Read())
			{
				if (!reader.IsDBNull(0))
				{
					start = reader.GetDateTime(0);
				}
				if (!reader.IsDBNull(1))
				{
					end = reader.GetDateTime(1);
				}
				return true;
			}
		}
		return false;
	}

	public static void BackUpFile(DateTime date)
	{
		lock (typeof(HDAIOHelper))
		{
			if (WriteToFile(date.AddDays(-1.0)) == 0)
			{
				DataHelper.Instance.ExecuteNonQuery($"DELETE FROM LOG_HDATA WHERE [TIMESTAMP]<='{date.ToShortDateString()}';");
			}
		}
	}

	public static int WriteToFile(DateTime date)
	{
		int year = date.Year;
		int month = date.Month;
		int day = date.Day;
		string path = m_Path + "\\" + year + "-" + month + ".bin";
		if (CreateFile(year, month))
		{
			using (FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				stream.Seek(day * 8, SeekOrigin.Begin);
				byte[] bits = new byte[8];
				stream.Read(bits, 0, 8);
				if (BitConverter.ToInt64(bits, 0) > 0)
				{
					return -1;
				}
			}
			using DbDataReader dataReader = DataHelper.Instance.ExecuteProcedureReader("WRITEHDATA", DataHelper.CreateParam("@DATE", SqlDbType.DateTime, date));
			if (dataReader == null)
			{
				return -10;
			}
			dataReader.Read();
			int cont = dataReader.GetInt32(0);
			if (cont == 0)
			{
				return -2;
			}
			string path2 = path + ".temp";
			try
			{
				File.Copy(path, path2, overwrite: true);
				using (FileStream stream2 = File.Open(path2, FileMode.Open))
				{
					long start = stream2.Seek(0L, SeekOrigin.End);
					long end = 0L;
					using BinaryWriter w = new BinaryWriter(stream2);
					w.Write(new SqlDateTime(date).DayTicks);
					w.Write(cont);
					int count = dataReader.GetInt32(1);
					w.Write(count);
					HDataFormat[] list = new HDataFormat[count];
					if (dataReader.NextResult())
					{
						int p = 0;
						int x = 0;
						while (dataReader.Read())
						{
							short id = dataReader.GetInt16(0);
							byte type = dataReader.GetByte(1);
							int cn = dataReader.GetInt32(2);
							list[x].Type = (DataType)type;
							list[x].Count = cn;
							w.Write(id);
							w.Write(type);
							w.Write(cn);
							w.Write(p);
							p += cn * dataLen[type];
							x++;
						}
						if (dataReader.NextResult())
						{
							for (int i = 0; i < list.Length; i++)
							{
								int len = list[i].Count;
								for (int j = 0; j < len; j++)
								{
									if (dataReader.Read())
									{
										w.Write(dataReader.GetTimeTick(0));
										switch (list[i].Type)
										{
										case DataType.BOOL:
											w.Write(dataReader.GetFloat(1) > 0f);
											break;
										case DataType.BYTE:
											w.Write((byte)dataReader.GetFloat(1));
											break;
										case DataType.UINT16:
											w.Write((ushort)dataReader.GetFloat(1));
											break;
										case DataType.INT16:
											w.Write((short)dataReader.GetFloat(1));
											break;
										case DataType.UINT32:
											w.Write((uint)dataReader.GetFloat(1));
											break;
										case DataType.INT32:
											w.Write((int)dataReader.GetFloat(1));
											break;
										case DataType.FLOAT:
											w.Write(dataReader.GetFloat(1));
											break;
										}
									}
								}
							}
						}
					}
					end = stream2.Position;
					w.Seek((day - 1) * 8, SeekOrigin.Begin);
					w.Write(start);
					w.Write(end);
				}
				File.Copy(path2, path, overwrite: true);
			}
			catch (Exception e)
			{
				DataHelper.AddErrorLog(e);
				return -3;
			}
			finally
			{
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
			}
			return 0;
		}
		return -10;
	}

	public static IEnumerable<HistoryData> LoadFromFile(DateTime start, DateTime end, bool sdt = false)
	{
		string path = m_Path + "\\" + start.Year + "-" + start.Month + (sdt ? ".sdt" : ".bin");
		if (!File.Exists(path))
		{
			yield break;
		}
		int day1 = start.Day;
		int startTicks = new SqlDateTime(start).TimeTicks;
		int endTicks = new SqlDateTime(end).TimeTicks;
		int ln = end.Day - day1 + 1;
		using FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		BinaryReader reader = new BinaryReader(stream);
		long[] positions = new long[ln + 1];
		long[] sizes = new long[ln];
		stream.Seek((day1 - 1) * 8, SeekOrigin.Begin);
		positions[0] = reader.ReadInt64();
		for (int i = 0; i < ln; i++)
		{
			positions[i + 1] = reader.ReadInt64();
			sizes[i] = positions[i + 1] - positions[i];
		}
		HistoryData data = HistoryData.Empty;
		using MemoryMappedFile mapp = MemoryMappedFile.CreateFromFile(stream, Guid.NewGuid().ToString(), 0L, MemoryMappedFileAccess.Read, new MemoryMappedFileSecurity(), HandleInheritability.Inheritable, leaveOpen: false);
		for (int k = 0; k < ln; k++)
		{
			if (positions[k] < 256 || sizes[k] <= 0 || positions[k] + sizes[k] > stream.Length)
			{
				continue;
			}
			using MemoryMappedViewAccessor acc = mapp.CreateViewAccessor(positions[k], sizes[k], MemoryMappedFileAccess.Read);
			long pos = 0L;
			int day2 = acc.ReadInt32(pos);
			pos += 8;
			int count = acc.ReadInt32(pos);
			pos += 4;
			HDataFormat[] arr = new HDataFormat[count];
			for (int j = 0; j < count; j++)
			{
				arr[j].ID = acc.ReadInt16(pos);
				pos += 2;
				arr[j].Type = (DataType)acc.ReadByte(pos);
				pos++;
				arr[j].Count = acc.ReadInt32(pos);
				pos += 8;
			}
			long tempos = pos;
			for (int l = 0; l < count; l++)
			{
				int con = arr[l].Count;
				int j2 = 0;
				pos = tempos + acc.ReadInt32(l * 11 + 19);
				long pf = pos;
				DataType type = arr[l].Type;
				int len = dataLen[(uint)type];
				if (k == 0)
				{
					int ind = BinarySearchTime(acc, pf, con, len, startTicks);
					if (ind < 0)
					{
						ind = ~ind;
					}
					j2 += ind;
					pos += ind * len;
				}
				if (k == ln - 1)
				{
					int index = BinarySearchTime(acc, pf, con, len, endTicks);
					con = ((index >= 0) ? index : (~index));
				}
				while (j2++ < con)
				{
					data.ID = Guid.Empty;
					data.TimeStamp = new SqlDateTime(day2, acc.ReadInt32(pos)).Value;
					pos += 4;
					switch (type)
					{
					case DataType.BOOL:
						data.Value.Boolean = acc.ReadBoolean(pos);
						pos++;
						break;
					case DataType.BYTE:
						data.Value.Byte = acc.ReadByte(pos);
						pos++;
						break;
					case DataType.UINT16:
						data.Value.UInt16 = acc.ReadUInt16(pos);
						pos += 2;
						break;
					case DataType.INT16:
						data.Value.Int16 = acc.ReadInt16(pos);
						pos += 2;
						break;
					case DataType.UINT32:
						data.Value.UInt32 = acc.ReadUInt32(pos);
						pos += 4;
						break;
					case DataType.INT32:
						data.Value.Int32 = acc.ReadInt32(pos);
						pos += 4;
						break;
					case DataType.FLOAT:
						data.Value.Float = acc.ReadSingle(pos);
						pos += 4;
						break;
					}
					yield return data;
				}
			}
		}
	}

	public static IEnumerable<HistoryData> LoadFromFile(DateTime start, DateTime end, Guid ID, bool sdt = false)
	{
		string path = m_Path + "\\" + start.Year + "-" + start.Month + (sdt ? ".sdt" : ".bin");
		if (!File.Exists(path))
		{
			yield break;
		}
		int day1 = start.Day;
		int startTicks = new SqlDateTime(start).TimeTicks;
		int endTicks = new SqlDateTime(end).TimeTicks;
		int ln = end.Day - day1 + 1;
		using FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		long filelen = stream.Length;
		BinaryReader reader = new BinaryReader(stream);
		long[] positions = new long[ln];
		stream.Seek((day1 - 1) * 8, SeekOrigin.Begin);
		for (int i = 0; i < ln; i++)
		{
			positions[i] = reader.ReadInt64();
		}
		long[] sizes = new long[ln];
		for (int j = 0; j < ln && positions[j] < filelen; j++)
		{
			stream.Seek(positions[j] + 8, SeekOrigin.Begin);
			sizes[j] = reader.ReadInt32();
		}
		HistoryData data = HistoryData.Empty;
		using (MemoryMappedFile mapp = MemoryMappedFile.CreateFromFile(stream, Guid.NewGuid().ToString(), filelen, MemoryMappedFileAccess.Read, new MemoryMappedFileSecurity(), HandleInheritability.Inheritable, leaveOpen: false))
		{
			for (int k = 0; k < ln; k++)
			{
				if (positions[k] < 256 || sizes[k] <= 0 || positions[k] + sizes[k] > filelen)
				{
					continue;
				}
				long pos = 0L;
				int count = 0;
				int day2 = 0;
				int len = 0;
				DataType type = DataType.NONE;
				using (MemoryMappedViewAccessor acc1 = mapp.CreateViewAccessor(positions[k], 12 + sizes[k] * 11, MemoryMappedFileAccess.Read))
				{
					day2 = acc1.ReadInt32(0L);
					int index = BinarySearch(acc1, (int)sizes[k], ID);
					if (index >= 0)
					{
						index = index * 11 + 12;
						byte tp = acc1.ReadByte(index + 2);
						type = (DataType)tp;
						len = dataLen[tp];
						count = acc1.ReadInt32(index + 3);
						pos = positions[k] + 12 + sizes[k] * 11 + acc1.ReadInt32(index + 7);
						goto IL_0384;
					}
				}
				continue;
				IL_0384:
				using MemoryMappedViewAccessor acc2 = mapp.CreateViewAccessor(pos, count * len, MemoryMappedFileAccess.Read);
				pos = 0L;
				int j2 = 0;
				if (k == 0)
				{
					int ind = BinarySearchTime(acc2, 0L, count, len, startTicks);
					if (ind < 0)
					{
						ind = ~ind;
					}
					j2 += ind;
					pos += ind * len;
				}
				if (k == ln - 1)
				{
					int ind2 = BinarySearchTime(acc2, 0L, count, len, endTicks);
					count = ((ind2 >= 0) ? ind2 : (~ind2));
				}
				while (j2++ < count)
				{
					data.ID = Guid.Empty;
					data.TimeStamp = new SqlDateTime(day2, acc2.ReadInt32(pos)).Value;
					pos += 4;
					switch (type)
					{
					case DataType.BOOL:
						data.Value.Boolean = acc2.ReadBoolean(pos);
						pos++;
						break;
					case DataType.BYTE:
						data.Value.Byte = acc2.ReadByte(pos);
						pos++;
						break;
					case DataType.UINT16:
						data.Value.UInt16 = acc2.ReadUInt16(pos);
						pos += 2;
						break;
					case DataType.INT16:
						data.Value.Int16 = acc2.ReadInt16(pos);
						pos += 2;
						break;
					case DataType.UINT32:
						data.Value.UInt32 = acc2.ReadUInt32(pos);
						pos += 4;
						break;
					case DataType.INT32:
						data.Value.Int32 = acc2.ReadInt32(pos);
						pos += 4;
						break;
					case DataType.FLOAT:
						data.Value.Float = acc2.ReadSingle(pos);
						pos += 4;
						break;
					}
					yield return data;
				}
			}
		}
		reader.Close();
	}

	public static IEnumerable<HistoryData> LoadFromDatabase(DateTime start, DateTime end, short? ID = null)
	{
		using DbDataReader dataReader = DataHelper.Instance.ExecuteProcedureReader("READHDATA", DataHelper.CreateParam("@STARTTIME", SqlDbType.DateTime, start), DataHelper.CreateParam("@ENDTIME", SqlDbType.DateTime, end), DataHelper.CreateParam("@ID", SqlDbType.Int, ((object)ID) ?? DBNull.Value));
		if (dataReader == null)
		{
			yield break;
		}
		HistoryData data = HistoryData.Empty;
		int itime = ((!ID.HasValue) ? 1 : 0);
		int ivalue = (ID.HasValue ? 1 : 2);
		int itype = (ID.HasValue ? 2 : 3);
		while (dataReader.Read())
		{
			data.ID = Guid.Empty;
			data.TimeStamp = dataReader.GetDateTime(itime);
			switch ((DataType)dataReader.GetByte(itype))
			{
			case DataType.BOOL:
				data.Value.Boolean = dataReader.GetFloat(ivalue) > 0f;
				break;
			case DataType.BYTE:
				data.Value.Byte = Convert.ToByte(dataReader.GetFloat(ivalue));
				break;
			case DataType.UINT16:
				data.Value.UInt16 = Convert.ToUInt16(dataReader.GetFloat(ivalue));
				break;
			case DataType.INT16:
				data.Value.Int16 = Convert.ToInt16(dataReader.GetFloat(ivalue));
				break;
			case DataType.UINT32:
				data.Value.UInt32 = Convert.ToUInt32(dataReader.GetFloat(ivalue));
				break;
			case DataType.INT32:
				data.Value.Int32 = Convert.ToInt32(dataReader.GetFloat(ivalue));
				break;
			case DataType.FLOAT:
				data.Value.Float = dataReader.GetFloat(ivalue);
				break;
			}
			yield return data;
		}
	}

	public static IEnumerable<HistoryData> LoadFromDatabaseAtTime(short? ID, params DateTime[] timeStamps)
	{
		StringBuilder sql = new StringBuilder("SELECT ");
		if (!ID.HasValue)
		{
			sql.Append("ID,");
		}
		sql.Append(" [TIMESTAMP],[VALUE],M.DATATYPE FROM LOG_HDATA L INNER JOIN META_TAG M ON L.ID=M.TAGID WHERE");
		if (ID.HasValue)
		{
			sql.Append("  ID=").Append(ID.Value).Append(" AND ");
		}
		sql.Append(" [TIMESTAMP] IN(");
		for (int i = 0; i < timeStamps.Length; i++)
		{
			sql.Append("'").Append(timeStamps[i]).Append("',");
		}
		using DbDataReader dataReader = DataHelper.Instance.ExecuteReader(sql.Append("1)").ToString());
		if (dataReader == null)
		{
			yield break;
		}
		HistoryData data = HistoryData.Empty;
		int itime = (ID.HasValue ? 1 : 0);
		int ivalue = ((!ID.HasValue) ? 1 : 2);
		int itype = ((!ID.HasValue) ? 2 : 3);
		while (dataReader.Read())
		{
			data.ID = Guid.Empty;
			data.TimeStamp = dataReader.GetDateTime(itime);
			switch ((DataType)dataReader.GetByte(itype))
			{
			case DataType.BOOL:
				data.Value.Boolean = dataReader.GetFloat(ivalue) > 0f;
				break;
			case DataType.BYTE:
				data.Value.Byte = Convert.ToByte(dataReader.GetFloat(ivalue));
				break;
			case DataType.UINT16:
				data.Value.UInt16 = Convert.ToUInt16(dataReader.GetFloat(ivalue));
				break;
			case DataType.INT16:
				data.Value.Int16 = Convert.ToInt16(dataReader.GetFloat(ivalue));
				break;
			case DataType.UINT32:
				data.Value.UInt32 = Convert.ToUInt32(dataReader.GetFloat(ivalue));
				break;
			case DataType.INT32:
				data.Value.Int32 = Convert.ToInt32(dataReader.GetFloat(ivalue));
				break;
			case DataType.FLOAT:
				data.Value.Float = dataReader.GetFloat(ivalue);
				break;
			}
			yield return data;
		}
	}

	private static int BinarySearch(MemoryMappedViewAccessor acc, int length, Guid value)
	{
		int i = 0;
		int num2 = length - 1;
		while (i <= num2)
		{
			int num3 = i + (num2 - i >> 1);
			int num4 = acc.ReadInt16(12 + num3 * 11).CompareTo(value);
			if (num4 == 0)
			{
				return num3;
			}
			if (num4 < 0)
			{
				i = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return -1;
	}

	private static int BinarySearchTime(MemoryMappedViewAccessor acc, long offset, int count, int len, int ticks)
	{
		int i = 0;
		int num2 = count - 1;
		while (i <= num2)
		{
			int num3 = i + (num2 - i >> 1);
			int num4 = acc.ReadInt32(offset + num3 * len).CompareTo(ticks);
			if (num4 == 0)
			{
				return num3;
			}
			if (num4 < 0)
			{
				i = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return ~i;
	}

	public static void SDTCompression(int year, int month, float E = 0.7f)
	{
		string path = m_Path + "\\" + year + "-" + month;
		using FileStream stream = File.Open(path + ".bin", FileMode.Open, FileAccess.Read, FileShare.Read);
		using FileStream outstream = File.Create(path + ".sdt");
		outstream.Write(new byte[256], 0, 256);
		BinaryWriter w = new BinaryWriter(outstream);
		using MemoryMappedFile mapp = MemoryMappedFile.CreateFromFile(stream, "map1", stream.Length, MemoryMappedFileAccess.ReadWrite, new MemoryMappedFileSecurity(), HandleInheritability.Inheritable, leaveOpen: false);
		int days = DateTime.DaysInMonth(year, month);
		long[] ps = new long[days + 1];
		long[] ps2 = new long[days + 1];
		long[] sizes = new long[days];
		MemoryMappedViewAccessor acc1 = mapp.CreateViewAccessor(0L, 8 * days);
		long begin = 0L;
		ps[0] = acc1.ReadInt64(begin);
		for (int i = 0; i < days; i++)
		{
			begin += 8;
			ps[i + 1] = ((i == days - 1) ? stream.Length : acc1.ReadInt64(begin));
			sizes[i] = ps[i + 1] - ps[i];
		}
		acc1.Dispose();
		for (int j = 0; j < days; j++)
		{
			if (ps[j] < 256 || sizes[j] <= 0)
			{
				continue;
			}
			using MemoryMappedViewAccessor acc2 = mapp.CreateViewAccessor(ps[j], sizes[j]);
			ps2[j] = outstream.Position;
			int len = acc2.ReadInt32(8L);
			int len2 = len * 11 + 12;
			HDataFormat[] list = new HDataFormat[len];
			w.Write(acc2.ReadInt32(0L));
			w.Write(acc2.ReadInt32(4L));
			w.Write(len);
			outstream.Write(new byte[len2 - 12], 0, len2 - 12);
			long pos = 12L;
			int off = 0;
			for (int k = 0; k < len; k++)
			{
				short id = acc2.ReadInt16(pos);
				byte type = acc2.ReadByte(pos + 2);
				int count = acc2.ReadInt32(pos + 3);
				int offset = acc2.ReadInt32(pos + 7);
				list[k].ID = id;
				list[k].Type = (DataType)type;
				list[k].Offset = off;
				if (count < 3)
				{
					long pos2 = len2 + offset;
					for (int m = 0; m < count; m++)
					{
						w.Write(acc2.ReadInt32(pos2));
						pos2 += 4;
						w.Write(acc2.ReadSingle(pos2));
						pos2 += 4;
					}
					continue;
				}
				switch (list[k].Type)
				{
				case DataType.FLOAT:
				{
					int crt2 = 0;
					int net2 = 0;
					float crv2 = 0f;
					float nev2 = 0f;
					int maxt2 = 0;
					int mint2 = maxt2;
					int sumt2 = 0;
					float minv2 = 0f;
					float maxv2 = minv2;
					float sumv2 = 0f;
					int old_time2 = 0;
					int time2 = 0;
					float mem2 = 0f;
					float old_mem2 = 0f;
					long pp2 = len2 + offset;
					long pos4 = pp2 + 16;
					for (int n = 0; n < 9; n++)
					{
						crt2 = acc2.ReadInt32(pp2);
						pp2 += 4;
						crv2 = acc2.ReadSingle(pp2);
						pp2 += 4;
						if (n > 0)
						{
							float cv2 = crv2 - nev2;
							int ct2 = crt2 - net2;
							if (n == 1)
							{
								time2 = crt2;
								mem2 = crv2;
								maxt2 = (mint2 = ct2);
								minv2 = (maxv2 = cv2);
							}
							else
							{
								if (cv2 > maxv2)
								{
									maxv2 = cv2;
								}
								if (cv2 < minv2)
								{
									minv2 = cv2;
								}
								if (ct2 > maxt2)
								{
									maxt2 = ct2;
								}
								if (ct2 < mint2)
								{
									mint2 = ct2;
								}
							}
							sumv2 += cv2;
							sumt2 += ct2;
						}
						else
						{
							old_mem2 = crv2;
							old_time2 = crt2;
						}
						nev2 = crv2;
						net2 = crt2;
					}
					int TLM2 = (sumt2 - maxt2 - mint2) / 2;
					float E3 = E * (sumv2 - maxv2 - minv2) / 6f;
					int sum2 = 1;
					w.Write(old_time2);
					w.Write(old_mem2);
					float timespan2 = time2 - old_time2;
					float k5 = (mem2 - old_mem2) / timespan2;
					float k6 = k5 + E3 / timespan2;
					float k7 = 2f * k5 - k6;
					for (int num = 2; num < count; num++)
					{
						if (timespan2 >= (float)TLM2 || k5 < k7 || k5 > k6)
						{
							sum2++;
							w.Write(old_time2);
							w.Write(old_mem2);
							k6 = k5 + E3 / timespan2;
							k7 = 2f * k5 - k6;
						}
						old_time2 = time2;
						old_mem2 = mem2;
						time2 = acc2.ReadInt32(pos4);
						pos4 += 4;
						mem2 = acc2.ReadSingle(pos4);
						pos4 += 4;
						timespan2 = time2 - old_time2;
						k5 = (mem2 - old_mem2) / timespan2;
					}
					list[k].Count = sum2;
					off += sum2 * 8;
					break;
				}
				case DataType.INT16:
				case DataType.INT32:
				{
					int crt = 0;
					int net = 0;
					short crv = 0;
					short nev = 0;
					int maxt = 0;
					int mint = maxt;
					int sumt = 0;
					int minv = 0;
					int maxv = minv;
					int sumv = 0;
					int old_time = 0;
					int time = 0;
					short mem = 0;
					short old_mem = 0;
					long pp = len2 + offset;
					long pos3 = pp + 12;
					for (int c = 0; c < 9; c++)
					{
						crt = acc2.ReadInt32(pp);
						pp += 4;
						crv = acc2.ReadInt16(pp);
						pp += 2;
						if (c > 0)
						{
							int cv = crv - nev;
							int ct = crt - net;
							if (c == 1)
							{
								time = crt;
								maxt = (mint = ct);
								mem = crv;
								minv = (maxv = cv);
							}
							else
							{
								if (cv > maxv)
								{
									maxv = cv;
								}
								if (cv < minv)
								{
									minv = cv;
								}
								if (ct > maxt)
								{
									maxt = ct;
								}
								if (ct < mint)
								{
									mint = ct;
								}
							}
							sumv += cv;
							sumt += ct;
						}
						else
						{
							old_mem = crv;
							old_time = crt;
						}
						nev = crv;
						net = crt;
					}
					int TLM = (sumt - maxt - mint) / 2;
					float E2 = E * (float)(sumv - maxv - minv) / 6f;
					int sum = 1;
					w.Write(old_time);
					w.Write(old_mem);
					float timespan = time - old_time;
					float k2 = (float)(mem - old_mem) / timespan;
					float k3 = k2 + E2 / timespan;
					float k4 = 2f * k2 - k3;
					for (int l = 2; l < count; l++)
					{
						if (timespan >= (float)TLM || k2 < k4 || k2 > k3)
						{
							sum++;
							w.Write(old_time);
							w.Write(old_mem);
							k3 = k2 + E2 / timespan;
							k4 = 2f * k2 - k3;
						}
						old_time = time;
						old_mem = mem;
						time = acc2.ReadInt32(pos3);
						pos3 += 4;
						mem = acc2.ReadInt16(pos3);
						pos3 += 2;
						timespan = time - old_time;
						k2 = (float)(mem - old_mem) / timespan;
					}
					list[k].Count = sum;
					off += sum * 8;
					break;
				}
				default:
				{
					byte[] buffer = new byte[count * dataLen[type]];
					stream.Seek(ps[j] + len2 + offset, SeekOrigin.Begin);
					stream.Read(buffer, 0, buffer.Length);
					outstream.Write(buffer, 0, buffer.Length);
					list[k].Count = count;
					off += buffer.Length;
					break;
				}
				}
				pos += 11;
			}
			outstream.Seek(ps2[j] + 12, SeekOrigin.Begin);
			for (int num2 = 0; num2 < len; num2++)
			{
				w.Write(list[num2].ID);
				w.Write((byte)list[num2].Type);
				w.Write(list[num2].Count);
				w.Write(list[num2].Offset);
			}
			ps2[j + 1] = outstream.Seek(0L, SeekOrigin.End);
		}
		outstream.Seek(0L, SeekOrigin.Begin);
		for (int num3 = 0; num3 < days + 1; num3++)
		{
			w.Write(ps2[num3]);
		}
	}

	public static bool Merge(string sourcePath, string targetPath)
	{
		return true;
	}

	public unsafe static ushort ToFloat16(float f)
	{
		uint* i = (uint*)(&f);
		uint num = (*i >> 31) & 1;
		uint exponent = ((*i >> 23) & 0xFF) - 127;
		uint mantissa = *i & 0x7FFFFF;
		exponent += 7;
		return (ushort)(((num & 1) << 15) | ((exponent & 0xF) << 11) | ((mantissa >> 13) & 0x7FF));
	}

	public unsafe static float ToFloat32(ushort f)
	{
		ushort* num = &f;
		int sign = (*num >> 15) & 1;
		int exponent = ((*num >> 11) & 0xF) - 7;
		int mantissa = *num & 0x7FF;
		exponent += 127;
		int ret = (sign & 1) << 31;
		ret |= (exponent & 0xFF) << 23;
		ret |= (mantissa << 13) & 0x7FFFFF;
		return *(float*)(&ret);
	}

	public static float[] Interpolation(float[] dataIn, int n)
	{
		float[] dataOut = new float[n];
		int lenIn = dataIn.Length;
		float[] divOut = new float[n];
		for (int i = 1; i < n; i++)
		{
			divOut[i] = divOut[i - 1] + (float)lenIn / (float)n;
		}
		for (int j = 0; j < n; j++)
		{
			for (int k = 0; k < lenIn - 1; k++)
			{
				if (divOut[j] >= (float)k && divOut[j] < (float)(k + 1))
				{
					dataOut[j] = (dataIn[k + 1] - dataIn[k]) * (divOut[j] - (float)k) + dataIn[k];
				}
			}
		}
		return dataOut;
	}
}
