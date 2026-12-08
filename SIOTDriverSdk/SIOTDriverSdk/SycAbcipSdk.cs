using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SIOTDriverSdk;

public class SycAbcipSdk
{
	public delegate void SYC_EVENT_CALLBACK(IntPtr handle, int events, IntPtr context);

	private static int MAX = 102400;

	public static bool SYC_ABCIP_SDK_ReadAllLabel(IntPtr handle, out List<LABLE_INFO> labelInfos)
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
		bool ret = SYC_ABCIP_SDK_ReadAllLabel(handle, pBuff, MAX, ref tagNums, extparam);
		for (int i = 0; i < tagNums; i++)
		{
			IntPtr pPonitor = new IntPtr(pBuff.ToInt64() + Marshal.SizeOf(typeof(LABLE_INFO)) * i);
			labelInfos.Add((LABLE_INFO)Marshal.PtrToStructure(pPonitor, typeof(LABLE_INFO)));
		}
		Marshal.FreeHGlobal(pBuff);
		return ret;
	}

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_ABCIP_SDK_Init(int loglevel);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_ABCIP_SDK_Fini();

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_ABCIP_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SYC_ABCIP_SDK_CreateHandle(string ip, int port, int slot);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_ABCIP_SDK_DeleteHandle(IntPtr handle);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_ABCIP_SDK_Open(IntPtr handle);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_ABCIP_SDK_Close(IntPtr handle);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_ABCIP_SDK_Read(IntPtr handle, List<string> tagList, IntPtr msg, ref int lenth, IntPtr extparam);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_ABCIP_SDK_Write(IntPtr handle, string addr, IntPtr data, int size, int type, IntPtr extparam);

	[DllImport("siot_driver_sdk\\syc_abcip_sdk\\lib32\\syc_abcip_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_ABCIP_SDK_ReadAllLabel(IntPtr handle, IntPtr tagList, int tagListSize, ref int tagNums, IntPtr extparam);
}
