using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid PLCID;

	private readonly Guid _siotId;

	public bool IsShowScanParam
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsShowScanParam");
			}
		}
	}

	public string devname
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("devname");
			}
		}
	}

	public string olddevname
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("olddevname");
			}
		}
	}

	public string devdec
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("devdec");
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

	public bool IsCustomRoundInterval
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsCustomRoundInterval");
			}
		}
	}

	public string RoundInterval
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("RoundInterval");
			}
		}
	}

	public NewDeviceViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid siotId)
	{
		IsShowScanParam = true;
		RoundInterval = "100";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		_siotId = siotId;
		titleName = "新建设备";
	}

	public NewDeviceViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
	{
		IsShowScanParam = true;
		RoundInterval = "100";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		this.PLCID = PLCID;
		_siotId = siotId;
		titleName = "修改设备配置";
		IntSource();
	}

	public void NextStep()
	{
		string text = ValiteData();
		if (!string.IsNullOrEmpty(text))
		{
			SYCMessageBox.Show(text);
		}
		else
		{
			RequestClose(true);
		}
	}

	public string ValiteData()
	{
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			if (string.IsNullOrEmpty(devname))
			{
				return "请输入通道名称！";
			}
			if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(devname, out var Info))
			{
				return "抱歉,通道名称格式不正确," + Info;
			}
			if (string.IsNullOrEmpty(olddevname))
			{
				if (nodeDbContext.scmsPLC.Any((scmsPLC l) => l.pName == devname))
				{
					return "通道名重复!";
				}
			}
			else if (nodeDbContext.scmsPLC.Any((scmsPLC l) => l.pId != PLCID && l.pName == devname))
			{
				return "通道名重复!";
			}
			if (IsCustomRoundInterval)
			{
				if (string.IsNullOrWhiteSpace(RoundInterval))
				{
					return "每轮采集休眠时间不能为空，请重新输入!";
				}
				if (!int.TryParse(RoundInterval, out var result))
				{
					return "每轮采集休眠时间仅支持正整数，请重新输入!";
				}
				if (result < 0)
				{
					return "每轮采集休眠时间仅支持正整数，请重新输入!";
				}
				if (result < 10 || result > 10000)
				{
					return "变量组每轮采集休眠时间设置范围为10-10000ms，请重新输入!";
				}
			}
			else
			{
				RoundInterval = "100";
			}
		}
		return null;
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void IntSource()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.FirstOrDefault((scmsPLC l) => l.pId == PLCID);
		if (scmsPLC2 != null)
		{
			devname = scmsPLC2.pName;
			devdec = scmsPLC2.pDesc;
			olddevname = scmsPLC2.pName;
		}
		IsCustomRoundInterval = !(nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo l) => l.pId == PLCID && l.pParam == "IsCustomRoundInterval")?.pParamValue == "0");
		if (int.TryParse(nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo l) => l.pId == PLCID && l.pParam == "RoundInterval")?.pParamValue, out var result))
		{
			RoundInterval = result.ToString();
		}
	}
}
