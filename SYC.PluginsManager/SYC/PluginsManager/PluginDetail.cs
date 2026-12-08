namespace SYC.PluginsManager;

public class PluginDetail
{
	public string Name { get; set; }

	public string Type { get; set; }

	public string LocalVersion { get; set; }

	public string Version { get; set; }

	public string Description { get; set; }

	public string DeviceType { get; set; }

	public string Suppiler { get; set; }

	public string Model { get; set; }

	public string PluginPath { get; set; }

	public IPluginProvider Provider { get; set; }
}
