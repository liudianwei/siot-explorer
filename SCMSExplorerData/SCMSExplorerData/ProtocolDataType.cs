using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CommonLanguageHelper;

namespace SCMSExplorerData;

public static class ProtocolDataType
{
	public static List<string> Inner = new List<string>
	{
		"二进制变量", "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "有符号64位整型", "无符号64位整型", "F32位浮点数IEEE754",
		"F64位浮点数IEEE754", "日期", "时间", "日期时间", "字符串"
	};

	public static List<string> S7_TCP = new List<string>
	{
		"二进制变量", "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "有符号64位整型", "无符号64位整型", "F32位浮点数IEEE754",
		"F64位浮点数IEEE754", "文本变量8位字符集", "文本变量16位字符集", "字符串", "宽字符串", "日期", "时间", "日期时间", "定时器"
	};

	public static List<string> S7_TCP_200Smart = new List<string> { "二进制变量", "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "F32位浮点数IEEE754", "文本变量8位字符集", "字符串" };

	public static List<string> Common = new List<string>
	{
		"二进制变量", "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "有符号64位整型", "无符号64位整型", "F32位浮点数IEEE754",
		"F64位浮点数IEEE754", "字符串"
	};

	public static List<string> OPC = new List<string>
	{
		"二进制变量", "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "F32位浮点数IEEE754", "F64位浮点数IEEE754", "文本变量8位字符集",
		"文本变量16位字符集", "字符串", "日期时间"
	};

	public static List<string> OPCUA = new List<string>
	{
		"二进制变量", "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "有符号64位整型", "无符号64位整型", "F32位浮点数IEEE754",
		"F64位浮点数IEEE754", "字符串", "日期", "时间", "日期时间"
	};

	public static List<string> HostLinkEth = new List<string> { "二进制变量", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "F32位浮点数IEEE754", "F64位浮点数IEEE754", "字符串" };

	public static List<string> EtherNetIP_CIP = new List<string> { "二进制变量", "字符串", "有符号8位整型", "有符号16位整型", "有符号32位整型", "有符号64位整型", "F32位浮点数IEEE754" };

	public static List<string> AllProtocolDataTypes = Inner.Union(S7_TCP).Union(S7_TCP_200Smart).Union(Common)
		.Union(OPC)
		.Union(OPCUA)
		.Union(HostLinkEth)
		.Union(EtherNetIP_CIP)
		.ToList();

	public static List<string> AB_Micro_TCP = new List<string> { "二进制变量", "有符号16位整型", "有符号32位整型", "F32位浮点数IEEE754", "字符串", "ASCII字符集" };

	public static List<string> CAN_BUS = new List<string> { "二进制变量", "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "F32位浮点数IEEE754" };

	public static bool CheckData(string dataType, string value, out string errorMessage, double? zoom = null)
	{
		errorMessage = string.Empty;
		if (value == null)
		{
			value = string.Empty;
		}
		if (!zoom.HasValue || zoom == 0.0)
		{
			zoom = 1.0;
		}
		bool returnResult = false;
		switch (dataType)
		{
		case "二进制变量":
		{
			if (value == "1" || value == "0" || bool.TryParse(value, out var _))
			{
				returnResult = true;
			}
			else
			{
				errorMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(dataType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Bool");
			}
			break;
		}
		case "有符号8位整型":
		{
			double val2 = -128.0 * zoom.Value;
			double tmp3 = 127.0 * zoom.Value;
			double min2 = Math.Min(val2, tmp3);
			double max2 = Math.Max(val2, tmp3);
			if (!double.TryParse(value, out var result2) || result2 < min2 || result2 > max2)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min2, max2);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "无符号8位整型":
		{
			double val8 = 0.0 * zoom.Value;
			double tmp11 = 255.0 * zoom.Value;
			double min8 = Math.Min(val8, tmp11);
			double max8 = Math.Max(val8, tmp11);
			if (!double.TryParse(value, out var result9) || result9 < min8 || result9 > max8)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min8, max8);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "有符号16位整型":
		{
			double val7 = -32768.0 * zoom.Value;
			double tmp10 = 32767.0 * zoom.Value;
			double min7 = Math.Min(val7, tmp10);
			double max7 = Math.Max(val7, tmp10);
			if (!double.TryParse(value, out var result8) || result8 < min7 || result8 > max7)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min7, max7);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "无符号16位整型":
		{
			double val9 = 0.0 * zoom.Value;
			double tmp12 = 65535.0 * zoom.Value;
			double min9 = Math.Min(val9, tmp12);
			double max9 = Math.Max(val9, tmp12);
			if (!double.TryParse(value, out var result10) || result10 < min9 || result10 > max9)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min9, max9);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "有符号32位整型":
		{
			double val3 = -2147483648.0 * zoom.Value;
			double tmp5 = 2147483647.0 * zoom.Value;
			double min3 = Math.Min(val3, tmp5);
			double max3 = Math.Max(val3, tmp5);
			if (!double.TryParse(value, out var result3) || result3 < min3 || result3 > max3)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min3, max3);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "定时器":
		case "无符号32位整型":
		{
			double val10 = 0.0 * zoom.Value;
			double tmp13 = 4294967295.0 * zoom.Value;
			double min10 = Math.Min(val10, tmp13);
			double max10 = Math.Max(val10, tmp13);
			if (!double.TryParse(value, out var result11) || result11 < min10 || result11 > max10)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min10, max10);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "有符号64位整型":
		{
			decimal val4 = -9223372036854775808m * (decimal)zoom.Value;
			decimal tmp7 = 9223372036854775807m * (decimal)zoom.Value;
			decimal min4 = Math.Min(val4, tmp7);
			decimal max4 = Math.Max(val4, tmp7);
			if (!decimal.TryParse(value, out var result5) || result5 < min4 || result5 > max4)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min4, max4);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "无符号64位整型":
		{
			decimal val5 = 0m * (decimal)zoom.Value;
			decimal tmp8 = 18446744073709551615m * (decimal)zoom.Value;
			decimal min5 = Math.Min(val5, tmp8);
			decimal max5 = Math.Max(val5, tmp8);
			if (!decimal.TryParse(value, out var result6) || result6 < min5 || result6 > max5)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min5, max5);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "F32位浮点数IEEE754":
		{
			double val = -3.4028234663852886E+38 * zoom.Value;
			double tmp2 = 3.4028234663852886E+38 * zoom.Value;
			double min = Math.Min(val, tmp2);
			double max = Math.Max(val, tmp2);
			if (!double.TryParse(value, out var result) || result < min || result > max)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min, max);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "F64位浮点数IEEE754":
		{
			double val6 = double.MinValue * zoom.Value;
			double tmp9 = double.MaxValue * zoom.Value;
			double min6 = Math.Min(val6, tmp9);
			double max6 = Math.Max(val6, tmp9);
			if (!double.TryParse(value, out var result7) || result7 < min6 || result7 > max6)
			{
				errorMessage = string.Format(LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_NumericalVerification"), min6, max6);
			}
			else
			{
				returnResult = true;
			}
			break;
		}
		case "日期":
		{
			if (CheckTime(value, new string[3] { "yyyy-MM-dd", "yyyy.MM.dd", "yyyy/MM/dd" }, out var _))
			{
				returnResult = true;
			}
			else
			{
				errorMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(dataType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Date");
			}
			break;
		}
		case "时间":
		{
			if (CheckTime(value, "HH:mm:ss", out var _))
			{
				returnResult = true;
			}
			else
			{
				errorMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(dataType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Time");
			}
			break;
		}
		case "日期时间":
		{
			if (CheckTime(value, new string[3] { "yyyy-MM-dd HH:mm:ss", "yyyy/MM/dd HH:mm:ss", "yyyy.MM.dd HH:mm:ss" }, out var _))
			{
				returnResult = true;
			}
			else
			{
				errorMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(dataType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Datetime");
			}
			break;
		}
		default:
			returnResult = true;
			break;
		}
		return returnResult;
	}

	public static string DataConvertToString(string argType, string argValue)
	{
		string result = string.Empty;
		object argResult = null;
		string argInfoMessage = null;
		if (DataConvert(argType, argValue, out argResult, out argInfoMessage) && argResult != null)
		{
			result = argResult.ToString();
			switch (argType)
			{
			case "日期":
				result = Convert.ToDateTime(result).ToShortDateString();
				break;
			case "时间":
				result = Convert.ToDateTime(result).ToLongTimeString();
				break;
			case "日期时间":
			case "日期/时间":
				result = Convert.ToDateTime(result).ToString();
				break;
			}
		}
		return result;
	}

	public static bool DataConvert(string argType, string argValue, out string argResult)
	{
		argResult = string.Empty;
		object data = null;
		string info = null;
		if (DataConvert(argType, argValue, out data, out info) && data != null)
		{
			argResult = data.ToString();
			switch (argType)
			{
			case "日期":
				argResult = Convert.ToDateTime(argResult).ToShortDateString();
				break;
			case "时间":
				argResult = Convert.ToDateTime(argResult).ToLongTimeString();
				break;
			case "日期时间":
			case "日期/时间":
				argResult = Convert.ToDateTime(argResult).ToString();
				break;
			}
			return true;
		}
		return false;
	}

	public static bool BoolDataConvert(string argValue)
	{
		object argResult = null;
		string info = null;
		if (DataConvert("二进制变量", argValue, out argResult, out info))
		{
			return (bool)argResult;
		}
		return false;
	}

	public static bool DataConvert(string argType, string argValue, out object argResult, out string argInfoMessage)
	{
		argResult = null;
		argInfoMessage = null;
		bool isSuccess = false;
		if (argValue == null)
		{
			return false;
		}
		if (argValue.ToLower() == "true")
		{
			argValue = "1";
		}
		else if (argValue.ToLower() == "false")
		{
			argValue = "0";
		}
		if (!string.IsNullOrEmpty(argType))
		{
			switch (argType)
			{
			case "二进制变量":
			{
				if (argValue == "1")
				{
					isSuccess = true;
					argResult = true;
					break;
				}
				if (argValue == "0")
				{
					isSuccess = true;
					argResult = false;
					break;
				}
				bool result7 = false;
				isSuccess = bool.TryParse(argValue, out result7);
				if (isSuccess)
				{
					argResult = result7;
				}
				else
				{
					argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Bool");
				}
				break;
			}
			case "有符号8位":
			case "有符号8位整型":
			{
				sbyte result2 = 0;
				isSuccess = sbyte.TryParse(argValue, out result2);
				if (isSuccess)
				{
					argResult = result2;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + sbyte.MinValue + " - " + sbyte.MaxValue;
				break;
			}
			case "无符号8位":
			case "无符号8位整型":
			{
				byte result11 = 0;
				isSuccess = byte.TryParse(argValue, out result11);
				if (isSuccess)
				{
					argResult = result11;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + (byte)0 + " - " + byte.MaxValue;
				break;
			}
			case "有符号16位":
			case "有符号16位整型":
			{
				short result9 = 0;
				isSuccess = short.TryParse(argValue, out result9);
				if (isSuccess)
				{
					argResult = result9;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + short.MinValue + " - " + short.MaxValue;
				break;
			}
			case "无符号16位":
			case "无符号16位整型":
			{
				ushort result4 = 0;
				isSuccess = ushort.TryParse(argValue, out result4);
				if (isSuccess)
				{
					argResult = result4;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + (ushort)0 + " - " + ushort.MaxValue;
				break;
			}
			case "有符号32位":
			case "有符号32位整型":
			{
				int result8 = 0;
				isSuccess = int.TryParse(argValue, out result8);
				if (isSuccess)
				{
					argResult = result8;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + int.MinValue + " - " + int.MaxValue;
				break;
			}
			case "无符号32位":
			case "无符号32位整型":
			{
				uint result5 = 0u;
				isSuccess = uint.TryParse(argValue, out result5);
				if (isSuccess)
				{
					argResult = result5;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + 0u + " - " + uint.MaxValue;
				break;
			}
			case "有符号64位":
			case "有符号64位整型":
			{
				long result12 = 0L;
				isSuccess = long.TryParse(argValue, out result12);
				if (isSuccess)
				{
					argResult = result12;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + long.MinValue + " - " + long.MaxValue;
				break;
			}
			case "无符号64位":
			case "无符号64位整型":
			{
				ulong result10 = 0uL;
				isSuccess = ulong.TryParse(argValue, out result10);
				if (isSuccess)
				{
					argResult = result10;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + 0uL + " - " + ulong.MaxValue;
				break;
			}
			case "F32位浮点数IEEE754":
			{
				float result6 = 0f;
				isSuccess = float.TryParse(argValue, out result6);
				if (isSuccess)
				{
					argResult = result6;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Float") + float.MinValue + " - " + float.MaxValue;
				break;
			}
			case "F64位浮点数IEEE754":
			{
				double result3 = 0.0;
				isSuccess = double.TryParse(argValue, out result3);
				if (isSuccess)
				{
					argResult = result3.ToString("R");
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Double") + double.MinValue + " - " + double.MaxValue;
				break;
			}
			case "日期":
			{
				isSuccess = DateTime.TryParse(argValue, out var tmp3);
				if (tmp3.Hour > 0 || tmp3.Minute > 0 || tmp3.Second > 0)
				{
					isSuccess = false;
				}
				if (isSuccess)
				{
					argResult = tmp3.ToShortDateString();
				}
				else
				{
					argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Date");
				}
				break;
			}
			case "日期时间":
			{
				isSuccess = DateTime.TryParse(argValue, out var tmp2);
				if (isSuccess)
				{
					argResult = tmp2.ToString();
				}
				else
				{
					argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Datetime");
				}
				break;
			}
			case "时间":
			{
				isSuccess = CheckTime(argValue, "HH:mm:ss", out var tmp);
				if (isSuccess)
				{
					argResult = tmp.ToLongTimeString();
					break;
				}
				isSuccess = false;
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Time");
				break;
			}
			case "定时器":
			{
				uint result = 0u;
				isSuccess = uint.TryParse(argValue, out result);
				if (isSuccess)
				{
					argResult = result;
					break;
				}
				argInfoMessage = LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_PECorrect") + LanguageHelper.FindResource(argType) + LanguageHelper.FindResource("SCMSExplorerData_ProtocolDataType_Integer") + 0u + " - " + uint.MaxValue;
				break;
			}
			default:
				isSuccess = true;
				argResult = argValue;
				break;
			}
		}
		return isSuccess;
	}

	public static bool IsIntDataType(string argType)
	{
		switch (argType)
		{
		case "有符号8位整型":
		case "无符号8位整型":
		case "有符号16位整型":
		case "无符号16位整型":
		case "有符号32位整型":
		case "无符号32位整型":
		case "有符号64位整型":
		case "无符号64位整型":
			return true;
		default:
			return false;
		}
	}

	public static bool IsNmericalDataType(string argType)
	{
		if (string.IsNullOrEmpty(argType))
		{
			return false;
		}
		switch (argType)
		{
		case "二进制变量":
		case "文本变量8位字符集":
		case "文本变量16位字符集":
		case "字符串":
		case "宽字符串":
		case "时间":
		case "日期":
		case "日期时间":
			return false;
		default:
			return true;
		}
	}

	public static bool IsIntegerDataType(string argType)
	{
		if (!IsNmericalDataType(argType))
		{
			return false;
		}
		return argType.Contains("整型");
	}

	public static bool IsRealDataType(string argType)
	{
		if (!IsNmericalDataType(argType))
		{
			return false;
		}
		return argType.Contains("浮点数");
	}

	public static bool IsTextDataType(string argType)
	{
		if (string.IsNullOrEmpty(argType))
		{
			return false;
		}
		switch (argType)
		{
		case "文本变量8位字符集":
		case "文本变量16位字符集":
		case "字符串":
		case "宽字符串":
		case "ASCII字符集":
			return true;
		default:
			return false;
		}
	}

	public static bool IsBoolDataType(string argType)
	{
		if (string.IsNullOrEmpty(argType))
		{
			return false;
		}
		if (argType == "二进制变量")
		{
			return true;
		}
		return false;
	}

	public static List<string> GetIntDataType()
	{
		return new List<string> { "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "有符号64位整型", "无符号64位整型" };
	}

	public static List<string> GetDateTimeType()
	{
		return new List<string> { "日期", "时间", "日期时间" };
	}

	public static List<string> GetNmericalDataType()
	{
		return new List<string> { "有符号8位整型", "无符号8位整型", "有符号16位整型", "无符号16位整型", "有符号32位整型", "无符号32位整型", "有符号64位整型", "无符号64位整型", "F32位浮点数IEEE754", "F64位浮点数IEEE754" };
	}

	public static List<string> GetBoolDataType()
	{
		return new List<string> { "二进制变量" };
	}

	private static bool IsTrueText(string argCondition, string argValue, string argCompare)
	{
		if (!(argCondition == "=="))
		{
			if (argCondition == "!=" && argValue != argCompare)
			{
				return true;
			}
		}
		else if (argValue == argCompare)
		{
			return true;
		}
		return false;
	}

	private static bool IsTrueBool(string argCondition, string argValue, string argCompare)
	{
		bool value1 = false;
		bool.TryParse(argValue, out value1);
		bool value2 = false;
		bool.TryParse(argCompare, out value2);
		if (!(argCondition == "=="))
		{
			if (argCondition == "!=" && value1 != value2)
			{
				return true;
			}
		}
		else if (value1 == value2)
		{
			return true;
		}
		return false;
	}

	private static bool IsTrueNmerical(string argCondition, string argValue, string argCompare)
	{
		decimal value1 = 0m;
		decimal.TryParse(argValue, out value1);
		decimal value2 = 0m;
		decimal.TryParse(argCompare, out value2);
		switch (argCondition)
		{
		case "==":
			if (value1 == value2)
			{
				return true;
			}
			break;
		case "!=":
			if (value1 != value2)
			{
				return true;
			}
			break;
		case ">":
			if (value1 > value2)
			{
				return true;
			}
			break;
		case "<":
			if (value1 < value2)
			{
				return true;
			}
			break;
		case ">=":
			if (value1 >= value2)
			{
				return true;
			}
			break;
		case "<=":
			if (value1 <= value2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public static bool IsTrue(string argCondition, string argType, string argValue, string argCompare)
	{
		if (IsTextDataType(argType))
		{
			return IsTrueText(argCondition, argValue, argCompare);
		}
		if (IsBoolDataType(argType))
		{
			return IsTrueBool(argCondition, argValue, argCompare);
		}
		if (IsNmericalDataType(argType))
		{
			return IsTrueNmerical(argCondition, argValue, argCompare);
		}
		return false;
	}

	public static bool ToSIOTTagValue(string dataType, ref string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		switch (dataType)
		{
		case "二进制变量":
		{
			if (bool.TryParse(value, out var boolValue))
			{
				value = (boolValue ? "1" : "0");
				return true;
			}
			if (double.TryParse(value, out var doubleValue))
			{
				value = ((doubleValue != 0.0) ? "1" : "0");
				return true;
			}
			return false;
		}
		case "日期":
		{
			if (CheckTime(value, new string[3] { "yyyy-MM-dd", "yyyy.MM.dd", "yyyy/MM/dd" }, out var tmp2))
			{
				value = tmp2.ToString("yyyyMMdd");
				return true;
			}
			return false;
		}
		case "时间":
		{
			if (CheckTime(value, new string[1] { "HH:mm:ss" }, out var tmp3))
			{
				value = tmp3.ToString("HHmmss");
				return true;
			}
			return false;
		}
		case "日期时间":
		{
			string format = "yyyyMMddTHHmmssZ";
			if (CheckTime(value, new string[3] { "yyyy-MM-dd HH:mm:ss", "yyyy/MM/dd HH:mm:ss", "yyyy.MM.dd HH:mm:ss" }, out var tmp))
			{
				value = tmp.ToUniversalTime().ToString();
				value = tmp.ToUniversalTime().ToString(format);
				return true;
			}
			return false;
		}
		default:
			return true;
		}
	}

	public static bool CheckTime(string str, string format, out DateTime dt)
	{
		return CheckTime(str, new string[1] { format }, out dt);
	}

	public static bool CheckTime(string str, string[] formats, out DateTime dt)
	{
		dt = DateTime.MinValue;
		if (formats == null || formats.Length == 0)
		{
			throw new NullReferenceException("the formats can not be null or empth");
		}
		foreach (string format in formats)
		{
			if (DateTime.TryParseExact(str, format, CultureInfo.CurrentCulture, DateTimeStyles.None, out dt))
			{
				return true;
			}
		}
		return false;
	}
}
