using System;
using System.Collections.Generic;
using System.Linq;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceBase : INewDevice
{
	public NewDeviceViewModel VmNewDevice { get; set; }

	public IDeviceParams VmNewParams { get; set; }

	public scmsPLC PLCDevice { get; set; } = new scmsPLC();

	public Guid SiotId { get; set; }

	public Guid? PlcId { get; set; }

	public virtual void BuildExtendPlcParams()
	{
		PLCDevice.pProtocal = VmNewParams.ProtocalName;
	}

	public virtual void BuildBaseInfomation()
	{
		BulidDeviceInfo();
		BulidSupplier();
		BuildExtendPlcParams();
	}

	public virtual void BulidDeviceInfo()
	{
		if (VmNewDevice != null)
		{
			PLCDevice.pName = VmNewDevice.devname;
			PLCDevice.pDesc = VmNewDevice.devdec;
		}
	}

	public virtual void SaveOtherInfomationToDb()
	{
		VmNewParams.SaveToDB();
	}

	public virtual TreeItem SaveDevice(TreeItem currentTree, Guid siotId, Guid? plcId, Func<TreeItem, scmsPLC, List<PLCParas>, Guid, Guid?, TreeItem> saveDevice)
	{
		return saveDevice?.Invoke(currentTree, PLCDevice, VmNewParams.PLCParas, siotId, plcId);
	}

	public virtual void UpdateDevice(Guid plcId, Guid siotId, Action<Guid, scmsPLC, List<PLCParas>, Guid, Func<string, string, string>> updateDevice)
	{
		updateDevice?.Invoke(plcId, PLCDevice, VmNewParams.PLCParas, siotId, UpdateNewPlcParam());
	}

	private Func<string, string, string> UpdateNewPlcParam()
	{
		return (string type, string oldVlaue) =>
		{
			if (type == "IsCustomRoundInterval")
			{
				if (!(VmNewDevice?.IsCustomRoundInterval).Value)
				{
					return "0";
				}
				return "1";
			}
			return (type == "RoundInterval") ? (VmNewDevice?.RoundInterval?.ToString() ?? "100") : oldVlaue;
		};
	}

	public void BulidSupplier()
	{
		if (VmNewParams?.Supplier != null)
		{
			PLCDevice.pSupplier = VmNewParams.Supplier.key;
		}
		if (VmNewParams?.Model != null)
		{
			PLCDevice.pModel = VmNewParams.Model.key;
		}
	}

	private List<PLCParas> SaveNewPlcParam(NewDeviceViewModel vm1, List<PLCParas> PLCParas)
	{
		short num = PLCParas.Select((PLCParas p) => p.No).Max();
		List<PLCParas> list = new List<PLCParas>();
		PLCParas pLCParas = new PLCParas();
		num = (pLCParas.No = (short)(num + 1));
		pLCParas.Param = "IsCustomRoundInterval";
		pLCParas.ParamValue = (vm1.IsCustomRoundInterval ? "1" : "0");
		pLCParas.ParamChinese = "是否自定义变量组每组轮巡时间";
		list.Add(pLCParas);
		PLCParas pLCParas2 = new PLCParas();
		num = (pLCParas2.No = (short)(num + 1));
		pLCParas2.Param = "RoundInterval";
		pLCParas2.ParamValue = vm1.RoundInterval?.ToString() ?? "100";
		pLCParas2.ParamChinese = "变量组每轮扫描休眠时间";
		list.Add(pLCParas2);
		list.AddRange(PLCParas);
		return list;
	}
}
