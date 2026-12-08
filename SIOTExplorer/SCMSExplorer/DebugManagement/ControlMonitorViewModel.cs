using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Prism.Commands;
using SIOTGatewayAPI;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.ExcelHelper;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class ControlMonitorViewModel : AutoScreen, IComponent
{
	private IWindowManager windowManager;

	private IViewManager viewManager;

	private Thread _refreshThread;

	private bool _refreshFlag = true;

	private readonly int maxSleepRange = 2000;

	private DataGrid _dataGrid;

	private int MaxCount = 50000;

	private List<ControlModel> _all = new List<ControlModel>();

	private global::SIOTGatewayAPI.SIOTGatewayAPI _gatewayAPI;

	public bool isAutoRefresh = true;

	private Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> selectedTreeItemExtend;

	private ICommand m_CommandShowDetails;

	private ICommand m_CommandCopyDetails;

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

	public string KeyWord_RequestID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_RequestID");
			}
		}
	}

	public string KeyWord_DeviceName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_DeviceName");
			}
		}
	}

	public string KeyWord_VariableName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_VariableName");
			}
		}
	}

	public bool IsCheckedSingle
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsCheckedSingle");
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
				Controls.Clear();
				Controls.AddRange(_all);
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

	public ObservableCollection<ControlModel> Controls
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Controls");
			}
		}
	}

	public ControlModel SeletedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SeletedItem");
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
				Controls.Clear();
				_all.Clear();
				_gatewayAPI = SelectedTreeItemExtend?.Item1;
			}
		}
	}

	public List<string> RequestTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("RequestTypes");
			}
		}
	}

	public int SeletedType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("SeletedType");
			}
		}
	}

	public ICommand CommandShowDetails
	{
		get
		{
			ICommand obj = m_CommandShowDetails ?? new DelegateCommand<ControlModel>((ControlModel controlModel) =>
			{
				if (controlModel != null)
				{
					MessageDetailsViewModel viewModel = new MessageDetailsViewModel(controlModel.detail);
					StyletEnv.Instance.WindowManager.ShowDialog(viewModel);
				}
			});
			ICommand result = obj;
			m_CommandShowDetails = obj;
			return result;
		}
	}

	public ICommand CommandCopyDetails
	{
		get
		{
			ICommand obj = m_CommandCopyDetails ?? new DelegateCommand<ControlModel>((ControlModel controlModel) =>
			{
				if (controlModel != null)
				{
					Clipboard.SetDataObject(controlModel.detail);
					SYCMessageBox.Show("复制成功");
				}
			});
			ICommand result = obj;
			m_CommandCopyDetails = obj;
			return result;
		}
	}

	public ControlMonitorViewModel(IWindowManager windowManager, IViewManager viewManager)
	{
		KeyWord_RequestID = "";
		KeyWord_DeviceName = "";
		KeyWord_VariableName = "";
		IsCheckedSingle = true;
		Controls = new ObservableCollection<ControlModel>();
		SeletedItem = new ControlModel();
		ListTreeItemExtends = new ObservableCollection<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>>();
		RequestTypes = new List<string> { "读设备状态", "读变量", "写变量" };
		this.windowManager = windowManager;
		this.viewManager = viewManager;
		_refreshThread = new Thread(RefreshThreadProccess);
		_refreshThread.IsBackground = true;
		_refreshThread?.Start();
		if (int.TryParse(ConfigurationManagerHelper.Read("DebugMessageTimeRange"), out var result))
		{
			maxSleepRange = Math.Max(500, result);
		}
	}

	private void RefreshThreadProccess()
	{
		while (_refreshFlag)
		{
			try
			{
				if (IsAutoRefresh && DebugViewModel.SelectedPageStatic == CurrentPageIndex && !IsBusy)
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
		Controls.Clear();
		Controls.AddRange(_all.Where((ControlModel p) => p.requestId.Contains(KeyWord_RequestID) && p.requestType == SeletedType && p.variables.Contains(KeyWord_VariableName) && p.devices.Contains(KeyWord_DeviceName)));
	}

	public async void ExportClicked()
	{
		if (Controls.Count == 0)
		{
			return;
		}
		try
		{
			string savePath = FileHelper.SaveFileDialog("File|*.xls");
			if (!string.IsNullOrEmpty(savePath))
			{
				List<ControlModel> exportEntities = Controls.ToList();
				await Task.Factory.StartNew(() =>
				{
					ExcelHelper.SimpleExportExcel(DataHelper.EntityToDataTableFilterDesc(exportEntities, "控制监控"), savePath);
				});
				SYCMessageBox.Show("导出成功");
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error($"控制监控导出失败，{ex}");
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
		List<ControlModel> listFilters = new List<ControlModel>();
		try
		{
			IsBusy = true;
			Task.Run(() =>
			{
				listFilters = gatewayAPI.GetControlMonitorDatas()?.control;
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
					Controls.AddRange(listFilters);
					int num = Controls.Count - MaxCount;
					if (num > 0)
					{
						for (int i = 0; i < num; i++)
						{
							Controls.RemoveAt(0);
						}
					}
					ScrollToBottom();
					IsBusy = false;
				});
			});
		}
		catch (Exception arg)
		{
			SYCLog.Error($"[Control Monitor] RefreshValues error: {arg}");
			IsBusy = false;
		}
	}

	public void DataGridLoaded(object sender, RoutedEventArgs e)
	{
		_dataGrid = sender as DataGrid;
		ScrollToBottom();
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
		_all.Clear();
		Controls.Clear();
		SIOTName = "";
		ListTreeItemExtends.Clear();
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

	private void ScrollToBottom()
	{
		if (_dataGrid != null && _dataGrid.HasItems && VisualTreeHelper.GetChild(_dataGrid, 0) is Decorator { Child: ScrollViewer child })
		{
			child.ScrollToBottom();
		}
	}
}
