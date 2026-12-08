using System;
using System.Collections.Generic;

namespace SIOTDriverSdk;

public class SycBeckhoffSdkHelper
{
	public static string SYC_BECKHOFF_ADS_SDK_Open(string remoteNetId, string remoteIpV4, int amsPort)
	{
		string msg = null;
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Init(0);
		IntPtr handle = SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_CreateHandle(remoteNetId, remoteIpV4, amsPort);
		if (handle == IntPtr.Zero)
		{
			SycAbcipSdk.SYC_ABCIP_SDK_Fini();
			return "获取句柄失败";
		}
		if (SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Open(handle) == 0)
		{
			msg = "连接失败！";
		}
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Close(handle);
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_DeleteHandle(handle);
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Fini();
		return msg;
	}

	public static string SYC_BECKHOFF_ADS_SDK_ReadAllVariableInfo(string remoteNetId, string remoteIpV4, int amsPort, out List<LABLE_INFO> labelInfos)
	{
		string msg = null;
		labelInfos = new List<LABLE_INFO>();
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Init(0);
		IntPtr handle = SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_CreateHandle(remoteNetId, remoteIpV4, amsPort);
		if (handle == IntPtr.Zero)
		{
			SycAbcipSdk.SYC_ABCIP_SDK_Fini();
			return "获取句柄失败";
		}
		if (SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Open(handle) != 0)
		{
			if (!SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_ReadAllLabel(handle, out labelInfos))
			{
				msg = "获取标签失败！";
			}
		}
		else
		{
			msg = "连接失败！";
		}
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Close(handle);
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_DeleteHandle(handle);
		SycBeckhoffSdk.SYC_BECKHOFF_ADS_SDK_Fini();
		return msg;
	}
}
