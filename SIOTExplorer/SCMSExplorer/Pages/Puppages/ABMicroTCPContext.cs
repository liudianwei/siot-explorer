using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class ABMicroTCPContext
{
	private Guid? _plcId;

	private Guid _siotId;

	public List<string> BaudRates { get; set; }

	public List<string> Ports { get; set; }

	public List<string> FrameTypes { get; set; }

	public List<string> FrameFormats { get; set; }

	[Remark("端口")]
	public string Port { get; set; }

	[Remark("波特率")]
	public string BaudRate { get; set; }

	[Remark("扫描周期")]
	public string ScanInterval { get; set; } = "50";

	[Remark("帧类型")]
	public string FrameType { get; set; }

	[Remark("帧格式")]
	public string FrameFormat { get; set; }

	public ABMicroTCPContext()
	{
		Ports = new List<string>();
		for (int i = 1; i <= 4; i++)
		{
			Ports.Add($"CAN{i}");
		}
		Port = Ports.First();
		BaudRates = new List<string> { "1000kbps", "800kbps", "500kbps", "250kbps", "125kbps", "100kbps", "50kbps", "20kbps", "10kbps", "5kbps" };
		BaudRate = BaudRates.First();
		FrameTypes = new List<string> { "标准帧", "扩展帧" };
		FrameType = FrameTypes.First();
		FrameFormats = new List<string> { "数据帧", "远程帧" };
		FrameFormat = FrameFormats.First();
	}

	public ABMicroTCPContext(Guid siotId, Guid? plcId)
		: this()
	{
		_siotId = siotId;
		_plcId = plcId;
		if (!plcId.HasValue)
		{
			return;
		}
		List<scmsPLCInfo> list;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			list = (from e in nodeDbContext.scmsPLCInfo
				where e.pId == plcId
				orderby e.pParamSort
				select e).ToList();
		}
		foreach (scmsPLCInfo item in list)
		{
			switch (item.pParam)
			{
			case "Port":
				Port = item.pParamValue;
				break;
			case "BaudRate":
				BaudRate = item.pParamValue;
				break;
			case "ScanInterval":
				ScanInterval = item.pParamValue;
				break;
			case "FrameType":
				FrameType = item.pParamValue;
				break;
			case "FrameFormat":
				FrameFormat = item.pParamValue;
				break;
			}
		}
	}

	public bool Validate(out string error)
	{
		error = null;
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			if (nodeDbContext.scmsPLC.Any((scmsPLC l) => l.pId != _plcId && l.pName == Port))
			{
				if (nodeDbContext.scmsPLCInfo.Any((scmsPLCInfo e) => e.pId != _plcId && e.pParam == "Port" && e.pParamValue == Port))
				{
					error = "【端口】已占用，请重新选择！";
				}
				else
				{
					error = "设备名<" + Port + ">在系统中已存在，请先删除！";
				}
				return false;
			}
		}
		if (string.IsNullOrWhiteSpace(ScanInterval))
		{
			error = "【扫描周期】不能为空，请重新输入！";
			return false;
		}
		if (int.TryParse(ScanInterval, out var result) && result > 0)
		{
			ScanInterval = result.ToString();
			return true;
		}
		error = "【扫描周期】格式错误，输入范围为 " + 1 + " - " + int.MaxValue + " 的正整数，请重新输入！";
		return false;
	}

	public List<PLCParas> ToPLCParas()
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
