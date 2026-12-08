using System;
using System.Collections.Generic;
using System.Linq;
using ProtocalManagement;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class NewDevice_Focas2 : NewDeviceBase
{
	public virtual string FileName { get; set; } = "Focas2.xls";

	public virtual bool EnableManualVariable { get; set; }

	public override void SaveOtherInfomationToDb()
	{
		if (!PlcId.HasValue)
		{
			PlcId = Guid.NewGuid();
			using NodeDbContext nodeDbContext = new NodeDbContext(SiotId);
			NewDefaultGroupAndIOVar(nodeDbContext);
			nodeDbContext.SaveChanges();
			return;
		}
		using NodeDbContext nodeDbContext2 = new NodeDbContext(SiotId);
		UpdateGroupAndIOVar(nodeDbContext2);
		nodeDbContext2.SaveChanges();
	}

	private void UpdateGroupAndIOVar(NodeDbContext dbContext)
	{
		PLCParas pLCParas = VmNewParams?.PLCParas.FirstOrDefault((PLCParas p) => p.Param == NewDeviceParamFocas2ViewModel.prefix_str);
		if (pLCParas == null)
		{
			return;
		}
		NewDeviceParamFocas2ViewModel newDeviceParamFocas2ViewModel = VmNewParams as NewDeviceParamFocas2ViewModel;
		if (pLCParas.ParamValue == newDeviceParamFocas2ViewModel?.VariablePrefix)
		{
			return;
		}
		newDeviceParamFocas2ViewModel.ModifiedVariablePrefix = new List<Tuple<string, string>>();
		foreach (scmsVariableArray item in dbContext.scmsVariableArray.Where((scmsVariableArray p) => p.pId == PlcId))
		{
			string vArrayName = item.vArrayName;
			item.vArrayName = vArrayName.Substring(0, 4) + pLCParas.ParamValue;
			newDeviceParamFocas2ViewModel.ModifiedVariablePrefix.Add(new Tuple<string, string>(vArrayName, item.vArrayName));
			if (!item.vArrayName.StartsWith(MachineVariableHelper.AutoArrayNamePrefix ?? ""))
			{
				continue;
			}
			foreach (scmsVariable item2 in dbContext.scmsVariable.Where((scmsVariable p) => p.vArrayId == item.vArrayId))
			{
				if (item2.vName.StartsWith(newDeviceParamFocas2ViewModel.VariablePrefix))
				{
					item2.vName = pLCParas.ParamValue + "_" + item2.vAddress;
				}
			}
		}
	}

	protected virtual void NewDefaultGroupAndIOVar(NodeDbContext dbContext)
	{
		PLCParas pLCParas = VmNewParams?.PLCParas.FirstOrDefault((PLCParas p) => p.Param == NewDeviceParamFocas2ViewModel.prefix_str);
		if (pLCParas == null)
		{
			return;
		}
		scmsVariableArray scmsVariableArray2 = new scmsVariableArray
		{
			vArrayId = Guid.NewGuid(),
			vArrayName = MachineVariableHelper.AutoArrayNamePrefix + pLCParas.ParamValue,
			pId = PlcId.Value
		};
		dbContext.scmsVariableArray.Add(scmsVariableArray2);
		if (EnableManualVariable)
		{
			scmsVariableArray entity = new scmsVariableArray
			{
				vArrayId = Guid.NewGuid(),
				vArrayName = "PLC_" + pLCParas.ParamValue,
				pId = PlcId.Value
			};
			dbContext.scmsVariableArray.Add(entity);
		}
		List<MachineVariable> machineVariables = MachineVariableHelper.GetMachineVariables(FileName);
		if (machineVariables == null)
		{
			return;
		}
		long timeStamp = WholeImportHelper.GetTimeStamp();
		foreach (MachineVariable item in machineVariables)
		{
			scmsVariable entity2 = new scmsVariable
			{
				vId = Guid.NewGuid(),
				vName = pLCParas.ParamValue + "_" + item.Address,
				vDesc = item.Describe,
				vDataType = item.DataType,
				vAddress = item.Address,
				vAddTime = timeStamp++,
				vArrayId = scmsVariableArray2.vArrayId,
				vMode = 0,
				vInterval = 100
			};
			dbContext.scmsVariable.Add(entity2);
		}
	}
}
