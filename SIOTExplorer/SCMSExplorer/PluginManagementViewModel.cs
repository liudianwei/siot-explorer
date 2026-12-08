using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using Microsoft.Practices.ObjectBuilder2;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.PluginsManager;
using Stylet;

namespace SCMSExplorer;

public class PluginManagementViewModel : AutoScreen
{
	private List<PluginModel> _allDataItems = new List<PluginModel>();

	private System.Windows.Controls.DataGrid _dataGrid;

	private bool? isCurrentProject;

	private List<Guid> _listSiotIds;

	private List<string> _filters;

	private List<string> projectDrivers;

	public bool HasEdited
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HasEdited");
			}
		}
	}

	public bool OnlyEnableInstall
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("OnlyEnableInstall");
			}
		}
	}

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

	public List<string> ProjectDrivers
	{
		get
		{
			return projectDrivers;
		}
		set
		{
			if (!object.Equals(projectDrivers, value))
			{
				projectDrivers = value;
				OnPropertyChanged("ProjectDrivers");
				if (value != null)
				{
					LackedPluginsName = string.Join("、", value);
				}
			}
		}
	}

	public string LackedPluginsName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("LackedPluginsName");
			}
		}
	}

	public string SearchKey
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SearchKey");
			}
		}
	}

	public bool? IsCurrentProject
	{
		get
		{
			return isCurrentProject;
		}
		set
		{
			if (!Nullable.Equals(isCurrentProject, value))
			{
				isCurrentProject = value;
				OnPropertyChanged("IsCurrentProject");
				if (isCurrentProject.HasValue)
				{
					FilterCurrentProjectPlugin();
				}
			}
		}
	}

	public string SelectedPluginType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SelectedPluginType");
			}
		}
	}

	public static ObservableCollection<string> PluginTypes { get; set; } = new ObservableCollection<string> { "驱动" };

	public PluginManagementViewModel(List<Guid> listSiotIds, bool? hasCurrentProject)
	{
		DataItems = new ObservableCollection<PluginModel>();
		SearchKey = "";
		SelectedPluginType = PluginTypes.FirstOrDefault();
		_listSiotIds = listSiotIds;
		IsCurrentProject = hasCurrentProject;
		InitPlugins();
	}

	private async void InitPlugins(bool isReload = false)
	{
		DataItems.Clear();
		_allDataItems.Clear();
		SearchKey = "";
		await Task.Factory.StartNew(() =>
		{
			if (isReload)
			{
				PluginHelper.Instance.LoadPlugins();
			}
			else
			{
				_filters = GetFilters();
			}
			AbstractPluginFactory abstractPluginFactory = PluginHelper.Instance.Plugins.FirstOrDefault((AbstractPluginFactory p) => p.PluginType == SelectedPluginType);
			_allDataItems = abstractPluginFactory.CreatePluginModes().ConvertAll((PluginDetail p) => new PluginModel(p));
		});
		int index = 1;
		ObservableCollection<PluginModel> dataItems = DataItems;
		IEnumerable<PluginModel> items;
		if (IsCurrentProject == true)
		{
			items = _allDataItems.Where((PluginModel p) => _filters.Contains(p.Name));
		}
		else
		{
			IEnumerable<PluginModel> allDataItems = _allDataItems;
			items = allDataItems;
		}
		dataItems.AddRange(items);
		DataItems.ForEach((PluginModel p) =>
		{
			p.No = index++;
		});
	}

	private void FilterCurrentProjectPlugin()
	{
		_filters = GetFilters();
		Search();
	}

	private List<string> GetFilters()
	{
		List<string> list = new List<string>();
		if (IsCurrentProject == true)
		{
			foreach (Guid listSiotId in _listSiotIds)
			{
				using NodeDbContext nodeDbContext = new NodeDbContext(listSiotId);
				list.AddRange(nodeDbContext.scmsPLC.Select((scmsPLC p) => p.pProtocal));
			}
		}
		return list?.Distinct().ToList();
	}

	private void Reload()
	{
		HasEdited = true;
		InitPlugins(isReload: true);
		if (ProjectDrivers == null)
		{
			return;
		}
		string[] array = ProjectDrivers.ToArray();
		foreach (string item in array)
		{
			if (_filters.Contains(item))
			{
				ProjectDrivers.Remove(item);
			}
		}
		if (ProjectDrivers.Count > 0)
		{
			LackedPluginsName = string.Join("、", ProjectDrivers);
		}
		else
		{
			LackedPluginsName = null;
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender != null && _dataGrid == null)
		{
			_dataGrid = sender as System.Windows.Controls.DataGrid;
		}
	}

	public void Search()
	{
		DataItems.Clear();
		IEnumerable<PluginModel> enumerable;
		if (IsCurrentProject == true)
		{
			enumerable = _allDataItems.Where((PluginModel p) => _filters.Contains(p.Name));
		}
		else
		{
			IEnumerable<PluginModel> allDataItems = _allDataItems;
			enumerable = allDataItems;
		}
		IEnumerable<PluginModel> source = enumerable;
		DataItems.AddRange(source.Where((PluginModel p) =>
		{
			string name = p.Name;
			if (name == null || name.IndexOf(SearchKey, StringComparison.OrdinalIgnoreCase) < 0)
			{
				string suppiler = p.Suppiler;
				if (suppiler == null || suppiler.IndexOf(SearchKey, StringComparison.OrdinalIgnoreCase) < 0)
				{
					string model = p.Model;
					if (model == null)
					{
						return false;
					}
					return model.IndexOf(SearchKey, StringComparison.OrdinalIgnoreCase) >= 0;
				}
			}
			return true;
		}));
		int index = 1;
		DataItems.ForEach((PluginModel p) =>
		{
			p.No = index++;
		});
	}

	public void Export()
	{
		List<PluginModel> list = new List<PluginModel>();
		IList list2 = _dataGrid?.SelectedItems;
		if (list2.Count == 0)
		{
			SYCMessageBox.Show("请选择需要导出的插件");
			return;
		}
		foreach (object item in list2)
		{
			list.Add((PluginModel)item);
		}
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "请选择文件夹";
		DialogResult dialogResult = folderBrowserDialog.ShowDialog();
		if (dialogResult != DialogResult.OK && dialogResult != DialogResult.Yes)
		{
			return;
		}
		string selectedPath = folderBrowserDialog.SelectedPath;
		try
		{
			foreach (PluginModel item2 in list)
			{
				item2.Provider.Export(selectedPath);
			}
			SYCMessageBox.Show("导出成功");
		}
		catch (Exception ex)
		{
			SYCLog.Error("导出时发生错误：" + ex);
			SYCMessageBox.Show("导出时发生错误：" + ex.Message);
		}
	}

	public void Install()
	{
		PluginInstallViewModel viewModel = new PluginInstallViewModel
		{
			ExsitPluginModels = _allDataItems
		};
		if (StyletEnv.Instance.WindowManager.ShowDialog(viewModel) == true)
		{
			Reload();
		}
	}

	public void UnInstall()
	{
		List<PluginModel> list = new List<PluginModel>();
		IList list2 = _dataGrid?.SelectedItems;
		if (list2.Count == 0)
		{
			SYCMessageBox.Show("请选择需要卸载的插件");
			return;
		}
		foreach (object item in list2)
		{
			list.Add((PluginModel)item);
		}
		if (list2 != null && list2.Count > 0 && SYCMessageBox.Show("确定要卸载插件“" + string.Join("、", list.Select((PluginModel p) => p.Name)) + "”？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
		{
			return;
		}
		List<string> list3 = new List<string>();
		foreach (PluginModel item2 in list)
		{
			try
			{
				item2.Provider.UnInstall();
				if (StyletEnv.Instance.EventAggregator != null)
				{
					StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "Mark_Refresh",
						Value = item2.Name
					});
				}
			}
			catch (Exception ex)
			{
				SYCLog.Error("卸载插件" + item2.Name + "时发生错误：" + ex);
				list3.Add(item2.Name);
			}
		}
		if (list3 != null && list3.Count > 0)
		{
			SYCMessageBox.Show("插件" + string.Join("、", list3) + "卸载失败" + ((list3?.Count == DataItems.Count) ? "" : "，其他插件卸载完成"));
		}
		else
		{
			SYCMessageBox.Show("插件" + string.Join("、", list.Select((PluginModel p) => p.Name)) + "卸载完成");
		}
		Reload();
	}
}
