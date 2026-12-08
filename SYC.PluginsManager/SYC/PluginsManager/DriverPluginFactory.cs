using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SYC.PluginsManager;

public class DriverPluginFactory : AbstractPluginFactory
{
	private string defaultPluginPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins", "drivers");

	public override string PluginType { get; protected set; } = "驱动";

	public override List<IPluginProvider> PluginProviders { get; protected set; } = new List<IPluginProvider>();

	public override List<IPluginProvider> CreatePluginProvider(string pluginPath = null)
	{
		if (string.IsNullOrEmpty(pluginPath))
		{
			pluginPath = defaultPluginPath;
		}
		if (Directory.Exists(pluginPath))
		{
			string[] files = Directory.GetFiles(pluginPath);
			PluginProviders = PluginHelper.CreatePluginProvider(files);
		}
		return PluginProviders;
	}

	public override List<PluginDetail> CreatePluginModes(IEnumerable<IPluginProvider> pluginProviders = null)
	{
		return (pluginProviders ?? PluginProviders)?.Select((IPluginProvider p) => p.PluginModel).ToList();
	}

	public override void Export(string destFolder, IEnumerable<IPluginProvider> pluginProviders = null)
	{
		if (pluginProviders == null)
		{
			pluginProviders = PluginProviders;
		}
		foreach (IPluginProvider pluginProvider in pluginProviders)
		{
			pluginProvider.Export(destFolder);
		}
	}
}
