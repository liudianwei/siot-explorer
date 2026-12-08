using System;
using System.Net;
using System.Text;

namespace DataService;

public static class Utility
{
	private static readonly ushort[] crcTable = new ushort[256]
	{
		0, 49345, 49537, 320, 49921, 960, 640, 49729, 50689, 1728,
		1920, 51009, 1280, 50625, 50305, 1088, 52225, 3264, 3456, 52545,
		3840, 53185, 52865, 3648, 2560, 51905, 52097, 2880, 51457, 2496,
		2176, 51265, 55297, 6336, 6528, 55617, 6912, 56257, 55937, 6720,
		7680, 57025, 57217, 8000, 56577, 7616, 7296, 56385, 5120, 54465,
		54657, 5440, 55041, 6080, 5760, 54849, 53761, 4800, 4992, 54081,
		4352, 53697, 53377, 4160, 61441, 12480, 12672, 61761, 13056, 62401,
		62081, 12864, 13824, 63169, 63361, 14144, 62721, 13760, 13440, 62529,
		15360, 64705, 64897, 15680, 65281, 16320, 16000, 65089, 64001, 15040,
		15232, 64321, 14592, 63937, 63617, 14400, 10240, 59585, 59777, 10560,
		60161, 11200, 10880, 59969, 60929, 11968, 12160, 61249, 11520, 60865,
		60545, 11328, 58369, 9408, 9600, 58689, 9984, 59329, 59009, 9792,
		8704, 58049, 58241, 9024, 57601, 8640, 8320, 57409, 40961, 24768,
		24960, 41281, 25344, 41921, 41601, 25152, 26112, 42689, 42881, 26432,
		42241, 26048, 25728, 42049, 27648, 44225, 44417, 27968, 44801, 28608,
		28288, 44609, 43521, 27328, 27520, 43841, 26880, 43457, 43137, 26688,
		30720, 47297, 47489, 31040, 47873, 31680, 31360, 47681, 48641, 32448,
		32640, 48961, 32000, 48577, 48257, 31808, 46081, 29888, 30080, 46401,
		30464, 47041, 46721, 30272, 29184, 45761, 45953, 29504, 45313, 29120,
		28800, 45121, 20480, 37057, 37249, 20800, 37633, 21440, 21120, 37441,
		38401, 22208, 22400, 38721, 21760, 38337, 38017, 21568, 39937, 23744,
		23936, 40257, 24320, 40897, 40577, 24128, 23040, 39617, 39809, 23360,
		39169, 22976, 22656, 38977, 34817, 18624, 18816, 35137, 19200, 35777,
		35457, 19008, 19968, 36545, 36737, 20288, 36097, 19904, 19584, 35905,
		17408, 33985, 34177, 17728, 34561, 18368, 18048, 34369, 33281, 17088,
		17280, 33601, 16640, 33217, 32897, 16448
	};

	public static string GetAsciiBytes(byte[] numbers)
	{
		string str = string.Empty;
		for (int i = 0; i < numbers.Length; i++)
		{
			str += numbers[i].ToString("X2");
		}
		return str;
	}

	public static string GetAsciiBytes(ushort[] numbers)
	{
		string str = string.Empty;
		for (int i = 0; i < numbers.Length; i++)
		{
			str += numbers[i].ToString("X4");
		}
		return str;
	}

	public static ushort[] NetworkBytesToHostUInt16(byte[] networkBytes)
	{
		if (networkBytes == null)
		{
			throw new ArgumentNullException("networkBytes");
		}
		if (networkBytes.Length % 2 != 0)
		{
			throw new FormatException("NetworkBytesNotEven");
		}
		ushort[] result = new ushort[networkBytes.Length / 2];
		for (int i = 0; i < result.Length; i++)
		{
			result[i] = (ushort)IPAddress.HostToNetworkOrder(BitConverter.ToInt16(networkBytes, i * 2));
		}
		return result;
	}

