using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using SCMSExplorerData;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.CustomMessageBox;
using SYC.IOService.Utils;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class WriteVariableViewModel : AutoScreen
{
	private string tagName;

	private string tagDataType;

	private string newValue;

	public string TagName
	{
		get
		{
			return tagName;
		}
		set
		{
			if (!string.Equals(tagName, value, StringComparison.Ordinal))
			{
				tagName = value;
				OnPropertyChanged("TagName");
			}
		}
	}

	public string TagDataType
	{
		get
		{
			return tagDataType;
		}
		set
		{
			if (!string.Equals(tagDataType, value, StringComparison.Ordinal))
			{
				tagDataType = value;
				OnPropertyChanged("TagDataType");
			}
		}
	}

	public string NewValue
	{
		get
		{
			return newValue;
		}
		set
		{
			if (!string.Equals(newValue, value, StringComparison.Ordinal))
			{
				newValue = value;
				OnPropertyChanged("NewValue");
			}
		}
	}

	public global::SIOTGatewayAPI.SIOTGatewayAPI GatewayAPI
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("GatewayAPI");
			}
		}
	}

	public void ConfirmClicked()
	{
		object argResult = null;
		if (string.IsNullOrEmpty(NewValue))
		{
			SYCMessageBox.Show("请输入变量值！");
			return;
		}
		if (!ProtocolDataType.DataConvert(TagDataType, NewValue, out argResult, out var argInfoMessage))
		{
			SYCMessageBox.Show(argInfoMessage);
			return;
		}
		try
		{
			string value = TagValueUtils.ValidateValue(NewValue, TagDataType).Item2.ToString();
			WriteTagResults writeTagResults = GatewayAPI?.WriteTag(new Dictionary<string, string> { { TagName, value } });
			if (writeTagResults == null)
			{
				SYCMessageBox.Show("下发失败!");
				return;
			}
			if (writeTagResults.code == EnumCodeType.AllSuccessed)
			{
				RequestClose(true);
				return;
			}
			SYCLog.Info("下发失败: " + JsonConvert.SerializeObject(writeTagResults.tagResults));
			SYCMessageBox.Show("下发失败, " + writeTagResults.tagResults.FirstOrDefault().Value.GetEnumDesc());
		}
		catch (Exception ex)
		{
			SYCLog.Error("WriteTag error: " + ex);
			SYCMessageBox.Show("下发失败, " + ex.Message);
		}
	}
}
