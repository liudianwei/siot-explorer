using System;
using System.IO;
using System.Text;

namespace SYC.Common;

public class TxtEncoding
{
	public static Encoding GetEncoding(string fileName)
	{
		return GetEncoding(fileName, Encoding.Default);
	}

	public static Encoding GetEncoding(FileStream stream)
	{
		return GetEncoding(stream, Encoding.Default);
	}

	public static Encoding GetEncoding(string fileName, Encoding defaultEncoding)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Open);
		Encoding targetEncoding = GetEncoding(fileStream, defaultEncoding);
		fileStream.Close();
		return targetEncoding;
	}

	public static Encoding GetEncoding(FileStream stream, Encoding defaultEncoding)
	{
		Encoding targetEncoding = defaultEncoding;
		if (stream != null && stream.Length >= 2)
		{
			byte byte2 = 0;
			byte byte3 = 0;
			long origPos = stream.Seek(0L, SeekOrigin.Begin);
			stream.Seek(0L, SeekOrigin.Begin);
			byte b = Convert.ToByte(stream.ReadByte());
			byte2 = Convert.ToByte(stream.ReadByte());
			if (stream.Length >= 3)
			{
				byte3 = Convert.ToByte(stream.ReadByte());
			}
			if (stream.Length >= 4)
			{
				Convert.ToByte(stream.ReadByte());
			}
			if (b == 254 && byte2 == byte.MaxValue)
			{
				targetEncoding = Encoding.BigEndianUnicode;
			}
			if (b == byte.MaxValue && byte2 == 254 && byte3 != byte.MaxValue)
			{
				targetEncoding = Encoding.Unicode;
			}
			if (b == 239 && byte2 == 187 && byte3 == 191)
			{
				targetEncoding = Encoding.UTF8;
			}
			stream.Seek(origPos, SeekOrigin.Begin);
		}
		return targetEncoding;
	}
}
