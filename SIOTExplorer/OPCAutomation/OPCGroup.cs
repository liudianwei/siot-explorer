using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OPCAutomation;

[ComImport]
[TypeIdentifier]
[Guid("28E68F96-8D75-11D1-8DC3-3C302A000000")]
[CoClass(typeof(object))]
[CompilerGenerated]
public interface OPCGroup : IOPCGroup, DIOPCGroupEvent_Event
{
}
