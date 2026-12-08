using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Newtonsoft.Json;

namespace SYC.PluginsManager;

public class PluginHelper
{
	private const string pluginInfoFileName = "Plugin_Info.json";

	private static PluginHelper _instance;

	private static object lockObj = new object();

	public List<AbstractPluginFactory> Plugins { get; private set; } = new List<AbstractPluginFactory>();

	public static PluginHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (lockObj)
				{
					if (_instance == null)
					{
						_instance = new PluginHelper();
					}
				}
			}
			return _instance;
		}
	}

	private PluginHelper()
	{
		LoadPlugins();
	}

	public void LoadPlugins()
	{
		Plugins.Clear();
		DriverPluginFactory drivers = new DriverPluginFactory();
		drivers.CreatePluginProvider();
		Plugins.Add(drivers);
	}

	public static List<IPluginProvider> CreatePluginProvider(IEnumerable<string> listPluginsPath)
	{
		List<IPluginProvider> list = new List<IPluginProvider>();
		if (listPluginsPath == null)
		{
			return list;
		}
		foreach (string zipPath in listPluginsPath)
		{
			PluginInfo pluginInfo = null;
			using (ZipArchive archive = ZipFile.OpenRead(zipPath))
			{
				ZipArchiveEntry fileEntry = archive.Entries.SingleOrDefault((ZipArchiveEntry p) => p.Name.EndsWith("Plugin_Info.json"));
				if (fileEntry != null)
				{
					using (StreamReader reader = new StreamReader(fileEntry.Open()))
					{
						pluginInfo = JsonConvert.DeserializeObject<PluginInfo>(reader.ReadToEnd());
					}
					goto IL_0093;
				}
			}
			continue;
			IL_0093:
			if (pluginInfo != null)
			{
				IPluginProvider pluginProvider = null;
				switch (pluginInfo.PluginType.ToLower())
				{
				case "driver":
					pluginProvider = new DriverPluginProvider();
					break;
				}
				pluginProvider.Name = pluginInfo.PluginName;
				pluginProvider.Version = pluginInfo.PluginVersion;
				pluginProvider.PluginSourcePath = zipPath;
				pluginProvider.PluginInfoFileName = "Plugin_Info.json";
				pluginProvider.GetPluginSourceData();
				list.Add(pluginProvider);
			}
		}
		return list;
	}

	public static AbstractPluginFactory CreateFactory(string pluginType)
	{
		return pluginType switch
		{
			"驱动" => (AbstractPluginFactory)new DriverPluginFactory(), 
			"服务" => new DriverPluginFactory(), 
			"组件" => new DriverPluginFactory(), 
			_ => null, 
		};
	}
}
