using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceParamCanBusViewModel : NewDeviceParamViewModel
{
	public string Port
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.Port);
			}
		}
	}

	public NewDeviceParamCanBusViewModel(string argProtocalName, Guid siotId, Guid? PLCID = null)
		: base(argProtocalName, siotId, PLCID)
	{
		IsShowDeviceLimit = true;
	}

	public override string CheckConfig()
	{
		string text = base.CheckConfig();
		if (string.IsNullOrEmpty(text))
		{
			PLCParas pLCParas = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "Port");
			if (pLCParas != null)
			{
				Port = pLCParas.ParamValue;
				using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
				if (nodeDbContext.scmsPLC.Any((scmsPLC l) => l.pId != PLCID && l.pName == Port))
				{
					text = ((!nodeDbContext.scmsPLCInfo.Any((scmsPLCInfo e) => e.pId != PLCID && e.pParam == "Port" && e.pParamValue == Port)) ? ("设备名<" + Port + ">在系统中已存在，请先删除！") : "【端口】已占用，请重新选择！");
				}
			}
		}
		return text;
	}
}
