using System;
using System.Runtime.CompilerServices;
using SCMSExplorer.Pages.Puppages;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class DeviceInfoViewModel : NewPlcDeviceViewModel, IHandle<UpdateTabPages>, IHandle
{
	private bool isDelayUpdate;

	public const string Mark_Update = "Mark_Update";

	public const string Mark_Refresh = "Mark_Refresh";

	private Action<NewPlcDeviceViewModel, Guid, TreeItem, string> OnUpdatePlcDeviceInfo;

	public TreeItem PlcTree
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PlcTree");
			}
		}
	}

	public DeviceInfoViewModel(IWindowManager windowManager, IViewManager viewManager, string argProtocalName, Guid siotId, TreeItem plcTree = null, Action<NewPlcDeviceViewModel, Guid, TreeItem, string> updatePlcDeviceInfo = null)
		: base(windowManager, viewManager, argProtocalName, siotId, plcTree.ID)
	{
		PlcTree = plcTree;
		StyletEnv.Instance.EventAggregator.Subscribe(this);
		OnUpdatePlcDeviceInfo = updatePlcDeviceInfo;
	}

	public void Handle(UpdateTabPages message)
	{
		string mark = message.Mark;
		if (!(mark == "Mark_Update"))
		{
			if (mark == "Mark_Refresh")
			{
				if (message.Value == null && isDelayUpdate)
				{
					isDelayUpdate = false;
					Init();
				}
				else if (message.Value?.ToString() == ProtocalName)
				{
					isDelayUpdate = true;
				}
			}
		}
		else if (message.Value == null)
		{
			Init();
		}
		else if (message.Value is Guid value && PLCID.HasValue && PLCID == value)
		{
			Init();
		}
	}

	~DeviceInfoViewModel()
	{
		StyletEnv.Instance.EventAggregator.Unsubscribe(this);
	}

	public override void Close()
	{
		StyletEnv.Instance.EventAggregator.Unsubscribe(this);
		base.Close();
	}

	public override void Save()
	{
		if (ValiteData())
		{
			OnUpdatePlcDeviceInfo?.Invoke(this, _siotId, PlcTree, ProtocalName);
			SYCMessageBox.Show("操作成功！");
			Init();
		}
	}
}
