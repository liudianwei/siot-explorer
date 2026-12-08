using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ProtocalManagement;

namespace SCMSExplorer.Pages.Puppages;

public interface IDeviceParams
{
	SuppilerModel Model { get; set; }

	Guid? PLCID { get; set; }

	List<PLCParas> PLCParas { get; set; }

	ProtocalModel ProtocalDataContext { get; set; }

	ProtocalSuppiler Supplier { get; set; }

	ObservableCollection<ProtocalSuppiler> SupplierList { get; set; }

	string ProtocalName { get; set; }

	void Save();

	void SaveToDB();
}
