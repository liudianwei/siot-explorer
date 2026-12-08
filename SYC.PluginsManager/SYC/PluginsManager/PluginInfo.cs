using Newtonsoft.Json;

namespace SYC.PluginsManager;

public class PluginInfo
{
	[JsonProperty("pluginName")]
	public string PluginName { get; set; }

	[JsonProperty("pluginVersion")]
	public string PluginVersion { get; set; }

	[JsonProperty("pluginType")]
	public string PluginType { get; set; }
}
