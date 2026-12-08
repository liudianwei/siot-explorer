using System;

namespace DataService;

public class ByteOrderHelper
{
	public static void ArrayOddEvenSwap(byte[] data)
	{
		if (data == null || data.Length == 0)
		{
			throw new Exception("data can not be null or empty");
		}
		for (int i = 0; i < data.Length - 1; i += 2)
		{
			byte tmp = data[i];
			data[i] = data[i + 1];
			data[i + 1] = tmp;
		}
	}
}
