using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorer.Common;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SIOTGatewayAPI;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class CloudDeviceViewModel : AutoScreen
{
	private KeyValuePair<int, string> selectedPushType;

	private Guid dId;

	private bool update;

	private Guid sId;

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

	public string DeviceName => DeviceId;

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

	public string DeviceId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DeviceName");
				OnPropertyChanged("DeviceId");
			}
		}
	}

	public string OriginalSecret
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("OriginalSecret");
			}
		}
	}

	public ObservableCollection<KeyValuePair<int, string>> PushTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PushTypes");
			}
		}
	}

	public KeyValuePair<int, string> SelectedPushType
	{
		get
		{
			return selectedPushType;
		}
		set
		{
			if (!EqualityComparer<KeyValuePair<int, string>>.Default.Equals(selectedPushType, value))
			{
				selectedPushType = value;
				OnPropertyChanged("SelectedPushType");
				if (selectedPushType.Key == 1)
				{
					ChangingPeriodEnabled = true;
					TimingPeriodEnabled = false;
				}
				else if (selectedPushType.Key == 2)
				{
					ChangingPeriodEnabled = false;
					TimingPeriodEnabled = true;
				}
				else if (selectedPushType.Key == 3)
				{
					ChangingPeriodEnabled = true;
					TimingPeriodEnabled = true;
				}
				else
				{
					ChangingPeriodEnabled = false;
					TimingPeriodEnabled = false;
				}
			}
		}
	}

	public string ChangingPeriod
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ChangingPeriod");
			}
		}
	}

	public bool ChangingPeriodEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ChangingPeriodEnabled");
			}
		}
	}

	public string TimingPeriod
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TimingPeriod");
			}
		}
	}

	public bool TimingPeriodEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("TimingPeriodEnabled");
			}
		}
	}

	public string OldName
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("OldName");
			}
		}
	}

	public CloudDeviceViewModel(Guid id, Guid sId)
	{
		Port = "1883";
		PushTypes = new ObservableCollection<KeyValuePair<int, string>>
		{
			new KeyValuePair<int, string>(1, "变化推送"),
			new KeyValuePair<int, string>(2, "定时推送"),
			new KeyValuePair<int, string>(3, "混合推送")
		};
		dId = id;
		this.sId = sId;
		Title = "新建上云设备";
		SelectedPushType = PushTypes[0];
	}

	public CloudDeviceViewModel(Guid id, Guid sId, bool update)
	{
		Port = "1883";
		PushTypes = new ObservableCollection<KeyValuePair<int, string>>
		{
			new KeyValuePair<int, string>(1, "变化推送"),
			new KeyValuePair<int, string>(2, "定时推送"),
			new KeyValuePair<int, string>(3, "混合推送")
		};
		dId = id;
		this.sId = sId;
		this.update = true;
		Title = "修改上云设备";
		LoadConfig(id);
	}

	private void LoadConfig(Guid id)
	{
		try
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(sId);
			scmsCloudDevice config = nodeDbContext.scmsCloudDevice.AsNoTracking().SingleOrDefault((scmsCloudDevice l) => l.dId == id);
			if (config != null)
			{
				ServerName = config.ServerName;
				Port = config.Port.ToString();
				DeviceId = config.CloudDeviceId;
				OldName = DeviceName;
				OriginalSecret = config.OriginalSecret;
				if (PushTypes.Any((KeyValuePair<int, string> l) => l.Key == config.PushType))
				{
					SelectedPushType = PushTypes[config.PushType - 1];
				}
				TimingPeriod = config.TimingPeriod.ToString();
				ChangingPeriod = config.ChangingPeriod.ToString();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("加载上云设备配置出错", exception);
		}
	}

	public void AddChangingPeriod()
	{
		if (int.TryParse(ChangingPeriod, out var result))
		{
			ChangingPeriod = (++result).ToString();
		}
		else
		{
			ChangingPeriod = 1.ToString();
		}
	}

	public void ReduceChangingPeriod()
	{
		if (int.TryParse(ChangingPeriod, out var result))
		{
			if (result > 1)
			{
				ChangingPeriod = (--result).ToString();
			}
		}
		else
		{
			ChangingPeriod = 1.ToString();
		}
	}

	public void AddTimingPeriod()
	{
		if (int.TryParse(TimingPeriod, out var result))
		{
			TimingPeriod = (++result).ToString();
		}
		else
		{
			TimingPeriod = 1.ToString();
		}
	}

	public void ReduceTimingPeriod()
	{
		if (int.TryParse(TimingPeriod, out var result))
		{
			if (result > 1)
			{
				TimingPeriod = (--result).ToString();
			}
		}
		else
		{
			TimingPeriod = 1.ToString();
		}
	}

	public void TestConnection()
	{
		try
		{
			string text = ValidateParameter();
			if (text != null)
			{
				SYCMessageBox.Show(text);
				return;
			}
			bool? flag = null;
			ViewGatewayNodeViewModel viewGatewayNodeViewModel = GatewayManageViewModel.StaticNodeCollection.Where((ViewGatewayNodeViewModel p) => p.nId == sId).FirstOrDefault();
			if (viewGatewayNodeViewModel == null || viewGatewayNodeViewModel.nState != ViewGatewayNodeViewModel.GatewayNode_State.Offline)
			{
				try
				{
					switch (new global::SIOTGatewayAPI.SIOTGatewayAPI(viewGatewayNodeViewModel.nIP, viewGatewayNodeViewModel.nPort).IotdaConfigTest(ServerName, int.Parse(Port), DeviceId))
					{
					case 0:
						flag = true;
						break;
					case 1:
						flag = false;
						break;
					}
				}
				catch (Exception)
				{
				}
			}
			if (!flag.HasValue)
			{
				MqttClientHelper mqttClientHelper = new MqttClientHelper();
				flag = mqttClientHelper.ConnectResult(ServerName, int.Parse(Port), DeviceId, OriginalSecret);
				mqttClientHelper.Close();
			}
			if (flag == true)
			{
				SYCMessageBox.Show("连接成功！");
				return;
			}
			throw new Exception("connect error");
		}
		catch (Exception exception)
		{
			SYCLog.Error("上云设备测试连接失败", exception);
			SYCMessageBox.Show("连接服务器失败，请检查配置！");
		}
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	private string ValidateParameter()
	{
		if (string.IsNullOrEmpty(ServerName))
		{
			return "服务端地址不能为空，请重新输入！";
		}
		if (!AddressValidateHelper.IsLocalIp(ServerName) && !AddressValidateHelper.IsDomain(ServerName))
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
		if (string.IsNullOrEmpty(DeviceId))
		{
			return "接入许可ID不能为空，请重新输入！";
		}
		if (string.IsNullOrEmpty(OriginalSecret))
		{
			return "原始密钥不能为空，请重新输入！";
		}
		return null;
	}

	public void Save()
	{
		try
		{
			string text = ValidateParameter();
			if (text != null)
			{
				SYCMessageBox.Show(text);
				return;
			}
			using (NodeDbContext nodeDbContext = new NodeDbContext(sId))
			{
				if (selectedPushType.Value == null)
				{
					SYCMessageBox.Show("请选择推送方式！");
					return;
				}
				int result = 1;
				int result2 = 1;
				if (selectedPushType.Key == 1 || selectedPushType.Key == 3)
				{
					if (string.IsNullOrEmpty(ChangingPeriod))
					{
						SYCMessageBox.Show("变化推送周期不能为空，请重新输入！");
						return;
					}
					if (!int.TryParse(ChangingPeriod, out result2) || result2 <= 0)
					{
						SYCMessageBox.Show("推送周期仅支持正整数，请重新输入！");
						return;
					}
				}
				if (selectedPushType.Key == 2 || selectedPushType.Key == 3)
				{
					if (string.IsNullOrEmpty(TimingPeriod))
					{
						SYCMessageBox.Show("定时推送周期不能为空，请重新输入！");
						return;
					}
					if (!int.TryParse(TimingPeriod, out result) || result <= 0)
					{
						SYCMessageBox.Show("推送周期仅支持正整数，请重新输入！");
						return;
					}
				}
				if (!update)
				{
					scmsCloudDevice entity = new scmsCloudDevice
					{
						dId = dId,
						ServerName = ServerName,
						Port = int.Parse(Port),
						CloudDeviceId = DeviceId,
						OriginalSecret = OriginalSecret,
						sId = sId,
						PushType = selectedPushType.Key,
						ChangingPeriod = result2,
						TimingPeriod = result
					};
					nodeDbContext.scmsCloudDevice.Add(entity);
				}
				else
				{
					scmsCloudDevice scmsCloudDevice2 = nodeDbContext.scmsCloudDevice.SingleOrDefault((scmsCloudDevice l) => l.dId == dId);
					if (scmsCloudDevice2 != null)
					{
						scmsCloudDevice2.ServerName = ServerName;
						scmsCloudDevice2.Port = int.Parse(Port);
						scmsCloudDevice2.CloudDeviceId = DeviceId;
						scmsCloudDevice2.OriginalSecret = OriginalSecret;
						scmsCloudDevice2.sId = sId;
						scmsCloudDevice2.PushType = selectedPushType.Key;
						scmsCloudDevice2.ChangingPeriod = result2;
						scmsCloudDevice2.TimingPeriod = result;
					}
				}
				nodeDbContext.SaveChanges();
			}
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error("保存上云设备出错", exception);
			SYCMessageBox.Show("保存失败！");
		}
	}
}
