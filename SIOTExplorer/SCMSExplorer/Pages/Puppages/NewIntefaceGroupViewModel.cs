using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorer.Common;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewIntefaceGroupViewModel : AutoScreenNode
{
	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public List<string> IntefaceTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("IntefaceTypes");
			}
		}
	}

	public List<KeyValuePair<int, string>> QoSTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("QoSTypes");
			}
		}
	}

	public ScmsIntefaceGroup ScmsIntefaceGroup
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ScmsIntefaceGroup");
			}
		}
	}

	public bool IsNew
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsNew");
			}
		}
	}

	public NewIntefaceGroupViewModel(Guid nodeId, Guid? id = null)
		: base(nodeId)
	{
		IntefaceTypes = new List<string> { "HTTP", "MQTT" };
		QoSTypes = new List<KeyValuePair<int, string>>
		{
			new KeyValuePair<int, string>(0, "最多一次(0)"),
			new KeyValuePair<int, string>(1, "最少一次(1)"),
			new KeyValuePair<int, string>(2, "只有一次(2)")
		};
		if (id.HasValue)
		{
			Title = "修改分组";
			ScmsIntefaceGroup = BusinessSession.ScmsIntefaceGroupLogic.FirstOrDefault((ScmsIntefaceGroup e) => e.Id == ((Guid?)id).Value, simple: false);
			return;
		}
		IsNew = true;
		Title = "新建分组";
		ScmsIntefaceGroup = new ScmsIntefaceGroup
		{
			Id = Guid.NewGuid(),
			Type = IntefaceTypes.First(),
			InsertTime = WholeImportHelper.GetTimeStamp(),
			IsNew = true
		};
	}

	public void Save()
	{
		try
		{
			if (ScmsIntefaceGroup != null && !ScmsIntefaceGroup.Validate(SiotId, out var error))
			{
				SYCMessageBox.Show(error);
				return;
			}
			BusinessSession.ScmsIntefaceGroupLogic.Save(new ScmsIntefaceGroup[1] { ScmsIntefaceGroup });
			RequestClose(true);
		}
		catch (Exception ex)
		{
			SYCLog.Error(ex);
			SYCMessageBox.Show(ex.Message);
		}
	}

	public void GenerateClientID()
	{
		if (ScmsIntefaceGroup?.MqttConfigurationObj != null)
		{
			ScmsIntefaceGroup.MqttConfigurationObj.ClientId = Guid.NewGuid().ToString();
		}
	}

	public void TestConnection()
	{
		if (ScmsIntefaceGroup != null && !ScmsIntefaceGroup.Validate(SiotId, out var error))
		{
			SYCMessageBox.Show(error);
			return;
		}
		try
		{
			MqttClientHelper mqttClientHelper = new MqttClientHelper();
			int num = ScmsIntefaceGroup.MqttConfigurationObj.Host.LastIndexOf(":");
			string serverName = ScmsIntefaceGroup.MqttConfigurationObj.Host.Substring(0, num);
			string s = ScmsIntefaceGroup.MqttConfigurationObj.Host.Substring(num + 1, ScmsIntefaceGroup.MqttConfigurationObj.Host.Length - num - 1);
			if (mqttClientHelper.ConnectResult(serverName, int.Parse(s), ScmsIntefaceGroup.MqttConfigurationObj.ClientId, ScmsIntefaceGroup.MqttConfigurationObj.UserName, ScmsIntefaceGroup.MqttConfigurationObj.PWD))
			{
				SYCMessageBox.Show("连接服务器成功！");
				mqttClientHelper.Close();
				return;
			}
			throw new Exception();
		}
		catch (Exception exception)
		{
			SYCLog.Error("mqtt标准配置测试连接失败", exception);
			SYCMessageBox.Show("连接服务器失败，请检查配置！");
		}
	}
}
