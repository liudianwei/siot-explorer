using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ProtocalManagement;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class AdvancedSettingViewModel : AutoScreen
{
	private Guid _siotId;

	private Guid? PLCID;

	public bool IsSucceed
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsSucceed");
			}
		}
	}

	public List<AdvancedParams> AdvancedParamsContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AdvancedParamsContext");
			}
		}
	}

	public AdvancedSettingViewModel(Guid siotId, Guid? pLCID)
	{
		_siotId = siotId;
		PLCID = pLCID;
	}

	private string CheckConfig()
	{
		string result = null;
		if (AdvancedParamsContext != null)
		{
			foreach (AdvancedParams item in AdvancedParamsContext)
			{
				foreach (ProtocalParam moduleParam in item.moduleParams)
				{
					switch (moduleParam.type)
					{
					case "bool":
					case "select":
						if (string.IsNullOrEmpty(moduleParam.selectValue))
						{
							result = "请选择" + moduleParam.name + "!";
						}
						continue;
					}
					if (string.IsNullOrEmpty(moduleParam.valueRule.defaultValue))
					{
						result = "请输入" + moduleParam.name + "！";
					}
					else if (!string.IsNullOrEmpty(moduleParam.valueRule?.rule) && !Regex.IsMatch(moduleParam.valueRule.defaultValue, moduleParam.valueRule.rule))
					{
						result = moduleParam.name + "错误，请重新输入!";
					}
				}
			}
		}
		return result;
	}

	public void Save()
	{
		string text = CheckConfig();
		if (!string.IsNullOrEmpty(text))
		{
			SYCMessageBox.Show(text);
			return;
		}
		IsSucceed = true;
		RequestClose(true);
	}
}
