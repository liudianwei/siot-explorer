using System;
using System.Collections.Generic;

namespace SIOTDriverSdk;

public class SycAbcipSdkHelper
{
	public static string SYC_ABCIP_SDK_ReadAllLabel(string ip, int port, int slot, out List<LABLE_INFO> labelInfos)
	{
		string msg = null;
		labelInfos = new List<LABLE_INFO>();
		SycAbcipSdk.SYC_ABCIP_SDK_Init(0);
		IntPtr handle = SycAbcipSdk.SYC_ABCIP_SDK_CreateHandle(ip, port, slot);
		if (handle == IntPtr.Zero)
		{
			SycAbcipSdk.SYC_ABCIP_SDK_Fini();
			return "获取句柄失败！";
		}
		if (SycAbcipSdk.SYC_ABCIP_SDK_Open(handle))
		{
			if (!SycAbcipSdk.SYC_ABCIP_SDK_ReadAllLabel(handle, out labelInfos))
			{
				msg = "获取标签失败！";
			}
		}
		else
		{
			msg = "连接失败！";
		}
		SycAbcipSdk.SYC_ABCIP_SDK_Close(handle);
		SycAbcipSdk.SYC_ABCIP_SDK_DeleteHandle(handle);
		SycAbcipSdk.SYC_ABCIP_SDK_Fini();
		return msg;
	}

	public static string SYC_ABCIP_SDK_Open(string ip, int port, int slot)
	{
		string msg = null;
		SycAbcipSdk.SYC_ABCIP_SDK_Init(0);
		IntPtr handle = SycAbcipSdk.SYC_ABCIP_SDK_CreateHandle(ip, port, slot);
		if (handle == IntPtr.Zero)
		{
			SycAbcipSdk.SYC_ABCIP_SDK_Fini();
			return "获取句柄失败！";
		}
		if (!SycAbcipSdk.SYC_ABCIP_SDK_Open(handle))
		{
			msg = "连接失败！";
		}
		SycAbcipSdk.SYC_ABCIP_SDK_Close(handle);
		SycAbcipSdk.SYC_ABCIP_SDK_DeleteHandle(handle);
		SycAbcipSdk.SYC_ABCIP_SDK_Fini();
		return msg;
	}
}
