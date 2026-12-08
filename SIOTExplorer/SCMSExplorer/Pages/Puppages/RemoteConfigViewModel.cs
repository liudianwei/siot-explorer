using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class RemoteConfigViewModel : AutoScreen
{
	private Guid gatewayId;

	private IWindowManager WindowManager;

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

	public bool IsEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsEnabled");
			}
		}
	}

	public ObservableCollection<NetworkInfo> NetworkInterfaces
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("NetworkInterfaces");
			}
		}
	}

	public string NetworkCard
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("NetworkCard");
			}
		}
	}

	public bool IsNotLinuxGateway
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsNotLinuxGateway");
			}
		}
	}

	public ObservableCollection<KeyValuePair<string, string>> Servers
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Servers");
			}
		}
	}

	public KeyValuePair<string, string> SelectedServer
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!EqualityComparer<KeyValuePair<string, string>>.Default.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedServer");
			}
		}
	}

	public string Server
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Server");
			}
		}
	}

	public string NodeId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("NodeId");
			}
		}
	}

	public string VerifCode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("VerifCode");
			}
		}
	}

	public bool IsEncry
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsEncry");
			}
		}
	}

	public bool IsCompress
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsCompress");
			}
		}
	}

	public RemoteConfigViewModel(IWindowManager WindowManager, Guid nodeId)
	{
		Servers = new ObservableCollection<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("http://124.71.212.109:11005", "VPN服务器1")
		};
		Server = "124.71.212.109";
		this.WindowManager = WindowManager;
		gatewayId = nodeId;
		IsLinux();
		LoadConfig();
	}

	private void IsLinux()
	{
		ViewGatewayNodeViewModel viewGatewayNodeViewModel = GatewayManageViewModel.StaticNodeCollection.FirstOrDefault((ViewGatewayNodeViewModel p) => p.nId == gatewayId);
		IsNotLinuxGateway = viewGatewayNodeViewModel != null && viewGatewayNodeViewModel.nVersion != null && !viewGatewayNodeViewModel.nVersion.Contains("linux");
	}

	private void LoadConfig()
	{
		try
		{
			if (IsNotLinuxGateway)
			{
				try
				{
					ViewGatewayNodeViewModel viewGatewayNodeViewModel = GatewayManageViewModel.StaticNodeCollection.FirstOrDefault((ViewGatewayNodeViewModel p) => p.nId == gatewayId);
					if (viewGatewayNodeViewModel != null)
					{
						global::SIOTGatewayAPI.SIOTGatewayAPI sIOTGatewayAPI = new global::SIOTGatewayAPI.SIOTGatewayAPI(viewGatewayNodeViewModel.nIP, viewGatewayNodeViewModel.nPort);
						NetworkInterfaces = new ObservableCollection<NetworkInfo>(sIOTGatewayAPI.GetNetworkInfos()?.adapter_info);
					}
				}
				catch (Exception exception)
				{
					SYCLog.Error("获取网卡信息失败: ", exception);
					SYCMessageBox.Show("获取网卡信息失败，请检查网关是否启动！");
				}
			}
			using NodeDbContext nodeDbContext = new NodeDbContext(gatewayId);
			scmsRemote config = nodeDbContext.scmsRemote.AsNoTracking().FirstOrDefault();
			if (config != null)
			{
				Name = config.NodeName;
				Server = config.Server;
				VerifCode = config.VerifCode;
				IsCompress = config.UseCompress;
				IsEncry = config.UseEncry;
				IsEnabled = config.IsEnabled;
				NetworkCard = NetworkInterfaces?.FirstOrDefault((NetworkInfo p) => p.adapterName == config?.Adapter)?.adapterName;
			}
			else
			{
				VerifCode = Guid.NewGuid().ToString().Substring(0, 4);
				NetworkCard = NetworkInterfaces?.FirstOrDefault()?.adapterName;
			}
			NodeId = GatewayManageViewModel.StaticNodeCollection.FirstOrDefault((ViewGatewayNodeViewModel p) => p.nId == gatewayId)?.nSN;
		}
		catch (Exception exception2)
		{
			SYCLog.Error("加载远程运维配置出错: ", exception2);
		}
	}

	public void Copy()
	{
		Clipboard.Clear();
		string data = "节点ID：" + NodeId + "，验证码：" + (VerifCode ?? string.Empty);
		Clipboard.SetData(DataFormats.Text, data);
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(NetworkCard) && IsNotLinuxGateway)
		{
			SYCMessageBox.Show("请选择网卡！");
			return;
		}
		if (string.IsNullOrEmpty(Server))
		{
			SYCMessageBox.Show("请输入服务器地址！");
			return;
		}
		if (!CloudConfigViewModel.IsDomain(Server) && !CloudConfigViewModel.IsLocalIp(Server))
		{
			SYCMessageBox.Show("服务端地址格式错误，请重新输入！");
			return;
		}
		if (string.IsNullOrEmpty(VerifCode))
		{
			SYCMessageBox.Show("验证码不能为空，请重新输入！");
			return;
		}
		if (string.IsNullOrEmpty(NodeId))
		{
			SYCMessageBox.Show("序列号不允许为空，请连接SIOT后重试！");
			return;
		}
		try
		{
			using (NodeDbContext nodeDbContext = new NodeDbContext(gatewayId))
			{
				scmsRemote scmsRemote2 = nodeDbContext.scmsRemote.FirstOrDefault();
				bool flag;
				if (scmsRemote2 == null)
				{
					flag = true;
					scmsRemote2 = new scmsRemote();
				}
				else
				{
					flag = false;
					if (scmsRemote2.NodeId != NodeId)
					{
						nodeDbContext.scmsRemote.Remove(scmsRemote2);
						nodeDbContext.SaveChanges();
						flag = true;
					}
				}
				scmsRemote2.NodeId = NodeId;
				scmsRemote2.NodeName = Name;
				scmsRemote2.IsEnabled = IsEnabled;
				scmsRemote2.Adapter = NetworkCard;
				scmsRemote2.Server = Server;
				scmsRemote2.VerifCode = VerifCode;
				scmsRemote2.UseCompress = IsCompress;
				scmsRemote2.UseEncry = IsEncry;
				if (flag)
				{
					nodeDbContext.scmsRemote.Add(scmsRemote2);
				}
				nodeDbContext.SaveChanges();
			}
			SYCMessageBox.Show("保存成功！");
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error("保存远程运维配置出错", exception);
			SYCMessageBox.Show("保存失败！");
		}
	}
}
