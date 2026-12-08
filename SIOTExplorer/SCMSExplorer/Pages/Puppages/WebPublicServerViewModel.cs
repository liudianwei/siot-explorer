using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SCMSExplorer.Common;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class WebPublicServerViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private new bool IsActive;

	private List<ComboBoxModel> RunOperatingTypes = new List<ComboBoxModel>
	{
		new ComboBoxModel
		{
			Id = 2,
			Name = "停止"
		},
		new ComboBoxModel
		{
			Id = 3,
			Name = "重新启动"
		}
	};

	private List<ComboBoxModel> StopOperatingTypes = new List<ComboBoxModel>
	{
		new ComboBoxModel
		{
			Id = 1,
			Name = "启动"
		}
	};

	private List<ComboBoxModel> ErrorOperatingTypes = new List<ComboBoxModel>
	{
		new ComboBoxModel
		{
			Id = 2,
			Name = "停止"
		},
		new ComboBoxModel
		{
			Id = 3,
			Name = "重新启动"
		}
	};

	private readonly string WebApiPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMSConsoleWebApiMySql\\SCMSConsoleWebApiMySql.exe";

	private readonly string NginxPath = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\nginx.exe";

	private int CurrentApplyTypeId;

	private ComboBoxModel startUpTypeSelected;

	public string WebProjectName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebProjectName");
			}
		}
	}

	public string WebProjectPath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebProjectPath");
			}
		}
	}

	public string WebApiUrl
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebApiUrl");
			}
		}
	}

	public string WebPageUrl
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebPageUrl");
			}
		}
	}

	public string WebServiceSatus
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebServiceSatus");
			}
		}
	}

	public Brush WebServiceSatusColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("WebServiceSatusColor");
			}
		}
	}

	public string ApiUrlSatus
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ApiUrlSatus");
			}
		}
	}

	public Brush ApiUrlSatusForeground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ApiUrlSatusForeground");
			}
		}
	}

	public string PageUrlSatus
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PageUrlSatus");
			}
		}
	}

	public Brush PageUrlSatusForeground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PageUrlSatusForeground");
			}
		}
	}

	public List<ComboBoxModel> StartUpTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("StartUpTypes");
			}
		}
	}

	public ComboBoxModel StartUpTypeSelected
	{
		get
		{
			return startUpTypeSelected;
		}
		set
		{
			if (!object.Equals(startUpTypeSelected, value))
			{
				startUpTypeSelected = value;
				OnPropertyChanged("StartUpTypeSelected");
				ChangeStartUpType(startUpTypeSelected);
			}
		}
	}

	public List<ComboBoxModel> OperatingTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("OperatingTypes");
			}
		}
	}

	public ComboBoxModel OperatingTypeSelected
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("OperatingTypeSelected");
			}
		}
	}

	public bool ApplyIsEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ApplyIsEnabled");
			}
		}
	}

	public string WebServiceConfig
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebServiceConfig");
			}
		}
	}

	public string WebApiAppConfig
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebApiAppConfig");
			}
		}
	}

	public WebPublicServerViewModel(IWindowManager WindowManager, IViewManager ViewManager, string webServiceConfig, string webApiAppConfig)
	{
		WebServiceSatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3BC00D"));
		ApiUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3BC00D"));
		PageUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3BC00D"));
		StartUpTypes = new List<ComboBoxModel>();
		OperatingTypes = new List<ComboBoxModel>();
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		WebServiceConfig = webServiceConfig;
		WebApiAppConfig = webApiAppConfig;
		LoadData();
		IsActive = true;
		Task.Factory.StartNew(() =>
		{
			WebStatusMonitorTask();
		});
	}

	private void LoadData()
	{
		WebProjectName = ShellViewModel.ProjectName;
		WebProjectPath = ShellViewModel.ProjectPath;
		StartUpTypes.Add(new ComboBoxModel
		{
			Id = 1,
			Name = "手动启动（默认不启动）"
		});
		StartUpTypes.Add(new ComboBoxModel
		{
			Id = 2,
			Name = "自动启动（跟随运行版）"
		});
		IniFile iniFile = new IniFile(ShellViewModel.ProjectPath + "\\scms.ini");
		string webStartUpTypeId = iniFile.IniReadValue("scms", "webstartuptype");
		ComboBoxModel comboBoxModel = StartUpTypes.FirstOrDefault((ComboBoxModel s) => s.Id.ToString() == webStartUpTypeId);
		if (comboBoxModel != null)
		{
			StartUpTypeSelected = comboBoxModel;
			CurrentApplyTypeId = comboBoxModel.Id;
			ApplyIsEnabled = false;
		}
		else
		{
			StartUpTypeSelected = StartUpTypes[0];
		}
		OperatingTypes.Add(new ComboBoxModel
		{
			Id = 1,
			Name = "启动"
		});
		OperatingTypes.Add(new ComboBoxModel
		{
			Id = 2,
			Name = "停止"
		});
		OperatingTypes.Add(new ComboBoxModel
		{
			Id = 3,
			Name = "重新启动"
		});
		OperatingTypeSelected = OperatingTypes[0];
		string webApiUrl = iniFile.IniReadValue("scms", "webapiurl");
		WebApiUrl = webApiUrl;
		string webPageUrl = iniFile.IniReadValue("scms", "webpageurl");
		WebPageUrl = webPageUrl;
	}

	public void ApplyCommand()
	{
		if (StartUpTypeSelected != null)
		{
			new IniFile(ShellViewModel.ProjectPath + "\\scms.ini").IniWriteValue("scms", "webstartuptype", StartUpTypeSelected.Id.ToString());
			SYCMessageBox.Show("应用成功！重启软件生效");
			CurrentApplyTypeId = StartUpTypeSelected.Id;
			ApplyIsEnabled = false;
		}
	}

	private void WebStatusMonitorTask()
	{
		IniFile iniFile = new IniFile(ShellViewModel.ProjectPath + "\\scms.ini");
		string text = iniFile.IniReadValue("scms", "webapiurl");
		string text2 = iniFile.IniReadValue("scms", "webpageurl");
		string text3 = text.Split(':')[1];
		string text4 = text2.Split(':')[1];
		int num = 0;
		int num2 = 0;
		while (IsActive)
		{
			num = 0;
			num2 = 0;
			Process[] processes = Process.GetProcesses();
			foreach (Process obj in processes)
			{
				if (obj.ProcessName == "SCMSConsoleWebApiMySql")
				{
					num = 1;
				}
				if (obj.ProcessName == "nginx")
				{
					num2 = 1;
				}
			}
			if (num == 1)
			{
				if (WebPublicHelper.ReadWebapiConfig(WebApiAppConfig, "WebUrl").Split(':')[2] == text3)
				{
					num = 3;
					Application.Current.Dispatcher.Invoke(() =>
					{
						ApiUrlSatus = "连接正常";
						ApiUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3BC00D"));
					});
				}
				else
				{
					num = 2;
					Application.Current.Dispatcher.Invoke(() =>
					{
						ApiUrlSatus = "连接异常";
						ApiUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9018"));
					});
				}
			}
			else
			{
				Application.Current.Dispatcher.Invoke(() =>
				{
					ApiUrlSatus = "未启动";
					ApiUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#999999"));
				});
			}
			if (num2 == 1)
			{
				if (WebPublicHelper.ReadNginxConf(138, WebServiceConfig).Replace("listen       ", "").Replace(";", "") == text4)
				{
					num2 = 3;
					Application.Current.Dispatcher.Invoke(() =>
					{
						PageUrlSatus = "连接正常";
						PageUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3BC00D"));
					});
				}
				else
				{
					num2 = 2;
					Application.Current.Dispatcher.Invoke(() =>
					{
						PageUrlSatus = "连接异常";
						PageUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9018"));
					});
				}
			}
			else
			{
				Application.Current.Dispatcher.Invoke(() =>
				{
					PageUrlSatus = "未启动";
					PageUrlSatusForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#999999"));
				});
			}
			if (num == 3 && num2 == 3)
			{
				Application.Current.Dispatcher.Invoke(() =>
				{
					WebServiceSatus = "正在运行";
					WebServiceSatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3BC00D"));
					if (OperatingTypes != RunOperatingTypes)
					{
						OperatingTypes = RunOperatingTypes;
						OperatingTypeSelected = OperatingTypes[0];
					}
				});
			}
			else if ((num == 0 && num2 == 0) || (num == 3 && num2 == 0) || (num == 0 && num2 == 3))
			{
				Application.Current.Dispatcher.Invoke(() =>
				{
					WebServiceSatus = "未启动";
					WebServiceSatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#999999"));
					if (OperatingTypes != StopOperatingTypes)
					{
						OperatingTypes = StopOperatingTypes;
						OperatingTypeSelected = OperatingTypes[0];
					}
				});
			}
			else
			{
				Application.Current.Dispatcher.Invoke(() =>
				{
					WebServiceSatus = "不可用";
					WebServiceSatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F44545"));
					if (OperatingTypes != StopOperatingTypes)
					{
						OperatingTypes = StopOperatingTypes;
						OperatingTypeSelected = OperatingTypes[0];
					}
				});
			}
			Thread.Sleep(5000);
		}
	}

	protected override void OnClose()
	{
		IsActive = false;
	}

	public void OperatingTypeClickCommand()
	{
		if (OperatingTypeSelected == null || SYCMessageBox.Show($"是否要{OperatingTypeSelected.Name}Web服务！", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
		{
			return;
		}
		switch (OperatingTypeSelected.Id)
		{
		case 1:
		case 3:
			if (!File.Exists(WebApiPath))
			{
				SYCMessageBox.Show("启动失败，WebApi可执行文件不存在");
				break;
			}
			if (!File.Exists(NginxPath))
			{
				SYCMessageBox.Show("启动失败，Nginx可执行文件不存在");
				break;
			}
			try
			{
				int num = 0;
				Process[] processes = Process.GetProcesses();
				foreach (Process process3 in processes)
				{
					if (process3.ProcessName == "SCMSConsoleWebApiMySql")
					{
						process3.Kill();
						break;
					}
				}
				if (num == 0)
				{
					if (new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator))
					{
						Process process4 = new Process();
						process4.StartInfo.FileName = WebApiPath;
						process4.StartInfo.WorkingDirectory = Path.GetDirectoryName(WebApiPath);
						process4.StartInfo.UseShellExecute = true;
						process4.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
						process4.StartInfo.Arguments = "--default-auth";
						process4.Start();
					}
					else
					{
						Process.Start(new ProcessStartInfo
						{
							UseShellExecute = true,
							WorkingDirectory = Path.GetDirectoryName(WebApiPath),
							FileName = WebApiPath,
							Verb = "runas",
							Arguments = "--default-auth"
						});
					}
				}
			}
			catch (Exception exception3)
			{
				SYCLog.Error(WebApiPath + " WebApi服务启动失败", exception3);
				SYCMessageBox.Show("启动失败，WebApi服务启动异常，详情请查看日志");
				break;
			}
			try
			{
				int num2 = 0;
				Process[] processes = Process.GetProcesses();
				foreach (Process process5 in processes)
				{
					if (process5.ProcessName == "nginx")
					{
						process5.Kill();
					}
				}
				if (num2 == 0)
				{
					Process process6 = new Process();
					process6.StartInfo.FileName = NginxPath;
					process6.StartInfo.WorkingDirectory = Path.GetDirectoryName(NginxPath);
					process6.StartInfo.UseShellExecute = true;
					process6.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
					process6.Start();
				}
			}
			catch (Exception exception4)
			{
				SYCLog.Error(NginxPath + " Nginx服务器启动失败", exception4);
				SYCMessageBox.Show("启动失败，Nginx服务启动异常，详情请查看日志");
				break;
			}
			SYCMessageBox.Show("启动成功！");
			break;
		case 2:
			if (!File.Exists(WebApiPath))
			{
				SYCMessageBox.Show("停止服务失败，WebApi可执行文件不存在");
				break;
			}
			if (!File.Exists(NginxPath))
			{
				SYCMessageBox.Show("停止服务失败，Nginx可执行文件不存在");
				break;
			}
			try
			{
				Process[] processes = Process.GetProcesses();
				foreach (Process process in processes)
				{
					if (process.ProcessName == "SCMSConsoleWebApiMySql")
					{
						process.Kill();
						break;
					}
				}
			}
			catch (Exception exception)
			{
				SYCLog.Error(WebApiPath + " WebApi服务停止失败", exception);
				SYCMessageBox.Show("停止服务失败，详情请查看日志");
				break;
			}
			try
			{
				Process[] processes = Process.GetProcesses();
				foreach (Process process2 in processes)
				{
					if (process2.ProcessName == "nginx")
					{
						process2.Kill();
					}
				}
			}
			catch (Exception exception2)
			{
				SYCLog.Error(WebApiPath + " WebApi服务停止失败", exception2);
				SYCMessageBox.Show("停止服务失败，详情请查看日志");
				break;
			}
			SYCMessageBox.Show("服务已停止！");
			break;
		}
	}

	private void ChangeStartUpType(ComboBoxModel startUpTypeSelected)
	{
		if (startUpTypeSelected.Id == CurrentApplyTypeId)
		{
			ApplyIsEnabled = false;
		}
		else
		{
			ApplyIsEnabled = true;
		}
	}
}
