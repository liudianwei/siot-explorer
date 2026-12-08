using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SIOTDriverSdk;

public class SycBeckhoffSdk
{
	public delegate void SYC_EVENT_CALLBACK(IntPtr handle, int events, IntPtr context);

	public delegate void SYC_MSG_CALLBACK(IntPtr handle, string addr, IntPtr data, int size, IntPtr context);

	private static int MAX = 102400;

	public static bool SYC_BECKHOFF_ADS_SDK_ReadAllLabel(IntPtr handle, out List<LABLE_INFO> labelInfos)
	{
		labelInfos = new List<LABLE_INFO>();
		if (handle == IntPtr.Zero)
		{
			return false;
		}
		int num = Marshal.SizeOf(typeof(LABLE_INFO)) * MAX;
		_ = new byte[num];
		IntPtr pBuff = Marshal.AllocHGlobal(num);
		int tagNums = 0;
		IntPtr extparam = IntPtr.Zero;
		bool ret = SYC_BECKHOFF_ADS_SDK_ReadAllLabel(handle, pBuff, MAX, ref tagNums, extparam);
		for (int i = 0; i < tagNums; i++)
		{
			IntPtr pPonitor = new IntPtr(pBuff.ToInt64() + Marshal.SizeOf(typeof(LABLE_INFO)) * i);
			labelInfos.Add((LABLE_INFO)Marshal.PtrToStructure(pPonitor, typeof(LABLE_INFO)));
		}
		Marshal.FreeHGlobal(pBuff);
		return ret;
	}

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_BECKHOFF_ADS_SDK_Init(int loglevel);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_BECKHOFF_ADS_SDK_Fini();

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_BECKHOFF_ADS_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_BECKHOFF_ADS_SDK_SetMsgCallback(IntPtr handle, SYC_MSG_CALLBACK callback, IntPtr context);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SYC_BECKHOFF_ADS_SDK_CreateHandle(string remoteNetId, string remoteIpV4, int amsPort);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_BECKHOFF_ADS_SDK_DeleteHandle(IntPtr handle);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern byte SYC_BECKHOFF_ADS_SDK_Open(IntPtr handle);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_BECKHOFF_ADS_SDK_Close(IntPtr handle);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_BECKHOFF_ADS_SDK_Read(IntPtr handle, string addr, int byteSize, IntPtr data, ref int size, IntPtr extparam);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_BECKHOFF_ADS_SDK_ReadByName(IntPtr handle, IntPtr reqList, IntPtr rspMap);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_BECKHOFF_ADS_SDK_Write(IntPtr handle, string addr, IntPtr data, int size, int offset, IntPtr extparam);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_BECKHOFF_ADS_SDK_WriteByName(IntPtr handle, string name, IntPtr data, int size, IntPtr extparam);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_BECKHOFF_ADS_SDK_Subscription(IntPtr handle, string context, string addr, int size);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_BECKHOFF_ADS_SDK_ReadVariableInfo(IntPtr handle, IntPtr beckhoffVariableMap);

	[DllImport("siot_driver_sdk\\syc_beckhoff_ads_sdk\\lib32\\syc_beckhoff_ads_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_BECKHOFF_ADS_SDK_ReadAllLabel(IntPtr handle, IntPtr tagList, int tagListSize, ref int tagNums, IntPtr extparam);
}
