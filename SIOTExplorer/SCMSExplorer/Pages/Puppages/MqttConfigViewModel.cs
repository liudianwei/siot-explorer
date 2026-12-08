using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorer.Common;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class MqttConfigViewModel : AutoScreen
{
	private KeyValuePair<int, string> selectedPushType;

	private IWindowManager WindowManager;

	private Guid sId;

	public string Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Name");
			}
		}
	}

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

	public string Username
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Username");
			}
		}
	}

	public string Password
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Password");
			}
		}
	}

	public string ClientId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ClientId");
			}
		}
	}

	public ObservableCollection<KeyValuePair<int, string>> Qoses
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Qoses");
			}
		}
	}

	public KeyValuePair<int, string> SelectedQos
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!EqualityComparer<KeyValuePair<int, string>>.Default.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedQos");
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

	public MqttConfigViewModel(IWindowManager WindowManager, Guid sId)
	{
		Qoses = new ObservableCollection<KeyValuePair<int, string>>
		{
			new KeyValuePair<int, string>(0, "最多一次(0)"),
			new KeyValuePair<int, string>(1, "最少一次(1)"),
			new KeyValuePair<int, string>(2, "只有一次(2)")
		};
		PushTypes = new ObservableCollection<KeyValuePair<int, string>>
		{
			new KeyValuePair<int, string>(1, "变化推送"),
			new KeyValuePair<int, string>(2, "定时推送"),
			new KeyValuePair<int, string>(3, "混合推送")
		};
		this.WindowManager = WindowManager;
		this.sId = sId;
		LoadConfig();
	}

	private void LoadConfig()
	{
		try
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(sId);
			scmsMqtt config = nodeDbContext.scmsMqtt.AsNoTracking().SingleOrDefault((scmsMqtt l) => l.sId == sId);
			if (config != null)
			{
				Name = config.Name;
				ServerName = config.ServerName;
				Port = config.Port.ToString();
				Username = config.Username;
				Password = config.Password;
				ClientId = config.ClientId;
				if (config.Qos >= 0 && config.Qos <= 2)
				{
					SelectedQos = Qoses[config.Qos];
				}
				if (PushTypes.Any((KeyValuePair<int, string> l) => l.Key == config.PushType))
				{
					SelectedPushType = PushTypes[config.PushType - 1];
				}
				TimingPeriod = config.TimingPeriod.ToString();
				ChangingPeriod = config.ChangingPeriod.ToString();
			}
			else
			{
				Port = "1883";
				ClientId = $"siot_{Guid.NewGuid()}";
				SelectedQos = Qoses[0];
				SelectedPushType = PushTypes[0];
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("加载mqtt标准配置出错", exception);
		}
	}

	public void TopicExplanation()
	{
		MqttTopicViewModel viewModel = new MqttTopicViewModel();
		WindowManager.ShowDialog(viewModel);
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

	private string ValidateParameter()
	{
		if (string.IsNullOrEmpty(ServerName))
		{
			return "服务端地址不能为空，请重新输入！";
		}
		if (!CloudConfigViewModel.IsLocalIp(ServerName) && !CloudConfigViewModel.IsDomain(ServerName))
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
		if (string.IsNullOrEmpty(Username))
		{
			return "用户名不能为空，请重新输入！";
		}
		if (string.IsNullOrEmpty(Password))
		{
			return "密码不能为空，请重新输入！";
		}
		if (string.IsNullOrEmpty(ClientId))
		{
			ClientId = Guid.NewGuid().ToString();
		}
		return null;
	}

	public void TestConnection()
	{
		string text = ValidateParameter();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		try
		{
			MqttClientHelper mqttClientHelper = new MqttClientHelper();
			bool flag = mqttClientHelper.ConnectResult(ServerName, int.Parse(Port), ClientId, Username, Password);
			mqttClientHelper.Close();
			if (flag)
			{
				SYCMessageBox.Show("连接服务器成功！");
				return;
			}
			throw new Exception("connect error");
		}
		catch (Exception exception)
		{
			SYCLog.Error("mqtt标准配置测试连接失败", exception);
			SYCMessageBox.Show("连接服务器失败，请检查配置！");
		}
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(Name))
		{
			SYCMessageBox.Show("名称不能为空，请重新输入！");
			return;
		}
		string text = ValidateParameter();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		if (SelectedQos.Value == null)
		{
			SYCMessageBox.Show("Qos不能为空，请重新选择！");
			return;
		}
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
		try
		{
			using (NodeDbContext nodeDbContext = new NodeDbContext(sId))
			{
				scmsMqtt scmsMqtt2 = nodeDbContext.scmsMqtt.SingleOrDefault((scmsMqtt l) => l.sId == sId);
				bool flag;
				if (scmsMqtt2 == null)
				{
					flag = true;
					scmsMqtt2 = new scmsMqtt();
					scmsMqtt2.sId = sId;
					scmsMqtt2.AddTime = DateTime.Now;
				}
				else
				{
					flag = false;
				}
				scmsMqtt2.Name = Name;
				scmsMqtt2.ServerName = ServerName;
				scmsMqtt2.Port = int.Parse(Port);
				scmsMqtt2.ClientId = ClientId;
				scmsMqtt2.Username = Username;
				scmsMqtt2.Password = Password;
				scmsMqtt2.Qos = SelectedQos.Key;
				scmsMqtt2.PushType = selectedPushType.Key;
				scmsMqtt2.ChangingPeriod = result2;
				scmsMqtt2.TimingPeriod = result;
				if (flag)
				{
					nodeDbContext.scmsMqtt.Add(scmsMqtt2);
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
