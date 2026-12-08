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

public class NewDeviceModbusTCPViewModel : BaseNewDeviceViewModel
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid PLCID;

	private readonly Guid _siotId;

	public string ModbusDeviceIP
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ModbusDeviceIP");
			}
		}
	}

	public string ModbusDevicePort
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ModbusDevicePort");
			}
		}
	}

	public string ModbusDeviceTime
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ModbusDeviceTime");
			}
		}
	}

	public string ModbusDeviceID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ModbusDeviceID");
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

	public ObservableCollection<string> ModbusCharacterOrderList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModbusCharacterOrderList");
			}
		}
	}

	public string ModbusCharacterOrder_SelectedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ModbusCharacterOrder_SelectedItem");
			}
		}
	}

	public string ModbusStrOrder_SelectedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ModbusStrOrder_SelectedItem");
			}
		}
	}

	public NewDeviceModbusTCPViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		ModbusDeviceIP = "192.168.1.1";
		ModbusDevicePort = "502";
		ModbusDeviceTime = "1000";
		ModbusDeviceID = "1";
		ModbusCharacterOrderList = new ObservableCollection<string> { "1234", "2143", "3412", "4321" };
		ModbusCharacterOrder_SelectedItem = "2143";
		ModbusStrOrder_SelectedItem = "2143";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		titleName = "新建设备";
		Init();
	}

	public NewDeviceModbusTCPViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
	{
		ModbusDeviceIP = "192.168.1.1";
		ModbusDevicePort = "502";
		ModbusDeviceTime = "1000";
		ModbusDeviceID = "1";
		ModbusCharacterOrderList = new ObservableCollection<string> { "1234", "2143", "3412", "4321" };
		ModbusCharacterOrder_SelectedItem = "2143";
		ModbusStrOrder_SelectedItem = "2143";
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

	public void Save()
	{
		if (ModbusDeviceIP != null && ModbusDevicePort != null && ModbusDeviceTime != null && ModbusDeviceID != null && ModbusDeviceIP != "" && ModbusDevicePort != "" && ModbusDeviceTime != "" && ModbusDeviceID != "")
		{
			bool flag = Regex.IsMatch(ModbusDeviceIP, "^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$");
			bool flag2 = Regex.IsMatch(ModbusDevicePort, "^\\d+$");
			bool flag3 = Regex.IsMatch(ModbusDeviceTime, "^\\d+$");
			bool flag4 = Regex.IsMatch(ModbusDeviceID, "^\\d+$");
			if (!flag)
			{
				SYCMessageBox.Show("保存失败，服务器IP格式不正确！");
				return;
			}
			if (!flag2)
			{
				SYCMessageBox.Show("保存失败，端口号格式不正确！");
				return;
			}
			if (!flag3)
			{
				SYCMessageBox.Show("保存失败，超时时间格式不正确！");
				return;
			}
			if (!flag4)
			{
				SYCMessageBox.Show("保存失败，设备ID格式不正确！");
				return;
			}
			PLCParas.Add(new PLCParas
			{
				No = 1,
				Param = "ServerName",
				ParamValue = ModbusDeviceIP,
				ParamChinese = "设备IP地址"
			});
			PLCParas.Add(new PLCParas
			{
				No = 2,
				Param = "DeviceID",
				ParamValue = ModbusDeviceID,
				ParamChinese = "设备ID"
			});
			PLCParas.Add(new PLCParas
			{
				No = 3,
				Param = "Port",
				ParamValue = ModbusDevicePort,
				ParamChinese = "端口号"
			});
			PLCParas.Add(new PLCParas
			{
				No = 4,
				Param = "TimeOut",
				ParamValue = ModbusDeviceTime,
				ParamChinese = "超时时间"
			});
			PLCParas.Add(new PLCParas
			{
				No = 5,
				Param = "ByteOrder",
				ParamValue = ModbusCharacterOrder_SelectedItem,
				ParamChinese = "32位字节顺序"
			});
			PLCParas.Add(new PLCParas
			{
				No = 6,
				Param = "StrByteOrder",
				ParamValue = ModbusStrOrder_SelectedItem,
				ParamChinese = "字符串字节顺序"
			});
			RequestClose(true);
		}
		else
		{
			SYCMessageBox.Show("保存失败，有参数未进行配置！");
		}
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
				ModbusDeviceIP = item.pParamValue;
			}
			if (item.pParam == "Port")
			{
				ModbusDevicePort = item.pParamValue;
			}
			if (item.pParam == "TimeOut")
			{
				ModbusDeviceTime = item.pParamValue;
			}
			if (item.pParam == "DeviceID")
			{
				ModbusDeviceID = item.pParamValue;
			}
			if (item.pParam == "ByteOrder")
			{
				ModbusCharacterOrder_SelectedItem = item.pParamValue;
			}
			if (item.pParam == "StrByteOrder")
			{
				ModbusStrOrder_SelectedItem = item.pParamValue;
			}
		}
	}
}
