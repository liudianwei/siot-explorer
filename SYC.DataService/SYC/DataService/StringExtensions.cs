using System;
using System.Globalization;

namespace SYC.DataService;

public static class StringExtensions
{
	public static string ToCMSTagValue(this string value, string dataType)
	{
		if (value == null)
		{
			return null;
		}
		switch (dataType)
		{
		case "日期":
		{
			string format = "yyyyMMdd";
			if (DateTime.TryParseExact(value, format, null, DateTimeStyles.None, out var dateTime))
			{
				return dateTime.ToString("yyyy-MM-dd");
			}
			break;
		}
		case "时间":
		{
			string format2 = "HHmmss";
			if (DateTime.TryParseExact(value, format2, null, DateTimeStyles.None, out var dateTime2))
			{
				return dateTime2.ToString("HH:mm:ss");
			}
			break;
		}
		case "日期时间":
		{
			string format3 = "yyyyMMddTHHmmssZ";
			if (DateTime.TryParseExact(value, format3, null, DateTimeStyles.None, out var dateTime3))
			{
				return dateTime3.ToString("yyyy-MM-dd HH:mm:ss");
			}
			break;
		}
		case "二进制变量":
		{
			if (bool.TryParse(value, out var boolValue))
			{
				return boolValue.ToString();
			}
			if (double.TryParse(value, out var doubleValue))
			{
				if (doubleValue == 0.0)
				{
					return false.ToString();
				}
				return true.ToString();
			}
			break;
		}
		}
		return value;
	}
}
