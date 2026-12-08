using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class BaseNewDeviceViewModel : AutoScreen
{
	public virtual List<string> SupplierList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SupplierList");
			}
		}
	}

	public virtual List<string> ModelList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModelList");
			}
		}
	}

	public virtual string Supplier
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Supplier");
			}
		}
	}

	public virtual string Model
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Model");
			}
		}
	}

	public virtual List<PLCParas> PLCParas
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PLCParas");
			}
		}
	}

	public virtual bool AddPLCPara(short argNo, string argParam, string argParamValue, string argParamChinese)
	{
		if (PLCParas.FirstOrDefault((PLCParas l) => l.No == argNo) == null)
		{
			PLCParas.Add(new PLCParas
			{
				No = argNo,
				Param = argParam,
				ParamValue = argParamValue,
				ParamChinese = argParamChinese
			});
		}
		return false;
	}

	public virtual bool AddPLCPara(PLCParas argPLCParas)
	{
		if (PLCParas.FirstOrDefault((PLCParas l) => l.No == argPLCParas.No) == null)
		{
			PLCParas.Add(new PLCParas
			{
				No = argPLCParas.No,
				Param = argPLCParas.Param,
				ParamValue = argPLCParas.ParamValue,
				ParamChinese = argPLCParas.ParamChinese
			});
		}
		return false;
	}

	public virtual void UpdatePLCParaValue(string argParam, string argParamValue)
	{
		PLCParas pLCParas = PLCParas.FirstOrDefault((PLCParas l) => l.Param == argParam);
		if (pLCParas != null)
		{
			pLCParas.ParamValue = argParamValue;
		}
	}

	public BaseNewDeviceViewModel()
	{
		SupplierList = new List<string>();
		ModelList = new List<string>();
		PLCParas = new List<PLCParas>();
	}
}
