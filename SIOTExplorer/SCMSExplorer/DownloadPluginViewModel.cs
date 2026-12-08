using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using SCMSExplorer.Pages;
using SIOTGatewayAPI;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.PluginsManager;
using Stylet;

namespace SCMSExplorer;

public class DownloadPluginViewModel : AutoScreen
{
	private string tempPath = Path.Combine(ShellViewModel.ProjectPath, "temp-plugin-drivers");

	private Func<string, PluginParamRoot, bool> _funcDownload;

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

	public DownloadPluginViewModel(Func<string, PluginParamRoot, bool> func)
	{
		DataItems = new ObservableCollection<PluginModel>();
		_funcDownload = func;
	}

	public void Install()
	{
		if (DataItems.Count == 0)
		{
			RequestClose(false);
		}
		else
		{
			if (SYCMessageBox.Show("是否确认安装？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			bool flag = false;
			try
			{
				IsBusy = true;
				flag = Task.Factory.StartNew(() =>
				{
					foreach (PluginModel dataItem in DataItems)
					{
						BusyText = "开始下载驱动[" + dataItem.Name + "]...";
						_funcDownload?.Invoke(tempPath, new PluginParamRoot
						{
							pluginName = dataItem.Name,
							version = dataItem.Version,
							pluginType = dataItem.Type
						});
					}
					AbstractPluginFactory abstractPluginFactory = PluginHelper.CreateFactory("驱动");
					abstractPluginFactory.CreatePluginProvider(tempPath);
					foreach (IPluginProvider pluginProvider in abstractPluginFactory.PluginProviders)
					{
						BusyText = "开始安装驱动[" + pluginProvider.Name + "]...";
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
					return true;
				}).Result;
			}
			catch (Exception ex)
			{
				SYCLog.Error("更新驱动失败：" + ex);
				SYCMessageBox.Show("更新驱动失败：" + ex.Message);
			}
			finally
			{
				try
				{
					if (Directory.Exists(tempPath))
					{
						Directory.Delete(tempPath, recursive: true);
					}
				}
				catch (Exception ex2)
				{
					SYCLog.Error("删除驱动临时文件夹失败：" + ex2);
				}
				IsBusy = false;
			}
			if (flag)
			{
				RequestClose(true);
			}
		}
	}

	public void DeletePlugin(PluginModel item)
	{
		if (item != null && SYCMessageBox.Show("是否确认删除？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			DataItems.Remove(item);
		}
	}
}
