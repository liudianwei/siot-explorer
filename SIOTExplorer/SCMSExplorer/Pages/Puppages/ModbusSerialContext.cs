using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class ModbusSerialContext
{
	public const string Para_Addr_Prefix = "Addr_";

	private Guid? _pclId;

	public List<string> Ports { get; set; }

	public List<string> BaudRates { get; set; }

	public List<string> DataBits { get; set; }

	public List<string> StopBits { get; set; }

	public List<Tuple<string, string>> CheckBits { get; set; }

	public List<string> Modes { get; set; }

	public List<string> ByteOrders { get; set; }

	[Remark("端口")]
	public string Port { get; set; }

	public string Port_Bak { get; set; }

	[Remark("波特率")]
	public string BaudRate { get; set; }

	[Remark("超时")]
	public string TimeOut { get; set; }

	[Remark("数据位")]
	public string DataBit { get; set; }

	[Remark("停止位")]
	public string StopBit { get; set; }

	[Remark("校验位")]
	public string CheckBit { get; set; }

	[Remark("模式")]
	public string Mode { get; set; }

	[Remark("扫码周期")]
	public string ScanningPeriod { get; set; }

	[Remark("32位字节顺序")]
	public string _32BitByteOrder { get; set; }

	[Remark("字符串字节顺序")]
	public string StringByteOrder { get; set; }

	public ObservableCollection<Site> Sites { get; set; } = new ObservableCollection<Site>();

	public ModbusSerialContext()
	{
		Ports = new List<string>();
		for (int i = 1; i <= 64; i++)
		{
			Ports.Add($"COM{i}");
		}
		Port = Ports[0];
		BaudRates = new List<string> { "4800", "9600", "19200", "38400", "57600", "115200", "230400", "460800", "921600" };
		BaudRate = BaudRates[1];
		TimeOut = 500.ToString();
		DataBits = new List<string> { "5", "6", "7", "8" };
		DataBit = DataBits[3];
		StopBits = new List<string> { "1", "2" };
		StopBit = StopBits[0];
		CheckBits = new List<Tuple<string, string>>
		{
			new Tuple<string, string>("none", "无"),
			new Tuple<string, string>("odd", "奇"),
			new Tuple<string, string>("even", "偶")
		};
		CheckBit = CheckBits.First().Item1;
		Modes = new List<string> { "RTU" };
		Mode = Modes[0];
		ScanningPeriod = 50.ToString();
		ByteOrders = new List<string> { "1234", "2143", "3412", "4321" };
		_32BitByteOrder = (StringByteOrder = ByteOrders[1]);
	}

	public ModbusSerialContext(Guid siotId, Guid? pclId)
		: this()
	{
		_pclId = pclId;
		if (pclId.HasValue)
		{
			List<scmsPLCInfo> list;
			using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
			{
				list = (from e in nodeDbContext.scmsPLCInfo
					where e.pId == pclId
					orderby e.pParamSort
					select e).ToList();
			}
			foreach (scmsPLCInfo item in list)
			{
				switch (item.pParam)
				{
				case "Port":
					Port = item.pParamValue;
					Port_Bak = item.pParamValue;
					continue;
				case "BaudRate":
					BaudRate = item.pParamValue;
					continue;
				case "TimeOut":
					TimeOut = item.pParamValue;
					continue;
				case "DataBit":
					DataBit = item.pParamValue;
					continue;
				case "StopBit":
					StopBit = item.pParamValue;
					continue;
				case "CheckBit":
					CheckBit = item.pParamValue;
					continue;
				case "Mode":
					Mode = item.pParamValue;
					continue;
				case "ScanningPeriod":
					ScanningPeriod = item.pParamValue;
					continue;
				case "_32BitByteOrder":
					_32BitByteOrder = item.pParamValue;
					continue;
				case "StringByteOrder":
					StringByteOrder = item.pParamValue;
					continue;
				}
				if (DeviceModbusSerialHelper.IsAddr(item.pParam))
				{
					Sites.Add(new Site
					{
						Name = item.pParamValue,
						Number = item.pParam.Split('_')[1],
						Name_Bak = item.pParamValue,
						Number_Bak = item.pParam.Split('_')[1]
					});
				}
			}
		}
		if (!Sites.Any())
		{
			Sites.Add(new Site
			{
				Number = "1",
				IsNew = true
			});
		}
	}

	public bool Validate(Guid siotId, out string error)
	{
		error = null;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			if (nodeDbContext.scmsPLC.Any((scmsPLC l) => l.pId != _pclId && l.pName == Port))
			{
				if (nodeDbContext.scmsPLCInfo.Any((scmsPLCInfo e) => e.pId != _pclId && e.pParam == "Port" && e.pParamValue == Port))
				{
					error = "【端口】已占用，请重新选择！";
				}
				else
				{
					error = "设备名<" + Port + ">在系统中已存在，请先删除！";
				}
				return false;
			}
			if (nodeDbContext.scmsInnerVariableArray.Any((scmsInnerVariableArray e) => (_pclId == null || e.BelongDeviceId != _pclId) && e.vArrayName == Port))
			{
				error = "【内部变量组】<" + Port + ">在系统中已存在，请先删除！";
				return false;
			}
		}
		if (string.IsNullOrWhiteSpace(TimeOut))
		{
			error = "【超时】不能为空，请重新输入！";
			return false;
		}
		if (int.TryParse(TimeOut, out var result) && result > 0)
		{
			TimeOut = result.ToString();
			if (string.IsNullOrWhiteSpace(ScanningPeriod))
			{
				error = "【扫描周期】不能为空，请重新输入！";
				return false;
			}
			if (int.TryParse(ScanningPeriod, out var result2) && result2 > 0)
			{
				ScanningPeriod = result2.ToString();
				return true;
			}
			error = "【扫描周期】格式错误，输入范围为 " + 1 + " - " + int.MaxValue + " 的正整数，请重新输入！";
			return false;
		}
		error = "【超时】格式错误，输入范围为 " + 1 + " - " + int.MaxValue + " 的正整数，请重新输入！";
		return false;
	}

	public List<PLCParas> ToList()
	{
		List<PLCParas> list = new List<PLCParas>();
		short num = 1;
		PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttribute(typeof(RemarkAttribute)) is RemarkAttribute remarkAttribute)
			{
				list.Add(new PLCParas
				{
					No = num++,
					Param = propertyInfo.Name,
					ParamValue = propertyInfo.GetValue(this)?.ToString(),
					ParamChinese = remarkAttribute.Remark
				});
			}
		}
		return list;
	}
}
