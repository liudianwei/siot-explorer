using System;
using System.Globalization;

namespace SYC.IOService.Utils;

public static class TagValueUtils
{
	public static Tuple<bool, object> ValidateValue(object value, string dataType)
	{
		if (value == null || dataType == null)
		{
			throw new ArgumentNullException("the value or the dataType is null");
		}
		return ValidateValue(value.ToString(), dataType);
	}

	public static Tuple<bool, object> ValidateValue(string value, string dataType)
	{
		if (value == null || dataType == null)
		{
			throw new ArgumentNullException("the value or the dataType is null");
		}
		bool item1 = false;
		object item2 = null;
		switch (dataType)
		{
		case "二进制变量":
		{
			item1 = bool.TryParse(value, out var result11);
			if (item1)
			{
				item2 = (result11 ? 1 : 0);
				break;
			}
			item1 = double.TryParse(value, out var doubleResult);
			if (item1)
			{
				item2 = doubleResult;
			}
			break;
		}
		case "有符号8位整型":
		{
			item1 = sbyte.TryParse(value, out var result10);
			item2 = result10;
			break;
		}
		case "无符号8位整型":
		{
			item1 = byte.TryParse(value, out var result9);
			item2 = result9;
			break;
		}
		case "有符号16位整型":
		{
			item1 = short.TryParse(value, out var result12);
			item2 = result12;
			break;
		}
		case "无符号16位整型":
		{
			item1 = ushort.TryParse(value, out var result8);
			item2 = result8;
			break;
		}
		case "有符号32位整型":
		{
			item1 = int.TryParse(value, out var result6);
			item2 = result6;
			break;
		}
		case "定时器":
		case "无符号32位整型":
		{
			item1 = uint.TryParse(value, out var result4);
			item2 = result4;
			break;
		}
		case "有符号64位整型":
		{
			item1 = long.TryParse(value, out var result3);
			item2 = result3;
			break;
		}
		case "无符号64位整型":
		{
			item1 = ulong.TryParse(value, out var result2);
			item2 = result2;
			break;
		}
		case "F32位浮点数IEEE754":
		{
			item1 = float.TryParse(value, out var result14);
			item2 = result14;
			break;
		}
		case "F64位浮点数IEEE754":
		{
			item1 = double.TryParse(value, out var result13);
			item2 = result13;
			break;
		}
		case "文本变量8位字符集":
		case "文本变量16位字符集":
		case "字符串":
		case "宽字符串":
		case "ASCII字符集":
			return new Tuple<bool, object>(item1: true, value);
		case "日期":
		{
			item1 = DateTime.TryParse(value, out var result7);
			if (item1)
			{
				if (result7.Hour > 0 || result7.Minute > 0 || result7.Second > 0)
				{
					item1 = false;
				}
				else
				{
					item2 = result7.ToString("yyyyMMdd");
				}
			}
			break;
		}
		case "时间":
		{
			string[] array = new string[2] { "HH:mm:ss", "HHmmss" };
			foreach (string format in array)
			{
				if (DateTime.TryParseExact(value, format, null, DateTimeStyles.None, out var result5))
				{
					item1 = true;
					item2 = result5.ToString("HHmmss");
					break;
				}
			}
			break;
		}
		case "日期时间":
		{
			if (DateTime.TryParseExact(value, "yyyyMMddTHHmmssZ", null, DateTimeStyles.None, out var result))
			{
				DateTime utcDateTime = result.ToUniversalTime();
				item1 = true;
				item2 = utcDateTime.ToString("yyyyMMddTHHmmssZ");
				break;
			}
			item1 = DateTime.TryParse(value, out result);
			if (item1)
			{
				item2 = result.ToUniversalTime().ToString("yyyyMMddTHHmmssZ");
			}
			break;
		}
		default:
			return new Tuple<bool, object>(item1: true, value);
		}
		return new Tuple<bool, object>(item1, item2);
	}
}
