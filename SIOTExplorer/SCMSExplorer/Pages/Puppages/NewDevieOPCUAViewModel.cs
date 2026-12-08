using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SCMSExplorer.Common;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDevieOPCUAViewModel : BaseNewDeviceViewModel
{
	private string securityMode;

	private string userIndetity;

	public string UserNameRes;

	public string PasswordRes;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid PLCID;

	private readonly Guid _siotId;

	public string TitleName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TitleName");
			}
		}
	}

	public string SessionName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SessionName");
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

	public ObservableCollection<string> SecurityModeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SecurityModeList");
			}
		}
	}

	public string SecurityMode
	{
		get
		{
			return securityMode;
		}
		set
		{
			if (string.Equals(securityMode, value, StringComparison.Ordinal))
			{
				return;
			}
			securityMode = value;
			OnPropertyChanged("SecurityMode");
			if (securityMode != null)
			{
				SecurityPolicyList.Clear();
				if (securityMode == SecurityModeList[0])
				{
					SecurityPolicyList.Add("不加密");
				}
				else
				{
					SecurityPolicyList.Add("Basic256Sha256");
				}
				SecurityPolicy = SecurityPolicyList[0];
			}
		}
	}

	public ObservableCollection<string> SecurityPolicyList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SecurityPolicyList");
			}
		}
	}

	public string SecurityPolicy
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SecurityPolicy");
			}
		}
	}

	public ObservableCollection<string> UserIdentityList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UserIdentityList");
			}
		}
	}

	public string UserIdentity
	{
		get
		{
			return userIndetity;
		}
		set
		{
			if (string.Equals(userIndetity, value, StringComparison.Ordinal))
			{
				return;
			}
			userIndetity = value;
			OnPropertyChanged("UserIdentity");
			if (userIndetity != null)
			{
				UserName = "";
				Password = "";
				if (userIndetity == UserIdentityList[0])
				{
					Visibility1 = Visibility.Hidden;
					Visibility2 = Visibility.Hidden;
				}
				else if (userIndetity == UserIdentityList[1])
				{
					Visibility1 = Visibility.Visible;
					Visibility2 = Visibility.Hidden;
					Label1 = "用户名";
				}
				else if (userIndetity == UserIdentityList[2])
				{
					Visibility1 = Visibility.Visible;
					Visibility2 = Visibility.Visible;
					Label1 = "客户端证书";
				}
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

	public string Label1
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Label1");
			}
		}
	}

	public Visibility Visibility1
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Visibility1");
			}
		}
	}

	public Visibility Visibility2
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Visibility2");
			}
		}
	}

	public NewDevieOPCUAViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		SessionName = "连接1";
		ServerName = "opc.tcp://192.168.1.1:4840";
		SecurityModeList = new ObservableCollection<string> { "不加密" };
		SecurityPolicyList = new ObservableCollection<string>();
		SecurityPolicy = "不加密";
		UserIdentityList = new ObservableCollection<string> { "匿名" };
		UserName = "";
		Password = "";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		TitleName = "新建设备";
		Init();
		Inlist();
	}

	public NewDevieOPCUAViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
	{
		SessionName = "连接1";
		ServerName = "opc.tcp://192.168.1.1:4840";
		SecurityModeList = new ObservableCollection<string> { "不加密" };
		SecurityPolicyList = new ObservableCollection<string>();
		SecurityPolicy = "不加密";
		UserIdentityList = new ObservableCollection<string> { "匿名" };
		UserName = "";
		Password = "";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		this.PLCID = PLCID;
		_siotId = siotId;
		TitleName = "修改设备配置";
		Init();
		IntSource();
	}

	private void Init()
	{
		RefreshSupplierList();
		RefreshModelList();
	}

	private void RefreshSupplierList()
	{
		List<string> list = new List<string>();
		list.Add("通用");
		SupplierList = list;
		Supplier = SupplierList.FirstOrDefault();
	}

	private void RefreshModelList()
	{
		List<string> list = new List<string>();
		list.Add("通用");
		ModelList = list;
		Model = ModelList.FirstOrDefault();
	}

	public void Inlist()
	{
		SecurityMode = SecurityModeList[0];
		UserIdentity = UserIdentityList[0];
		Label1 = "用户名";
		Visibility1 = Visibility.Hidden;
		Visibility2 = Visibility.Hidden;
	}

	public void IntSource()
	{
		Inlist();
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == PLCID);
		if (scmsPLC2 != null)
		{
			Supplier = scmsPLC2.pSupplier;
			Model = scmsPLC2.pModel;
		}
		List<scmsPLCInfo> source = nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo l) => l.pId == PLCID).ToList();
		scmsPLCInfo scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "SessionName");
		if (scmsPLCInfo2 != null)
		{
			SessionName = scmsPLCInfo2.pParamValue;
		}
		scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "ServerName");
		if (scmsPLCInfo2 != null)
		{
			ServerName = scmsPLCInfo2.pParamValue;
		}
		scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "SecurityMode");
		if (scmsPLCInfo2 != null)
		{
			SecurityMode = scmsPLCInfo2.pParamValue;
		}
		scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "UserIdentity");
		if (scmsPLCInfo2 != null)
		{
			UserIdentity = scmsPLCInfo2.pParamValue;
			scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "UserName");
			if (scmsPLCInfo2 != null)
			{
				UserName = scmsPLCInfo2.pParamValue;
			}
			scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "Password");
			if (scmsPLCInfo2 != null)
			{
				Password = scmsPLCInfo2.pParamValue;
			}
		}
	}

	public void Save()
	{
		string text = CheckConfig();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		PLCParas.Add(new PLCParas
		{
			No = 1,
			Param = "SessionName",
			ParamValue = SessionName,
			ParamChinese = "连接名"
		});
		PLCParas.Add(new PLCParas
		{
			No = 2,
			Param = "ServerName",
			ParamValue = ServerName,
			ParamChinese = "连接地址"
		});
		PLCParas.Add(new PLCParas
		{
			No = 3,
			Param = "SecurityMode",
			ParamValue = SecurityMode,
			ParamChinese = "安全模式"
		});
		PLCParas.Add(new PLCParas
		{
			No = 4,
			Param = "SecurityPolicy",
			ParamValue = SecurityPolicy,
			ParamChinese = "安全策略"
		});
		PLCParas.Add(new PLCParas
		{
			No = 5,
			Param = "UserIdentity",
			ParamValue = UserIdentity,
			ParamChinese = "验证方式"
		});
		PLCParas.Add(new PLCParas
		{
			No = 6,
			Param = "UserName",
			ParamValue = UserNameRes,
			ParamChinese = "用户名或客户端证书"
		});
		PLCParas.Add(new PLCParas
		{
			No = 7,
			Param = "Password",
			ParamValue = PasswordRes,
			ParamChinese = "密码"
		});
		RequestClose(true);
	}

	public void TestLink()
	{
		string text = CheckConfig();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		try
		{
			OPCUAHelper oPCUAHelper = new OPCUAHelper(UserIdentity, UserName, Password);
			oPCUAHelper.Connect(ServerName, SessionName);
			SYCMessageBox.Show("连接成功！");
			oPCUAHelper.Dispose();
		}
		catch (Exception ex)
		{
			if (ex.Message.Contains("Certificate is not trusted."))
			{
				OPCUAHelper.CreateTrustedPath();
				SYCMessageBox.Show($"服务器证书不被信任，请把服务器证书从路径【{OPCUAHelper.RejectPath}】拷贝到路径【{OPCUAHelper.TrustedPath}】！");
			}
			else
			{
				SYCLog.Error("opc ua测试连接出错", ex);
				SYCMessageBox.Show("连接失败！");
			}
		}
	}

	private string CheckConfig()
	{
		if (string.IsNullOrEmpty(SessionName))
		{
			return "请输入连接名！";
		}
		if (string.IsNullOrEmpty(ServerName))
		{
			return "请输入连接地址！";
		}
		if (string.IsNullOrEmpty(SecurityMode))
		{
			return "请选择安全模式！";
		}
		if (string.IsNullOrEmpty(SecurityPolicy))
		{
			return "请选择安全策略！";
		}
		if (string.IsNullOrEmpty(UserIdentity))
		{
			return "请选择验证方式！";
		}
		UserNameRes = "*";
		PasswordRes = "*";
		if (UserIdentity != UserIdentityList[0])
		{
			if (string.IsNullOrEmpty(UserName))
			{
				if (UserIdentity == UserIdentityList[1])
				{
					return "请输入用户名！";
				}
				if (UserIdentity == UserIdentityList[2])
				{
					return "请输入客户端证书路径！";
				}
			}
			if (string.IsNullOrEmpty(Password))
			{
				return "请输入密码！";
			}
			UserNameRes = UserName;
			PasswordRes = Password;
		}
		return null;
	}

	public void Cancel()
	{
		RequestClose(false);
	}
}
