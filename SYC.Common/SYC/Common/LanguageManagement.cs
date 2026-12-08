using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace SYC.Common;

public class LanguageManagement
{
	public class LanguageConst
	{
		public const string Main_Language_ZH = "Main_Language_ZH";

		public const string Main_Language_EN = "Main_Language_EN";
	}

	private static string _scmsPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\";

	public static Dictionary<string, Dictionary<string, string>> StaticMultiLanguageDic = new Dictionary<string, Dictionary<string, string>>();

	internal static void InitStaticMultiLanguageDic()
	{
		try
		{
			foreach (string lang in new List<string> { "Main_Language_ZH", "Main_Language_EN" })
			{
				List<string> list = new List<string>
				{
					lang + ".xaml",
					lang + "_Project.xaml"
				};
				Dictionary<string, string> dic = new Dictionary<string, string>();
				StaticMultiLanguageDic.Add(lang, dic);
				foreach (string name in list)
				{
					string configPath = Path.Combine(_scmsPath, "Language\\" + name);
					if (!File.Exists(configPath))
					{
						continue;
					}
					XmlDocument xmldoc = new XmlDocument();
					XmlReaderSettings settings = new XmlReaderSettings();
					settings.IgnoreComments = true;
					using XmlReader reader = XmlReader.Create(configPath, settings);
					xmldoc.Load(reader);
					XmlNodeList xmlnodelist = xmldoc.DocumentElement.ChildNodes;
					if (xmlnodelist == null)
					{
						continue;
					}
					foreach (XmlNode xe in xmlnodelist)
					{
						if (xe.Name == "system:String")
						{
							string key = xe.Attributes["x:Key"].Value;
							string value = xe.InnerText;
							dic.Add(key, value);
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	public static string GetStaticLanguageText(string key, string argOrigin)
	{
		string language = ApplicationContext.Language ?? "Main_Language_ZH";
		if (StaticMultiLanguageDic.TryGetValue(language, out var dic) && dic.TryGetValue(key, out var text))
		{
			return text;
		}
		return argOrigin;
	}
}
