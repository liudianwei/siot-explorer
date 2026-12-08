using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using BaseDataBase;
using Microsoft.Practices.ObjectBuilder2;
using ProtocalManagement;
using SCMSExplorer.Pages;
using SIOTExplorer.NodeDb;
using SIOTGatewayAPI;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.PluginsManager;
using Stylet;

namespace SCMSExplorer;

public class PluginManagerHelper
{
	public static int SIOTPluginHttpPort = int.Parse(ConfigurationManagerHelper.Read("SIOTPluginHttpPort") ?? "7700");

	public static bool LocalPluginsInstall(List<Guid> siotIds)
	{
		List<string> list = new List<string>();
		foreach (Guid siotId in siotIds)
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(siotId);
			list.AddRange(from p in nodeDbContext.scmsPLC.AsNoTracking()
				select p.pProtocal);
		}
		if (list != null && list.Count > 0)
		{
			IEnumerable<string> localDrivers = from p in ProtocalManagementHelper.Instance.GetAllProtocal()
				select p.protocalKey;
			IEnumerable<string> enumerable = localDrivers;
			if (enumerable != null && enumerable.Count() > 0)
			{
				list.RemoveAll((string p) => localDrivers.Contains(p));
			}
			if (list.Count != 0)
			{
				if (SYCMessageBox.Show("发现软件缺少工程所用驱动" + string.Join("、", list.Distinct()) + "，是否进入安装页？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
				{
					return ShowPluginsManagement(list);
				}
				return false;
			}
		}
		return true;
	}

	public static bool ShowPluginsManagement(List<string> projectDrivers)
	{
		bool? hasCurrentProject = null;
		if (!string.IsNullOrEmpty(ShellViewModel.ProjectName))
		{
			hasCurrentProject = true;
		}
		return Application.Current.Dispatcher.InvokeAsync(() =>
		{
			PluginManagementViewModel pluginManagementViewModel = new PluginManagementViewModel(ShellViewModel.GetSiotIDS(), hasCurrentProject)
			{
				ProjectDrivers = projectDrivers?.Distinct().ToList(),
				OnlyEnableInstall = (projectDrivers != null)
			};
			StyletEnv.Instance.WindowManager.ShowDialog(pluginManagementViewModel);
			if (pluginManagementViewModel.HasEdited)
			{
				ProtocalManagementHelper.Instance.ReloadProtocal();
				if (StyletEnv.Instance.EventAggregator != null)
				{
					StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "Mark_Refresh"
					});
				}
			}
			List<string> projectDrivers2 = pluginManagementViewModel.ProjectDrivers;
			return (projectDrivers2 == null || projectDrivers2.Count <= 0) ? true : false;
		}).Result;
	}

	public static bool DownloadSiotPlugins(Guid? siotId)
	{
		List<scmsGateway> list = null;
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			list = baseDbContext.scmsGateway.AsNoTracking().ToList();
			if (siotId.HasValue)
			{
				list = list.Where((scmsGateway p) => p.Id == siotId.Value).ToList();
			}
		}
		List<PluginParamRoot> pluginInfos = new List<PluginParamRoot>();
		foreach (scmsGateway gateway in list)
		{
			try
			{
				global::SIOTGatewayAPI.SIOTGatewayAPI api = new global::SIOTGatewayAPI.SIOTGatewayAPI(gateway.IP, SIOTPluginHttpPort, 2000);
				List<PluginParamRoot> list2 = api.QueryPlugin("driver");
				if (list2 != null)
				{
					list2.ForEach((PluginParamRoot p) =>
					{
						p.siotId = gateway.Id;
						p.api = api;
					});
					pluginInfos.AddRange(list2);
				}
			}
			catch
			{
			}
		}
		if (pluginInfos != null && pluginInfos.Count > 0)
		{
			List<PluginModel> updatePluginModels = new List<PluginModel>();
			pluginInfos = (from p in pluginInfos
				orderby p.version descending
				group p by p.pluginName into p
				select p.FirstOrDefault()).ToList();
			List<IPluginProvider> list3 = PluginHelper.Instance.Plugins.FirstOrDefault((AbstractPluginFactory p) => p.PluginType == "驱动")?.PluginProviders;
			if (pluginInfos != null)
			{
				foreach (PluginParamRoot item in pluginInfos)
				{
					IPluginProvider pluginProvider = list3?.FirstOrDefault((IPluginProvider l) => l.Name == item.pluginName);
					PluginModel item2 = new PluginModel
					{
						Name = item.pluginName,
						DeviceType = item.protocalDeviceType,
						Description = item.description,
						Version = item.version,
						LocalVersion = pluginProvider?.Version,
						Type = "driver",
						Suppiler = string.Join("、", item.param?.Select((PluginParam l) => l.supplier) ?? new List<string>()),
						Model = string.Join("、", item.param?.Select((PluginParam l) => l.model) ?? new List<string>())
					};
					if (pluginProvider == null)
					{
						updatePluginModels.Add(item2);
						continue;
					}
					Version version = new Version(pluginProvider.Version);
					if (new Version(item.version) > version)
					{
						updatePluginModels.Add(item2);
					}
				}
			}
			if (updatePluginModels.Count > 0 && SYCMessageBox.Show("检测存在网关驱动版本高于本地驱动版本，是否更新？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				bool result = Application.Current.Dispatcher.InvokeAsync(() =>
				{
					DownloadPluginViewModel downloadPluginViewModel = new DownloadPluginViewModel((string tempPath, PluginParamRoot plugin) =>
					{
						PluginParamRoot pluginParamRoot = pluginInfos.FirstOrDefault((PluginParamRoot p) => p.pluginName == plugin.pluginName);
						if (pluginParamRoot != null)
						{
							pluginParamRoot.api.Timeout = TimeSpan.FromSeconds(30.0);
							return pluginParamRoot.api.DownloadPlugins(tempPath, new List<PluginParamRoot> { plugin });
						}
						return true;
					});
					downloadPluginViewModel.DataItems.AddRange(updatePluginModels);
					bool num = StyletEnv.Instance.WindowManager.ShowDialog(downloadPluginViewModel) == true;
					if (num)
					{
						SYCMessageBox.Show("插件" + string.Join("、", downloadPluginViewModel.DataItems.Select((PluginModel p) => p.Name)) + "安装完成");
					}
					return num;
				}).Result;
				if (StyletEnv.Instance.EventAggregator != null)
				{
					StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "Mark_Refresh"
					});
				}
				PluginHelper.Instance.LoadPlugins();
				ProtocalManagementHelper.Instance.ReloadProtocal();
				return result;
			}
		}
		return true;
	}

	public static IEnumerable<PluginParamRoot> UploadSiotPlugin(global::SIOTGatewayAPI.SIOTGatewayAPI api, Guid siotId, string gatewayName, Func<IEnumerable<PluginModel>, List<IEnumerable<PluginParamRoot>>> func, Action<int> action = null)
	{
		List<IPluginProvider> providers = PluginHelper.Instance.Plugins.FirstOrDefault((AbstractPluginFactory p) => p.PluginType == "驱动")?.PluginProviders;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			IQueryable<string> protocals = nodeDbContext.scmsPLC.Select((scmsPLC p) => p.pProtocal).Distinct();
			providers = providers.Where((IPluginProvider p) => protocals.Contains(p.Name)).ToList();
		}
		List<PluginParamRoot> pluginInfos = api.QueryPlugin("driver");
		if (providers != null && providers.Count > 0)
		{
			IEnumerable<PluginModel> result = Application.Current.Dispatcher.InvokeAsync(() =>
			{
				UploadPluginViewModel uploadPluginViewModel = new UploadPluginViewModel(siotId)
				{
					SiotName = gatewayName
				};
				uploadPluginViewModel.DataItems.AddRange(providers.ConvertAll((IPluginProvider p) =>
				{
					PluginParamRoot pluginParamRoot = pluginInfos?.FirstOrDefault((PluginParamRoot l) => l.pluginName == p.Name);
					PluginModel pluginModel = new PluginModel
					{
						Name = p.PluginModel.Name,
						Description = p.PluginModel.Description,
						DeviceType = p.PluginModel.DeviceType,
						LocalVersion = p.PluginModel.Version,
						Version = pluginParamRoot?.version,
						Type = "驱动",
						Suppiler = p.PluginModel.Suppiler,
						Model = p.PluginModel.Model,
						PluginPath = p.PluginModel.PluginPath
					};
					pluginModel.IsChecked = pluginModel.Version != pluginModel.LocalVersion;
					return pluginModel;
				}));
				return (StyletEnv.Instance.WindowManager.ShowDialog(uploadPluginViewModel) == true) ? uploadPluginViewModel.DataItems.Where((PluginModel p) => p.IsChecked) : null;
			}).Result;
			if (result == null)
			{
				return null;
			}
			List<PluginParamRoot> plugins = new List<PluginParamRoot>();
			List<IEnumerable<PluginParamRoot>> listUploads = new List<IEnumerable<PluginParamRoot>>();
			result.ForEach((PluginModel p) =>
			{
				listUploads.Add(new List<PluginParamRoot>
				{
					new PluginParamRoot
					{
						pluginName = p.Name,
						pluginType = "driver",
						version = p.LocalVersion,
						filePath = p.PluginPath
					}
				});
			});
			if (listUploads != null)
			{
				listUploads.ForEach((IEnumerable<PluginParamRoot> p) =>
				{
					action?.Invoke(listUploads.Count);
					List<PluginParamRoot> list = api.InstallPlugin(p);
					if (list != null)
					{
						plugins.AddRange(list);
					}
				});
			}
			return plugins;
		}
		return new List<PluginParamRoot>();
	}
}
