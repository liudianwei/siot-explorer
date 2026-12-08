using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OPCAutomation;

[ComImport]
[TypeIdentifier]
[DefaultMember("Item")]
[Guid("28E68F98-8D75-11D1-8DC3-3C302A000000")]
[CompilerGenerated]
public interface OPCItems : IEnumerable
{
	void _VtblGap1_8();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(-4)]
	[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler, CustomMarshalers, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	new IEnumerator GetEnumerator();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(0)]
	[return: MarshalAs(UnmanagedType.Interface)]
	OPCItem Item([In][MarshalAs(UnmanagedType.Struct)] object ItemSpecifier);

	void _VtblGap2_1();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(1610743819)]
	[return: MarshalAs(UnmanagedType.Interface)]
	OPCItem AddItem([In][MarshalAs(UnmanagedType.BStr)] string ItemID, [In] int ClientHandle);
}
