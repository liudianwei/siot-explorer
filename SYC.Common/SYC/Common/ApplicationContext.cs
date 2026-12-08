using System;

namespace SYC.Common;

public class ApplicationContext
{
	[ThreadStatic]
	private static string _language;

	public static string Language
	{
		get
		{
			return _language;
		}
		set
		{
			if (value != "Main_Language_EN" && value != "Main_Language_ZH")
			{
				value = "Main_Language_ZH";
			}
			_language = value;
		}
	}

	static ApplicationContext()
	{
		LanguageManagement.InitStaticMultiLanguageDic();
	}
}
