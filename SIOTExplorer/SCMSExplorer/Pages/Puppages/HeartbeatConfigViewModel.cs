using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class HeartbeatConfigViewModel : AutoScreen
{
	private readonly Guid gatewayId;

	private readonly Guid deviceId;

	private readonly IWindowManager windowManager;

	public bool HeartbeatEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HeartbeatEnable");
			}
		}
	}

	public ObservableCollection<KeyValuePair<int, string>> HeartbeatPeriods
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HeartbeatPeriods");
			}
		}
	}

	public KeyValuePair<int, string> SelectedPeriod
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!EqualityComparer<KeyValuePair<int, string>>.Default.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedPeriod");
			}
		}
	}

	public string SelectedTag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SelectedTag");
			}
		}
	}

	public HeartbeatConfigViewModel(IWindowManager windowManager, Guid gatewayId, Guid deviceId)
	{
		HeartbeatPeriods = new ObservableCollection<KeyValuePair<int, string>>
		{
			new KeyValuePair<int, string>(30, "30秒"),
			new KeyValuePair<int, string>(60, "60秒")
		};
		this.windowManager = windowManager;
		this.gatewayId = gatewayId;
		this.deviceId = deviceId;
		LoadConfig();
	}

	private void LoadConfig()
	{
		try
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(gatewayId);
			scmsPLCMonitor config = nodeDbContext.scmsPLCMonitor.AsNoTracking().FirstOrDefault((scmsPLCMonitor p) => p.PLCId == deviceId);
			if (config != null)
			{
				HeartbeatEnable = config.Enable;
				if (HeartbeatPeriods.Select((KeyValuePair<int, string> p) => p.Key).Contains(config.HeartbeatPeriod))
				{
					SelectedPeriod = HeartbeatPeriods.First((KeyValuePair<int, string> p) => p.Key == config.HeartbeatPeriod);
				}
				else
				{
					SelectedPeriod = HeartbeatPeriods[0];
				}
				if (nodeDbContext.scmsVariable.Any((scmsVariable p) => p.vName == config.HeartbeatTag))
				{
					SelectedTag = config.HeartbeatTag;
				}
			}
			else
			{
				HeartbeatEnable = false;
				SelectedPeriod = HeartbeatPeriods[0];
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("加载配置出错", exception);
		}
	}

	public void SelectTag()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(gatewayId, deviceId, ProtocolDataType.GetIntDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		bool? flag = windowManager.ShowDialog(commonVariableChoseViewModel);
		if (flag.HasValue && flag.Value)
		{
			SelectedTag = commonVariableChoseViewModel.SelectedItem.VariableName;
		}
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void Save()
	{
		if (HeartbeatEnable && string.IsNullOrEmpty(SelectedTag))
		{
			SYCMessageBox.Show("心跳变量不能为空，请重新选择！");
			return;
		}
		try
		{
			using (NodeDbContext nodeDbContext = new NodeDbContext(gatewayId))
			{
				scmsPLCMonitor scmsPLCMonitor2 = nodeDbContext.scmsPLCMonitor.FirstOrDefault((scmsPLCMonitor p) => p.PLCId == deviceId);
				if (scmsPLCMonitor2 == null)
				{
					scmsPLCMonitor2 = new scmsPLCMonitor
					{
						Id = Guid.NewGuid(),
						PLCId = deviceId
					};
					nodeDbContext.scmsPLCMonitor.Add(scmsPLCMonitor2);
					nodeDbContext.SaveChanges();
				}
				scmsPLCMonitor2.Enable = HeartbeatEnable;
				scmsPLCMonitor2.HeartbeatPeriod = SelectedPeriod.Key;
				scmsPLCMonitor2.HeartbeatTag = SelectedTag;
				nodeDbContext.SaveChanges();
			}
			SYCMessageBox.Show("保存成功！");
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error("保存配置出错", exception);
			SYCMessageBox.Show("保存失败！");
		}
	}
}
