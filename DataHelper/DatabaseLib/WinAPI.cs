using System.Runtime.InteropServices;
using System.Text;

namespace DatabaseLib;

public static class WinAPI
{
	[DllImport("kernel32")]
	public static extern long WritePrivateProfileString(string section, string key, string val, string filepath);

	[DllImport("kernel32")]
	public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retval, int size, string filePath);
}
