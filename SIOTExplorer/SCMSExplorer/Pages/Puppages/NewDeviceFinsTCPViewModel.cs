using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceFinsTCPViewModel : BaseNewDeviceViewModel
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid PLCID;

	private readonly Guid _siotId;

	public string View_IP
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("View_IP");
			}
		}
	}

	public string View_Port
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("View_Port");
			}
		}
	}

	public bool View_IsOrderByAsc
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("View_IsOrderByAsc");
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

	public NewDeviceFinsTCPViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		View_IP = "192.168.1.1";
		View_Port = "9600";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		titleName = "新建设备";
		Init();
	}

	public NewDeviceFinsTCPViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
	{
		View_IP = "192.168.1.1";
		View_Port = "9600";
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
		list.Add("欧姆龙Omron");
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
			switch (item.pParam)
			{
			case "ServerName":
				View_IP = item.pParamValue;
				break;
			case "Port":
				View_Port = item.pParamValue;
				break;
			case "StrByteOrder":
				View_IsOrderByAsc = item.pParamValue == "1234";
				break;
			}
		}
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(View_IP))
		{
			SYCMessageBox.Show("请输入ip地址！");
			return;
		}
		if (string.IsNullOrEmpty(View_Port))
		{
			SYCMessageBox.Show("请输入端口号！");
			return;
		}
		if (!Regex.IsMatch(View_IP, "^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$"))
		{
			SYCMessageBox.Show("IP地址格式错误，请重新输入！");
			return;
		}
		if (!Regex.IsMatch(View_Port, "^\\d+$"))
		{
			SYCMessageBox.Show("端口号格式错误，请重新输入！");
			return;
		}
		PLCParas.Add(new PLCParas
		{
			No = 1,
			Param = "ServerName",
			ParamValue = View_IP,
			ParamChinese = "IP地址"
		});
		PLCParas.Add(new PLCParas
		{
			No = 2,
			Param = "Port",
			ParamValue = View_Port,
			ParamChinese = "端口号"
		});
		PLCParas.Add(new PLCParas
		{
			No = 3,
			Param = "StrByteOrder",
			ParamValue = (View_IsOrderByAsc ? "1234" : "2143"),
			ParamChinese = "字符串字节反转"
		});
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
	}
}
