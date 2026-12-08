using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ProtocalManagement;
using SCMSExplorer.Pages.Puppages;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;

namespace SCMSExplorer;

public class WholeImportHelper
{
	public class ModbusSerialParasObject
	{
		public string PKey { get; set; }

		public string PName { get; set; }

		public string Sample { get; set; }

		public Func<string, bool> FormatFunc { get; set; }

		public ModbusSerialParasObject(string pKey, string pName, string sample, Func<string, bool> formatFunc)
		{
			PKey = pKey;
			PName = pName;
			Sample = sample;
			FormatFunc = formatFunc;
		}
	}

	public static readonly List<string> YesNo = new List<string> { "True", "False" };

	public static readonly string YesNoStr = "True或False";

	public static readonly List<string> Protocals = new List<string>
	{
		"S7_TCP", "Modbus_TCP", "MC3E_Binary_Ethernet", "MCA1E_Binary_Ethernet", "OPC_DA", "OPC_UA", "Fins_TCP", "KV_HostLinkEth", "EtherNet/IP_CIP", "Modbus_Serial",
		"AB_Micro_TCP", "CAN_BUS"
	};

	public static readonly string ProtocalsStr = "S7_TCP、Modbus_TCP、OPC_DA、OPC_UA、MC3E_Binary_Ethernet、MCA1E_Binary_Ethernet、Fins_TCP、Modbus_Serial、AB_Micro_TCP或CAN_BUS";

	public static readonly List<string> SwitchAlarmConditions = new List<string> { "等于", "不等于", "==", "!=" };

	public static readonly string SwitchAlarmConditionsStr = "等于(==)或不等于(!=)";

	public static readonly List<string> AllAlarmConditions = new List<string>
	{
		"等于", "不等于", "大于", "大于等于", "小于", "小于等于", "==", "!=", ">", ">=",
		"<", "<="
	};

	public static readonly string AllAlarmConditionsStr = "等于(==)、不等于(!=)、大于(>)、大于等于(>=)、小于(<)、小于等于(<=)";

	public static readonly List<string> AlarmLevels = new List<string> { "HH", "H", "L", "LL" };

	public static readonly string AlarmLevelsStr = "HH、H、L或LL";

	public static readonly List<string> SwitchLimits = new List<string> { "true", "false", "1", "0" };

	public static readonly string SwitchLimitsStr = "true(1)或false(0)";

	public static readonly List<string> ModbusByteOrder = new List<string> { "2143", "4321", "1234", "3412" };

	private const string emptyInfo = "【设备参数】缺少{0}({1})，请添加，格式为<{0}= {2}>";

	private const string dumplcateInfo = "【设备参数】{0}({1})重复，请只保留一项";

	private const string formatInfo = "【设备参数】{0}({1})格式不正确，格式为<{0}= {2}>";

	public static readonly List<string> CommonByteOrder = new List<string> { "1234", "2143" };

	public static readonly List<string> OPCUASecurityMode = new List<string> { "不加密" };

	public static readonly List<string> OPCUASecurityPolicy = new List<string> { "不加密" };

	public static readonly List<string> OPCUAUserIdentity = new List<string> { "匿名" };

