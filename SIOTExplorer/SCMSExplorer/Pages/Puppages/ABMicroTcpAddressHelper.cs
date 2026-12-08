using System;
using System.Collections.Generic;
using System.Linq;

namespace SCMSExplorer.Pages.Puppages;

public class ABMicroTcpAddressHelper
{
	public const int MaxASCIILength = 256;

	public const string Input = "输入(I)";

	public const string Output = "输出(O)";

	public const string BitFile = "位文件(B)";

	public const string ByteFile = "字文件(N)";

	public const string StatesFile = "状态文件(S)";

	public const string TimerFile = "定时器(T)";

	public const string CounterFile = "计数器(C)";

	public const string ControlFile = "控制文件(R)";

	public const string LongByteFile = "长字文件(L)";

	public const string FloatFile = "浮点文件(F)";

	public const string StringFile = "字符串文件(ST)";

	public const string ASCIIFile = "ASCII文件(A)";

	private static Dictionary<string, List<ABMicroTcpAddressObject>> _dicAddressContext = new Dictionary<string, List<ABMicroTcpAddressObject>>();

	private static bool ValidataCPUNotch(string p, out string errorMsg, int min = 0, int max = 38)
	{
		errorMsg = null;
		int result;
		if (string.IsNullOrEmpty(p))
		{
			errorMsg = "插槽号不允许为空";
		}
		else if (int.TryParse(p, out result))
		{
			if (result < min || result > max)
			{
				errorMsg = $"插槽号格式不正确，请输入{min}-{max}的整数";
			}
		}
		else
		{
			errorMsg = $"插槽号格式不正确，请输入{min}-{max}的整数";
		}
		return string.IsNullOrEmpty(errorMsg);
	}

	private static bool ValidataBit(string p, out string errorMsg, int min = 0, int max = 15)
	{
		errorMsg = null;
		int result;
		if (string.IsNullOrEmpty(p))
		{
			errorMsg = "位不允许为空";
		}
		else if (int.TryParse(p, out result))
		{
			if (result < min || result > max)
			{
				errorMsg = $"位格式不正确，请输入{min}-{max}的整数";
			}
		}
		else
		{
			errorMsg = $"位格式不正确，请输入{min}-{max}的整数";
		}
		return string.IsNullOrEmpty(errorMsg);
	}

	private static bool ValidataStateBits(string bit, List<string> stateBits, Action funcErrorMsg)
	{
		if (stateBits.Contains(bit))
		{
			return true;
		}
		funcErrorMsg?.Invoke();
		return false;
	}

	private static bool ValidataFileNo(string p, out string errorMsg, int min = 0, int max = 255)
	{
		errorMsg = null;
		int result;
		if (string.IsNullOrEmpty(p))
		{
			errorMsg = "文件编号不允许为空";
		}
		else if (int.TryParse(p, out result))
		{
			if (result < min || result > max)
			{
				errorMsg = $"文件编号格式不正确，请输入{min}-{max}的整数";
			}
		}
		else
		{
			errorMsg = $"文件编号格式不正确，请输入{min}-{max}的整数";
		}
		return string.IsNullOrEmpty(errorMsg);
	}

	private static bool ValidataElementNo(string p, out string errorMsg, int min = 0, int max = 255)
	{
		errorMsg = null;
		int result;
		if (string.IsNullOrEmpty(p))
		{
			errorMsg = "元素编号不允许为空";
		}
		else if (int.TryParse(p, out result))
		{
			if (result < min || result > max)
			{
				errorMsg = $"元素编号格式不正确，请输入{min}-{max}的整数";
			}
		}
		else
		{
			errorMsg = $"元素编号格式不正确，请输入{min}-{max}的整数";
		}
		return string.IsNullOrEmpty(errorMsg);
	}

	private static bool ValidataLength(string p, out string errorMsg, int min = 1, int max = 256)
	{
		errorMsg = null;
		int result;
		if (string.IsNullOrEmpty(p))
		{
			errorMsg = "长度不允许为空";
		}
		else if (int.TryParse(p, out result))
		{
			if (result < min || result > max)
			{
				errorMsg = $"长度格式不正确，请输入{min}-{max}的整数";
			}
		}
		else
		{
			errorMsg = $"长度格式不正确，请输入{min}-{max}的整数";
		}
		return string.IsNullOrEmpty(errorMsg);
	}

