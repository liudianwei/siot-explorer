using System;

namespace SCMSExplorer.Pages.Puppages;

public class NewDevice_SerialBase : NewDeviceBase
{
	public override void SaveOtherInfomationToDb()
	{
		if (!VmNewParams.PLCID.HasValue)
		{
			VmNewParams.PLCID = Guid.NewGuid();
		}
		PlcId = VmNewParams.PLCID.Value;
		VmNewParams.SaveToDB();
	}
}
