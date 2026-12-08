using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Prism.Mvvm;
using ProtocalManagement;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceParamViewModel : BindableBase, IDeviceParams
{
	private ProtocalSuppiler supplier;

	private SuppilerModel model;

	protected readonly Guid _siotId;

	public int TabSelectedIndex
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.TabSelectedIndex);
			}
		}
	}

	public bool IsShowDeviceLimit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.IsShowDeviceLimit);
			}
		}
	}

	public ProtocalModel ProtocalDataContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ProtocalDataContext);
			}
		}
	}

	public ObservableCollection<ProtocalSuppiler> SupplierList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.SupplierList);
			}
		}
	}

	public ProtocalSuppiler Supplier
	{
		get
		{
			return supplier;
		}
		set
		{
			if (!object.Equals(supplier, value))
			{
				supplier = value;
				RaisePropertyChanged("Supplier");
			}
		}
	}

	public List<PLCParas> PLCParas
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.PLCParas);
			}
		}
	}

	public SuppilerModel Model
	{
		get
		{
			return model;
		}
		set
		{
			if (!object.Equals(model, value))
			{
				model = value;
				RaisePropertyChanged("Model");
			}
		}
	}

	public Guid? PLCID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.PLCID);
			}
		}
	}

	public string ProtocalName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ProtocalName);
			}
		}
	}

	public NewDeviceParamViewModel(string argProtocalName, Guid siotId, Guid? PLCID = null)
	{
		SupplierList = new ObservableCollection<ProtocalSuppiler>();
		PLCParas = new List<PLCParas>();
		ProtocalName = argProtocalName;
		_siotId = siotId;
		this.PLCID = PLCID;
		ProtocalDataContext = ProtocalManagementHelper.Instance.GetProtocalModelByKey(argProtocalName);
		Init();
	}

	protected virtual void IntSource()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		scmsPLC plc = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == PLCID);
		if (plc != null)
		{
			Supplier = SupplierList.FirstOrDefault((ProtocalSuppiler p) => p.key == plc.pSupplier);
			if (!string.IsNullOrEmpty(plc.pModel))
			{
				Model = Supplier?.model?.FirstOrDefault((SuppilerModel p) => p.key == plc.pModel);
			}
		}
		List<scmsPLCInfo> list = nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo l) => l.pId == PLCID).ToList();
		InitPLCParams(list, ProtocalDataContext.protocalParams);
		if (ProtocalDataContext.advancedParams == null)
		{
			return;
		}
		foreach (AdvancedParams advancedParam in ProtocalDataContext.advancedParams)
		{
			InitPLCParams(list, advancedParam.moduleParams);
		}
	}

	private void InitPLCParams(List<scmsPLCInfo> list, List<ProtocalParam> protocalParams)
	{
		foreach (ProtocalParam param in protocalParams)
		{
			scmsPLCInfo scmsPLCInfo2 = list.FirstOrDefault((scmsPLCInfo p) => p.pParam == param.key);
			if (param != null && scmsPLCInfo2 != null)
			{
				switch (param.type)
				{
				default:
					param.valueRule.defaultValue = scmsPLCInfo2.pParamValue;
					break;
				case "bool":
				case "select":
					param.selectValue = scmsPLCInfo2.pParamValue;
					break;
				}
			}
		}
	}

	private void InitAdvancedPLCParams(List<ProtocalParam> protocalParams)
	{
		foreach (ProtocalParam protocalParam in protocalParams)
		{
			switch (protocalParam.type)
			{
			case "bool":
			case "select":
				if (protocalParam.selectValue == null)
				{
					protocalParam.selectValue = protocalParam.selectValues?.FirstOrDefault();
				}
				break;
			}
		}
	}

	protected virtual void Init()
	{
		if (ProtocalDataContext == null)
		{
			return;
		}
		if (ProtocalDataContext.protocalSuppiler == null)
		{
			ProtocalDataContext.protocalSuppiler = new List<ProtocalSuppiler> { ProtocalManagementHelper.Instance.GetDefaultSuppiler() };
		}
		SupplierList = new ObservableCollection<ProtocalSuppiler>(ProtocalDataContext.protocalSuppiler);
		if (ProtocalDataContext.advancedParams != null)
		{
			foreach (AdvancedParams advancedParam in ProtocalDataContext.advancedParams)
			{
				InitAdvancedPLCParams(advancedParam.moduleParams);
			}
		}
		if (PLCID.HasValue)
		{
			IntSource();
		}
	}

	public virtual string CheckConfig()
	{
		string error = null;
		short index = 1;
		PLCParas.Clear();
		GetPLCParams(ProtocalDataContext.protocalParams, ref error, ref index);
		if (ProtocalDataContext.advancedParams != null)
		{
			foreach (AdvancedParams advancedParam in ProtocalDataContext.advancedParams)
			{
				GetPLCParams(advancedParam.moduleParams, ref error, ref index, isAdvanced: true);
			}
		}
		return error;
	}

	private void GetPLCParams(List<ProtocalParam> protocalParams, ref string error, ref short index, bool isAdvanced = false)
	{
		string flagMsg = (isAdvanced ? "[高级配置]" : "");
		foreach (ProtocalParam protocalParam in protocalParams)
		{
			switch (protocalParam.type)
			{
			default:
				CheckValueParam(flagMsg, protocalParam, ref error);
				PLCParas.Add(new PLCParas
				{
					No = index++,
					Param = protocalParam.key,
					ParamValue = protocalParam.valueRule.defaultValue,
					ParamChinese = protocalParam.name
				});
				break;
			case "bool":
			case "select":
				CheckSelectParam(flagMsg, protocalParam, ref error);
				PLCParas.Add(new PLCParas
				{
					No = index++,
					Param = protocalParam.key,
					ParamValue = protocalParam.selectValue,
					ParamChinese = protocalParam.name
				});
				break;
			}
		}
	}

	public virtual void CheckValueParam(string flagMsg, ProtocalParam param, ref string error)
	{
		if (string.IsNullOrEmpty(param.valueRule.defaultValue))
		{
			error = "请输入" + flagMsg + param.name + "！";
		}
		else if (!string.IsNullOrEmpty(param.valueRule?.rule) && !Regex.IsMatch(param.valueRule.defaultValue, param.valueRule.rule))
		{
			error = flagMsg + param.name + "错误，请重新输入!";
		}
	}

	public virtual void CheckSelectParam(string flagMsg, ProtocalParam param, ref string error)
	{
		if (string.IsNullOrEmpty(param.selectValue))
		{
			error = "请选择" + flagMsg + param.name + "!";
		}
	}

	public virtual void SaveToDB()
	{
	}

	public void Save()
	{
	}
}
