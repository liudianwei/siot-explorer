using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OPCAutomation;

[ComImport]
[Guid("28e68f91-8d75-11d1-8dc3-3c302a000000")]
[ComEventInterface(typeof(DIOPCServerEvent), typeof(DIOPCServerEvent))]
[TypeIdentifier("28e68f91-8d75-11d1-8dc3-3c302a000000", "OPCAutomation.DIOPCServerEvent_Event")]
[CompilerGenerated]
public interface DIOPCServerEvent_Event
{
	event DIOPCServerEvent_ServerShutDownEventHandler ServerShutDown;
}
