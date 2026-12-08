using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceS7TCPViewModel : BaseNewDeviceViewModel
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid PLCID;

	private readonly Guid _siotId;

	private string m_model;

	public override string Model
	{
		get
		{
			return m_model;
		}
		set
		{
			if (m_model != value)
			{
				m_model = value;
				OnPropertyChanged("Model");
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

	public string Rack
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Rack");
			}
		}
	}

	public string Slot
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Slot");
			}
		}
	}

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

	public NewDeviceS7TCPViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		ServerName = "192.168.1.1";
		Rack = "0";
		Slot = "1";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		TitleName = "新建设备";
		Init();
	}

	public NewDeviceS7TCPViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
	{
		ServerName = "192.168.1.1";
		Rack = "0";
		Slot = "1";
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
		list.Add("西门子Siemens");
		SupplierList = list;
		Supplier = SupplierList.FirstOrDefault();
	}

	private void RefreshModelList()
	{
		List<string> list = new List<string>();
		list.Add("S7-300/400/1200/1500");
		list.Add("S7-200Smart");
		ModelList = list;
		Model = ModelList.FirstOrDefault();
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(ServerName))
		{
			SYCMessageBox.Show("请输入IP地址！");
			return;
		}
		if (string.IsNullOrEmpty(Rack))
		{
			SYCMessageBox.Show("请输入机架号！");
			return;
		}
		if (string.IsNullOrEmpty(Slot))
		{
			SYCMessageBox.Show("请输入槽号！");
			return;
		}
		bool flag = Regex.IsMatch(ServerName, "^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$");
		bool flag2 = Regex.IsMatch(Rack, "^\\d+$");
		bool flag3 = Regex.IsMatch(Slot, "^\\d+$");
		if (!flag)
		{
			SYCMessageBox.Show("IP地址格式不正确");
			return;
		}
		if (!flag2)
		{
			SYCMessageBox.Show("机架号格式不正确");
			return;
		}
		if (!flag3)
		{
			SYCMessageBox.Show("槽号格式不正确");
			return;
		}
		PLCParas.Add(new PLCParas
		{
			No = 1,
			Param = "ServerName",
			ParamValue = ServerName,
			ParamChinese = "设备IP"
		});
		PLCParas.Add(new PLCParas
		{
			No = 2,
			Param = "Rack",
			ParamValue = Rack,
			ParamChinese = "机架号"
		});
		PLCParas.Add(new PLCParas
		{
			No = 3,
			Param = "Slot",
			ParamValue = Slot,
			ParamChinese = "CPU槽号"
		});
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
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
			if (item.pParam == "ServerName")
			{
				ServerName = item.pParamValue;
			}
			else if (item.pParam == "Rack")
			{
				Rack = item.pParamValue;
			}
			else if (item.pParam == "Slot")
			{
				Slot = item.pParamValue;
			}
		}
	}
}
