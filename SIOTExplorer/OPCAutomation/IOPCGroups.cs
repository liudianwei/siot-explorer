using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OPCAutomation;

[ComImport]
[DefaultMember("Item")]
[Guid("28E68F95-8D75-11D1-8DC3-3C302A000000")]
[TypeIdentifier]
[CompilerGenerated]
public interface IOPCGroups : IEnumerable
{
	void _VtblGap1_5();

	[DispId(1610743813)]
	float DefaultGroupDeadband
	{
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[DispId(1610743813)]
		get;
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[DispId(1610743813)]
		[param: In]
		set;
	}

	void _VtblGap2_6();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(0)]
	[return: MarshalAs(UnmanagedType.Interface)]
	OPCGroup Item([In][MarshalAs(UnmanagedType.Struct)] object ItemSpecifier);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(1610743822)]
	[return: MarshalAs(UnmanagedType.Interface)]
	OPCGroup Add([Optional][In][MarshalAs(UnmanagedType.Struct)] object Name);
}
