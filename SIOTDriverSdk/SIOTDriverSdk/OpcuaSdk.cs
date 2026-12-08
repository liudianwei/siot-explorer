using System;
using System.Runtime.InteropServices;

namespace SIOTDriverSdk;

public class OpcuaSdk
{
	public delegate void SYC_EVENT_CALLBACK(IntPtr handle, int events, IntPtr context);

	public delegate void SYC_MSG_CALLBACK(IntPtr handle, string addr, IntPtr data, int size, IntPtr context);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SDK_Init(IntPtr param);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SDK_Fini();

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SDK_SetMsgCallback(IntPtr handle, SYC_MSG_CALLBACK callback, IntPtr context);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SYC_OPCUA_SDK_CreateHandle(string url, int tokenType, string username, string password, int securityMode, int securityPolicy);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SDK_DeleteHandle(IntPtr handle);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SDK_Open(IntPtr handle);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SDK_Close(IntPtr handle);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SDK_Read(IntPtr handle, string addr, int offset, string data, ref int size);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SDK_MutilRead(IntPtr handle, IntPtr nodeIdList, IntPtr rspResultMap);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SDK_Write(IntPtr handle, string addr, IntPtr data, int size);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SDK_WriteExt(IntPtr handle, string addr, IntPtr data, int size, int type);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SDK_SUBSCRIPTION(IntPtr handle, IntPtr nodeIdList);

	[DllImport("siot_driver_sdk\\sdk_opcua_x86\\syc_opcua_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SDK_Browse(IntPtr handle, string nodeId, IntPtr nodeArray, int nodeArraySize, ref int nodeNums, IntPtr extparam);
}
