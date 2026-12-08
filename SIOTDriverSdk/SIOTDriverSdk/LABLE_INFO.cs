using System.Runtime.InteropServices;

namespace SIOTDriverSdk;

public struct LABLE_INFO
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
	public string parentName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
	public string name;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
	public string type;

	public uint size;

	public uint iGroup;

	public uint iOffs;
}
