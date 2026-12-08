using System;
using System.Runtime.CompilerServices;
using SYC.Common;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class AboutViewModel : AutoScreen
{
	public string VersionInfo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("VersionInfo");
			}
		}
	}

	public string ProjectInfo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ProjectInfo");
			}
		}
	}

	public AboutViewModel()
	{
		VersionInfo = ConfigurationManagerHelper.Read("Version");
		IniFile iniFile = new IniFile(ShellViewModel.ProjectPath + "\\scms.ini");
		ProjectInfo = iniFile.IniReadValue("scms", "createversion");
	}
}
