using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Win32;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.PluginsManager;
using Stylet;

namespace SCMSExplorer;

public class PluginInstallViewModel : AutoScreen
{
	private List<IPluginProvider> pluginSources = new List<IPluginProvider>();

	public List<PluginModel> ExsitPluginModels = new List<PluginModel>();

	public ObservableCollection<PluginModel> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataItems");
			}
		}
	}

	public PluginModel SelectDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectDataItem");
			}
		}
	}

	public PluginInstallViewModel()
	{
		DataItems = new ObservableCollection<PluginModel>();
	}

	private async void InitPlugins(IEnumerable<string> files)
	{
		DataItems.Clear();
		await Task.Factory.StartNew(() =>
		{
			pluginSources.AddRange(PluginHelper.CreatePluginProvider(files));
			pluginSources = (from p in pluginSources
				orderby p.Version descending
				group p by new { p.Type, p.Name } into p
				select p.First()).ToList();
		});
		List<string> list = new List<string>();
		foreach (string file in files)
		{
			if (pluginSources.FirstOrDefault((IPluginProvider p) => p.PluginSourcePath == file) == null)
			{
				list.Add(Path.GetFileName(file));
			}
		}
		if (list.Any())
		{
			SYCMessageBox.Show(string.Join("\n", list) + "\n上述文件无法识别");
		}
		if (pluginSources == null)
		{
			return;
		}
		foreach (string pluginType in PluginManagementViewModel.PluginTypes)
		{
			AbstractPluginFactory abstractPluginFactory = PluginHelper.CreateFactory(pluginType);
			DataItems.AddRange(abstractPluginFactory.CreatePluginModes(pluginSources).ConvertAll((PluginDetail p) => new PluginModel(p)));
		}
		int index = 1;
		DataItems.ForEach((PluginModel p) =>
		{
			p.No = index++;
			p.LocalVersion = ExsitPluginModels.FirstOrDefault((PluginModel l) => l.Name == p.Name)?.Version;
		});
	}

	public void SelectPlugin()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Multiselect = true;
		openFileDialog.DefaultExt = ".zip";
		openFileDialog.Filter = "压缩包|*.zip";
		if (openFileDialog.ShowDialog() == true && openFileDialog.FileNames.Length != 0)
		{
			InitPlugins(openFileDialog.FileNames);
		}
	}

	public void Install()
	{
		if (DataItems.Count == 0)
		{
			SYCMessageBox.Show("请选择插件");
		}
		else
		{
			if (SYCMessageBox.Show("是否确认安装？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			List<string> list = InstallSuccess(pluginSources);
			if (list != null && list.Count > 0)
			{
				SYCMessageBox.Show("插件" + string.Join("、", list) + "安装失败" + ((list?.Count == DataItems.Count) ? "" : "，其他插件安装完成"));
			}
			else
			{
				SYCMessageBox.Show("插件" + string.Join("、", DataItems.Select((PluginModel p) => p.Name)) + "安装完成");
			}
			RequestClose(true);
		}
	}

	private List<string> InstallSuccess(IEnumerable<IPluginProvider> pluginProviders)
	{
		List<string> list = new List<string>();
		if (pluginProviders != null)
		{
			foreach (IPluginProvider pluginProvider in pluginProviders)
			{
				try
				{
					pluginProvider.Install();
					if (StyletEnv.Instance.EventAggregator != null)
					{
						StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
						{
							Mark = "Mark_Refresh",
							Value = pluginProvider.Name
						});
					}
				}
				catch (Exception arg)
				{
					SYCLog.Error($"安装驱动包{pluginProvider.Name}失败：路径 - {pluginProvider.PluginSourcePath}， 错误：{arg}");
					list.Add(pluginProvider.Name);
				}
			}
		}
		return list;
	}

	public void DeletePlugin(PluginModel item)
	{
		if (item != null && SYCMessageBox.Show("是否确认删除？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			DataItems.Remove(item);
			pluginSources.RemoveAll((IPluginProvider p) => p.Name == item.Name);
		}
	}
}
