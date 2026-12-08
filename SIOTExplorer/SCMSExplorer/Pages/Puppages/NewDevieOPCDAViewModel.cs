using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDevieOPCDAViewModel : BaseNewDeviceViewModel
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid PLCID;

	private readonly Guid _siotId;

	public new string IsActive
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("IsActive");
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

	public string TypeID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TypeID");
			}
		}
	}

	public string GroupName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("GroupName");
			}
		}
	}

	public string RefreshRate
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("RefreshRate");
			}
		}
	}

	public string DeadZone
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DeadZone");
			}
		}
	}

	public ObservableCollection<string> ActiveList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ActiveList");
			}
		}
	}

	public string titleName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("titleName");
			}
		}
	}

	public NewDevieOPCDAViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		IsActive = "True";
		ServerName = "127.0.0.1";
		TypeID = "OPCServer.WinCC.1";
		GroupName = "Group0";
		RefreshRate = "100";
		DeadZone = "0";
		ActiveList = new ObservableCollection<string> { "True", "False" };
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		titleName = "新建设备";
		Init();
	}

	public NewDevieOPCDAViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
	{
		IsActive = "True";
		ServerName = "127.0.0.1";
		TypeID = "OPCServer.WinCC.1";
		GroupName = "Group0";
		RefreshRate = "100";
		DeadZone = "0";
		ActiveList = new ObservableCollection<string> { "True", "False" };
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		this.PLCID = PLCID;
		_siotId = siotId;
		titleName = "修改设备配置";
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

	public void IntSource()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == PLCID);
		if (scmsPLC2 != null)
		{
			Supplier = scmsPLC2.pSupplier;
			Model = scmsPLC2.pModel;
		}
		foreach (scmsPLCInfo item in nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo l) => l.pId == PLCID).ToList())
		{
			if (item.pParam == "GroupName")
			{
				GroupName = item.pParamValue;
			}
			if (item.pParam == "UpdateRate")
			{
				RefreshRate = item.pParamValue;
			}
			if (item.pParam == "DeadBand")
			{
				DeadZone = item.pParamValue;
			}
			if (item.pParam == "ServerName")
			{
				ServerName = item.pParamValue;
			}
			if (item.pParam == "TypeID")
			{
				TypeID = item.pParamValue;
			}
			if (item.pParam == "IsActive")
			{
				IsActive = item.pParamValue;
			}
		}
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(ServerName))
		{
			SYCMessageBox.Show("请输入IP地址！");
			return;
		}
		if (string.IsNullOrEmpty(TypeID))
		{
			SYCMessageBox.Show("请输入服务器名称！");
			return;
		}
		if (string.IsNullOrEmpty(GroupName))
		{
			SYCMessageBox.Show("请输入组名称！");
			return;
		}
		if (string.IsNullOrEmpty(RefreshRate))
		{
			SYCMessageBox.Show("请输入刷新速率！");
			return;
		}
		if (string.IsNullOrEmpty(DeadZone))
		{
			SYCMessageBox.Show("请输入死区！");
			return;
		}
		if (!Regex.IsMatch(GroupName, "^[a-zA-Z_][A-Za-z0-9_]*$"))
		{
			SYCMessageBox.Show("组名称格式错误，只能输入字母、数字、下划线，且不能以数字开头，请重新输入！");
			return;
		}
		int result = 0;
		if (int.TryParse(RefreshRate, out result))
		{
			if (result < 100)
			{
				SYCMessageBox.Show("刷新速率只能为大于或等于100的整数，请重新输入！");
				RefreshRate = "100";
				return;
			}
			int result2 = 0;
			if (!int.TryParse(DeadZone, out result2))
			{
				SYCMessageBox.Show("死区格式错误，只能整数，请重新输入！");
				return;
			}
			PLCParas.Add(new PLCParas
			{
				No = 1,
				Param = "ServerName",
				ParamValue = ServerName,
				ParamChinese = "设备IP地址"
			});
			PLCParas.Add(new PLCParas
			{
				No = 2,
				Param = "TypeID",
				ParamValue = TypeID,
				ParamChinese = "服务器名称"
			});
			PLCParas.Add(new PLCParas
			{
				No = 3,
				Param = "GroupName",
				ParamValue = GroupName,
				ParamChinese = "组名称"
			});
			PLCParas.Add(new PLCParas
			{
				No = 4,
				Param = "UpdateRate",
				ParamValue = RefreshRate,
				ParamChinese = "刷新速率"
			});
			PLCParas.Add(new PLCParas
			{
				No = 5,
				Param = "DeadBand",
				ParamValue = DeadZone,
				ParamChinese = "死区"
			});
			PLCParas.Add(new PLCParas
			{
				No = 6,
				Param = "IsActive",
				ParamValue = IsActive,
				ParamChinese = "是否启用"
			});
			RequestClose(true);
		}
		else
		{
			SYCMessageBox.Show("刷新速率格式错误，只能为大于或等于100的整数，请重新输入！");
		}
	}

	public void Cancel()
	{
		RequestClose(false);
	}
}
