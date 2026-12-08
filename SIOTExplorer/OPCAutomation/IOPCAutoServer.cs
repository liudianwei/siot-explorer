using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OPCAutomation;

[ComImport]
[CompilerGenerated]
[Guid("28E68F92-8D75-11D1-8DC3-3C302A000000")]
[DefaultMember("OPCGroups")]
[TypeIdentifier]
public interface IOPCAutoServer
{
	void _VtblGap1_7();

	[DispId(1610743815)]
	int ServerState
	{
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[DispId(1610743815)]
		get;
	}

	[DispId(1610743816)]
	string ServerName
	{
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[DispId(1610743816)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	void _VtblGap2_6();

	[DispId(0)]
	OPCGroups OPCGroups
	{
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[DispId(0)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	void _VtblGap3_2();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(1610743826)]
	void Connect([In][MarshalAs(UnmanagedType.BStr)] string ProgID, [Optional][In][MarshalAs(UnmanagedType.Struct)] object Node);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(1610743827)]
	void Disconnect();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(1610743828)]
	[return: MarshalAs(UnmanagedType.Interface)]
	OPCBrowser CreateBrowser();
}
