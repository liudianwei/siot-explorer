using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SYC.Common;

public class IniFile
{
	private string inipath;

	[DllImport("kernel32")]
	private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

	[DllImport("kernel32")]
	private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

	public IniFile(string argINIPath)
	{
		inipath = argINIPath;
	}

	public void IniWriteValue(string Section, string Key, string Value)
	{
		string dir = Path.GetDirectoryName(inipath);
		if (!Directory.Exists(dir))
		{
			Directory.CreateDirectory(dir);
		}
		WritePrivateProfileString(Section, Key, Value, inipath);
	}

	public string IniReadValue(string Section, string Key)
	{
		StringBuilder temp = new StringBuilder(500);
		GetPrivateProfileString(Section, Key, "", temp, 500, inipath);
		return temp.ToString();
	}

	public bool ExistINIFile()
	{
		return File.Exists(inipath);
	}
}
