using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class CloudConfigViewModel : AutoScreen
{
	private Guid sId;

	public static string[] tails = new string[16]
	{
		"top", "com", "xyz", "xin", "vip", "win", "red", "net", "org", "wang",
		"gov", "edu", "mil", "co", "biz", "name"
	};

	public string ServerName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ServerName");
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

	public CloudConfigViewModel(Guid sId)
	{
		this.sId = sId;
		LoadConfig();
	}

	private void LoadConfig()
	{
		try
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(sId);
			scmsCloud scmsCloud2 = nodeDbContext.scmsCloud.AsNoTracking().SingleOrDefault((scmsCloud l) => l.sId == sId);
			if (scmsCloud2 != null)
			{
				ServerName = scmsCloud2.ServerName;
				Port = scmsCloud2.Port.ToString();
			}
			else
			{
				Port = "1883";
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("加载IOTDA上云配置出错", exception);
		}
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public static bool IsLocalIp(string str)
	{
		return Regex.IsMatch(str, "^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$");
	}

	public static bool IsDomain(string str)
	{
		if (!new Regex("^[a-zA-Z0-9][-a-zA-Z0-9]{0,62}(\\.[a-zA-Z0-9][-a-zA-Z0-9]{0,62})+$").IsMatch(str))
		{
			return false;
		}
		string[] array = str.Split('.');
		if (array.Length < 2 || !tails.Contains(array[array.Length - 1]))
		{
			return false;
		}
		return true;
	}

	private string ValidateParameter()
	{
		if (string.IsNullOrEmpty(ServerName))
		{
			return "服务端地址不能为空，请重新输入！";
		}
		if (!IsLocalIp(ServerName) && !IsDomain(ServerName))
		{
			return "服务端地址格式错误，请重新输入！";
		}
		if (string.IsNullOrEmpty(Port))
		{
			return "端口号不能为空，请重新输入！";
		}
		if (!int.TryParse(Port, out var result) || result < 0 || result > 65535)
		{
			return "端口号格式错误，请重新输入！";
		}
		return null;
	}

	public void Save()
	{
		string text = ValidateParameter();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		try
		{
			using (NodeDbContext nodeDbContext = new NodeDbContext(sId))
			{
				scmsCloud scmsCloud2 = nodeDbContext.scmsCloud.SingleOrDefault((scmsCloud l) => l.sId == sId);
				bool flag;
				if (scmsCloud2 == null)
				{
					flag = true;
					scmsCloud2 = new scmsCloud();
					scmsCloud2.sId = sId;
				}
				else
				{
					flag = false;
				}
				scmsCloud2.ServerName = ServerName;
				scmsCloud2.Port = int.Parse(Port);
				if (flag)
				{
					nodeDbContext.scmsCloud.Add(scmsCloud2);
				}
				nodeDbContext.SaveChanges();
			}
			SYCMessageBox.Show("保存成功！");
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error("保存mqtt标准配置出错", exception);
			SYCMessageBox.Show("保存失败！");
		}
	}
}
