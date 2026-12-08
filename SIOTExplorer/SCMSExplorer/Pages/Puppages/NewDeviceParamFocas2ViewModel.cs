using System;
using System.Collections.Generic;
using System.Linq;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceParamFocas2ViewModel : NewDeviceParamViewModel
{
	public static string prefix_str = "VariablePrefix";

	public string VariablePrefix;

	public List<Tuple<string, string>> ModifiedVariablePrefix;

	public NewDeviceParamFocas2ViewModel(string argProtocalName, Guid siotId, Guid? PLCID = null)
		: base(argProtocalName, siotId, PLCID)
	{
	}

	public override string CheckConfig()
	{
		string text = base.CheckConfig();
		if (string.IsNullOrEmpty(text))
		{
			text = CheckPrefixConfig();
		}
		return text;
	}

	protected override void IntSource()
	{
		base.IntSource();
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		VariablePrefix = nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo p) => p.pId == PLCID && p.pParam == prefix_str)?.pParamValue;
	}

	private string CheckPrefixConfig()
	{
		PLCParas param = PLCParas.FirstOrDefault((PLCParas p) => p.Param == prefix_str);
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			if (nodeDbContext.scmsPLCInfo.Any((scmsPLCInfo e) => e.pId != PLCID && e.pParam == prefix_str && e.pParamValue == param.ParamValue))
			{
				return "变量前缀在系统中已存在，请重新设置";
			}
		}
		return null;
	}
}
