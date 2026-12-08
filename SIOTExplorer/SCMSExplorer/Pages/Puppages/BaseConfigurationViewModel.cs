using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using SIOTExplorer.NodeDb;
using SIOTExplorer.NodeDb.Entity;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class BaseConfigurationViewModel : AutoScreen
{
	private Guid sId;

	public List<Tuple<string, string>> ListLogLevels
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListLogLevels");
			}
		}
	}

	public List<Tuple<string, string>> LogEnables
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("LogEnables");
			}
		}
	}

	public string SelectedModule
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SelectedModule");
			}
		}
	}

	public dynamic ScmsLogbasicinfo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals((object)field, (object)value))
			{
				field = value;
				OnPropertyChanged("ScmsLogbasicinfo");
			}
		}
	}

	public dynamic NetworkModeContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals((object)field, (object)value))
			{
				field = value;
				OnPropertyChanged("NetworkModeContext");
			}
		}
	}

	public dynamic ServiceContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals((object)field, (object)value))
			{
				field = value;
				OnPropertyChanged("ServiceContext");
			}
		}
	}

	public BaseConfigurationViewModel(Guid sId)
	{
		ListLogLevels = new List<Tuple<string, string>>
		{
			new Tuple<string, string>("None", "请选择"),
			new Tuple<string, string>("OFF", "关闭(OFF)"),
			new Tuple<string, string>("FATAL", "致命(FATAL)"),
			new Tuple<string, string>("ERROR", "错误(ERROR)"),
			new Tuple<string, string>("WARN", "警告(WARN)"),
			new Tuple<string, string>("INFO", "信息(INFO)"),
			new Tuple<string, string>("DEBUG", "调试(DEBUG)"),
			new Tuple<string, string>("TRACE", "跟踪(TRACE)")
		};
		LogEnables = new List<Tuple<string, string>>
		{
			new Tuple<string, string>("None", "请选择"),
			new Tuple<string, string>("OFF", "关闭(OFF)"),
			new Tuple<string, string>("ON", "开启(ON)")
		};
		this.sId = sId;
		LoadConfig();
	}

	private async void LoadConfig()
	{
		try
		{
			using NodeDbContext db = new NodeDbContext(sId);
			LoadLogConfigs(db);
			LoadNetworkModeConfigs(db);
			LoadServiceConfigs(db);
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取基本设置失败： ", exception);
			SYCMessageBox.Show("获取配置失败");
		}
	}

	private void LoadLogConfigs(NodeDbContext db)
	{
		IDictionary<string, object> dictionary = CreateItem(db, "log");
		if (dictionary.Count == 0)
		{
			dictionary.Add("level", "None");
			dictionary.Add("keepDays", "");
			dictionary.Add("capacity", "");
			dictionary.Add("driverLevel", "None");
			dictionary.Add("driverKeepDays", "");
			dictionary.Add("driverCapacity", "");
			dictionary.Add("pressLevel", "None");
			dictionary.Add("pressKeepDays", "");
			dictionary.Add("pressCapacity", "");
		}
		ScmsLogbasicinfo = dictionary;
	}

	private void LoadNetworkModeConfigs(NodeDbContext db)
	{
		IDictionary<string, object> dictionary = CreateItem(db, "network");
		if (dictionary.Count == 0)
		{
			dictionary.Add("isEnabled", "1");
			dictionary.Add("netWorkMode", "0");
		}
		NetworkModeContext = dictionary;
	}

	private void LoadServiceConfigs(NodeDbContext db)
	{
		IDictionary<string, object> dictionary = CreateItem(db, "service");
		if (dictionary.Count == 0)
		{
			dictionary.Add("isAutoRestart", "1");
			dictionary.Add("isStaticSimulation", "0");
		}
		ServiceContext = dictionary;
	}

	private IDictionary<string, object> CreateItem(NodeDbContext db, string moduleName)
	{
		IDictionary<string, object> dictionary = new ExpandoObject();
		scmsBasicConfig log = db.ScmsBasicConfigs.FirstOrDefault((scmsBasicConfig p) => p.ModuleName == moduleName);
		if (log != null)
		{
			IQueryable<scmsBasicConfigInfo> queryable = db.ScmsBasicConfigInfos.Where((scmsBasicConfigInfo p) => p.pId == log.pId);
			if (queryable != null && queryable.Count() > 0)
			{
				foreach (scmsBasicConfigInfo item in queryable)
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		return dictionary;
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void Save()
	{
		try
		{
			IDictionary<string, object> dictionary = null;
			switch (SelectedModule)
			{
			default:
				return;
			case "log":
				dictionary = (IDictionary<string, object>)ScmsLogbasicinfo;
				break;
			case "network":
				dictionary = (IDictionary<string, object>)NetworkModeContext;
				break;
			case "service":
				dictionary = (IDictionary<string, object>)ServiceContext;
				break;
			}
			if (dictionary == null || !ValidateConfig())
			{
				return;
			}
			using (NodeDbContext nodeDbContext = new NodeDbContext(sId))
			{
				scmsBasicConfig scmsBasicConfig2 = nodeDbContext.ScmsBasicConfigs.FirstOrDefault((scmsBasicConfig p) => p.ModuleName == SelectedModule);
				if (scmsBasicConfig2 == null)
				{
					scmsBasicConfig2 = new scmsBasicConfig
					{
						pId = Guid.NewGuid(),
						ModuleName = SelectedModule
					};
					nodeDbContext.ScmsBasicConfigs.Add(scmsBasicConfig2);
				}
				nodeDbContext.ScmsBasicConfigInfos.RemoveRange(nodeDbContext.ScmsBasicConfigInfos.Where((scmsBasicConfigInfo p) => p.pId == scmsBasicConfig2.pId));
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					scmsBasicConfigInfo entity = new scmsBasicConfigInfo
					{
						pId = scmsBasicConfig2.pId,
						iId = Guid.NewGuid(),
						Key = item.Key,
						Value = item.Value?.ToString()
					};
					nodeDbContext.ScmsBasicConfigInfos.Add(entity);
				}
				nodeDbContext.SaveChanges();
			}
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error("保存基本设置失败： ", exception);
			SYCMessageBox.Show("保存配置失败");
		}
	}

	private bool ValidateConfig()
	{
		if (SelectedModule == "log")
		{
			return ValidatePartical(ScmsLogbasicinfo.level, ScmsLogbasicinfo.keepDays, ScmsLogbasicinfo.capacity, "应用服务日志") && ValidatePartical(ScmsLogbasicinfo.pressLevel, ScmsLogbasicinfo.pressKeepDays, ScmsLogbasicinfo.pressCapacity, "压力日志") && ValidatePartical(ScmsLogbasicinfo.driverLevel, ScmsLogbasicinfo.driverKeepDays, ScmsLogbasicinfo.driverCapacity, "驱动日志");
		}
		return true;
	}

	private bool ValidatePartical(string level, string keepDays, string capacity, string logType)
	{
		if (string.IsNullOrWhiteSpace(level) || level == "None")
		{
			SYCMessageBox.Show(logType + "请选择保存等级！");
			return false;
		}
		if (string.IsNullOrWhiteSpace(keepDays))
		{
			SYCMessageBox.Show(logType + "保存时长不允许为空！");
			return false;
		}
		if (!int.TryParse(keepDays, out var result))
		{
			SYCMessageBox.Show(logType + "请输入正确的保存时长！");
			return false;
		}
		if (result < 1)
		{
			SYCMessageBox.Show(logType + "保存时长最小可设置1天！");
			return false;
		}
		if (result > 30)
		{
			SYCMessageBox.Show(logType + "保存时长最大可设置30天！");
			return false;
		}
		if (string.IsNullOrWhiteSpace(capacity))
		{
			SYCMessageBox.Show(logType + "保存容量不允许为空！");
			return false;
		}
		if (!int.TryParse(capacity, out var result2))
		{
			SYCMessageBox.Show(logType + "请输入正确的保存容量！");
			return false;
		}
		if (result2 < 1)
		{
			SYCMessageBox.Show(logType + "保存容量最小可设置1MB！");
			return false;
		}
		return true;
	}
}
