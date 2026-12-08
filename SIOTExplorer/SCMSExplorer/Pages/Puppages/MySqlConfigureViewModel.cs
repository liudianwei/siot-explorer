using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.MYSQl;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class MySqlConfigureViewModel : AutoScreen
{
	private Func<bool> action;

	private bool isConnect;

	public string HostName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("HostName");
			}
		}
	}

	public string UserName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("UserName");
			}
		}
	}

	public string PWD
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PWD");
			}
		}
	}

	public string Port
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Port");
			}
		}
	}

	public MySqlConfigureViewModel(bool argIsConnect = false)
	{
		HostName = "127.0.0.1";
		Port = "3306";
		isConnect = argIsConnect;
	}

	public MySqlConfigureViewModel(bool argIsConnect, string argHostName, string argUserName, string argPWD, string argPort, Func<bool> argAction = null)
	{
		HostName = "127.0.0.1";
		Port = "3306";
		isConnect = argIsConnect;
		HostName = argHostName;
		UserName = argUserName;
		PWD = argPWD;
		Port = argPort;
		action = argAction;
	}

	public void TestConnect()
	{
		if (string.IsNullOrEmpty(HostName))
		{
			SYCMessageBox.Show("<主机名称>不能为空！");
		}
		else if (string.IsNullOrEmpty(UserName))
		{
			SYCMessageBox.Show("<用户名>不能为空！");
		}
		else if (string.IsNullOrEmpty(Port))
		{
			SYCMessageBox.Show("<端口>不能为空！");
		}
		else if (SYCProgressBar.Show(() => new MySqlHelper(HostName, UserName, PWD, "sys", Port).IsConnect(), "测试连接数据库中...") == true)
		{
			SYCMessageBox.Show("测试连接数据库成功！");
		}
		else
		{
			SYCMessageBox.Show("测试连接数据库失败！");
		}
	}

	public void Cancel()
	{
		if (isConnect)
		{
			RequestClose(true);
		}
		else
		{
			RequestClose(false);
		}
	}

	public void SetRunningProject_SetXml(string argPath, Dictionary<string, string> argDic)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			XmlReader xmlReader = XmlReader.Create(argPath, xmlReaderSettings);
			xmlDocument.Load(xmlReader);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration");
			foreach (XmlElement childNode in xmlNode.SelectSingleNode("appSettings").ChildNodes)
			{
				string attribute = childNode.GetAttribute("key");
				if (argDic.Keys.Contains(attribute))
				{
					childNode.SetAttribute("value", argDic[attribute]);
					argDic.Remove(attribute);
				}
			}
			foreach (KeyValuePair<string, string> item in argDic)
			{
				XmlElement xmlElement2 = xmlDocument.CreateElement("add");
				xmlElement2.SetAttribute("key", item.Key);
				xmlElement2.SetAttribute("value", item.Value);
				xmlNode.SelectSingleNode("appSettings").AppendChild(xmlElement2);
			}
			xmlReader.Close();
			xmlDocument.Save(argPath);
		}
		catch (Exception ex)
		{
			SYCLog.Error("设置当前项目为运行项目出现异常(SetRunningProject_SetXml())", ex);
			throw ex;
		}
	}

	public void Confirm()
	{
		if (string.IsNullOrEmpty(HostName))
		{
			SYCMessageBox.Show("<主机名称>不能为空！");
		}
		else if (string.IsNullOrEmpty(UserName))
		{
			SYCMessageBox.Show("<用户名>不能为空！");
		}
		else if (string.IsNullOrEmpty(Port))
		{
			SYCMessageBox.Show("<端口>不能为空！");
		}
		else
		{
			if (action != null && !action())
			{
				return;
			}
			if (SYCProgressBar.Show(() => new MySqlHelper(HostName, UserName, PWD, "sys", Port).IsConnect(), "测试连接数据库中...") == true)
			{
				try
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary["MySQLServer"] = HostName;
					dictionary["MySQLUserID"] = UserName;
					dictionary["MySQLPassword"] = PWD;
					dictionary["MySQLPort"] = Port;
					SetRunningProject_SetXml(ShellViewModel.SCMSAppConfigPath, dictionary);
				}
				catch (Exception exception)
				{
					SYCLog.Error("配置数据库连接出现异常(SetRunningProject_SetXml())", exception);
				}
				ConfigurationManagerHelper.Write("MySQLServer", HostName);
				ConfigurationManagerHelper.Write("MySQLUserID", UserName);
				ConfigurationManagerHelper.Write("MySQLPassword", PWD);
				ConfigurationManagerHelper.Write("MySQLPort", Port);
				ShellViewModel.server = HostName;
				ShellViewModel.userid = UserName;
				ShellViewModel.pwd = PWD;
				ShellViewModel.port = Port;
				RequestClose(true);
			}
			else if (SYCMessageBox.Show("测试连接数据库失败，是否退出关闭软件？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				Application.Current.Shutdown();
			}
		}
	}
}
