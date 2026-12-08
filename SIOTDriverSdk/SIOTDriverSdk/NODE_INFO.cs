using System.Runtime.InteropServices;

namespace SIOTDriverSdk;

public struct NODE_INFO
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 200)]
	public string browseName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 200)]
	public string nodeId;

	public uint nodeClass;

	public uint variableType;

	public uint dataType;

	public uint dataSize;
}
