using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Newtonsoft.Json;
using SIOTGatewayAPI;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.ExcelHelper;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class LogMonitorViewModel : AutoScreen, IComponent
{
	private IWindowManager windowManager;

	private IViewManager viewManager;

	private Thread _refreshThread;

	private bool _refreshFlag = true;

	private readonly int maxSleepRange = 2000;

	private readonly int MaxCount = 50000;

	private global::SIOTGatewayAPI.SIOTGatewayAPI _gatewayAPI;

	private List<LogModel> _all = new List<LogModel>();

	private DataGrid _dataGrid;

	private bool isAutoRefresh = true;

	private Tuple<string, List<string>> seletedModule;

	private Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> selectedTreeItemExtend;

	public List<string> LogTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("LogTypes");
			}
		}
	}

	public List<Tuple<string, List<string>>> LogModules
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("LogModules");
			}
		}
	}

	public bool IsAutoRefresh
	{
		get
		{
			return isAutoRefresh;
		}
		set
		{
			if (isAutoRefresh != value)
			{
				DataItems.Clear();
				DataItems.AddRange(_all);
				isAutoRefresh = value;
				OnPropertyChanged("IsAutoRefresh");
			}
		}
	}

	public int CurrentPageIndex
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CurrentPageIndex");
			}
		}
	}

	public string SeletedType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SeletedType");
			}
		}
	}

	public Tuple<string, List<string>> SeletedModule
	{
		get
		{
			return seletedModule;
		}
		set
		{
			if (!object.Equals(seletedModule, value))
			{
				seletedModule = value;
				OnPropertyChanged("SeletedModule");
				SeletedSubModule = seletedModule?.Item2.FirstOrDefault();
			}
		}
	}

	public string SeletedSubModule
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SeletedSubModule");
			}
		}
	}

	public string StartTime
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("StartTime");
			}
		}
	}

	public string EndTime
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("EndTime");
			}
		}
	}

	public string SIOTName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SIOTName");
			}
		}
	}

	public ObservableCollection<LogModel> DataItems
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

	public ObservableCollection<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> ListTreeItemExtends
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListTreeItemExtends");
			}
		}
	}

	public Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> SelectedTreeItemExtend
	{
		get
		{
			return selectedTreeItemExtend;
		}
		set
		{
			if (!object.Equals(selectedTreeItemExtend, value))
			{
				selectedTreeItemExtend = value;
				OnPropertyChanged("SelectedTreeItemExtend");
				DataItems.Clear();
				_all.Clear();
				_gatewayAPI = SelectedTreeItemExtend?.Item1;
			}
		}
	}

	public LogMonitorViewModel(IWindowManager windowManager, IViewManager viewManager)
	{
		LogTypes = new List<string> { "全部", "致命(FATAL)", "错误(ERROR)", "警告(WARN)", "信息(INFO)", "调试(DEBUG)", "跟踪(TRACE)" };
		LogModules = new List<Tuple<string, List<string>>>
		{
			new Tuple<string, List<string>>("全部", new List<string> { "全部" }),
			new Tuple<string, List<string>>("系统", new List<string> { "全部" }),
			new Tuple<string, List<string>>("数据库", new List<string> { "全部" }),
			new Tuple<string, List<string>>("变量管理", new List<string> { "全部" }),
			new Tuple<string, List<string>>("设备管理", new List<string> { "全部" }),
			new Tuple<string, List<string>>("远程运维", new List<string> { "全部" }),
			new Tuple<string, List<string>>("接口管理", new List<string> { "全部" }),
			new Tuple<string, List<string>>("心跳监测配置", new List<string> { "全部" })
		};
		StartTime = DateTime.Now.Date.ToString(DebugViewModel.DateTimeStringFormat);
		EndTime = DateTime.Now.Date.AddDays(1.0).AddSeconds(-1.0).ToString(DebugViewModel.DateTimeStringFormat);
		DataItems = new ObservableCollection<LogModel>();
		ListTreeItemExtends = new ObservableCollection<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>>();
		this.windowManager = windowManager;
		this.viewManager = viewManager;
		_refreshThread = new Thread(RefreshThreadProccess);
		_refreshThread.IsBackground = true;
		_refreshThread?.Start();
		if (int.TryParse(ConfigurationManagerHelper.Read("DebugMessageTimeRange"), out var result))
		{
			maxSleepRange = Math.Max(500, result);
		}
		Task.Factory.StartNew(() =>
		{
			InitModules();
		});
	}

	private void InitModules()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs", "LogModule.json");
			if (File.Exists(path))
			{
				LogModules = JsonConvert.DeserializeObject<List<Tuple<string, List<string>>>>(File.ReadAllText(path));
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error("InitModules error: " + ex);
		}
	}

	private void RefreshThreadProccess()
	{
		while (_refreshFlag)
		{
			try
			{
				if (DebugViewModel.SelectedPageStatic == CurrentPageIndex && !IsBusy && IsAutoRefresh)
				{
					GetControlDatas(_gatewayAPI);
				}
			}
			catch (Exception arg)
			{
				SYCLog.Error($"[Control Monitor] RefreshThreadProccess error: {arg}");
			}
			finally
			{
				Thread.Sleep(maxSleepRange);
			}
		}
	}

	public void SearchClicked()
	{
		long st = TimeStampHelper.DateTimeToTimeStamp(DateTime.Parse(StartTime));
		long et = TimeStampHelper.DateTimeToTimeStamp(DateTime.Parse(EndTime));
		if (et < st)
		{
			SYCMessageBox.Show("开始时间不能大于结束时间！");
			return;
		}
		DataItems.Clear();
		DataItems.AddRange(_all.Where((LogModel p) => (SeletedType == "全部" || p.levelStr.Contains(SeletedType)) && (SeletedModule.Item1 == "全部" || p.module.Contains(SeletedModule.Item1)) && (SeletedSubModule == "全部" || p.subModule.Contains(SeletedSubModule)) && p.timestamp >= st && p.timestamp <= et));
	}

	public async void ExportClicked()
	{
		if (DataItems.Count == 0)
		{
			return;
		}
		try
		{
			string savePath = FileHelper.SaveFileDialog("File|*.xls");
			if (!string.IsNullOrEmpty(savePath))
			{
				List<LogModel> exportEntities = DataItems.ToList();
				await Task.Factory.StartNew(() =>
				{
					ExcelHelper.SimpleExportExcel(DataHelper.EntityToDataTableFilterDesc(exportEntities, "日志监控"), savePath);
				});
				SYCMessageBox.Show("导出成功");
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error($"日志监控导出失败，{ex}");
			SYCMessageBox.Show("导出失败，" + ex.Message);
		}
	}

	public void TreeNodeChecked(global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI)
	{
		_gatewayAPI = gatewayAPI;
		IsAutoRefresh = true;
	}

	public void GetControlDatas(global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI)
	{
		if (gatewayAPI == null)
		{
			return;
		}
		List<LogModel> listFilters = new List<LogModel>();
		try
		{
			Task.Run(() =>
			{
				listFilters = gatewayAPI.GetInfoLogs()?.logs;
				_all.AddRange(listFilters);
				if (_all.Count - MaxCount > 0)
				{
					for (int i = 0; i < _all.Count - MaxCount; i++)
					{
						_all.RemoveAt(0);
					}
				}
			}).ContinueWith((Task t) =>
			{
				Execute.OnUIThreadAsync(() =>
				{
					DataItems.AddRange(listFilters);
					int num = DataItems.Count - MaxCount;
					if (num > 0)
					{
						for (int i = 0; i < num; i++)
						{
							DataItems.RemoveAt(0);
						}
					}
					ScrollToBottom();
					IsBusy = false;
				});
			});
		}
		catch (Exception arg)
		{
			SYCLog.Error($"[Log Monitor] RefreshValues error: {arg}");
			IsBusy = false;
		}
	}

	public void Dispose()
	{
		try
		{
			_refreshFlag = false;
			_refreshThread?.Abort();
		}
		finally
		{
			_refreshThread = null;
		}
		base.OnClose();
	}

	public void Clear()
	{
		DataItems.Clear();
		ListTreeItemExtends.Clear();
		_all.Clear();
		SIOTName = "";
	}

	public void TreeNodeCheckedAll()
	{
		List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> listTreeItemExtends = DebugViewModel.GetCheckedGateway();
		Execute.OnUIThread(() =>
		{
			List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> list = listTreeItemExtends;
			if (list != null && list.Count > 0)
			{
				Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> tuple = listTreeItemExtends.FirstOrDefault((Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> p) =>
				{
					Guid iD = p.Item2.ID;
					Guid? guid = SelectedTreeItemExtend?.Item2?.ID;
					return iD == guid;
				});
				if (tuple != null)
				{
					foreach (Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> item in ListTreeItemExtends.ToList())
					{
						if (item != selectedTreeItemExtend)
						{
							ListTreeItemExtends.Remove(item);
						}
					}
					listTreeItemExtends.Remove(tuple);
				}
				ListTreeItemExtends.AddRange(listTreeItemExtends);
				ObservableCollection<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> listTreeItemExtends2 = ListTreeItemExtends;
				if (listTreeItemExtends2 != null && listTreeItemExtends2.Count > 0 && SelectedTreeItemExtend == null)
				{
					SelectedTreeItemExtend = ListTreeItemExtends.FirstOrDefault();
				}
			}
			else
			{
				ListTreeItemExtends.Clear();
			}
		});
	}

	public void DataGridLoaded(object sender, RoutedEventArgs e)
	{
		_dataGrid = sender as DataGrid;
		ScrollToBottom();
	}

	private void ScrollToBottom()
	{
		if (_dataGrid != null && _dataGrid.HasItems && VisualTreeHelper.GetChild(_dataGrid, 0) is Decorator { Child: ScrollViewer child })
		{
			child.ScrollToBottom();
		}
	}
}
