using System;
using System.Linq;
using System.Threading.Tasks;
using SIOTDriverSdk;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer.Pages.Puppages;

public class NewDevieParamBeckhoffADSTagViewModel : NewDeviceParamViewModel
{
	public NewDevieParamBeckhoffADSTagViewModel(string argProtocalName, Guid siotId, Guid? PLCID = null)
		: base(argProtocalName, siotId, PLCID)
	{
	}

	public async void TestLink()
	{
		string text = CheckConfig();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		try
		{
			string remoteNetId = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "AmsNetId").ParamValue;
			string remoteIpV4 = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "ServerName").ParamValue;
			string amsPort = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "ADSPort").ParamValue;
			string error = null;
			await Task.Factory.StartNew(() =>
			{
				error = SycBeckhoffSdkHelper.SYC_BECKHOFF_ADS_SDK_Open(remoteNetId, remoteIpV4, int.Parse(amsPort));
			});
			if (string.IsNullOrEmpty(error))
			{
				SYCMessageBox.Show("连接成功！");
			}
			else
			{
				SYCMessageBox.Show(error);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("BeckhoffADSTag 测试连接出错", exception);
			SYCMessageBox.Show("连接失败！");
		}
	}
}
