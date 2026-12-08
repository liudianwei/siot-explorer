using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OPCAutomation;

[ComImport]
[CompilerGenerated]
[Guid("28E68F93-8D75-11D1-8DC3-3C302A000000")]
[InterfaceType(2)]
[TypeIdentifier]
public interface DIOPCServerEvent
{
	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[DispId(1)]
	void ServerShutDown([In][MarshalAs(UnmanagedType.BStr)] string Reason);
}
