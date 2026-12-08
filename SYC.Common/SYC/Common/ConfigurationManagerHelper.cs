using System.Configuration;

namespace SYC.Common;

public class ConfigurationManagerHelper
{
	public static string Read(string argKey)
	{
		return ConfigurationManager.AppSettings[argKey];
	}

	public static void Write(string argKey, string argValue)
	{
		bool isModified = false;
		if (ConfigurationManager.AppSettings[argKey] != null)
		{
			isModified = true;
		}
		Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
		if (isModified)
		{
			config.AppSettings.Settings[argKey].Value = argValue;
		}
		else
		{
			config.AppSettings.Settings.Add(argKey, argValue);
		}
		config.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection("appSettings");
	}

	public static void Remove(string argKey)
	{
		if (ConfigurationManager.AppSettings[argKey] != null)
		{
			Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
			configuration.AppSettings.Settings.Remove(argKey);
			configuration.Save(ConfigurationSaveMode.Modified);
			ConfigurationManager.RefreshSection("appSettings");
		}
	}
}
