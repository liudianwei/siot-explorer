using System;
using System.Runtime.CompilerServices;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceCANBUSViewModel : BaseNewDeviceViewModel
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public Guid? PLCID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PLCID");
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

	public ABMicroTCPContext ABMicroTCPContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ABMicroTCPContext");
			}
		}
	}

	public NewDeviceCANBUSViewModel(IWindowManager windowManager, IViewManager viewManager, Guid siotId, Guid? PLCID = null)
	{
		WindowManager = windowManager;
		ViewManager = viewManager;
		if (PLCID.HasValue)
		{
			this.PLCID = PLCID;
			TitleName = "修改设备配置";
		}
		else
		{
			TitleName = "新建设备";
		}
		Supplier = "通用";
		Model = "通用";
		ABMicroTCPContext = new ABMicroTCPContext(siotId, PLCID);
	}

	public void Save()
	{
		if (!ABMicroTCPContext.Validate(out var error))
		{
			SYCMessageBox.Show(error);
			return;
		}
		PLCParas.Clear();
		PLCParas.AddRange(ABMicroTCPContext.ToPLCParas());
		RequestClose(true);
	}
}
