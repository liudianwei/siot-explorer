namespace SYC.PluginsManager;

public interface IPluginProvider
{
	string Name { get; set; }

	string Version { get; set; }

	string Type { get; }

	string PluginSourcePath { get; set; }

	string PluginBaseDirectory { get; set; }

	string PluginInfoFileName { get; set; }

	PluginDetail PluginModel { get; set; }

	dynamic PluginSourceData { get; set; }

	void GetPluginSourceData();

	void Export(string destFolder);

	void Install();

	void UnInstall();
}