	public static byte[] HexToBytes(string hex)
	{
		if (string.IsNullOrEmpty(hex))
		{
			throw new ArgumentNullException("hex");
		}
		if (hex.Length % 2 != 0)
		{
			throw new FormatException("HexCharacterCountNotEven");
		}
		byte[] bytes = new byte[hex.Length / 2];
		for (int i = 0; i < bytes.Length; i++)
		{
			bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
		}
		return bytes;
	}

	public static byte CalculateLrc(byte[] data, int len = 0)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (len == 0)
		{
			len = data.Length;
		}
		byte lrc = 0;
		for (int i = 0; i < len; i++)
		{
			lrc += data[i];
		}
		return (byte)((lrc ^ 0xFF) + 1);
	}

	public static byte[] CalculateCrc(byte[] data, int len = 0)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (len == 0)
		{
			len = data.Length;
		}
		ushort crc = ushort.MaxValue;
		for (int i = 0; i < len; i++)
		{
			byte tableIndex = (byte)(crc ^ data[i]);
			crc >>= 8;
			crc ^= crcTable[tableIndex];
		}
		return BitConverter.GetBytes(crc);
	}

	public static bool CheckSumCRC(byte[] frame)
	{
		int len = frame.Length;
		byte[] chk = CalculateCrc(frame, len - 2);
		if (chk[0] == frame[len - 2])
		{
			return chk[1] == frame[len - 1];
		}
		return false;
	}

	public unsafe static short NetToInt16(byte[] value, int startIndex)
	{
		if (value == null || startIndex > value.Length)
		{
			throw new NotImplementedException();
		}
		if (startIndex > value.Length - 2)
		{
			return value[value.Length - startIndex];
		}
		fixed (byte* numRef = &value[startIndex])
		{
			return (short)((*numRef << 8) | numRef[1]);
		}
	}

	public unsafe static int NetToInt32(byte[] value, int startIndex)
	{
		if (value == null || startIndex > value.Length)
		{
			throw new NotImplementedException();
		}
		if (startIndex > value.Length - 4)
		{
			return value[value.Length - startIndex];
		}
		fixed (byte* numRef = &value[startIndex])
		{
			return (*numRef << 24) | (numRef[1] << 16) | (numRef[2] << 8) | numRef[3];
		}
	}

	public static long NetToInt64(byte[] value, int startIndex)
	{
		if (value == null || startIndex > value.Length)
		{
			throw new NotImplementedException();
		}
		if (startIndex > value.Length - 8)
		{
			return value[value.Length - startIndex];
		}
		byte b0 = value[startIndex];
		byte b1 = value[startIndex + 1];
		byte b2 = value[startIndex + 2];
		byte b3 = value[startIndex + 3];
		byte b4 = value[startIndex + 4];
		byte b5 = value[startIndex + 5];
		byte b6 = value[startIndex + 6];
		byte b7 = value[startIndex + 7];
		long s0 = b0;
		long s1 = b1;
		long s2 = b2;
		long s3 = b3;
		long s4 = b4;
		long s5 = b5;
		long s6 = b6;
		long s7 = b7;
		s0 <<= 56;
		s1 <<= 48;
		s2 <<= 40;
		s3 <<= 32;
		s4 <<= 24;
		s5 <<= 16;
		s6 <<= 8;
		return s0 | s1 | s2 | s3 | s4 | s5 | s6 | s7;
	}

	public unsafe static int Int32ToNetShort(int value)
	{
		fixed (byte* Ref = &BitConverter.GetBytes(value)[0])
		{
			BitConverter.GetBytes((*Ref << 16) | (Ref[1] << 24) | (Ref[3] << 8) | Ref[2]);
			return (*Ref << 16) | (Ref[1] << 24) | (Ref[3] << 8) | Ref[2];
		}
	}

	public static byte[] FloatToNetShort(float value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		for (int i = 0; i < 2; i++)
		{
			byte temp = bytes[i];
			bytes[i] = bytes[bytes.Length - 1 - i];
			bytes[bytes.Length - 1 - i] = temp;
		}
		return bytes;
	}

	public unsafe static float FloatToShort(float value)
	{
		fixed (byte* Ref = &BitConverter.GetBytes(value)[0])
		{
			int temp = (*Ref << 8) | Ref[1] | (Ref[2] << 24) | (Ref[3] << 16);
			return *(float*)(&temp);
		}
	}

	public unsafe static double DoubleToNetShort(double value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		byte[] bytescopy = BitConverter.GetBytes(value);
		fixed (byte* Ref = &bytes[0])
		{
			fixed (byte* ptr = &bytescopy[0])
			{
				short* prcv = (short*)Ref;
				short* prcvcopy = (short*)ptr;
				for (int i = 0; i < 4; i++)
				{
					prcv[i] = IPAddress.HostToNetworkOrder(prcvcopy[3 - i]);
				}
			}
			long temp = BitConverter.ToInt64(bytes, 0);
			return *(double*)(&temp);
		}
	}

	public unsafe static double DoubleToShort(double value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		fixed (byte* ptr = &bytes[0])
		{
			short* prcv = (short*)ptr;
			for (int i = 0; i < 4; i++)
			{
				prcv[i] = IPAddress.HostToNetworkOrder(prcv[i]);
			}
			long temp = BitConverter.ToInt64(bytes, 0);
			return *(double*)(&temp);
		}
	}

	public unsafe static double NetToDouble(byte[] value, int startIndex)
	{
		if (value == null || startIndex > value.Length)
		{
			throw new NotImplementedException();
		}
		if (startIndex > value.Length - 8)
		{
			return (int)value[value.Length - startIndex];
		}
		double test1 = 0.0;
		fixed (byte* numRef = &value[startIndex])
		{
			void* pf = &test1;
			for (int i = 0; i < 8; i++)
			{
				((sbyte*)pf)[i] = (sbyte)(*(numRef + 7 - i));
			}
			return test1;
		}
	}

	public unsafe static float NetToSingle(byte[] value, int startIndex)
	{
		int a = NetToInt32(value, startIndex);
		return *(float*)(&a);
	}

	public static string ConvertToString(byte[] bytes, int start = 0, int len = 0, bool isShortString = false)
	{
		if (bytes == null || bytes.Length < start)
		{
			return string.Empty;
		}
		if (isShortString)
		{
			if (bytes.Length >= start + 1)
			{
				int varlen = bytes[start];
				if (bytes.Length >= start + 1 + varlen)
				{
					byte[] buffer = new byte[varlen];
					Array.Copy(bytes, start + 1, buffer, 0, varlen);
					return Encoding.GetEncoding("GBK").GetString(buffer).Trim(default(char));
				}
			}
		}
		else if (bytes.Length >= start + 2)
		{
			int varlen2 = bytes[start + 1];
			if (bytes.Length >= start + 2 + varlen2)
			{
				byte[] buffer2 = new byte[varlen2];
				Array.Copy(bytes, start + 2, buffer2, 0, varlen2);
				return Encoding.GetEncoding("GBK").GetString(buffer2).Trim(default(char));
			}
		}
		return string.Empty;
	}

	public static string ConvertToWString(byte[] bytes, int start = 0, int len = 0)
	{
		if (bytes == null || bytes.Length < start)
		{
			return string.Empty;
		}
		if (bytes.Length >= start + 4)
		{
			int length = BitConverter.ToInt16(new byte[2]
			{
				bytes[start + 3],
				bytes[start + 2]
			}, 0) * 2;
			if (bytes.Length >= start + 4 + length)
			{
				byte[] buffer = new byte[length];
				Array.Copy(bytes, start + 4, buffer, 0, length);
				return Encoding.BigEndianUnicode.GetString(buffer).Trim(default(char));
			}
		}
		return string.Empty;
	}

	public static string ConvertToWCharas(byte[] bytes, int start = 0, int len = 0)
	{
		if (bytes == null || bytes.Length < start)
		{
			return string.Empty;
		}
		if (bytes.Length >= start + len)
		{
			byte[] buffer = new byte[len];
			Array.Copy(bytes, start, buffer, 0, len);
			return Encoding.BigEndianUnicode.GetString(buffer).Trim(default(char));
		}
		return string.Empty;
	}

	public static string ConvertToCharas(byte[] bytes, int start = 0, int len = 0)
	{
		if (bytes == null || bytes.Length < start)
		{
			return string.Empty;
		}
		if (bytes.Length >= start + len)
		{
			return Encoding.ASCII.GetString(bytes, start, len).Trim(default(char));
		}
		return string.Empty;
	}

	public static DateTime ConvertToTime(byte[] bytes, int start = 0, int len = 0)
	{
		DateTime dt = new DateTime(1990, 1, 1);
		if (bytes == null || bytes.Length < start)
		{
			return dt;
		}
		if (bytes.Length >= start + len)
		{
			byte[] array = new byte[len];
			array[2] = bytes[start + 1];
			array[3] = bytes[start];
			array[0] = bytes[start + 3];
			array[1] = bytes[start + 2];
			uint milliSecond = BitConverter.ToUInt32(array, 0);
			return dt.AddMilliseconds(milliSecond);
		}
		return dt;
	}

	public static DateTime ConvertToDate(byte[] bytes, int start = 0, int len = 0)
	{
		DateTime dt = new DateTime(1990, 1, 1);
		if (bytes == null || bytes.Length < start)
		{
			return dt;
		}
		if (bytes.Length >= start + len)
		{
			byte[] array = new byte[len];
			array[0] = bytes[start + 1];
			array[1] = bytes[start];
			ushort day = BitConverter.ToUInt16(array, 0);
			return dt.AddDays((int)day);
		}
		return dt;
	}

	public static DateTime ConvertToDateTime(byte[] bytes, int start = 0, int len = 0)
	{
		DateTime dt = new DateTime(1990, 1, 1);
		if (bytes == null || bytes.Length < start)
		{
			return dt;
		}
		if (bytes.Length >= start + len)
		{
			int year = bytes[start + 1] + bytes[start] * 256;
			byte month = bytes[start + 2];
			byte day = bytes[start + 3];
			byte hour = bytes[start + 5];
			byte minute = bytes[start + 6];
			byte second = bytes[start + 7];
			return new DateTime(year, month, day, hour, minute, second);
		}
		return dt;
	}

	public static ushort ReverseInt16(short value)
	{
		ushort num = (ushort)(((ushort)value & 0xFF) << 8);
		ushort high = (ushort)(((ushort)value & 0xFF00) >> 8);
		return (ushort)(num | high);
	}

	public static string Pinchstring(string allStr, string startStr, string endStr)
	{
		int i1 = allStr.IndexOf(startStr);
		int i2 = allStr.IndexOf(endStr);
		try
		{
			return allStr.Substring(i1 + startStr.Length, i2 - i1 - startStr.Length);
		}
		catch
		{
			return string.Empty;
		}
	}

	public static string XorCheck(string xorStr)
	{
		try
		{
			xorStr = xorStr.ToUpper();
			byte[] bt = Encoding.Default.GetBytes(xorStr);
			byte VerifyByte = bt[0];
			for (int i = 1; i < bt.Length; i++)
			{
				VerifyByte ^= bt[i];
			}
			string xor = "";
			if (VerifyByte < 16)
			{
				return "0" + VerifyByte.ToString("X");
			}
			return VerifyByte.ToString("X");
		}
		catch
		{
			throw;
		}
	}
}
