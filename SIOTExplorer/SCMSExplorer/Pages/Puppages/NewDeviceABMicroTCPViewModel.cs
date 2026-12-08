using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SIOTExplorer.NodeDb;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceABMicroTCPViewModel : NewDeviceEtherNetViewModel
{
	public override bool IsHasCPUNotch
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsHasCPUNotch");
			}
		}
	}

	public NewDeviceABMicroTCPViewModel(IWindowManager WindowManager, IViewManager ViewManager)
		: base(WindowManager, ViewManager)
	{
	}

	public NewDeviceABMicroTCPViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, Guid siotId)
		: base(WindowManager, ViewManager, PLCID, siotId)
	{
	}

	protected override void Init()
	{
		RefreshSupplierList();
		RefreshModelList();
	}

	public override void IntSource()
	{
		base.IntSource();
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == PLCID);
		if (scmsPLC2 != null)
		{
			Model = scmsPLC2.pModel;
		}
	}

	private void RefreshSupplierList()
	{
		List<string> list = new List<string>();
		list.Add("Rockwell_AB");
		SupplierList = list;
		Supplier = SupplierList.FirstOrDefault();
	}

	private void RefreshModelList()
	{
		List<string> list = new List<string>();
		list.Add("MicroLogix,SLC");
		ModelList = list;
		Model = ModelList.FirstOrDefault();
	}
}
