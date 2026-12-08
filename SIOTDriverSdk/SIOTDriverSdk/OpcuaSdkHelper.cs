using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SIOTDriverSdk;

public class OpcuaSdkHelper
{
	private const int MAX = 10240;

	private int tokenType;

	private int securityMode;

	private int securityPolicy;

	private string url;

	private string username;

	private string password;

	private IntPtr handle = IntPtr.Zero;

	private GCHandle logGCHandle = GCHandle.Alloc(new INIT_PARAM
	{
		logLevel = 7,
		logKeepDays = 30u,
		logCapacity = 10240uL
	});

	public OpcuaSdkHelper(string url, string tokenTypeStr, string username, string password, string securityModeStr, string securityPolicyStr)
	{
		this.url = url;
		this.username = username;
		this.password = password;
		ToParams(tokenTypeStr, securityModeStr, securityPolicyStr, ref tokenType, ref securityMode, ref securityPolicy);
	}

	public bool Connect()
	{
		bool result = Open();
		Dispose();
		return result;
	}

	public bool Open()
	{
		OpcuaSdk.SYC_OPCUA_SDK_Init(GCHandle.ToIntPtr(logGCHandle));
		handle = OpcuaSdk.SYC_OPCUA_SDK_CreateHandle(url, tokenType, username, password, securityMode, securityPolicy);
		_ = handle;
		return OpcuaSdk.SYC_OPCUA_SDK_Open(handle);
	}

	public List<NODE_INFO> GetNodeInfos(string nodeId)
	{
		List<NODE_INFO> nodeInfos = new List<NODE_INFO>();
		int nodeNums = 0;
		int size = Marshal.SizeOf(typeof(NODE_INFO)) * 10240;
		_ = new byte[size];
		IntPtr pBuff = Marshal.AllocHGlobal(size);
		OpcuaSdk.SYC_OPCUA_SDK_Browse(handle, nodeId, pBuff, size, ref nodeNums, IntPtr.Zero);
		for (int i = 0; i < nodeNums; i++)
		{
			NODE_INFO model = (NODE_INFO)Marshal.PtrToStructure(new IntPtr(pBuff.ToInt64() + Marshal.SizeOf(typeof(NODE_INFO)) * i), typeof(NODE_INFO));
			nodeInfos.Add(model);
		}
		Marshal.FreeHGlobal(pBuff);
		return nodeInfos;
	}

	public static string GetNodeDataType(uint dataType)
	{
		return dataType switch
		{
			0u => "二进制变量", 
			1u => "有符号8位整型", 
			2u => "无符号8位整型", 
			3u => "有符号16位整型", 
			4u => "无符号16位整型", 
			5u => "有符号32位整型", 
			6u => "无符号32位整型", 
			7u => "有符号64位整型", 
			8u => "无符号64位整型", 
			9u => "F32位浮点数IEEE754", 
			10u => "F64位浮点数IEEE754", 
			11u => "字符串", 
			12u => "日期时间", 
			_ => null, 
		};
	}

	public void Dispose()
	{
		OpcuaSdk.SYC_OPCUA_SDK_Close(handle);
		OpcuaSdk.SYC_OPCUA_SDK_Fini();
		logGCHandle.Free();
	}

	private void sys_opcua_sdk_event_callback(IntPtr handle, int events, IntPtr context)
	{
	}

	private void ToParams(string tokenTypeStr, string securityModeStr, string securityPolicyStr, ref int tokenType, ref int securityMode, ref int securityPolicy)
	{
		if (!(tokenTypeStr == "匿名"))
		{
			if (tokenTypeStr == "登录验证")
			{
				tokenType = 1;
			}
		}
		else
		{
			tokenType = 0;
		}
		switch (securityModeStr)
		{
		case "Invalid":
			securityMode = 0;
			break;
		case "None":
			securityMode = 1;
			break;
		case "Sign":
			securityMode = 2;
			break;
		case "SignAndEncrypt":
			securityMode = 3;
			break;
		}
		switch (securityPolicyStr)
		{
		case "None":
			securityPolicy = 0;
			break;
		case "Basic128Rsa15":
			securityPolicy = 1;
			break;
		case "Basic256":
			securityPolicy = 2;
			break;
		case "Basic256Sha256":
			securityPolicy = 3;
			break;
		}
	}
}
