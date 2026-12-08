using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceHostLinkEthViewModel : BaseNewDeviceViewModel
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid PLCID;

	private readonly Guid _siotId;

	public string IP
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("IP");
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

	public List<string> EncodingFormatList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("EncodingFormatList");
			}
		}
	}

	public string EncodingFormat
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("EncodingFormat");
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

	public NewDeviceHostLinkEthViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		IP = "192.168.1.1";
		Port = "8501";
		EncodingFormatList = new List<string> { "ASCII" };
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		TitleName = "新建设备";
		Init();
		EncodingFormat = EncodingFormatList[0];
	}

	public NewDeviceHostLinkEthViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
	{
		IP = "192.168.1.1";
		Port = "8501";
		EncodingFormatList = new List<string> { "ASCII" };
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
	}

	private void RefreshSupplierList()
	{
		List<string> list = new List<string>();
		list.Add("基恩士（Keyence）");
		SupplierList = list;
		Supplier = SupplierList.FirstOrDefault();
		List<string> list2 = new List<string>();
		list2.Add("KV_8000");
		ModelList = list2;
		Model = ModelList.FirstOrDefault();
	}

	public void IntSource()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == PLCID);
		if (scmsPLC2 != null)
		{
			Supplier = scmsPLC2.pSupplier;
		}
		List<scmsPLCInfo> source = nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo l) => l.pId == PLCID).ToList();
		scmsPLCInfo scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "IPAddress");
		if (scmsPLCInfo2 != null)
		{
			IP = scmsPLCInfo2.pParamValue;
		}
		scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "Port");
		if (scmsPLCInfo2 != null)
		{
			Port = scmsPLCInfo2.pParamValue;
		}
		scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == "EncodingFormat");
		if (scmsPLCInfo2 != null)
		{
			EncodingFormat = scmsPLCInfo2.pParamValue;
		}
	}

	private string CheckConfig()
	{
		if (string.IsNullOrEmpty(IP))
		{
			return "请输入设备IP地址！";
		}
		if (!Regex.IsMatch(IP, "^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$"))
		{
			return "IP地址格式不正确";
		}
		if (string.IsNullOrEmpty(Port))
		{
			return "请输入端口号！";
		}
		if (!Regex.IsMatch(Port, "^\\d+$"))
		{
			return "端口号格式不正确";
		}
		return null;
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
			Param = "IPAddress",
			ParamValue = IP,
			ParamChinese = "设备IP地址"
		});
		PLCParas.Add(new PLCParas
		{
			No = 2,
			Param = "Port",
			ParamValue = Port,
			ParamChinese = "端口号"
		});
		PLCParas.Add(new PLCParas
		{
			No = 3,
			Param = "EncodingFormat",
			ParamValue = EncodingFormat,
			ParamChinese = "编码格式"
		});
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
	}
}
