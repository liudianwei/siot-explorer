using System;
using System.Linq;
using SIOTDriverSdk;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer.Pages.Puppages;

public class NewDevieParamAbcipViewModel : NewDeviceParamViewModel
{
	public NewDevieParamAbcipViewModel(string argProtocalName, Guid siotId, Guid? PLCID = null)
		: base(argProtocalName, siotId, PLCID)
	{
	}

	public void TestLink()
	{
		string text = CheckConfig();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		try
		{
			string paramValue = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "IPAddress").ParamValue;
			string paramValue2 = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "Port").ParamValue;
			string text2 = SycAbcipSdkHelper.SYC_ABCIP_SDK_Open(slot: int.Parse(PLCParas.FirstOrDefault((PLCParas p) => p.Param == "CPUNotch").ParamValue), ip: paramValue, port: int.Parse(paramValue2));
			if (string.IsNullOrEmpty(text2))
			{
				SYCMessageBox.Show("连接成功！");
			}
			else
			{
				SYCMessageBox.Show(text2);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("Abcip 测试连接出错", exception);
			SYCMessageBox.Show("连接失败！");
		}
	}
}
