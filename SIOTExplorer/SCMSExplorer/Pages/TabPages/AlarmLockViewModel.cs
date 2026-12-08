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
using System.Windows.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class AlarmLockViewModel : Screen, IHandle<UpdateTabPages>, IHandle
{
	private Guid _siotId;

	private Guid _systemVariableGroupId;

	public DataGrid DataGrid;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public AlarmLockContext CurrentDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentDataItem");
			}
		}
	}

	public ObservableCollection<AlarmLockContext> DataItems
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

	public ObservableCollection<ComboBoxItem<int>> EnableTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("EnableTypeList");
			}
		}
	}

	public ObservableCollection<ComboBoxItem<int>> WriteTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("WriteTypeList");
			}
		}
	}

	public ObservableCollection<ComboBoxItem<int>> PeriodTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PeriodTypeList");
			}
		}
	}

	public AlarmLockViewModel(IWindowManager argWindowManager, IViewManager argViewManager, Guid siotId, Guid systemVariableGroupId)
	{
		DataItems = new ObservableCollection<AlarmLockContext>();
		EnableTypeList = new ObservableCollection<ComboBoxItem<int>>
		{
			new ComboBoxItem<int>
			{
				Text = "否",
				Value = 0
			},
			new ComboBoxItem<int>
			{
				Text = "是",
				Value = 1
			}
		};
		WriteTypeList = new ObservableCollection<ComboBoxItem<int>>
		{
			new ComboBoxItem<int>
			{
				Text = "数值",
				Value = 0
			},
			new ComboBoxItem<int>
			{
				Text = "变量",
				Value = 1
			}
		};
		PeriodTypeList = new ObservableCollection<ComboBoxItem<int>>
		{
			new ComboBoxItem<int>
			{
				Text = "30秒",
				Value = 30
			},
			new ComboBoxItem<int>
			{
				Text = "60秒",
				Value = 60
			}
		};
		_siotId = siotId;
		_systemVariableGroupId = systemVariableGroupId;
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		StyletEnv.Instance.EventAggregator.Subscribe(this, GatewayManageViewModel.MessageChannelId);
		RefreshDataGridFromDB();
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	public void Add()
	{
		DataGridCommitEdit();
		StartEdited();
		AddDefaultItem();
		DataGridCommitEdit();
	}

	public void Delete()
	{
		if (CurrentDataItem == null)
		{
			SYCMessageBox.Show("请选择要删除的心跳事件");
			return;
		}
		IList items = DataGrid.SelectedItems;
		List<Guid> ids = new List<Guid>();
		_ = items.Count;
		Task.Factory.StartNew(() =>
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				ObservableCollection<AlarmLockContext> observableCollection = new ObservableCollection<AlarmLockContext>();
				observableCollection.AddRange(DataItems);
				for (int num = items.Count - 1; num >= 0; num--)
				{
					if (items[num] is AlarmLockContext alarmLockContext)
					{
						ids.Add(alarmLockContext.ID);
						observableCollection.Remove(alarmLockContext);
					}
					DoEvents();
				}
				DataItems = observableCollection;
				DoEvents();
			});
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				List<ScmsAlarmLock> source = nodeDbContext.ScmsAlarmLocks.ToList();
				List<ScmsAlarmLock> list = new List<ScmsAlarmLock>();
				foreach (Guid id in ids)
				{
					ScmsAlarmLock scmsAlarmLock = source.SingleOrDefault((ScmsAlarmLock l) => l.Id == id);
					if (scmsAlarmLock != null)
					{
						list.Add(scmsAlarmLock);
					}
				}
				nodeDbContext.ScmsAlarmLocks.RemoveRange(list);
				nodeDbContext.SaveChanges();
			}
			Application.Current.Dispatcher.Invoke(() =>
			{
				int num = 1;
				foreach (AlarmLockContext dataItem in DataItems)
				{
					dataItem.Number = num;
					num++;
				}
				RefreshTextDataGrid();
				FinishEdited();
			});
			SYCMessageBox.Show("删除成功");
		});
	}

	public void Save()
	{
		if (DataItems.Count == 0)
		{
			return;
		}
		if ((from p in DataItems
			where !string.IsNullOrWhiteSpace(p.HeartbeatEvent)
			group p by p.HeartbeatEvent.Trim()).Any((IGrouping<string, AlarmLockContext> p) => p.Count() > 1))
		{
			SYCMessageBox.Show("心跳事件名称不能重复");
			return;
		}
		_ = DataItems.Count;
		Task.Factory.StartNew(() =>
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
			scmsVariable[] ioVars = nodeDbContext.scmsVariable.AsNoTracking().ToArray();
			scmsInnerVariable[] innerVars = nodeDbContext.scmsInnerVariable.AsNoTracking().ToArray();
			new List<AlarmLockContext>();
			foreach (AlarmLockContext item2 in DataItems.ToList())
			{
				if (!item2.ValidityCheck(ioVars, innerVars, out var msg))
				{
					SYCMessageBox.Show($"表格第<{item2.Number}>行{msg}");
					return;
				}
			}
			List<ScmsAlarmLock> source = nodeDbContext.ScmsAlarmLocks.ToList();
			List<ScmsAlarmLock> list = new List<ScmsAlarmLock>();
			long num = WholeImportHelper.GetTimeStamp();
			foreach (AlarmLockContext item in DataItems)
			{
				ScmsAlarmLock scmsAlarmLock = source.SingleOrDefault((ScmsAlarmLock l) => l.Id == item.ID);
				if (scmsAlarmLock != null)
				{
					scmsAlarmLock.Number = item.Number;
					scmsAlarmLock.HeartEvent = item.HeartbeatEvent;
					scmsAlarmLock.IsEnable = item.IsEnable.Value;
					scmsAlarmLock.HeartBeatVar = item.HeartbeatVariable;
					scmsAlarmLock.WriteType = item.WriteType.Value;
					scmsAlarmLock.WriteValue = item.WriteValue;
					scmsAlarmLock.HeartPeriod = int.Parse(item.HeartbeatPeriod);
					scmsAlarmLock.StopCondition = item.StopCondition;
				}
				else
				{
					list.Add(new ScmsAlarmLock
					{
						Id = item.ID,
						Number = item.Number,
						HeartEvent = item.HeartbeatEvent,
						IsEnable = item.IsEnable.Value,
						HeartBeatVar = item.HeartbeatVariable,
						WriteType = item.WriteType.Value,
						WriteValue = item.WriteValue,
						HeartPeriod = int.Parse(item.HeartbeatPeriod),
						StopCondition = item.StopCondition,
						AddTime = num
					});
					num++;
				}
			}
			try
			{
				nodeDbContext.ScmsAlarmLocks.AddRange(list);
				nodeDbContext.SaveChanges();
				Application.Current.Dispatcher.Invoke(() =>
				{
					RefreshDataGridFromDB();
					FinishEdited();
				});
				SYCMessageBox.Show("保存成功！");
			}
			catch (Exception exception)
			{
				SYCMessageBox.Show("保存失败！");
				SYCLog.Error("保存失败", exception);
			}
		});
	}

	public void SelectToHeartbeatVariable()
	{
		DataGridCommitEdit();
		if (CurrentDataItem != null)
		{
			StartEdited();
			string text = SelectVariable();
			if (!string.IsNullOrWhiteSpace(text))
			{
				CurrentDataItem.HeartbeatVariable = text;
				RefreshTextDataGrid();
			}
		}
	}

	public void SelectToWriteValue()
	{
		DataGridCommitEdit();
		if (CurrentDataItem != null)
		{
			StartEdited();
			string text = SelectVariable();
			if (!string.IsNullOrWhiteSpace(text))
			{
				CurrentDataItem.WriteValue = text;
				RefreshTextDataGrid();
			}
		}
	}

	public string SelectVariable()
	{
		List<string> list = new List<string>();
		list.AddRange(ProtocolDataType.GetBoolDataType());
		list.AddRange(ProtocolDataType.GetNmericalDataType());
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(list, _siotId, _systemVariableGroupId);
		bool? flag = WindowManager.ShowDialog(commonVariableChoseViewModel);
		if (flag.HasValue && flag.Value)
		{
			return commonVariableChoseViewModel.SelectedItems[0].VariableName;
		}
		return null;
	}

	public void SelectCondition()
	{
		DataGridCommitEdit();
		if (CurrentDataItem == null)
		{
			return;
		}
		StartEdited();
		ConditionalSetting conditionalSetting = null;
		JsonSerializerSettings settings = new JsonSerializerSettings
		{
			Formatting = Formatting.None,
			ContractResolver = new CamelCasePropertyNamesContractResolver()
		};
		if (!string.IsNullOrWhiteSpace(CurrentDataItem.StopCondition))
		{
			conditionalSetting = JsonConvert.DeserializeObject<ConditionalSetting>(CurrentDataItem.StopCondition, settings);
		}
		ConditionSettingViewModel conditionSettingViewModel = new ConditionSettingViewModel(_siotId, conditionalSetting);
		bool? flag = WindowManager.ShowDialog(conditionSettingViewModel);
		if (flag.HasValue && flag.Value)
		{
			if (conditionSettingViewModel.Result.Group.Count == 0)
			{
				CurrentDataItem.StopCondition = null;
				CurrentDataItem.StopConditionDisplay = string.Empty;
			}
			else
			{
				string stopCondition = JsonConvert.SerializeObject(conditionSettingViewModel.Result, settings);
				CurrentDataItem.StopCondition = stopCondition;
				CurrentDataItem.StopConditionDisplay = "已配置";
			}
			RefreshTextDataGrid();
		}
	}

	public void DataGridCommitEdit()
	{
		if (DataGrid != null)
		{
			DataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void DataGridNumber_Ascending()
	{
		IOrderedEnumerable<AlarmLockContext> collection = from u in DataItems.ToList()
			orderby u.Number
			select u;
		DataItems = new ObservableCollection<AlarmLockContext>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<AlarmLockContext> collection = from u in DataItems.ToList()
			orderby u.Number descending
			select u;
		DataItems = new ObservableCollection<AlarmLockContext>(collection);
	}

	public int GetListMaxNumber()
	{
		if (DataItems == null)
		{
			return 0;
		}
		if (DataItems.Count == 0)
		{
			return 0;
		}
		return DataItems.Max((AlarmLockContext l) => l.Number);
	}

	public void AddDefaultItem()
	{
		if (DataItems != null)
		{
			int listMaxNumber = GetListMaxNumber();
			DataItems.Add(new AlarmLockContext
			{
				ID = Guid.NewGuid(),
				HeartbeatPeriod = "30",
				IsEnable = EnableTypeList[1],
				WriteType = WriteTypeList[0],
				Number = listMaxNumber + 1
			});
		}
	}

	public List<AlarmLockContext> GetAlarmLockData()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		return (from p in nodeDbContext.ScmsAlarmLocks.AsNoTracking().ToArray()
			orderby p.Number
			select GetContextFromEntity(p)).ToList();
	}

	public AlarmLockContext GetContextFromEntity(ScmsAlarmLock entity)
	{
		return new AlarmLockContext
		{
			ID = entity.Id,
			Number = entity.Number,
			HeartbeatVariable = entity.HeartBeatVar,
			HeartbeatEvent = entity.HeartEvent,
			HeartbeatPeriod = entity.HeartPeriod.ToString(),
			IsEnable = EnableTypeList.FirstOrDefault((ComboBoxItem<int> p) => p.Value == entity.IsEnable),
			WriteType = WriteTypeList.FirstOrDefault((ComboBoxItem<int> p) => p.Value == entity.WriteType),
			WriteValue = entity.WriteValue,
			StopCondition = entity.StopCondition,
			StopConditionDisplay = ((!string.IsNullOrEmpty(entity.StopCondition)) ? "已配置" : string.Empty)
		};
	}

	public void RefreshDataGrid(List<AlarmLockContext> list)
	{
		DataItems = new ObservableCollection<AlarmLockContext>(list);
	}

	public void RefreshDataGridFromDB()
	{
		List<AlarmLockContext> alarmLockData = GetAlarmLockData();
		RefreshDataGrid(alarmLockData);
	}

	public void RefreshTextDataGrid()
	{
		if (DataGrid != null)
		{
			DataGridCommitEdit();
			DataGrid.Items.Refresh();
		}
	}

	public void SetMainMenuItemUp(object sender, MouseButtonEventArgs e)
	{
		DataGridCommitEdit();
		if (sender is Button { DataContext: AlarmLockContext dataContext })
		{
			CurrentDataItem = dataContext;
			int num = DataItems.IndexOf(CurrentDataItem);
			if (DataItems != null && num > 0)
			{
				AlarmLockContext alarmLockContext = DataItems[num - 1];
				int number = alarmLockContext.Number;
				alarmLockContext.Number = CurrentDataItem.Number;
				CurrentDataItem.Number = number;
				DataItems.Remove(alarmLockContext);
				DataItems.Insert(num, alarmLockContext);
				RefreshTextDataGrid();
			}
		}
	}

	public void SetMainMenuItemDown(object sender, MouseButtonEventArgs e)
	{
		DataGridCommitEdit();
		if (sender is Button { DataContext: AlarmLockContext dataContext })
		{
			CurrentDataItem = dataContext;
			int num = DataItems.IndexOf(CurrentDataItem);
			if (DataItems != null && num < DataItems.Count - 1)
			{
				AlarmLockContext alarmLockContext = DataItems[num + 1];
				int number = alarmLockContext.Number;
				alarmLockContext.Number = CurrentDataItem.Number;
				CurrentDataItem.Number = number;
				DataItems.Remove(alarmLockContext);
				DataItems.Insert(num, alarmLockContext);
				RefreshTextDataGrid();
			}
		}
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

	public void Handle(UpdateTabPages message)
	{
		if (message.Mark == GatewayManageViewModel.Mark_DownGatewayConfig && message.Value is Guid guid && guid == _siotId)
		{
			Execute.OnUIThread(() =>
			{
				RefreshDataGridFromDB();
			});
		}
	}
}