	private static bool GetIncreasingNo(string oldValue, out string result, int interval = 1, int max = 255)
	{
		result = null;
		if (int.TryParse(oldValue, out var result2))
		{
			result2 += interval;
			if (result2 > max)
			{
				return false;
			}
			result = result2.ToString();
			return true;
		}
		return false;
	}

	public static ABMicroTcpAddressObject InputBuilder(bool isShowBit = false)
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "输入(I)",
			FileTypeID = "I",
			FileNo = "1",
			CPUNotch = "0",
			Bit = "0",
			IsShowCPUNotch = true,
			IsEnableFileNo = false,
			IsShowElementNo = false,
			IsShowBit = isShowBit,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataCPUNotch(p.CPUNotch, out errorMsg) || (isShowBit && !ValidataBit(p.Bit, out errorMsg)) || p.FileNo != "1"))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject OutputBuilder(bool isShowBit = false)
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "输出(O)",
			FileTypeID = "O",
			FileNo = "0",
			CPUNotch = "0",
			Bit = "0",
			IsShowCPUNotch = true,
			IsEnableFileNo = false,
			IsShowElementNo = false,
			IsShowBit = isShowBit,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataCPUNotch(p.CPUNotch, out errorMsg) || (isShowBit && !ValidataBit(p.Bit, out errorMsg)) || p.FileNo != "0"))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject BitFileBuilder()
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "位文件(B)",
			FileTypeID = "B",
			FileNo = "3",
			ElementNo = "0",
			Bit = "0",
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = true,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 3) || !ValidataElementNo(p.ElementNo, out errorMsg) || !ValidataBit(p.Bit, out errorMsg)))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject ByteFileBuilder(bool isShowBit = false)
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "字文件(N)",
			FileTypeID = "N",
			FileNo = "7",
			ElementNo = "0",
			Bit = "0",
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = isShowBit,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 7) || !ValidataElementNo(p.ElementNo, out errorMsg) || (isShowBit && !ValidataBit(p.Bit, out errorMsg))))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject LongByteFileBuilder()
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "长字文件(L)",
			FileTypeID = "L",
			FileNo = "9",
			ElementNo = "0",
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = false,
			IsShowStateBits = false,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 9) || !ValidataElementNo(p.ElementNo, out errorMsg)))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject FloatFileBuilder()
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "浮点文件(F)",
			FileTypeID = "F",
			FileNo = "8",
			ElementNo = "0",
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = false,
			IsShowStateBits = false,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 8) || !ValidataElementNo(p.ElementNo, out errorMsg)))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject StringFileBuilder()
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "字符串文件(ST)",
			FileTypeID = "ST",
			FileNo = "9",
			ElementNo = "0",
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = false,
			IsShowStateBits = false,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 9) || !ValidataElementNo(p.ElementNo, out errorMsg)))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject ASCIIFileBuilder()
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "ASCII文件(A)",
			FileTypeID = "A",
			FileNo = "9",
			ElementNo = "0",
			Length = "1",
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = false,
			IsShowStateBits = false,
			IsShowChildElementNos = false,
			IsShowLength = true,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 9) || !ValidataElementNo(p.ElementNo, out errorMsg) || !ValidataLength(p.Length, out errorMsg)))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject StatesFileBuilder(bool isShowBit = false)
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "状态文件(S)",
			FileTypeID = "S",
			FileNo = "2",
			ElementNo = "0",
			Bit = "0",
			IsShowCPUNotch = false,
			IsEnableFileNo = false,
			IsShowElementNo = true,
			IsShowBit = isShowBit,
			IsShowChildElementNos = false,
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataElementNo(p.ElementNo, out errorMsg, 0, 163) || (isShowBit && !ValidataBit(p.Bit, out errorMsg)) || p.FileNo != "2"))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject TimerFileBuilder(bool isShowBit = false, bool isShowChildElement = false)
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "定时器(T)",
			FileTypeID = "T",
			FileNo = "4",
			ElementNo = "0",
			StateBits = (isShowBit ? new List<string> { "DN", "TT", "EN" } : null),
			Bit = (isShowBit ? "DN" : null),
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = false,
			IsShowStateBits = isShowBit,
			IsShowChildElementNos = isShowChildElement,
			ChildElementNos = (isShowChildElement ? new List<string> { "PRE", "ACC" } : null),
			ChildElementNo = (isShowChildElement ? "PRE" : null),
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 4) || !ValidataElementNo(p.ElementNo, out errorMsg) || (p.IsShowStateBits && !ValidataStateBits(p.Bit, p.StateBits, () =>
				{
					errorMsg = "状态位不正确！";
				})) || (p.IsShowChildElementNos && !ValidataStateBits(p.ChildElementNo, p.ChildElementNos, () =>
				{
					errorMsg = "次级元素不正确！";
				}))))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject CounterFileBuilder(bool isShowBit = false, bool isShowChildElement = false)
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "计数器(C)",
			FileTypeID = "C",
			FileNo = "5",
			ElementNo = "0",
			StateBits = (isShowBit ? new List<string> { "UN", "OV", "DN", "CD", "CU" } : null),
			Bit = (isShowBit ? "DN" : null),
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = false,
			IsShowStateBits = isShowBit,
			IsShowChildElementNos = isShowChildElement,
			ChildElementNos = (isShowChildElement ? new List<string> { "PRE", "ACC" } : null),
			ChildElementNo = (isShowChildElement ? "PRE" : null),
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 5) || !ValidataElementNo(p.ElementNo, out errorMsg) || (p.IsShowStateBits && !ValidataStateBits(p.Bit, p.StateBits, () =>
				{
					errorMsg = "状态位不正确！";
				})) || (p.IsShowChildElementNos && !ValidataStateBits(p.ChildElementNo, p.ChildElementNos, () =>
				{
					errorMsg = "次级元素不正确！";
				}))))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	public static ABMicroTcpAddressObject ControlFileBuilder(bool isShowBit = false, bool isShowChildElement = false)
	{
		return new ABMicroTcpAddressObject
		{
			FileTypeName = "控制文件(R)",
			FileTypeID = "R",
			FileNo = "6",
			ElementNo = "0",
			StateBits = (isShowBit ? new List<string> { "FD", "RN", "UL", "ER", "EM", "DN", "EU", "EN" } : null),
			Bit = (isShowBit ? "DN" : null),
			IsShowCPUNotch = false,
			IsShowElementNo = true,
			IsShowBit = false,
			IsShowStateBits = isShowBit,
			IsShowChildElementNos = isShowChildElement,
			ChildElementNos = (isShowChildElement ? new List<string> { "LEN", "POS" } : null),
			ChildElementNo = (isShowChildElement ? "LEN" : null),
			FuncValidate = (ABMicroTcpAddressObject p) =>
			{
				string errorMsg = null;
				if (p != null && (!ValidataFileNo(p.FileNo, out errorMsg, 6) || !ValidataElementNo(p.ElementNo, out errorMsg) || (p.IsShowStateBits && !ValidataStateBits(p.Bit, p.StateBits, () =>
				{
					errorMsg = "状态位不正确！";
				})) || (p.IsShowChildElementNos && !ValidataStateBits(p.ChildElementNo, p.ChildElementNos, () =>
				{
					errorMsg = "次级元素不正确！";
				}))))
				{
					p.ErrorMsg = errorMsg;
					return false;
				}
				return true;
			}
		};
	}

	private ABMicroTcpAddressHelper()
	{
	}

	public static List<ABMicroTcpAddressObject> GetListABMicroTcpAddressObject(string dataType, bool isReload = false)
	{
		if (isReload && _dicAddressContext.ContainsKey(dataType))
		{
			_dicAddressContext.Remove(dataType);
		}
		if (!_dicAddressContext.ContainsKey(dataType))
		{
			switch (dataType)
			{
			case "二进制变量":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject>
				{
					InputBuilder(isShowBit: true),
					OutputBuilder(isShowBit: true),
					BitFileBuilder(),
					ByteFileBuilder(isShowBit: true),
					StatesFileBuilder(isShowBit: true),
					TimerFileBuilder(isShowBit: true),
					CounterFileBuilder(isShowBit: true),
					ControlFileBuilder(isShowBit: true)
				};
				break;
			case "有符号16位整型":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject>
				{
					ByteFileBuilder(),
					StatesFileBuilder(),
					TimerFileBuilder(isShowBit: false, isShowChildElement: true),
					CounterFileBuilder(isShowBit: false, isShowChildElement: true),
					ControlFileBuilder(isShowBit: false, isShowChildElement: true)
				};
				break;
			case "无符号16位整型":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject>
				{
					InputBuilder(),
					OutputBuilder()
				};
				break;
			case "有符号32位整型":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject> { LongByteFileBuilder() };
				break;
			case "无符号32位整型":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject> { ByteFileBuilder() };
				break;
			case "F32位浮点数IEEE754":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject> { FloatFileBuilder() };
				break;
			case "字符串":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject> { StringFileBuilder() };
				break;
			case "ASCII字符集":
				_dicAddressContext[dataType] = new List<ABMicroTcpAddressObject> { ASCIIFileBuilder() };
				break;
			default:
				return null;
			}
		}
		return _dicAddressContext[dataType];
	}

	public static bool IsAddressValidate(string dataType, string address, out ABMicroTcpAddressObject addressObject)
	{
		addressObject = null;
		if (string.IsNullOrEmpty(address))
		{
			return false;
		}
		List<ABMicroTcpAddressObject> listABMicroTcpAddressObject = GetListABMicroTcpAddressObject(dataType);
		if (dataType == "字符串")
		{
			addressObject = listABMicroTcpAddressObject.FirstOrDefault((ABMicroTcpAddressObject p) => p.FileTypeName == "字符串文件(ST)");
		}
		else
		{
			addressObject = listABMicroTcpAddressObject.FirstOrDefault((ABMicroTcpAddressObject p) => p.FileTypeID == address.FirstOrDefault().ToString());
		}
		if (addressObject == null)
		{
			return false;
		}
		string[] array = address.Split(':');
		if (array.Length == 2)
		{
			if (array[0].StartsWith(addressObject.FileTypeID))
			{
				addressObject.FileNo = array[0].Substring(addressObject.FileTypeID.Length, array[0].Length - addressObject.FileTypeID.Length);
				string text = array[1];
				switch (dataType)
				{
				case "二进制变量":
					switch (addressObject.FileTypeName)
					{
					case "输入(I)":
					case "输出(O)":
					{
						string[] array4 = text.Split('/');
						if (array4.Length == 2)
						{
							addressObject.CPUNotch = array4[0];
							addressObject.Bit = array4[1];
							break;
						}
						return false;
					}
					case "位文件(B)":
					case "字文件(N)":
					case "状态文件(S)":
					case "定时器(T)":
					case "计数器(C)":
					case "控制文件(R)":
					{
						string[] array3 = text.Split('/');
						if (array3.Length == 2)
						{
							addressObject.ElementNo = array3[0];
							addressObject.Bit = array3[1];
							break;
						}
						return false;
					}
					}
					break;
				case "有符号16位整型":
					switch (addressObject.FileTypeName)
					{
					case "字文件(N)":
					case "状态文件(S)":
						addressObject.ElementNo = text;
						break;
					case "定时器(T)":
					case "计数器(C)":
					case "控制文件(R)":
					{
						string[] array2 = text.Split('.');
						if (array2.Length >= 2)
						{
							addressObject.ElementNo = array2[0];
							addressObject.ChildElementNo = array2[1];
							break;
						}
						return false;
					}
					}
					break;
				case "无符号16位整型":
					addressObject.CPUNotch = text;
					break;
				case "有符号32位整型":
				case "无符号32位整型":
				case "F32位浮点数IEEE754":
				case "字符串":
				case "ASCII字符集":
					addressObject.ElementNo = text;
					break;
				}
				return addressObject.Validate();
			}
			return false;
		}
		return false;
	}

	public static string IncreasingAddress(string dataType, int length, ABMicroTcpAddressObject addressObject)
	{
		string text = null;
		switch (dataType)
		{
		case "二进制变量":
			switch (addressObject.FileTypeName)
			{
			case "输入(I)":
			case "输出(O)":
			{
				int.TryParse(addressObject.Bit, out var result8);
				result8++;
				if (result8 > 15)
				{
					addressObject.Bit = "0";
					GetIncreasingNo(addressObject.CPUNotch, out var result9, 1, 38);
					addressObject.CPUNotch = result9;
				}
				else
				{
					addressObject.Bit = result8.ToString();
				}
				text = addressObject.CPUNotch + "/" + addressObject.Bit;
				break;
			}
			case "位文件(B)":
			case "字文件(N)":
			{
				int.TryParse(addressObject.Bit, out var result6);
				result6++;
				if (result6 > 15)
				{
					addressObject.Bit = "0";
					GetIncreasingNo(addressObject.ElementNo, out var result7);
					addressObject.ElementNo = result7;
				}
				else
				{
					addressObject.Bit = result6.ToString();
				}
				text = addressObject.ElementNo + "/" + addressObject.Bit;
				break;
			}
			case "状态文件(S)":
			{
				int.TryParse(addressObject.Bit, out var result4);
				result4++;
				if (result4 > 15)
				{
					addressObject.Bit = "0";
					GetIncreasingNo(addressObject.ElementNo, out var result5, 1, 163);
					addressObject.ElementNo = result5;
				}
				else
				{
					addressObject.Bit = result4.ToString();
				}
				text = addressObject.ElementNo + "/" + addressObject.Bit;
				break;
			}
			case "定时器(T)":
			case "计数器(C)":
			case "控制文件(R)":
			{
				GetIncreasingNo(addressObject.ElementNo, out var result3);
				addressObject.ElementNo = result3;
				text = addressObject.ElementNo + "/" + addressObject.Bit;
				break;
			}
			}
			break;
		case "有符号16位整型":
			switch (addressObject.FileTypeName)
			{
			case "字文件(N)":
			case "状态文件(S)":
			{
				GetIncreasingNo(addressObject.ElementNo, out var result13);
				addressObject.ElementNo = result13;
				text = addressObject.ElementNo ?? "";
				break;
			}
			case "定时器(T)":
			case "计数器(C)":
			case "控制文件(R)":
			{
				GetIncreasingNo(addressObject.ElementNo, out var result12);
				addressObject.ElementNo = result12;
				text = addressObject.ElementNo + "." + addressObject.ChildElementNo;
				break;
			}
			}
			break;
		case "无符号16位整型":
		{
			GetIncreasingNo(addressObject.CPUNotch, out var result11, 1, 38);
			addressObject.CPUNotch = result11;
			text = addressObject.CPUNotch ?? "";
			break;
		}
		case "有符号32位整型":
		{
			int interval2 = 1;
			if (addressObject.FileTypeName == "字文件(N)")
			{
				interval2 = 2;
			}
			GetIncreasingNo(addressObject.ElementNo, out var result10, interval2);
			addressObject.ElementNo = result10;
			text = addressObject.ElementNo ?? "";
			break;
		}
		case "无符号32位整型":
		{
			GetIncreasingNo(addressObject.ElementNo, out var result15, 2);
			addressObject.ElementNo = result15;
			text = addressObject.ElementNo ?? "";
			break;
		}
		case "F32位浮点数IEEE754":
		{
			int interval = 1;
			if (addressObject.FileTypeName == "字文件(N)")
			{
				interval = 2;
			}
			GetIncreasingNo(addressObject.ElementNo, out var result2, interval);
			addressObject.ElementNo = result2;
			text = addressObject.ElementNo ?? "";
			break;
		}
		case "字符串":
		{
			GetIncreasingNo(addressObject.ElementNo, out var result14);
			addressObject.ElementNo = result14;
			text = addressObject.ElementNo ?? "";
			break;
		}
		case "ASCII字符集":
		{
			GetIncreasingNo(addressObject.ElementNo, out var result, (length == 0) ? 1 : length);
			addressObject.ElementNo = result;
			text = addressObject.ElementNo ?? "";
			break;
		}
		}
		return addressObject.FileTypeID + addressObject.FileNo + ":" + text;
	}
}