	public static bool InnerMaxMinFormat(string string_max, string string_datatype, string string_MaxMin, string name)
	{
		switch (string_datatype)
		{
		case "二进制变量":
			if (!string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<二进制变量>的变量<" + name + ">不存在" + string_MaxMin + "！");
				return false;
			}
			break;
		case "有符号8位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!sbyte.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + sbyte.MinValue + " 至 " + sbyte.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "无符号8位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!byte.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + (byte)0 + " 至 " + byte.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "有符号16位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!short.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + short.MinValue + " 至 " + short.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "无符号16位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!ushort.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + (ushort)0 + " 至 " + ushort.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "有符号32位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!int.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + int.MinValue + " 至 " + int.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "无符号32位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!uint.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + 0u + " 至 " + uint.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "有符号64位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!long.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + long.MinValue + " 至 " + long.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "无符号64位整型":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!ulong.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + 0uL + " 至 " + ulong.MaxValue + " 的整数！");
				return false;
			}
			break;
		}
		case "F32位浮点数IEEE754":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!float.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "的输入范围为 " + float.MinValue + " 至 " + float.MaxValue + " ，有效位为7位！");
				return false;
			}
			break;
		}
		case "F64位浮点数IEEE754":
		{
			if (string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">的" + string_MaxMin + "不能为空！");
				return false;
			}
			if (!double.TryParse(string_max, out var _))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">" + string_MaxMin + "格式不正确，输入范围为 -1.7976931348623157E+308 至 1.7976931348623157E+308 ，有效位为15位！");
				return false;
			}
			break;
		}
		case "字符串":
			if (!string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">不存在" + string_MaxMin + "！");
				return false;
			}
			break;
		case "日期时间":
			if (!string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">不存在" + string_MaxMin + "！");
				return false;
			}
			break;
		case "日期":
			if (!string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">不存在" + string_MaxMin + "！");
				return false;
			}
			break;
		case "时间":
			if (!string.IsNullOrEmpty(string_max))
			{
				SYCMessageBox.Show("数据类型为<" + string_datatype + ">的变量<" + name + ">不存在" + string_MaxMin + "！");
				return false;
			}
			break;
		}
		return true;
	}

	public static string S7Paras(string paraStr, out List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.ToLower().Split('|').ToList();
		List<string> list = source.Where((string l) => l.Contains("ipaddress")).ToList();
		if (list.Count == 0)
		{
			return "【设备参数】缺少IPAddress(IP地址)，请添加，格式为<IPAddress=192.168.1.1>";
		}
		if (list.Count > 1)
		{
			return "【设备参数】IPAddress(IP地址)重复，请只保留一项";
		}
		string[] array = list[0].Split('=');
		if (array.Length != 2 || !IPRex(array[1]))
		{
			return "【设备参数】IPAddress(IP地址)格式不正确，格式为<IPAddress=192.168.1.1>";
		}
		scmsPLCInfo item = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "ServerName",
			pParamSort = 1,
			pParamValue = array[1],
			pParamChinese = "设备IP地址"
		};
		scmsPLCInfoList.Add(item);
		List<string> list2 = source.Where((string l) => l.Contains("rack")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少Rack(机架号)，请添加，格式为<Rack=0>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】缺少Rack(机架号)重复，请只保留一项";
		}
		array = list2[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】Rack(机架号)格式不正确，格式为<Rack=0>";
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2) || result2 < 0)
		{
			return "【设备参数】Rack(机架号)格式不正确，格式为<Rack=0>，输入一个不小于0的整数";
		}
		scmsPLCInfo item2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "Rack",
			pParamSort = 2,
			pParamValue = array[1],
			pParamChinese = "机架号"
		};
		scmsPLCInfoList.Add(item2);
		List<string> list3 = source.Where((string l) => l.Contains("slot")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少Slot(CPU槽号)，请添加，格式为<Slot=0>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】缺少Slot(CPU槽号)重复，请只保留一项";
		}
		array = list3[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】Slot(CPU槽号)格式不正确，格式为<Slot=0>";
		}
		int result3 = 0;
		if (!int.TryParse(array[1], out result3) || result3 < 0)
		{
			return "【设备参数】Slot(CPU槽号)格式不正确，格式为<Slot=0>，输入一个不小于0的整数";
		}
		scmsPLCInfo item3 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "Slot",
			pParamSort = 3,
			pParamValue = array[1],
			pParamChinese = "CPU槽号"
		};
		scmsPLCInfoList.Add(item3);
		return result;
	}

	public static string ModbusParas(string paraStr, out List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.ToLower().Split('|').ToList();
		List<string> list = source.Where((string l) => l.Contains("ipaddress")).ToList();
		if (list.Count == 0)
		{
			return "【设备参数】缺少IPAddress(IP地址)，请添加，格式为<IPAddress=192.168.1.1>";
		}
		if (list.Count > 1)
		{
			return "【设备参数】IPAddress(IP地址)重复，请只保留一项";
		}
		string[] array = list[0].Split('=');
		if (array.Length != 2 || !IPRex(array[1]))
		{
			return "【设备参数】IPAddress(IP地址)格式不正确，格式为<IPAddress=192.168.1.1>";
		}
		scmsPLCInfo item = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "ServerName",
			pParamSort = 1,
			pParamValue = array[1],
			pParamChinese = "设备IP地址"
		};
		scmsPLCInfoList.Add(item);
		List<string> list2 = source.Where((string l) => l.Contains("deviceid")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少DeviceID(设备ID)，请添加，格式为<DeviceID=1>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】DeviceID(设备ID)重复，请只保留一项";
		}
		array = list2[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】DeviceID(设备ID)格式不正确，格式为<DeviceID=1>";
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2) || result2 < 0)
		{
			return "【设备参数】DeviceID(设备ID)格式不正确，格式为<DeviceID=1>，输入一个不小于0的整数";
		}
		scmsPLCInfo item2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "DeviceID",
			pParamSort = 2,
			pParamValue = array[1],
			pParamChinese = "设备ID"
		};
		scmsPLCInfoList.Add(item2);
		List<string> list3 = source.Where((string l) => l.Contains("port")).ToList();
		if (list3.Count == 0)
		{
			return "【设备参数】缺少Port(端口号)，请添加，格式为<Prot=502>";
		}
		if (list3.Count > 1)
		{
			return "【设备参数】Port(端口号)重复，请只保留一项";
		}
		array = list3[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>";
		}
		int result3 = 0;
		if (!int.TryParse(array[1], out result3) || result3 < 0)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>，输入一个不小于0的整数";
		}
		scmsPLCInfo item3 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "Port",
			pParamSort = 3,
			pParamValue = array[1],
			pParamChinese = "端口号"
		};
		scmsPLCInfoList.Add(item3);
		List<string> list4 = source.Where((string l) => l.Contains("timeout")).ToList();
		if (list4.Count == 0)
		{
			return "【设备参数】缺少TimeOut(超时时间)，请添加，格式为<TimeOut=1000>";
		}
		if (list4.Count > 1)
		{
			return "【设备参数】TimeOut(超时时间)重复，请只保留一项";
		}
		array = list4[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】TimeOut(超时时间)格式不正确，格式为<TimeOut=1000>";
		}
		int result4 = 0;
		if (!int.TryParse(array[1], out result4) || result4 < 0)
		{
			return "【设备参数】TimeOut(超时时间)格式不正确，格式为<TimeOut=1000>，输入一个不小于0的整数";
		}
		scmsPLCInfo item4 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "TimeOut",
			pParamSort = 4,
			pParamValue = array[1],
			pParamChinese = "超时时间"
		};
		scmsPLCInfoList.Add(item4);
		List<string> list5 = source.Where((string l) => l.Contains("byteorder") && !l.Contains("strbyteorder")).ToList();
		if (list5.Count == 0)
		{
			return "【设备参数】缺少ByteOrder(32位字节顺序)，请添加，格式为<ByteOrder=2143>";
		}
		if (list5.Count > 1)
		{
			return "【设备参数】ByteOrder(32位字节顺序)重复，请只保留一项";
		}
		array = list5[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】ByteOrder(32位字节顺序)格式不正确，格式为<ByteOrder=2143>";
		}
		if (!ModbusByteOrder.Contains(array[1]))
		{
			return "【设备参数】ByteOrder(32位字节顺序)格式不正确，格式为<ByteOrder=2143>，只能输入2143、4321、1234或3412";
		}
		scmsPLCInfo item5 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "ByteOrder",
			pParamSort = 5,
			pParamValue = array[1],
			pParamChinese = "32位字节顺序"
		};
		scmsPLCInfoList.Add(item5);
		List<string> list6 = source.Where((string l) => l.Contains("strbyteorder")).ToList();
		if (list6.Count == 0)
		{
			return "【设备参数】缺少StrByteOrder(字符串字节顺序)，请添加，格式为<StrByteOrder=2143>";
		}
		if (list6.Count > 1)
		{
			return "【设备参数】StrByteOrder(字符串字节顺序)重复，请只保留一项";
		}
		array = list6[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】StrByteOrder(字符串字节顺序)格式不正确，格式为<StrByteOrder=2143>";
		}
		if (!ModbusByteOrder.Contains(array[1]))
		{
			return "【设备参数】StrByteOrder(字符串字节顺序)格式不正确，格式为<StrByteOrder=2143>，只能输入2143、4321、1234或3412";
		}
		scmsPLCInfo item6 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "StrByteOrder",
			pParamSort = 6,
			pParamValue = array[1],
			pParamChinese = "字符串字节顺序"
		};
		scmsPLCInfoList.Add(item6);
		return result;
	}

	public static string ModbusSerialParas(string paraStr, ref List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID, string deviceName, string protocalName, SiteParams siteParam)
	{
		string result = null;
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.Split('|').ToList();
		short num = 1;
		ModbusSerialParasObject[] array = BulidParamBaseDatas(protocalName);
		foreach (ModbusSerialParasObject po in array)
		{
			string[] array2 = null;
			List<string> list = source.Where((string l) => l.StartsWith(po.PKey)).ToList();
			if (po.PKey == "Addr_")
			{
				if (list.Count == 0)
				{
					return string.Format("【设备参数】缺少{0}({1})，请添加，格式为<{0}= {2}>", "Addr_X", po.PName, po.Sample);
				}
				foreach (string item3 in list)
				{
					array2 = item3.Split('=');
					if (array2.Length < 2 || !po.FormatFunc(array2[1]))
					{
						result = string.Format("【设备参数】{0}({1})格式不正确，格式为<{0}= {2}>", array2[0], po.PName, po.Sample);
						return result;
					}
					if (!string.IsNullOrEmpty(siteParam?.rule))
					{
						try
						{
							if (!Regex.IsMatch(array2[0].Split('_')[1], siteParam?.rule))
							{
								result = string.Format("【设备参数】" + array2[0] + "(" + po.PName + ")格式不正确！" + siteParam?.ruleErrorMessage);
								return result;
							}
						}
						catch (Exception)
						{
							result = "【设备参数】" + array2[0] + "(" + po.PName + ")发生错误！" + siteParam?.ruleErrorMessage + "!";
							return result;
						}
					}
					scmsPLCInfo item = new scmsPLCInfo
					{
						iId = Guid.NewGuid(),
						pId = deviceID,
						pParam = array2[0],
						pParamSort = num++,
						pParamValue = array2[1],
						pParamChinese = po.PName
					};
					scmsPLCInfoList.Add(item);
				}
				IGrouping<string, string> grouping = (from e in list
					group e by e.Split('=')[0].Split('_')[1]).FirstOrDefault((IGrouping<string, string> e) => e.Count() > 1);
				if (grouping != null)
				{
					return "【设备参数】站点号" + grouping.Key + "重复，请只保留一项";
				}
				grouping = (from e in list
					group e by e.Split('=')[1]).FirstOrDefault((IGrouping<string, string> e) => e.Count() > 1);
				if (grouping != null)
				{
					return "【设备参数】站点名称" + grouping.Key + "重复，请只保留一项";
				}
			}
			else
			{
				if (list.Count == 0)
				{
					return string.Format("【设备参数】缺少{0}({1})，请添加，格式为<{0}= {2}>", po.PKey, po.PName, po.Sample);
				}
				if (list.Count > 1)
				{
					return $"【设备参数】{po.PKey}({po.PName})重复，请只保留一项";
				}
				array2 = list[0].Split('=');
				string arg = array2[1];
				if (!po.FormatFunc(arg))
				{
					return string.Format("【设备参数】{0}({1})格式不正确，格式为<{0}= {2}>", po.PKey, po.PName, po.Sample);
				}
				scmsPLCInfo item2 = new scmsPLCInfo
				{
					iId = Guid.NewGuid(),
					pId = deviceID,
					pParam = po.PKey,
					pParamSort = num++,
					pParamValue = array2[1],
					pParamChinese = po.PName
				};
				scmsPLCInfoList.Add(item2);
			}
		}
		return result;
	}

	private static ModbusSerialParasObject[] BulidParamBaseDatas(string protocalName)
	{
		ProtocalModel protocalModelByKey = ProtocalManagementHelper.Instance.GetProtocalModelByKey(protocalName);
		if (protocalModelByKey == null)
		{
			return new ModbusSerialParasObject[0];
		}
		List<ModbusSerialParasObject> list = new List<ModbusSerialParasObject>
		{
			new ModbusSerialParasObject("Addr_", "站点配置", "YYYY", (string value) => !string.IsNullOrWhiteSpace(value))
		};
		ProtocalParam itemPort = protocalModelByKey.protocalParams.FirstOrDefault((ProtocalParam p) => p.key == "Port");
		list.Add(new ModbusSerialParasObject(itemPort.key, itemPort.name, "COM1", (string value) => itemPort.FormatFunc(value, out var _)));
		return list.ToArray();
	}

	private static ModbusSerialParasObject[] BulidParamBaseDatasOld(ModbusSerialContext context)
	{
		return new ModbusSerialParasObject[11]
		{
			new ModbusSerialParasObject("Port", "端口号", context.Port, (string value) => context.Ports.Contains(value)),
			new ModbusSerialParasObject("BaudRate", "波特率", context.BaudRate, (string value) => context.BaudRates.Contains(value)),
			new ModbusSerialParasObject("TimeOut", "超时", context.TimeOut, (string value) => int.TryParse(value, out var result) && result > 0),
			new ModbusSerialParasObject("DataBit", "数据位", context.DataBit, (string value) => context.DataBits.Contains(value)),
			new ModbusSerialParasObject("StopBit", "停止位", context.StopBit, (string value) => context.StopBits.Contains(value)),
			new ModbusSerialParasObject("CheckBit", "校验位", context.CheckBit, (string value) => context.CheckBits.Any((Tuple<string, string> e) => e.Item1 == value)),
			new ModbusSerialParasObject("Mode", "模式", context.Mode, (string value) => context.Modes.Contains(value)),
			new ModbusSerialParasObject("ScanningPeriod", "扫码周期", context.ScanningPeriod, (string value) => int.TryParse(value, out var result) && result > 0),
			new ModbusSerialParasObject("_32BitByteOrder", "32位字节顺序", context._32BitByteOrder, (string value) => context.ByteOrders.Contains(value)),
			new ModbusSerialParasObject("StringByteOrder", "字符串字节顺序", context.StringByteOrder, (string value) => context.ByteOrders.Contains(value)),
			new ModbusSerialParasObject("Addr_", "站点配置", "YYYY", (string value) => !string.IsNullOrWhiteSpace(value))
		};
	}

	public static string OPCParas(string paraStr, out List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.Split('|').ToList();
		List<string> list = source.Where((string l) => l.ToLower().Contains("ipaddress")).ToList();
		if (list.Count == 0)
		{
			return "【设备参数】缺少IPAddress(IP地址)，请添加，格式为<IPAddress=192.168.1.1>";
		}
		if (list.Count > 1)
		{
			return "【设备参数】IPAddress(IP地址)重复，请只保留一项";
		}
		string[] array = list[0].Split('=');
		if (array.Length != 2 || !IPRex(array[1]))
		{
			return "【设备参数】IPAddress(IP地址)格式不正确，格式为<IPAddress=192.168.1.1>";
		}
		scmsPLCInfo item = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "ServerName",
			pParamSort = 1,
			pParamValue = array[1],
			pParamChinese = "设备IP地址"
		};
		scmsPLCInfoList.Add(item);
		List<string> list2 = source.Where((string l) => l.ToLower().Contains("servername")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少ServerName(服务器名称)，请添加，格式为<ServerName=OPCServer.WinCC.1>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】ServerName(服务器名称)重复，请只保留一项";
		}
		array = list2[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】ServerName(服务器名称)格式不正确，格式为<ServerName=OPCServer.WinCC.1>";
		}
		if (string.IsNullOrEmpty(array[1]))
		{
			return "【设备参数】ServerName(服务器名称)格式不正确，格式为<ServerName=OPCServer.WinCC.1>，输入不能为空";
		}
		scmsPLCInfo item2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "TypeID",
			pParamSort = 2,
			pParamValue = array[1],
			pParamChinese = "服务器名称"
		};
		scmsPLCInfoList.Add(item2);
		List<string> list3 = source.Where((string l) => l.ToLower().Contains("groupname")).ToList();
		if (list3.Count == 0)
		{
			return "【设备参数】缺少GroupName(组名称)，请添加，格式为<GroupName=组1>";
		}
		if (list3.Count > 1)
		{
			return "【设备参数】GroupName(组名称)重复，请只保留一项";
		}
		array = list3[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】GroupName(组名称)格式不正确，格式为<GroupName=组1>";
		}
		string text = array[1];
		if (string.IsNullOrEmpty(text) || !OPCGroupNameRex(text))
		{
			return "【设备参数】GroupName(组名称)格式不正确，只能输入字母、数字、下划线，且不能以数字开头";
		}
		scmsPLCInfo item3 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "GroupName",
			pParamSort = 3,
			pParamValue = array[1],
			pParamChinese = "组名称"
		};
		scmsPLCInfoList.Add(item3);
		List<string> list4 = source.Where((string l) => l.ToLower().Contains("updaterate")).ToList();
		if (list4.Count == 0)
		{
			return "【设备参数】缺少UpdateRate(刷新速率)，请添加，格式为<UpdateRate=100>";
		}
		if (list4.Count > 1)
		{
			return "【设备参数】UpdateRate(刷新速率)重复，请只保留一项";
		}
		array = list4[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】UpdateRate(刷新速率)格式不正确，格式为<UpdateRate=100>";
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2) || result2 < 100)
		{
			return "【设备参数】UpdateRate(刷新速率)格式不正确，格式为<UpdateRate=100>，输入一个不小于100的整数";
		}
		scmsPLCInfo item4 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "UpdateRate",
			pParamSort = 4,
			pParamValue = array[1],
			pParamChinese = "刷新速率"
		};
		scmsPLCInfoList.Add(item4);
		List<string> list5 = source.Where((string l) => l.ToLower().Contains("deadband")).ToList();
		if (list5.Count == 0)
		{
			return "【设备参数】缺少DeadBand(死区)，请添加，格式为<DeadBand=0>";
		}
		if (list5.Count > 1)
		{
			return "【设备参数】DeadBand(死区)重复，请只保留一项";
		}
		array = list5[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】DeadBand(死区)格式不正确，格式为<DeadBand=0>";
		}
		int result3 = 0;
		if (!int.TryParse(array[1], out result3))
		{
			return "【设备参数】UpdateRate(刷新速率)格式不正确，格式为<DeadBand=0>，输入一个整数";
		}
		scmsPLCInfo item5 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "DeadBand",
			pParamSort = 5,
			pParamValue = array[1],
			pParamChinese = "死区"
		};
		scmsPLCInfoList.Add(item5);
		List<string> list6 = source.Where((string l) => l.ToLower().Contains("isactive")).ToList();
		if (list6.Count == 0)
		{
			return "【设备参数】IsActive(是否启用)，请添加，格式为<IsActive=True>";
		}
		if (list6.Count > 1)
		{
			return "【设备参数】IsActive(是否启用)重复，请只保留一项";
		}
		array = list6[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】IsActive(是否启用)格式不正确，格式为<IsActive=True>";
		}
		if (!YesNo.Contains(array[1]))
		{
			return $"【设备参数】IsActive(是否启用)格式不正确，格式为<IsActive=True>，只能输入{YesNoStr}";
		}
		scmsPLCInfo item6 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "IsActive",
			pParamSort = 6,
			pParamValue = array[1],
			pParamChinese = "是否启用"
		};
		scmsPLCInfoList.Add(item6);
		return result;
	}

	public static string MCParas(string paraStr, out List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.ToLower().Split('|').ToList();
		List<string> list = source.Where((string l) => l.Contains("ipaddress")).ToList();
		if (list.Count == 0)
		{
			return "【设备参数】缺少IPAddress(IP地址)，请添加，格式为<IPAddress=192.168.1.1>";
		}
		if (list.Count > 1)
		{
			return "【设备参数】IPAddress(IP地址)重复，请只保留一项";
		}
		string[] array = list[0].Split('=');
		if (array.Length != 2 || !IPRex(array[1]))
		{
			return "【设备参数】IPAddress(IP地址)格式不正确，格式为<IPAddress=192.168.1.1>";
		}
		scmsPLCInfo item = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "ServerName",
			pParamSort = 1,
			pParamValue = array[1],
			pParamChinese = "设备IP地址"
		};
		scmsPLCInfoList.Add(item);
		List<string> list2 = source.Where((string l) => l.Contains("port")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少Port(端口号)，请添加，格式为<Prot=502>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】Port(端口号)重复，请只保留一项";
		}
		array = list2[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>";
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2) || result2 < 0)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>，输入一个不小于0的整数";
		}
		scmsPLCInfo item2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "Port",
			pParamSort = 2,
			pParamValue = array[1],
			pParamChinese = "端口号"
		};
		scmsPLCInfoList.Add(item2);
		List<string> list3 = source.Where((string l) => l.Contains("strbyteorder")).ToList();
		if (list3.Count == 0)
		{
			return "【设备参数】缺少StrByteOrder(字符串字节顺序)，请添加，格式为<StrByteOrder=2143>";
		}
		if (list3.Count > 1)
		{
			return "【设备参数】StrByteOrder(字符串字节顺序)重复，请只保留一项";
		}
		array = list3[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】StrByteOrder(字符串字节顺序)格式不正确，格式为<StrByteOrder=2143>";
		}
		if (!CommonByteOrder.Contains(array[1]))
		{
			return "【设备参数】StrByteOrder(字符串字节顺序)格式不正确，格式为<StrByteOrder=2143>，只能输入1234或2143";
		}
		scmsPLCInfo item3 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "StrByteOrder",
			pParamSort = 3,
			pParamValue = array[1],
			pParamChinese = "字符串字节顺序"
		};
		scmsPLCInfoList.Add(item3);
		return result;
	}

	public static string OPCUA(string paraStr, out List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.Split('|').ToList();
		List<string> list = source.Where((string l) => l.Contains("SessionName")).ToList();
		if (list.Count == 0)
		{
			return "【设备参数】缺少SessionName(连接名)，请添加，格式为<SessionName=session0>";
		}
		if (list.Count > 1)
		{
			return "【设备参数】SessionName(连接名)重复，请只保留一项";
		}
		string[] array = list[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】缺少SessionName(连接名)，请添加，格式为<SessionName=session0>";
		}
		scmsPLCInfo item = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "SessionName",
			pParamSort = 1,
			pParamValue = array[1],
			pParamChinese = "连接名"
		};
		scmsPLCInfoList.Add(item);
		List<string> list2 = source.Where((string l) => l.Contains("IPAddress")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少IPAddress(连接地址)，请添加，格式为<IPAddress=opc.tcp://127.0.0.1:62547>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】IPAddress(连接地址)重复，请只保留一项";
		}
		array = list2[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】缺少IPAddress(连接地址)，请添加，格式为<IPAddress=opc.tcp://127.0.0.1:62547>";
		}
		scmsPLCInfo item2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "ServerName",
			pParamSort = 2,
			pParamValue = array[1],
			pParamChinese = "连接地址"
		};
		scmsPLCInfoList.Add(item2);
		List<string> list3 = source.Where((string l) => l.Contains("SecurityMode")).ToList();
		if (list3.Count == 0)
		{
			return "【设备参数】缺少SecurityMode(安全模式)，请添加，格式为<SecurityMode=不加密>";
		}
		if (list3.Count > 1)
		{
			return "【设备参数】SecurityMode(安全模式)重复，请只保留一项";
		}
		array = list3[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】缺少SecurityMode(安全模式)，请添加，格式为<SecurityMode=不加密>";
		}
		if (!OPCUASecurityMode.Contains(array[1]))
		{
			return "【设备参数】SecurityMode(安全模式)格式不正确，格式为<SecurityMode=不加密>，只能输入不加密";
		}
		scmsPLCInfo item3 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "SecurityMode",
			pParamSort = 3,
			pParamValue = array[1],
			pParamChinese = "安全模式"
		};
		scmsPLCInfoList.Add(item3);
		List<string> list4 = source.Where((string l) => l.Contains("SecurityPolicy")).ToList();
		if (list4.Count == 0)
		{
			return "【设备参数】缺少SecurityPolicy(安全策略)，请添加，格式为<SecurityPolicy=不加密>";
		}
		if (list4.Count > 1)
		{
			return "【设备参数】SecurityPolicy(安全策略)重复，请只保留一项";
		}
		array = list4[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】缺少SecurityPolicy(安全策略)，请添加，格式为<SecurityPolicy=不加密>";
		}
		if (!OPCUASecurityMode.Contains(array[1]))
		{
			return "【设备参数】SecurityPolicy(安全策略)格式不正确，格式为<SecurityPolicy=不加密>，只能输入不加密";
		}
		scmsPLCInfo item4 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "SecurityPolicy",
			pParamSort = 4,
			pParamValue = array[1],
			pParamChinese = "安全策略"
		};
		scmsPLCInfoList.Add(item4);
		List<string> list5 = source.Where((string l) => l.Contains("UserIdentity")).ToList();
		if (list5.Count == 0)
		{
			return "【设备参数】缺少UserIdentity(验证方式)，请添加，格式为<UserIdentity=匿名>";
		}
		if (list5.Count > 1)
		{
			return "【设备参数】UserIdentity(验证方式)重复，请只保留一项";
		}
		array = list5[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】缺少UserIdentity(验证方式)，请添加，格式为<UserIdentity=匿名>";
		}
		if (!OPCUAUserIdentity.Contains(array[1]))
		{
			return "【设备参数】UserIdentity(验证方式)格式不正确，格式为<UserIdentity=匿名>，只能输入匿名或登录验证";
		}
		scmsPLCInfo scmsPLCInfo2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "UserIdentity",
			pParamSort = 5,
			pParamValue = array[1],
			pParamChinese = "验证方式"
		};
		scmsPLCInfoList.Add(scmsPLCInfo2);
		if (scmsPLCInfo2.pParamValue == "匿名")
		{
			scmsPLCInfo item5 = new scmsPLCInfo
			{
				iId = Guid.NewGuid(),
				pId = deviceID,
				pParam = "UserName",
				pParamSort = 6,
				pParamValue = "*",
				pParamChinese = "用户名或客户端证书"
			};
			scmsPLCInfoList.Add(item5);
		}
		else if (scmsPLCInfo2.pParamValue == "登录验证")
		{
			List<string> list6 = source.Where((string l) => l.Contains("UserName")).ToList();
			if (list6.Count == 0)
			{
				return "【设备参数】缺少UserName(用户名)，请添加，格式为<UserName=admin>";
			}
			if (list6.Count > 1)
			{
				return "【设备参数】UserName(用户名)重复，请只保留一项";
			}
			array = list6[0].Split('=');
			if (array.Length != 2)
			{
				return "【设备参数】缺少UserName(用户名)，请添加，格式为<UserName=admin>";
			}
			scmsPLCInfo item6 = new scmsPLCInfo
			{
				iId = Guid.NewGuid(),
				pId = deviceID,
				pParam = "UserName",
				pParamSort = 6,
				pParamValue = array[1],
				pParamChinese = "用户名或客户端证书"
			};
			scmsPLCInfoList.Add(item6);
		}
		else if (scmsPLCInfo2.pParamValue == "证书认证")
		{
			List<string> list7 = source.Where((string l) => l.Contains("Certificate")).ToList();
			if (list7.Count == 0)
			{
				return "【设备参数】缺少Certificate(客户端证书)，请添加，格式为<Certificate=d:\\file\\客户端证书.der>";
			}
			if (list7.Count > 1)
			{
				return "【设备参数】Certificate(客户端证书)重复，请只保留一项";
			}
			array = list7[0].Split('=');
			if (array.Length != 2)
			{
				return "【设备参数】缺少Certificate(客户端证书)，请添加，格式为<Certificate=d:\\file\\客户端证书.der>";
			}
			scmsPLCInfo item7 = new scmsPLCInfo
			{
				iId = Guid.NewGuid(),
				pId = deviceID,
				pParam = "UserName",
				pParamSort = 6,
				pParamValue = array[1],
				pParamChinese = "用户名或客户端证书"
			};
			scmsPLCInfoList.Add(item7);
		}
		if (scmsPLCInfo2.pParamValue == "匿名")
		{
			scmsPLCInfo item8 = new scmsPLCInfo
			{
				iId = Guid.NewGuid(),
				pId = deviceID,
				pParam = "Password",
				pParamSort = 7,
				pParamValue = "*",
				pParamChinese = "密码"
			};
			scmsPLCInfoList.Add(item8);
		}
		else
		{
			List<string> list8 = source.Where((string l) => l.Contains("Password")).ToList();
			if (list8.Count == 0)
			{
				return "【设备参数】缺少Password(密码)，请添加，格式为<Password=admin>";
			}
			if (list8.Count > 1)
			{
				return "【设备参数】Password(密码)重复，请只保留一项";
			}
			array = list8[0].Split('=');
			if (array.Length != 2)
			{
				return "【设备参数】缺少Password(密码)，请添加，格式为<Password=admin>";
			}
			scmsPLCInfo item9 = new scmsPLCInfo
			{
				iId = Guid.NewGuid(),
				pId = deviceID,
				pParam = "Password",
				pParamSort = 7,
				pParamValue = array[1],
				pParamChinese = "密码"
			};
			scmsPLCInfoList.Add(item9);
		}
		return result;
	}

	public static string EtherNetIP_CIP(string paraStr, out List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID, bool isAbMicro = false)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.Split('|').ToList();
		List<string> list = source.Where((string l) => l.Contains("IPAddress")).ToList();
		if (list.Count == 0)
		{
			return "【设备参数】缺少IPAddress(IP地址)，请添加，格式为<IPAddress=192.168.1.1>";
		}
		if (list.Count > 1)
		{
			return "【设备参数】IPAddress(IP地址)重复，请只保留一项";
		}
		string[] array = list[0].Split('=');
		if (array.Length != 2 || !IPRex(array[1]))
		{
			return "【设备参数】IPAddress(IP地址)格式不正确，格式为<IPAddress=192.168.1.1>";
		}
		scmsPLCInfo item = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "IPAddress",
			pParamSort = 1,
			pParamValue = array[1],
			pParamChinese = "设备IP地址"
		};
		scmsPLCInfoList.Add(item);
		List<string> list2 = source.Where((string l) => l.Contains("Port")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少Port(端口号)，请添加，格式为<Prot=502>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】Port(端口号)重复，请只保留一项";
		}
		array = list2[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>";
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2) || result2 < 0)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>，输入一个不小于0的整数";
		}
		scmsPLCInfo item2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "Port",
			pParamSort = 2,
			pParamValue = array[1],
			pParamChinese = "端口号"
		};
		scmsPLCInfoList.Add(item2);
		if (isAbMicro)
		{
			return result;
		}
		List<string> list3 = source.Where((string l) => l.Contains("CPUNotch")).ToList();
		if (list3.Count == 0)
		{
			return "【设备参数】CPUNotch(CPU槽号)，请添加，格式为<CPUNotch=0>";
		}
		if (list3.Count > 1)
		{
			return "【设备参数】CPUNotch(CPU槽号)重复，请只保留一项";
		}
		array = list3[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】CPUNotch(CPU槽号)格式不正确，格式为<CPUNotch=0>";
		}
		if (!int.TryParse(array[1], out result2) || result2 < 0)
		{
			return "【设备参数】CPUNotch(CPU槽号)格式不正确，格式为<CPUNotch=0>，输入一个不小于0的整数";
		}
		scmsPLCInfo item3 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "CPUNotch",
			pParamSort = 3,
			pParamValue = array[1],
			pParamChinese = "CPU槽号"
		};
		scmsPLCInfoList.Add(item3);
		return result;
	}

	public static string KV_HostLinkEth(string paraStr, out List<scmsPLCInfo> scmsPLCInfoList, Guid deviceID)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (paraStr == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = paraStr.Split('|').ToList();
		List<string> list = source.Where((string l) => l.Contains("IPAddress")).ToList();
		if (list.Count == 0)
		{
			return "【设备参数】缺少IPAddress(IP地址)，请添加，格式为<IPAddress=192.168.1.1>";
		}
		if (list.Count > 1)
		{
			return "【设备参数】IPAddress(IP地址)重复，请只保留一项";
		}
		string[] array = list[0].Split('=');
		if (array.Length != 2 || !IPRex(array[1]))
		{
			return "【设备参数】IPAddress(IP地址)格式不正确，格式为<IPAddress=192.168.1.1>";
		}
		scmsPLCInfo item = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "IPAddress",
			pParamSort = 1,
			pParamValue = array[1],
			pParamChinese = "设备IP地址"
		};
		scmsPLCInfoList.Add(item);
		List<string> list2 = source.Where((string l) => l.Contains("Port")).ToList();
		if (list2.Count == 0)
		{
			return "【设备参数】缺少Port(端口号)，请添加，格式为<Prot=502>";
		}
		if (list2.Count > 1)
		{
			return "【设备参数】Port(端口号)重复，请只保留一项";
		}
		array = list2[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>";
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2) || result2 < 0)
		{
			return "【设备参数】Port(端口号)格式不正确，格式为<Prot=502>，输入一个不小于0的整数";
		}
		scmsPLCInfo item2 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "Port",
			pParamSort = 2,
			pParamValue = array[1],
			pParamChinese = "端口号"
		};
		scmsPLCInfoList.Add(item2);
		List<string> list3 = source.Where((string l) => l.Contains("EncodingFormat")).ToList();
		if (list3.Count == 0)
		{
			return "【设备参数】EncodingFormat(编码格式)，请添加，格式为<EncodingFormat=ASCII>";
		}
		if (list3.Count > 1)
		{
			return "【设备参数】EncodingFormat(编码格式)重复，请只保留一项";
		}
		array = list3[0].Split('=');
		if (array.Length != 2)
		{
			return "【设备参数】EncodingFormat(编码格式)格式不正确，格式为<EncodingFormat=ASCII>";
		}
		if (array[1] != "ASCII")
		{
			return "【设备参数】EncodingFormat(编码格式)格式不正确，格式为<EncodingFormat=ASCII>";
		}
		scmsPLCInfo item3 = new scmsPLCInfo
		{
			iId = Guid.NewGuid(),
			pId = deviceID,
			pParam = "EncodingFormat",
			pParamSort = 6,
			pParamValue = array[1],
			pParamChinese = "编码格式"
		};
		scmsPLCInfoList.Add(item3);
		return result;
	}

	public static string CanBusParas(string deviceParas, out List<scmsPLCInfo> scmsPLCInfoList, Guid pId, string deviceName)
	{
		string result = null;
		scmsPLCInfoList = new List<scmsPLCInfo>();
		if (deviceParas == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = deviceParas.Split('|').ToList();
		ABMicroTCPContext context = new ABMicroTCPContext();
		short num = 1;
		ModbusSerialParasObject[] array = new ModbusSerialParasObject[5]
		{
			new ModbusSerialParasObject("Port", "端口号", context.Port, (string value) => context.Ports.Contains(value)),
			new ModbusSerialParasObject("BaudRate", "波特率", context.BaudRate, (string value) => context.BaudRates.Contains(value)),
			new ModbusSerialParasObject("ScanInterval", "扫描周期", context.ScanInterval, (string value) => int.TryParse(value, out var result2) && result2 > 0),
			new ModbusSerialParasObject("FrameType", "帧类型", context.FrameType, (string value) => context.FrameTypes.Contains(value)),
			new ModbusSerialParasObject("FrameFormat", "帧格式", context.FrameFormat, (string value) => context.FrameFormats.Contains(value))
		};
		foreach (ModbusSerialParasObject po in array)
		{
			string[] array2 = null;
			List<string> list = source.Where((string l) => l.StartsWith(po.PKey)).ToList();
			if (list.Count == 0)
			{
				return string.Format("【设备参数】缺少{0}({1})，请添加，格式为<{0}= {2}>", po.PKey, po.PName, po.Sample);
			}
			if (list.Count > 1)
			{
				return $"【设备参数】{po.PKey}({po.PName})重复，请只保留一项";
			}
			array2 = list[0].Split('=');
			if (!po.FormatFunc(array2[1]))
			{
				return string.Format("【设备参数】{0}({1})格式不正确，格式为<{0}= {2}>", po.PKey, po.PName, po.Sample);
			}
			if (po.PKey == "Port" && deviceName != array2[1])
			{
				return $"【设备参数】端口号与设备名不一致";
			}
			scmsPLCInfo item = new scmsPLCInfo
			{
				iId = Guid.NewGuid(),
				pId = pId,
				pParam = po.PKey,
				pParamSort = num++,
				pParamValue = array2[1],
				pParamChinese = po.PName
			};
			scmsPLCInfoList.Add(item);
		}
		return result;
	}

	public static string CommonDeviceParas(string protocalName, string deviceParas, ref List<scmsPLCInfo> scmsPLCInfoList, Guid pId, Func<ProtocalParam, string, string> func = null)
	{
		string text = null;
		if (deviceParas == null)
		{
			return "无【设备参数】，请添加";
		}
		List<string> source = deviceParas.Split('|').ToList();
		ProtocalModel protocalModelByKey = ProtocalManagementHelper.Instance.GetProtocalModelByKey(protocalName);
		if (protocalModelByKey == null)
		{
			return "协议不存在";
		}
		short num = 1;
		foreach (ProtocalParam po in protocalModelByKey.allProtocalParams.Where((ProtocalParam p) => p.isShow))
		{
			string[] valueArray = null;
			List<string> list = source.Where((string l) => l.StartsWith(po.key + "=")).ToList();
			if (list.Count == 0)
			{
				text = string.Format("【设备参数】缺少{0}({1})，请添加，格式为<{0}= {2}>", po.key, po.name, po.valueRule?.defaultValue ?? "xxx");
				return text;
			}
			if (list.Count > 1)
			{
				text = $"【设备参数】{po.key}({po.name})重复，请只保留一项";
				return text;
			}
			valueArray = list[0].Split('=');
			if (scmsPLCInfoList.FirstOrDefault((scmsPLCInfo p) => p.pParam == valueArray[0]) == null)
			{
				if (!po.FormatFunc(valueArray[1], out var sample))
				{
					text = string.Format("【设备参数】{0}({1})格式不正确，格式为<{0}= {2}>", po.key, po.name, sample);
					return text;
				}
				text = func?.Invoke(po, valueArray[1]);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				scmsPLCInfo item = new scmsPLCInfo
				{
					iId = Guid.NewGuid(),
					pId = pId,
					pParam = po.key,
					pParamSort = num++,
					pParamValue = valueArray[1],
					pParamChinese = po.name
				};
				scmsPLCInfoList.Add(item);
			}
		}
		foreach (ProtocalParam item3 in protocalModelByKey.protocalParams.Where((ProtocalParam p) => !p.isShow))
		{
			scmsPLCInfo item2 = new scmsPLCInfo
			{
				iId = Guid.NewGuid(),
				pId = pId,
				pParam = item3.key,
				pParamSort = num++,
				pParamValue = GetDefault(item3),
				pParamChinese = item3.name
			};
			scmsPLCInfoList.Add(item2);
		}
		return text;
	}

	private static string GetDefault(ProtocalParam po)
	{
		if (po == null)
		{
			return null;
		}
		switch (po.type)
		{
		default:
			return po.valueRule?.defaultValue;
		case "bool":
		case "select":
			return po.selectValue;
		}
	}

	public static bool IPRex(string ip)
	{
		return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
	}

	public static bool OPCGroupNameRex(string groupName)
	{
		return Regex.IsMatch(groupName, "^[a-zA-Z_][A-Za-z0-9_]*$");
	}

	public static long GetTimeStamp()
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(DateTime.Now - dateTime).TotalMilliseconds;
	}

	public static long GetTimeStamp(DateTime time)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(time - dateTime).TotalMilliseconds;
	}
}
