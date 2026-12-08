using System.Collections.Generic;

namespace SYC.PluginsManager;

public abstract class AbstractPluginFactory
{
	public abstract string PluginType { get; protected set; }

	public abstract List<IPluginProvider> PluginProviders { get; protected set; }

	public abstract List<IPluginProvider> CreatePluginProvider(string pluginPath = null);

	public abstract List<PluginDetail> CreatePluginModes(IEnumerable<IPluginProvider> pluginProviders = null);

	public abstract void Export(string destFolder, IEnumerable<IPluginProvider> pluginProviders = null);
}
