using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Windows;
using Newtonsoft.Json;
using SYC.CustomMessageBox;

namespace SYC.PluginsManager;

public class DriverPluginProvider : IPluginProvider
{
	private string destProtocalFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProtocalConfigs");

	public string Name { get; set; }

	public string Version { get; set; }

	public string Type { get; } = "驱动";

	public string PluginBaseDirectory { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins", "drivers");

	public string PluginSourcePath { get; set; }

	public string PluginInfoFileName { get; set; }

	public PluginDetail PluginModel { get; set; }

	public dynamic PluginSourceData { get; set; }

	public void GetPluginSourceData()
	{
		using ZipArchive archive = ZipFile.OpenRead(PluginSourcePath);
		ZipArchiveEntry fileEntry = archive.GetEntry(Name.Replace('/', ' ') + ".json");
		if (fileEntry == null)
		{
			return;
		}
		using StreamReader reader = new StreamReader(fileEntry.Open());
		ProtocalModel pluginSourceData = (ProtocalModel)(object)(PluginSourceData = JsonConvert.DeserializeObject<ProtocalModel>(reader.ReadToEnd()));
		PluginModel = new PluginDetail
		{
			Name = Name,
			Type = Type,
			Version = Version,
			Description = pluginSourceData.protocalSupportDesc,
			DeviceType = pluginSourceData.protocalDeviceType,
			PluginPath = PluginSourcePath,
			Provider = this,
			Suppiler = string.Join(",", pluginSourceData.protocalSuppiler?.Select((ProtocalSuppiler o) => o.name) ?? new List<string>()),
			Model = string.Join(",", pluginSourceData.protocalSuppiler?.Select((ProtocalSuppiler o) => o.model?.Select((SuppilerModel p) => p)?.Select((SuppilerModel l) => l.name))?.SelectMany((IEnumerable<string> p) => p)?.Distinct() ?? new List<string>())
		};
	}

	public void Export(string destFolder)
	{
		string destPath = Path.Combine(destFolder, Path.GetFileName(PluginSourcePath));
		if (!File.Exists(destPath) || SYCMessageBox.Show("插件" + Path.GetFileName(PluginSourcePath) + "已存在，要替换它吗？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			File.Copy(PluginSourcePath, destPath, overwrite: true);
		}
	}

	public void Install()
	{
		IPluginProvider provider = PluginHelper.Instance.Plugins.FirstOrDefault((AbstractPluginFactory l) => l.PluginType == Type)?.PluginProviders?.FirstOrDefault((IPluginProvider p) => p.Name == Name);
		if (provider != null)
		{
			File.Delete(provider.PluginSourcePath);
		}
		if (!Directory.Exists(PluginBaseDirectory))
		{
			Directory.CreateDirectory(PluginBaseDirectory);
		}
		string targetPath = Path.Combine(PluginBaseDirectory, Path.GetFileName(PluginSourcePath));
		File.Copy(PluginSourcePath, targetPath, overwrite: true);
		ExtractProtocalFile();
	}

	public void UnInstall()
	{
		if (File.Exists(PluginSourcePath))
		{
			File.Delete(PluginSourcePath);
		}
		string protocalFilePath = Path.GetFullPath(Path.Combine(destProtocalFolder, Name.Replace('/', ' ') + ".json"));
		if (File.Exists(protocalFilePath))
		{
			File.Delete(protocalFilePath);
		}
	}

	private void ExtractProtocalFile()
	{
		if (!Directory.Exists(destProtocalFolder))
		{
			Directory.CreateDirectory(destProtocalFolder);
		}
		using ZipArchive archive = ZipFile.OpenRead(PluginSourcePath);
		ZipArchiveEntry fileEntry = archive.GetEntry(Name.Replace('/', ' ') + ".json");
		string destinationPath = Path.GetFullPath(Path.Combine(destProtocalFolder, fileEntry.FullName));
		fileEntry?.ExtractToFile(destinationPath, overwrite: true);
	}
}
