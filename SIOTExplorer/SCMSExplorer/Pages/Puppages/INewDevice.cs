using System;
using System.Collections.Generic;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public interface INewDevice
{
	scmsPLC PLCDevice { get; set; }

	Guid SiotId { get; set; }

	Guid? PlcId { get; set; }

	NewDeviceViewModel VmNewDevice { get; set; }

	IDeviceParams VmNewParams { get; set; }

	void BuildBaseInfomation();

	void BuildExtendPlcParams();

	void BulidDeviceInfo();

	void BulidSupplier();

	TreeItem SaveDevice(TreeItem currentTree, Guid siotId, Guid? plcId, Func<TreeItem, scmsPLC, List<PLCParas>, Guid, Guid?, TreeItem> saveDevice);

	void SaveOtherInfomationToDb();

	void UpdateDevice(Guid plcId, Guid siotId, Action<Guid, scmsPLC, List<PLCParas>, Guid, Func<string, string, string>> updateDevice);
}
