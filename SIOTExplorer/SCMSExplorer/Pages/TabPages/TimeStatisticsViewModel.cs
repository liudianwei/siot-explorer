using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using SCMSDataBase;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class TimeStatisticsViewModel : Screen, IHandle<UpdateTabPages>, IHandle
{
	private IWindowManager windowManager;

	private IViewManager viewManager;

	private IEventAggregator eventAggregator;

	private DataGrid dataGrid;

	private Grid animationGrid;

	private Guid arrayId;

	private string arrayName;

	private string updateMsg = "UpdateInnerVariable";

	private int falg_name;

	public TimeStatisticsDataItem SelectedDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedDataItem");
			}
		}
	}

	public ObservableCollection<TimeStatisticsDataItem> DataItems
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

	public List<string> TriggerConditions { get; }

	public List<string> StatisticTypes { get; }

	public List<string> RecordTypes { get; }

	public List<string> Digits { get; }

	public Visibility AnimationVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AnimationVisibility");
			}
		}
	}

	public string AnimationTips
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("AnimationTips");
			}
		}
	}

	public TimeStatisticsViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, Guid argArrayID, string argArrayName)
	{
		DataItems = new ObservableCollection<TimeStatisticsDataItem>();
		TriggerConditions = new List<string> { "信号为True时", "信号为False时" };
		StatisticTypes = new List<string> { "小时", "日", "周", "月", "季", "年" };
		RecordTypes = new List<string> { "分钟", "小时" };
		Digits = new List<string> { "0", "1", "2", "3", "4" };
		AnimationVisibility = Visibility.Collapsed;
		windowManager = argWindowManager;
		viewManager = argViewManager;
		eventAggregator = argEventAggregator;
		argEventAggregator.Subscribe(this);
		arrayId = argArrayID;
		arrayName = argArrayName;
		RefreshSheetSource();
	}

	public void Handle(UpdateTabPages argMessage)
	{
		if (argMessage != null && argMessage.Mark == updateMsg)
		{
			RefreshSheetSource();
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
	}

	public void AnimationGrid_Loaded(object sender, RoutedEventArgs e)
	{
		animationGrid = sender as Grid;
	}

	public void Add()
	{
		StartEdited();
		AddDefaultDataItems();
	}

	public void Delete()
	{
	}

	public void Save()
	{
	}

	public void Input()
	{
	}

	public void Output()
	{
	}

	public void Reset()
	{
		if (SelectedDataItem == null)
		{
			SYCMessageBox.Show("请选择要归档清零的变量");
			return;
		}
		IList selectedItems = dataGrid.SelectedItems;
		if (SYCMessageBox.Show($"将要对选中的{selectedItems.Count}个变量进行归档清零操作，变量数据将从零开始累计，被清零的数据无法恢复，是否继续", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
		{
			return;
		}
		AnimationVisibility = Visibility.Visible;
		Storyboard storyboard = animationGrid.Resources["Storyboard_Loaded"] as Storyboard;
		animationGrid.BeginStoryboard(storyboard);
		Task.Factory.StartNew(() =>
		{
			using (new ScmsDbContext())
			{
				storyboard.Stop();
			}
			AnimationVisibility = Visibility.Collapsed;
			SYCMessageBox.Show("归档清零完成");
		});
	}

	public void EditDataArchive()
	{
	}

	public void SelectVariable()
	{
		DataGridCommitEdit();
		if (SelectedDataItem != null)
		{
			StartEdited();
			List<string> list = new List<string>();
			list.AddRange(ProtocolDataType.GetBoolDataType());
			list.AddRange(ProtocolDataType.GetNmericalDataType());
			CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(list, argCanSelectInnerVariable: true, argCanSelectVariable: true, argCanSelectSystemVariable: true, argCanSelectTimeStatistics: false);
			if (windowManager.ShowDialog(commonVariableChoseViewModel) == true)
			{
				SelectedDataItem.TriggerSignal = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			}
		}
	}

	public void PreviewGotKeyboardFocus_Name(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_name = 0;
	}

	public void PreviewLostKeyboardFocus_Name(object sender, KeyboardFocusChangedEventArgs e)
	{
	}

	public void DataGridNumber_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Number
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Number descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Name
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Name descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridDescription_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Describe
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridDescription_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Describe descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.DataType
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.DataType descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridTriggerSignal_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.TriggerSignal
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridTriggerSignal_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.TriggerSignal descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridTriggerCondition_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.TriggerCondition
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridTriggerCondition_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.TriggerCondition descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridRecordType_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.RecordType
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridRecordType_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.RecordType descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridStatisticType_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.StatisticType
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridStatisticType_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.StatisticType descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridDigit_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Digit
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridDigit_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.Digit descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridArchive_Ascending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.DataArchive
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void DataGridArchive_Descending()
	{
		IOrderedEnumerable<TimeStatisticsDataItem> collection = from u in DataItems.ToList()
			orderby u.DataArchive descending
			select u;
		DataItems = new ObservableCollection<TimeStatisticsDataItem>(collection);
	}

	public void RefreshSheetSource()
	{
		DataItems.Clear();
	}

	public int GetDataItemsMaxNO()
	{
		if (DataItems == null)
		{
			return 0;
		}
		if (DataItems.Count == 0)
		{
			return 0;
		}
		return DataItems.Max((TimeStatisticsDataItem l) => l.Number);
	}

	public void DataGridCommitEdit()
	{
		if (dataGrid != null)
		{
			dataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	private void AddDefaultDataItems()
	{
	}

	public void DoEvents()
	{
		DispatcherFrame dispatcherFrame = new DispatcherFrame();
		Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (DispatcherOperationCallback)((object f) =>
		{
			((DispatcherFrame)f).Continue = false;
			return (object)null;
		}), dispatcherFrame);
		Dispatcher.PushFrame(dispatcherFrame);
	}

	private void SendMessageToSystemVariableTab()
	{
		if (eventAggregator != null)
		{
			eventAggregator.Publish(new UpdateTabPages
			{
				Mark = "UpdateSystemVariable"
			});
		}
	}

	private void StopAnimation(Storyboard storyboard)
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			storyboard.Stop();
			AnimationVisibility = Visibility.Collapsed;
		});
	}

	private void StartEdited()
	{
		TabItem tabItem = ((FrameworkElement)View).Parent as TabItem;
		string text = tabItem.Tag.ToString();
		if (!text.EndsWith("*"))
		{
			tabItem.Tag = text + "*";
		}
	}

	private void FinishEdited()
	{
		TabItem tabItem = ((FrameworkElement)View).Parent as TabItem;
		string text = tabItem.Tag.ToString();
		if (text.EndsWith("*"))
		{
			tabItem.Tag = text.TrimEnd('*');
		}
	}

	private bool IfEdited()
	{
		return (((FrameworkElement)View).Parent as TabItem).Tag.ToString().EndsWith("*");
	}
}
