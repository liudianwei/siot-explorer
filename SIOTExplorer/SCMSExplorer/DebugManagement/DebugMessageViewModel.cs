using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using Newtonsoft.Json;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class DebugMessageViewModel : Screen, IComponent
{
	private readonly string AllTagTypeConst = "不限";

	private readonly int maxSleepRange = 2000;

	private DataGrid _dataGrid;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private bool onlyShowErrorMessages;

	private string seletedProtocolType;

	private Thread _refreshThread;

	private bool _refreshFlag = true;

	private List<DebugMessage> _allDataItems = new List<DebugMessage>();

	private bool _isManualLoad;

	public bool IsBusy
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsBusy");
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

	public ObservableCollection<DebugMessage> DataItems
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

	public DebugMessage SeletedItem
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

	public ObservableCollection<string> ProtocolTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ProtocolTypes");
			}
		}
	}

	public string SeletedProtocolType
	{
		get
		{
			return seletedProtocolType;
		}
		set
		{
			if (!string.Equals(seletedProtocolType, value, StringComparison.Ordinal))
			{
				seletedProtocolType = value;
				OnPropertyChanged("SeletedProtocolType");
				if (IsAutoRefresh == false)
				{
					FilterProtocolType();
				}
			}
		}
	}

	public bool? IsAutoRefresh
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("IsAutoRefresh");
			}
		}
	}

	public bool OnlyShowErrorMessages
	{
		get
		{
			return onlyShowErrorMessages;
		}
		set
		{
			if (onlyShowErrorMessages != value)
			{
				onlyShowErrorMessages = value;
				OnPropertyChanged("OnlyShowErrorMessages");
				if (IsAutoRefresh == false)
				{
					FilterErrorMessages();
				}
			}
		}
	}

	public DebugMessageViewModel(IWindowManager windowManager, IViewManager viewManager)
	{
		CurrentPageIndex = 1;
		DataItems = new ObservableCollection<DebugMessage>();
		SeletedItem = new DebugMessage();
		ProtocolTypes = new ObservableCollection<string>();
		WindowManager = windowManager;
		ViewManager = viewManager;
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
				if (IsAutoRefresh == true || _isManualLoad)
				{
					_isManualLoad = false;
					if (DebugViewModel.SelectedPageStatic == CurrentPageIndex && !IsBusy)
					{
						InitDebugMessages();
					}
				}
			}
			catch (Exception arg)
			{
				SYCLog.Error($"RefreshThreadProccess error: {arg}");
			}
			finally
			{
				Thread.Sleep(maxSleepRange);
			}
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

	public void DataGridLoaded(object sender, RoutedEventArgs e)
	{
		_dataGrid = sender as DataGrid;
		ScrollToBottom();
	}

	public void VisibleChanged()
	{
		if (View.IsVisible)
		{
			IsAutoRefresh = IsAutoRefresh ?? true;
		}
		else if (IsAutoRefresh == true)
		{
			IsAutoRefresh = null;
		}
	}

	public void ClearClicked()
	{
		if (IsAutoRefresh == true)
		{
			SYCMessageBox.Show("请先取消自动滚屏");
			return;
		}
		_allDataItems.Clear();
		DataItems.Clear();
	}

	public void ExportClicked()
	{
		if (IsAutoRefresh == true)
		{
			SYCMessageBox.Show("请先取消自动滚屏");
			return;
		}
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.RestoreDirectory = true;
			saveFileDialog.Filter = "Packet Data File|*.pkt";
			if (saveFileDialog.ShowDialog() == true)
			{
				string contents = JsonConvert.SerializeObject(DataItems);
				File.WriteAllText(saveFileDialog.FileName, contents);
				SYCMessageBox.Show("保存成功！");
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error($"Export message error - {ex}");
			SYCMessageBox.Show("保存失败！" + ex.Message);
		}
	}

	public void InitDebugMessages()
	{
		IsBusy = true;
		IEnumerable<DebugMessage> listFilters = null;
		new List<string>();
		try
		{
			List<DebugMessage> checkedDevicesDatas = DebugViewModel.GetCheckedDevicesDatas(ExcuteGetDebugMessages);
			listFilters = (from l in checkedDevicesDatas
				where Predicate(l)
				orderby l.time
				select l).Take(500);
			if (OnlyShowErrorMessages)
			{
				listFilters = listFilters.Where((DebugMessage p) => p.errorCode != 0);
			}
			listFilters.ToList().ForEach((DebugMessage l) =>
			{
				l.stringTime = TimeStampHelper.TimeStampToDateTime(l.time).ToString(DebugViewModel.DateTimeStringFormat);
			});
		}
		catch (Exception arg)
		{
			SYCLog.Error($"SearchClicked error: {arg}");
		}
		finally
		{
			Execute.OnUIThreadAsync(() =>
			{
				DataItems.Clear();
				_allDataItems.Clear();
				if (listFilters != null)
				{
					_allDataItems.AddRange(listFilters);
					DataItems.AddRange(listFilters);
					SeletedItem = DataItems.LastOrDefault();
					ScrollToBottom();
				}
				IsBusy = false;
			});
		}
	}

	public void TreeNodeCheckedAll()
	{
		_isManualLoad = true;
	}

	public void Clear()
	{
		DataItems.Clear();
	}

	private void GetDataTypes()
	{
		ProtocolTypes.Add(AllTagTypeConst);
		SeletedProtocolType = ProtocolTypes.FirstOrDefault();
	}

	private void FilterErrorMessages()
	{
		if (OnlyShowErrorMessages)
		{
			IEnumerable<DebugMessage> items = _allDataItems.Where((DebugMessage p) => p.errorCode != 0);
			DataItems.Clear();
			DataItems.AddRange(items);
		}
	}

	private void FilterProtocolType()
	{
		IEnumerable<DebugMessage> items = _allDataItems.Where((DebugMessage p) => Predicate(p));
		DataItems.Clear();
		DataItems.AddRange(items);
	}

	private bool Predicate(DebugMessage p)
	{
		return true;
	}

	private List<DebugMessage> ExcuteGetDebugMessages(string siotName, global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI, List<string> devices)
	{
		List<DebugMessage> list = new List<DebugMessage>();
		try
		{
			ResponseDebugMessages debugMessages = gatewayAPI.GetDebugMessages(devices);
			if (debugMessages.devices != null)
			{
				foreach (KeyValuePair<string, List<DebugMessage>> device in debugMessages.devices)
				{
					device.Value.ForEach((DebugMessage l) =>
					{
						l.deviceName = (string.IsNullOrEmpty(l.deviceName) ? siotName : (siotName + "-" + l.deviceName));
					});
					list.AddRange(device.Value);
				}
			}
		}
		catch (Exception arg)
		{
			SYCLog.Error($"ExcuteGetDebugMessages error: {arg}");
		}
		return list;
	}

	private void ScrollToBottom()
	{
		if (DebugViewModel.SelectedPageStatic == CurrentPageIndex && _dataGrid != null && _dataGrid.HasItems && VisualTreeHelper.GetChild(_dataGrid, 0) is Decorator { Child: ScrollViewer child })
		{
			child.ScrollToBottom();
		}
	}
}
