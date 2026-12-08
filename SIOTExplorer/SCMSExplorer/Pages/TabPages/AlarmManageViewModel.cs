using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using BaseDataBase;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class AlarmManageViewModel : Screen, IHandle<UpdateTabPages>, IHandle
{
	public DataGrid DataGrid;

	private Grid AnimationGrid;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid ArrayId;

	private string ArrayName;

	private const string AlarmVariableMark = "UpdateAlarmVariable";

	private const string AlarmTypeMark = "UpdateAlarmType";

	public AlarmDataItem CurrentAlarmDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentAlarmDataItem");
			}
		}
	}

	public ObservableCollection<AlarmDataItem> DataItems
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

	public List<string> AlarmTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AlarmTypeList");
			}
		}
	}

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

	public AlarmManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, Guid ArrayId, string ArrayName)
	{
		DataItems = new ObservableCollection<AlarmDataItem>();
		AlarmTypeList = new List<string>();
		AnimationVisibility = Visibility.Collapsed;
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		argEventAggregator.Subscribe(this);
		this.ArrayId = ArrayId;
		this.ArrayName = ArrayName;
		RefreshAlarmTypeList();
		RefreshDataGridFromDB();
	}

	public void Handle(UpdateTabPages argMessage)
	{
		if (argMessage == null)
		{
			return;
		}
		if (argMessage.Mark == "UpdateAlarmType")
		{
			ObservableCollection<AlarmDataItem> observableCollection = CopyHelper.DeepCopyByBin(new ObservableCollection<AlarmDataItem>(DataItems));
			if (argMessage.Value is ChangeAlarmType changeAlarmType)
			{
				if (changeAlarmType.ModifyList.Count > 0)
				{
					using BaseDbContext baseDbContext = new BaseDbContext();
					DbSet<scmsAlarmType> source = baseDbContext.scmsAlarmType;
					int num = 0;
					foreach (AlarmDataItem item2 in observableCollection)
					{
						foreach (scmsAlarmType changeitem in changeAlarmType.ModifyList)
						{
							if (num == 0)
							{
								List<scmsAlarm> list = baseDbContext.scmsAlarm.Where((scmsAlarm l) => l.aType == changeitem.tName).ToList();
								scmsAlarmType scmsAlarmType2 = source.SingleOrDefault((scmsAlarmType l) => l.tId == changeitem.tId);
								foreach (scmsAlarm item3 in list)
								{
									item3.aType = scmsAlarmType2.tName;
								}
								baseDbContext.SaveChanges();
							}
							if (item2.AlarmType == changeitem.tName)
							{
								scmsAlarmType scmsAlarmType3 = source.SingleOrDefault((scmsAlarmType l) => l.tId == changeitem.tId);
								item2.AlarmType = scmsAlarmType3.tName;
								break;
							}
						}
						num = 1;
					}
				}
				if (changeAlarmType.DeleteList.Count > 0)
				{
					RefreshAlarmTypeList();
					using BaseDbContext baseDbContext2 = new BaseDbContext();
					scmsAlarmType scmsAlarmType4 = baseDbContext2.scmsAlarmType.FirstOrDefault();
					if (scmsAlarmType4 != null)
					{
						DbSet<scmsAlarm> source2 = baseDbContext2.scmsAlarm;
						if (AlarmTypeList != null && AlarmTypeList.Count > 0)
						{
							foreach (AlarmDataItem item4 in observableCollection)
							{
								if (!AlarmTypeList.Contains(item4.AlarmType))
								{
									item4.AlarmType = scmsAlarmType4.tName;
								}
							}
						}
						foreach (scmsAlarmType item in changeAlarmType.DeleteList)
						{
							foreach (scmsAlarm item5 in source2.Where((scmsAlarm l) => l.aType == item.tName).ToList())
							{
								item5.aType = scmsAlarmType4.tName;
							}
						}
						baseDbContext2.SaveChanges();
					}
				}
			}
			RefreshAlarmTypeList();
			DataItems = observableCollection;
			RefreshTextDataGrid();
		}
		else if (argMessage.Mark == "UpdateAlarmVariable")
		{
			RefreshAlarmTypeList();
			RefreshDataGridFromDB();
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	public void AnimationGrid_Loaded(object sender, RoutedEventArgs e)
	{
		AnimationGrid = sender as Grid;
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
		if (CurrentAlarmDataItem == null)
		{
			SYCMessageBox.Show("请选择要删除的报警变量！");
			return;
		}
		AnimationVisibility = Visibility.Visible;
		Storyboard storyboard = AnimationGrid.Resources["Storyboard_Loaded"] as Storyboard;
		AnimationGrid.BeginStoryboard(storyboard);
		IList items = DataGrid.SelectedItems;
		List<Guid> ids = new List<Guid>();
		int num = 1;
		int total = items.Count;
		Task.Factory.StartNew(() =>
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				ObservableCollection<AlarmDataItem> observableCollection = new ObservableCollection<AlarmDataItem>();
				observableCollection.AddRange(DataItems);
				for (int num2 = items.Count - 1; num2 >= 0; num2--)
				{
					if (items[num2] is AlarmDataItem alarmDataItem)
					{
						ids.Add(alarmDataItem.ID);
						observableCollection.Remove(alarmDataItem);
					}
					AnimationTips = $"删除{num++}/{total}";
					DoEvents();
				}
				DataItems = observableCollection;
				AnimationTips = "保存中";
				DoEvents();
			});
			using (BaseDbContext baseDbContext = new BaseDbContext())
			{
				List<scmsAlarm> source = baseDbContext.scmsAlarm.ToList();
				List<scmsAlarm> list = new List<scmsAlarm>();
				foreach (Guid id in ids)
				{
					scmsAlarm scmsAlarm2 = source.SingleOrDefault((scmsAlarm l) => l.aId == id);
					if (scmsAlarm2 != null)
					{
						list.Add(scmsAlarm2);
					}
				}
				baseDbContext.scmsAlarm.RemoveRange(list);
				baseDbContext.SaveChanges();
			}
			Application.Current.Dispatcher.Invoke(() =>
			{
				int num2 = 1;
				foreach (AlarmDataItem dataItem in DataItems)
				{
					dataItem.Number = num2;
					num2++;
				}
				RefreshTextDataGrid();
				storyboard.Stop();
				AnimationVisibility = Visibility.Collapsed;
				FinishEdited();
			});
			SYCMessageBox.Show("删除成功");
		});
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

	public void SelectVariable()
	{
		DataGridCommitEdit();
		if (CurrentAlarmDataItem == null)
		{
			return;
		}
		StartEdited();
		List<string> list = new List<string>();
		list.AddRange(ProtocolDataType.GetBoolDataType());
		list.AddRange(ProtocolDataType.GetNmericalDataType());
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(list);
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) != true)
		{
			return;
		}
		CurrentAlarmDataItem.Name = commonVariableChoseViewModel.SelectedItems[0].VariableName;
		CurrentAlarmDataItem.Address = commonVariableChoseViewModel.SelectedItems[0].VariableAddress;
		CurrentAlarmDataItem.DataType = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
		CurrentAlarmDataItem.Desc = commonVariableChoseViewModel.SelectedItems[0].VariableDesc;
		CurrentAlarmDataItem.vId = commonVariableChoseViewModel.SelectedItems[0].VariableID;
		if (CurrentAlarmDataItem.AlarmType == null)
		{
			CurrentAlarmDataItem.AlarmType = ((AlarmTypeList != null && AlarmTypeList.Count > 0) ? AlarmTypeList[0] : null);
		}
		CurrentAlarmDataItem.ConditionList = ConditionHelper.GetConditionList(CurrentAlarmDataItem.DataType);
		if (CurrentAlarmDataItem.ConditionList != null && CurrentAlarmDataItem.ConditionList.Count > 0)
		{
			CurrentAlarmDataItem.Condition = CurrentAlarmDataItem.ConditionList.FirstOrDefault();
		}
		CurrentAlarmDataItem.Limit = ((CurrentAlarmDataItem.DataType == "二进制变量") ? "TRUE" : null);
		CurrentAlarmDataItem.Device = commonVariableChoseViewModel.SelectedItems[0].DeviceName;
		if (commonVariableChoseViewModel.SelectedItems.Count > 1)
		{
			for (int i = 1; i < commonVariableChoseViewModel.SelectedItems.Count; i++)
			{
				string variableDataType = commonVariableChoseViewModel.SelectedItems[i].VariableDataType;
				List<string> conditionList = ConditionHelper.GetConditionList(variableDataType);
				int listMaxNumber = GetListMaxNumber();
				AlarmDataItem alarmDataItem = new AlarmDataItem();
				alarmDataItem.ID = Guid.NewGuid();
				alarmDataItem.Number = listMaxNumber + 1;
				alarmDataItem.vId = commonVariableChoseViewModel.SelectedItems[i].VariableID;
				alarmDataItem.Name = commonVariableChoseViewModel.SelectedItems[i].VariableName;
				alarmDataItem.Address = commonVariableChoseViewModel.SelectedItems[i].VariableAddress;
				alarmDataItem.DataType = commonVariableChoseViewModel.SelectedItems[i].VariableDataType;
				alarmDataItem.Desc = commonVariableChoseViewModel.SelectedItems[i].VariableDesc;
				alarmDataItem.AlarmType = CurrentAlarmDataItem.AlarmType;
				alarmDataItem.ConditionList = conditionList;
				alarmDataItem.Condition = CurrentAlarmDataItem.Condition;
				alarmDataItem.Limit = ((variableDataType == "二进制变量") ? "TRUE" : null);
				alarmDataItem.Text = CurrentAlarmDataItem.Text;
				alarmDataItem.Device = commonVariableChoseViewModel.SelectedItems[i].DeviceName;
				alarmDataItem.Level = CurrentAlarmDataItem.Level;
				alarmDataItem.AlarmType = ((AlarmTypeList != null && AlarmTypeList.Count > 0) ? AlarmTypeList[0] : null);
				DataItems.Add(alarmDataItem);
			}
		}
		RefreshTextDataGrid();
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
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Number
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Number descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Name
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Name descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAddress_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Address
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAddress_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Address descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.DataType
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.DataType descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridDesc_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Desc
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridDesc_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Desc descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmType_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.AlarmType
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmType_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.AlarmType descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridCondition_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Condition
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridCondition_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Condition descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridLimit_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Limit
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridLimit_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Limit descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmText_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Text
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmText_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Text descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmDevice_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Device
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmDevice_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Device descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmLevel_Ascending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Level
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void DataGridAlarmLevel_Descending()
	{
		IOrderedEnumerable<AlarmDataItem> collection = from u in DataItems.ToList()
			orderby u.Level descending
			select u;
		DataItems = new ObservableCollection<AlarmDataItem>(collection);
	}

	public void RefreshAlarmTypeList()
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		AlarmTypeList = (from a in baseDbContext.scmsAlarmType
			select a.tName into l
			orderby l
			select l).ToList();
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
		return DataItems.Max((AlarmDataItem l) => l.Number);
	}

	public void AddDefaultItem()
	{
		if (DataItems != null)
		{
			int listMaxNumber = GetListMaxNumber();
			DataItems.Add(new AlarmDataItem
			{
				ID = Guid.NewGuid(),
				Number = listMaxNumber + 1
			});
		}
	}

	public List<AlarmDataItem> GetAlarmData()
	{
		return null;
	}

	public void RefreshDataGrid(List<AlarmDataItem> list)
	{
		DataItems = new ObservableCollection<AlarmDataItem>(list);
	}

	public void RefreshDataGridFromDB()
	{
		List<AlarmDataItem> alarmData = GetAlarmData();
		RefreshDataGrid(alarmData);
	}

	public void RefreshTextDataGrid()
	{
		if (DataGrid != null)
		{
			DataGridCommitEdit();
			DataGrid.Items.Refresh();
		}
	}

	public List<scmsAlarm> DataConvert()
	{
		List<scmsAlarm> list = new List<scmsAlarm>();
		if (DataItems != null)
		{
			List<scmsAlarm> list2 = DataItems.Select((AlarmDataItem a) => new scmsAlarm
			{
				aId = a.ID,
				vName = a.Name,
				aType = a.AlarmType,
				aLimit = a.Limit,
				aCondition = a.Condition,
				aText = a.Text,
				aLevel = a.Level.ToString(),
				aArrayId = ArrayId,
				aDevice = a.Device,
				aCompareType = 1
			}).ToList();
			if (list2 != null && list2.Count > 0)
			{
				list.AddRange(list2);
			}
		}
		return list;
	}

	public string CheckAlarmDataItem(AlarmDataItem argAlarmDataItem, List<AlarmDataItem> argDataItems, List<GroupAndVName> otherGroups, List<AlarmDataItem> dbDataItems = null)
	{
		if (argAlarmDataItem != null && argDataItems != null)
		{
			string variableName = argAlarmDataItem.Name;
			string dataType = argAlarmDataItem.DataType;
			string alarmType = argAlarmDataItem.AlarmType;
			string limit = argAlarmDataItem.Limit;
			string alarmCondition = argAlarmDataItem.Condition;
			string text = argAlarmDataItem.Text;
			string device = argAlarmDataItem.Device;
			string alarmLevel = argAlarmDataItem.Level.ToString();
			if (string.IsNullOrEmpty(alarmType))
			{
				return $"【报警类别】字段为空！";
			}
			if (AlarmTypeList.FirstOrDefault((string l) => l == alarmType) == null)
			{
				return $"【报警类别】<{alarmType}>不正确，请使用系统存在的报警类别！";
			}
			if (string.IsNullOrEmpty(limit))
			{
				return $"【限值】字段为空！";
			}
			limit = limit.Trim();
			if (string.IsNullOrEmpty(alarmCondition))
			{
				return $"【报警条件】字段为空！";
			}
			alarmCondition = alarmCondition.Trim();
			if (ConditionHelper.GetConditionList(dataType).Count((string l) => l == alarmCondition) == 0)
			{
				return $"【报警条件】<{alarmCondition}>不正确，请使用正确的报警条件！";
			}
			if (string.IsNullOrEmpty(text))
			{
				return $"【报警文本】字段为空！";
			}
			text = text.Trim();
			if (string.IsNullOrEmpty(device))
			{
				return $"【报警设备】字段为空！";
			}
			device = device.Trim();
			if (string.IsNullOrEmpty(alarmLevel))
			{
				return $"【报警级别】字段为空！";
			}
			if (!Enum.TryParse<level1Opt>(alarmLevel, ignoreCase: true, out var _))
			{
				return $"【报警级别】<{alarmLevel}>不正确，请使用正确的报警级别！";
			}
			GroupAndVName groupAndVName = otherGroups.FirstOrDefault((GroupAndVName l) => l.VariableName == variableName);
			if (groupAndVName != null)
			{
				return $"报警组<{groupAndVName.GroupName}>中已存在变量名为<{variableName}>的报警变量，不能在多个报警组中配置同一个报警变量！";
			}
			switch (dataType)
			{
			case "二进制变量":
				if (alarmCondition != "==" && alarmCondition != "!=")
				{
					return $"【变量名】<{variableName}>是【数据类型】<{dataType}>，报警条件只能为等于或不等于！";
				}
				if (limit.ToLower() != "true" && limit.ToLower() != "false")
				{
					return $"【变量名】<{variableName}>是【数据类型】<{dataType}>限值<{limit}>，请输入true或false的限值！";
				}
				if (argDataItems.SingleOrDefault((AlarmDataItem l) => l.Name == variableName) != null)
				{
					return $"【变量】<{variableName}>不能重复配置为报警变量！";
				}
				if (dbDataItems != null && dbDataItems.FirstOrDefault((AlarmDataItem l) => l.Name == variableName) != null)
				{
					return $"【变量】<{variableName}>不能重复配置为报警变量！";
				}
				break;
			case "文本变量8位字符集":
			case "文本变量16位字符集":
			case "日期":
			case "时间":
			case "日期时间":
			case "字符串":
			case "宽字符串":
			case "定时器":
				return $"【变量】<{variableName}>为<{dataType}>，不能配置为报警变量！";
			default:
			{
				double result2 = 0.0;
				if (!double.TryParse(argAlarmDataItem.Limit, out result2))
				{
					return $"【变量】<{variableName}>是【数据类型】<{dataType}>限值<{limit}>，请输入正确的数值！";
				}
				if (alarmCondition == "==" || alarmCondition == "!=")
				{
					if (argDataItems.FirstOrDefault((AlarmDataItem l) => l.Name == variableName) != null)
					{
						return $"【变量】<{variableName}>【报警条件】<{alarmCondition}>不能重复配置为报警变量！";
					}
					if (dbDataItems != null && dbDataItems.FirstOrDefault((AlarmDataItem l) => l.Name == variableName) != null)
					{
						return $"【变量】<{variableName}>【报警条件】<{alarmCondition}>不能重复配置为报警变量！";
					}
					break;
				}
				List<AlarmDataItem> list = argDataItems.Where((AlarmDataItem l) => l.Name == variableName).ToList();
				if (dbDataItems != null)
				{
					List<AlarmDataItem> collection = dbDataItems.Where((AlarmDataItem l) => l.Name == variableName).ToList();
					list.AddRange(collection);
				}
				if (alarmCondition == ">" || alarmCondition == ">=")
				{
					if (alarmLevel == "LL" || alarmLevel == "L")
					{
						return $"【变量】<{variableName}>报警条件为大于或大于等于时，报警等级只能选HH或H！";
					}
					if (argDataItems.SingleOrDefault((AlarmDataItem l) => l.Name == variableName && l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), alarmLevel)) != null)
					{
						return $"【变量】<{variableName}>【报警等级】<{alarmLevel}>不能重复配置为报警变量！";
					}
					if (dbDataItems != null && dbDataItems.SingleOrDefault((AlarmDataItem l) => l.Name == variableName && l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), alarmLevel)) != null)
					{
						return $"【变量】<{variableName}>【报警等级】<{alarmLevel}>不能重复配置为报警变量！";
					}
					if (alarmLevel == "HH")
					{
						AlarmDataItem alarmDataItem = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "H"));
						if (alarmDataItem != null && double.Parse(alarmDataItem.Limit) >= result2)
						{
							return $"【变量】<{variableName}>HH的限值必须大于H的限值";
						}
					}
					else
					{
						AlarmDataItem alarmDataItem2 = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "HH"));
						if (alarmDataItem2 != null && double.Parse(alarmDataItem2.Limit) <= result2)
						{
							return $"【变量】<{variableName}>HH的限值必须大于H的限值";
						}
					}
					AlarmDataItem alarmDataItem3 = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "LL"));
					if (alarmDataItem3 != null && double.Parse(alarmDataItem3.Limit) >= result2)
					{
						return $"【变量】<{variableName}>HH或H的限值必须大于LL或L的限值";
					}
					AlarmDataItem alarmDataItem4 = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "L"));
					if (alarmDataItem4 != null && double.Parse(alarmDataItem4.Limit) >= result2)
					{
						return $"【变量】<{variableName}>HH或H的限值必须大于LL或L的限值";
					}
					break;
				}
				if (alarmLevel == "HH" || alarmLevel == "H")
				{
					return $"【变量】<{variableName}>报警条件为小于或小于等于时，报警等级只能选LL或L！";
				}
				if (argDataItems.SingleOrDefault((AlarmDataItem l) => l.Name == variableName && l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), alarmLevel)) != null)
				{
					return $"【变量】<{variableName}>【报警等级】<{alarmLevel}>不能重复配置为报警变量！";
				}
				if (dbDataItems != null && dbDataItems.SingleOrDefault((AlarmDataItem l) => l.Name == variableName && l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), alarmLevel)) != null)
				{
					return $"【变量】<{variableName}>【报警等级】<{alarmLevel}>不能重复配置为报警变量！";
				}
				if (alarmLevel == "LL")
				{
					AlarmDataItem alarmDataItem5 = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "L"));
					if (alarmDataItem5 != null && double.Parse(alarmDataItem5.Limit) <= result2)
					{
						return $"【变量】<{variableName}>LL的限值必须小于L的限值";
					}
				}
				else
				{
					AlarmDataItem alarmDataItem6 = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "LL"));
					if (alarmDataItem6 != null && double.Parse(alarmDataItem6.Limit) >= result2)
					{
						return $"【变量】<{variableName}>LL的限值必须小于L的限值";
					}
				}
				AlarmDataItem alarmDataItem7 = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "HH"));
				if (alarmDataItem7 != null && double.Parse(alarmDataItem7.Limit) <= result2)
				{
					return $"【变量】<{variableName}>HH或H的限值必须大于LL或L的限值";
				}
				AlarmDataItem alarmDataItem8 = list.SingleOrDefault((AlarmDataItem l) => l.Level == (level1Opt)Enum.Parse(typeof(level1Opt), "H"));
				if (alarmDataItem8 != null && double.Parse(alarmDataItem8.Limit) <= result2)
				{
					return $"【变量】<{variableName}>HH或H的限值必须大于LL或L的限值";
				}
				break;
			}
			}
		}
		argDataItems.Add(argAlarmDataItem);
		return null;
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
}
