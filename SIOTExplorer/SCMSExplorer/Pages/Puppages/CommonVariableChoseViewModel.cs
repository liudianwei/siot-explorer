using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BaseDataBase;
using Prism.Commands;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class CommonVariableChoseViewModel : AutoScreen
{
	private DataGrid dataGrid;

	private List<string> dataTypes = new List<string>();

	private bool CanSelectInnerVariable = true;

	private bool CanSelectVariable = true;

	private bool selectSignal;

	private ComboboxDevice deviceSelectedItem;

	private ComboboxGroup groupSelectedItem;

	private string dataTypeSelectedItem;

	private Action systemVariableFilter;

	private bool hasSystemVariableFilter;

	private Action timeStatisticsFilter;

	private bool hasTimeStatisticsFilter;

	private Action historyArchiveFilter;

	private bool hasHistoryArchiveFilter;

	private Action statisticsArchiveFilter;

	private bool hasStatisticsArchiveFilter;

	private bool m_CanChangeFilter;

	private readonly Guid _siotId;

	private readonly Guid _deviceId;

	private readonly Guid _systemVariableGroupId;

	private List<scmsTree> _scmsTree;

	public ObservableCollection<VariableDataItem> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("DataItems");
			}
		}
	}

	public List<VariableDataItem> SelectedItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedItems");
			}
		}
	}

	public VariableDataItem SelectedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedItem");
			}
		}
	}

	public string KeyWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("KeyWord");
			}
		}
	}

	public ObservableCollection<ComboboxDevice> DeviceList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DeviceList");
			}
		}
	}

	public ComboboxDevice DeviceSelectedItem
	{
		get
		{
			return deviceSelectedItem;
		}
		set
		{
			if (!object.Equals(deviceSelectedItem, value))
			{
				deviceSelectedItem = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("DeviceSelectedItem");
				DeviceChange();
			}
		}
	}

	public ObservableCollection<ComboboxGroup> GroupList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("GroupList");
			}
		}
	}

	public ComboboxGroup GroupSelectedItem
	{
		get
		{
			return groupSelectedItem;
		}
		set
		{
			if (!object.Equals(groupSelectedItem, value))
			{
				groupSelectedItem = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("GroupSelectedItem");
				GroupChange();
			}
		}
	}

	public ObservableCollection<string> DataTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataTypeList");
			}
		}
	}

	public string DataTypeSelectedItem
	{
		get
		{
			return dataTypeSelectedItem;
		}
		set
		{
			if (!string.Equals(dataTypeSelectedItem, value, StringComparison.Ordinal))
			{
				dataTypeSelectedItem = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("DataTypeSelectedItem");
				DataTypeChange();
			}
		}
	}

	public bool HasSystemVariableFilter
	{
		get
		{
			return hasSystemVariableFilter;
		}
		set
		{
			if (hasSystemVariableFilter != value)
			{
				hasSystemVariableFilter = value;
				OnPropertyChanged("HasSystemVariableFilter");
				SystemVariableFilterChange();
			}
		}
	}

	public bool HasTimeStatisticsFilter
	{
		get
		{
			return hasTimeStatisticsFilter;
		}
		set
		{
			if (hasTimeStatisticsFilter != value)
			{
				hasTimeStatisticsFilter = value;
				OnPropertyChanged("HasTimeStatisticsFilter");
				TimeStatisticsFilterChange();
			}
		}
	}

	public Visibility FilterPanelVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("FilterPanelVisibility");
			}
		}
	}

	public bool HasHistoryArchiveFilter
	{
		get
		{
			return hasHistoryArchiveFilter;
		}
		set
		{
			if (hasHistoryArchiveFilter != value)
			{
				hasHistoryArchiveFilter = value;
				OnPropertyChanged("HasHistoryArchiveFilter");
				HistoryArchiveFilterChange();
			}
		}
	}

	public bool HasStatisticsArchiveFilter
	{
		get
		{
			return hasStatisticsArchiveFilter;
		}
		set
		{
			if (hasStatisticsArchiveFilter != value)
			{
				hasStatisticsArchiveFilter = value;
				OnPropertyChanged("HasStatisticsArchiveFilter");
				StatisticsArchiveFilterChange();
			}
		}
	}

	public bool CanChangeFilter
	{
		get
		{
			return m_CanChangeFilter;
		}
		set
		{
			if (m_CanChangeFilter != value)
			{
				SetAndNotify(ref m_CanChangeFilter, value, "CanChangeFilter");
				OnPropertyChanged("CanChangeFilter");
			}
		}
	}

	public ICommand ReturnCommand => new DelegateCommand(() =>
	{
		SelectCommand();
	});

	public event Action Query;

	public CommonVariableChoseViewModel(List<string> dataTypes)
	{
		DataItems = new ObservableCollection<VariableDataItem>();
		SelectedItems = new List<VariableDataItem>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		FilterPanelVisibility = Visibility.Collapsed;
		m_CanChangeFilter = true;
		_scmsTree = new List<scmsTree>();
		this.dataTypes.Add("不限");
		this.dataTypes.AddRange(dataTypes);
		InitDeviceList();
		SelectCommand();
	}

	public CommonVariableChoseViewModel(List<string> dataTypes, Guid siotId, Guid systemVariableGroupId)
	{
		DataItems = new ObservableCollection<VariableDataItem>();
		SelectedItems = new List<VariableDataItem>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		FilterPanelVisibility = Visibility.Collapsed;
		m_CanChangeFilter = true;
		_scmsTree = new List<scmsTree>();
		_siotId = siotId;
		_systemVariableGroupId = systemVariableGroupId;
		this.dataTypes.Add("不限");
		this.dataTypes.AddRange(dataTypes);
		InitTree();
		InitDeviceList();
		SelectCommand();
	}

	public CommonVariableChoseViewModel(List<string> dataTypes, bool argCanSelectInnerVariable, bool argCanSelectVariable, bool argCanSelectSystemVariable, bool argCanSelectTimeStatistics)
	{
		DataItems = new ObservableCollection<VariableDataItem>();
		SelectedItems = new List<VariableDataItem>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		FilterPanelVisibility = Visibility.Collapsed;
		m_CanChangeFilter = true;
		_scmsTree = new List<scmsTree>();
		this.dataTypes.Add("不限");
		this.dataTypes.AddRange(dataTypes);
		CanSelectVariable = argCanSelectVariable;
		CanSelectInnerVariable = argCanSelectInnerVariable;
		HasSystemVariableFilter = !argCanSelectSystemVariable;
		HasTimeStatisticsFilter = !argCanSelectTimeStatistics;
		InitDeviceList();
		SelectCommand();
	}

	public CommonVariableChoseViewModel(Guid siotId, Guid deviceId, List<string> dataTypes)
	{
		DataItems = new ObservableCollection<VariableDataItem>();
		SelectedItems = new List<VariableDataItem>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		FilterPanelVisibility = Visibility.Collapsed;
		m_CanChangeFilter = true;
		_scmsTree = new List<scmsTree>();
		_siotId = siotId;
		_deviceId = deviceId;
		this.dataTypes.Add("不限");
		this.dataTypes.AddRange(dataTypes);
		CanSelectVariable = true;
		CanSelectInnerVariable = false;
		HasSystemVariableFilter = false;
		HasTimeStatisticsFilter = false;
		InitTree();
		InitDeviceList();
		SelectCommand();
	}

	private void InitTree()
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		List<scmsTree> source = baseDbContext.scmsTree.AsNoTracking().ToList();
		scmsTree scmsTree2 = source.SingleOrDefault((scmsTree l) => l.nodeId == _siotId);
		if (scmsTree2 == null)
		{
			return;
		}
		_scmsTree.Add(scmsTree2);
		List<Guid> list = new List<Guid> { scmsTree2.nodeId };
		while (true)
		{
			List<scmsTree> list2 = source.Where((scmsTree l) => list.Contains(l.nodeFatherId)).ToList();
			if (list2.Count == 0)
			{
				break;
			}
			_scmsTree.AddRange(list2);
			list = list2.Select((scmsTree l) => l.nodeId).Distinct().ToList();
		}
	}

	public void SetSelectionMode(bool signal)
	{
		selectSignal = signal;
	}

	public void EnableFilterPanel(int defaultFilter = 0, bool canChange = true)
	{
	}

	public void InitDeviceList()
	{
		DeviceList.Add(new ComboboxDevice
		{
			ID = 0,
			PID = Guid.Empty,
			PName = "不限"
		});
		if (CanSelectInnerVariable)
		{
			DeviceList.Add(new ComboboxDevice
			{
				ID = -1,
				PID = Guid.Empty,
				PName = "内部变量"
			});
		}
		DeviceSelectedItem = DeviceList[0];
		if (!CanSelectVariable)
		{
			return;
		}
		NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		List<scmsPLC> list = nodeDbContext.scmsPLC.AsNoTracking().ToList();
		List<scmsTree> inner = _scmsTree.Where((scmsTree s) => s.nodeType == "array").ToList();
		nodeDbContext.Dispose();
		if (!_deviceId.Equals(default))
		{
			list = list.Where((scmsPLC p) => p.pId == _deviceId).ToList();
		}
		foreach (scmsPLC item in from p in list
			join t in inner on p.pName equals t.nodeName
			orderby t.createTime
			select p)
		{
			DeviceList.Add(new ComboboxDevice
			{
				ID = 1,
				PID = item.pId,
				PName = item.pName
			});
		}
	}

	private void DeviceChange()
	{
		if (DeviceSelectedItem == null)
		{
			return;
		}
		GroupList.Clear();
		GroupList.Add(new ComboboxGroup
		{
			ID = 0,
			GID = Guid.Empty,
			GName = "不限"
		});
		scmsTree scmsTree2 = _scmsTree.SingleOrDefault((scmsTree p) => p.nodeType == "SystemVariableArray");
		scmsTree scmsTree3 = _scmsTree.SingleOrDefault((scmsTree p) => p.nodeType == "TimeStatistics");
		var source = (from x in _scmsTree
			where x.nodeType == "variablelist" || x.nodeType == "innerVariableList"
			orderby x.createTime
			select new
			{
				IsInner = (x.nodeType == "innerVariableList"),
				Id = x.nodeId,
				Name = x.nodeName,
				pid = x.nodeFatherId
			}).ToArray();
		if (DeviceSelectedItem.ID == 0)
		{
			if (CanSelectInnerVariable)
			{
				if (scmsTree2 != null && !HasSystemVariableFilter)
				{
					GroupList.Add(new ComboboxGroup
					{
						ID = -1,
						GID = scmsTree2.nodeId,
						GName = scmsTree2.nodeName
					});
				}
				if (scmsTree3 != null && !HasTimeStatisticsFilter)
				{
					GroupList.Add(new ComboboxGroup
					{
						ID = -1,
						GID = scmsTree3.nodeId,
						GName = scmsTree3.nodeName
					});
				}
				var array = source.Where(x => x.IsInner).ToArray();
				foreach (var anon in array)
				{
					GroupList.Add(new ComboboxGroup
					{
						ID = -1,
						GID = anon.Id,
						GName = anon.Name
					});
				}
			}
			if (CanSelectVariable)
			{
				var array2 = source.Where(x => !x.IsInner).ToArray();
				if (!_deviceId.Equals(default))
				{
					array2 = array2.Where(p => p.pid == _deviceId).ToArray();
				}
				var array = array2;
				foreach (var anon2 in array)
				{
					GroupList.Add(new ComboboxGroup
					{
						ID = 1,
						GID = anon2.Id,
						GName = anon2.Name
					});
				}
			}
		}
		else if (DeviceSelectedItem.ID == -1)
		{
			if (scmsTree2 != null && !HasSystemVariableFilter)
			{
				GroupList.Add(new ComboboxGroup
				{
					ID = -1,
					GID = scmsTree2.nodeId,
					GName = scmsTree2.nodeName
				});
			}
			if (scmsTree3 != null && !HasTimeStatisticsFilter)
			{
				GroupList.Add(new ComboboxGroup
				{
					ID = -1,
					GID = scmsTree3.nodeId,
					GName = scmsTree3.nodeName
				});
			}
			var array = source.Where(x => x.IsInner).ToArray();
			foreach (var anon3 in array)
			{
				GroupList.Add(new ComboboxGroup
				{
					ID = -1,
					GID = anon3.Id,
					GName = anon3.Name
				});
			}
		}
		else if (DeviceSelectedItem.ID == 1)
		{
			var array = source.Where(x => x.pid == DeviceSelectedItem.PID).ToArray();
			foreach (var anon4 in array)
			{
				GroupList.Add(new ComboboxGroup
				{
					ID = 1,
					GID = anon4.Id,
					GName = anon4.Name
				});
			}
		}
		GroupSelectedItem = GroupList[0];
	}

	private void GroupChange()
	{
		if (DeviceSelectedItem == null || GroupSelectedItem == null)
		{
			return;
		}
		DataTypeList.Clear();
		NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		List<scmsInnerVariable> source = nodeDbContext.scmsInnerVariable.ToList();
		if (HasSystemVariableFilter)
		{
			source = source.Where((scmsInnerVariable p) => p.vArrayId != _systemVariableGroupId).ToList();
		}
		if (GroupSelectedItem.ID == 0)
		{
			if (DeviceSelectedItem.ID == 0)
			{
				List<string> list = source.Select((scmsInnerVariable l) => l.vDataType).Distinct().ToList();
				List<string> list2 = nodeDbContext.scmsVariable.Select((scmsVariable l) => l.vDataType).Distinct().ToList();
				List<string> list3 = new List<string>();
				if (CanSelectInnerVariable)
				{
					foreach (string item2 in list)
					{
						list3.Add(item2);
					}
				}
				if (CanSelectVariable)
				{
					foreach (string item3 in list2)
					{
						list3.Add(item3);
					}
				}
				list3 = list3.Distinct().ToList();
				foreach (string item4 in list3)
				{
					DataTypeList.Add(item4);
				}
			}
			else if (DeviceSelectedItem.ID == -1)
			{
				foreach (string item5 in source.Select((scmsInnerVariable l) => l.vDataType).Distinct().ToList())
				{
					DataTypeList.Add(item5);
				}
			}
			else if (DeviceSelectedItem.ID == 1)
			{
				foreach (string item6 in (from p in nodeDbContext.scmsPLC
					join g in nodeDbContext.scmsVariableArray on p.pId equals g.pId
					join v in nodeDbContext.scmsVariable on g.vArrayId equals v.vArrayId
					where p.pId == DeviceSelectedItem.PID
					select v.vDataType).Distinct().ToList())
				{
					DataTypeList.Add(item6);
				}
			}
		}
		if (GroupSelectedItem.ID == -1)
		{
			foreach (string item7 in (from l in source
				where l.vArrayId == GroupSelectedItem.GID
				select l.vDataType).Distinct().ToList())
			{
				DataTypeList.Add(item7);
			}
		}
		else if (GroupSelectedItem.ID == 1)
		{
			foreach (string item8 in (from l in nodeDbContext.scmsVariable
				where l.vArrayId == GroupSelectedItem.GID
				select l.vDataType).Distinct().ToList())
			{
				DataTypeList.Add(item8);
			}
		}
		string[] first = ProtocolDataType.Inner.ToArray();
		string[] second = DataTypeList.ToArray();
		string[] array = first.Except(first.Except(second)).ToArray();
		DataTypeList.Clear();
		DataTypeList.Add("不限");
		string[] array2 = array;
		foreach (string item in array2)
		{
			DataTypeList.Add(item);
		}
		if (dataTypes.Count > 1)
		{
			for (int num2 = DataTypeList.Count - 1; num2 >= 0; num2--)
			{
				if (!dataTypes.Contains(DataTypeList[num2]))
				{
					DataTypeList.RemoveAt(num2);
				}
			}
		}
		if (DataTypeList.Count > 0)
		{
			DataTypeSelectedItem = DataTypeList[0];
		}
		nodeDbContext.Dispose();
	}

	private void DataTypeChange()
	{
		DataItems.Clear();
		if (DataTypeSelectedItem != null)
		{
			SelectCommand();
		}
	}

	private void SystemVariableFilterChange()
	{
		if (HasSystemVariableFilter)
		{
			Query += systemVariableFilter;
			SelectCommand();
		}
		else
		{
			Query -= systemVariableFilter;
			SelectCommand();
		}
	}

	private void TimeStatisticsFilterChange()
	{
		if (HasTimeStatisticsFilter)
		{
			Query += timeStatisticsFilter;
			SelectCommand();
		}
		else
		{
			Query -= timeStatisticsFilter;
			SelectCommand();
		}
	}

	private void HistoryArchiveFilterChange()
	{
		if (historyArchiveFilter != null)
		{
			if (HasHistoryArchiveFilter)
			{
				Query += historyArchiveFilter;
				SelectCommand();
			}
			else
			{
				Query -= historyArchiveFilter;
				SelectCommand();
			}
		}
	}

	private void StatisticsArchiveFilterChange()
	{
		if (statisticsArchiveFilter != null)
		{
			if (HasStatisticsArchiveFilter)
			{
				Query += statisticsArchiveFilter;
				SelectCommand();
			}
			else
			{
				Query -= statisticsArchiveFilter;
				SelectCommand();
			}
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
		if (selectSignal)
		{
			dataGrid.SelectionMode = DataGridSelectionMode.Single;
		}
	}

	public void SelectCommand()
	{
		DataItems.Clear();
		NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		List<VariableDataItem> list = new List<VariableDataItem>();
		if (DeviceSelectedItem == null || GroupSelectedItem == null || DataTypeSelectedItem == null)
		{
			return;
		}
		if (GroupSelectedItem.ID == 0)
		{
			if (DeviceSelectedItem.ID == 0)
			{
				if (CanSelectInnerVariable)
				{
					List<VariableDataItem> collection = (from g in nodeDbContext.scmsInnerVariableArray
						join v in nodeDbContext.scmsInnerVariable on g.vArrayId equals v.vArrayId
						orderby v.vAddTime
						select new VariableDataItem
						{
							ArrayID = g.vArrayId,
							VariableID = v.vId,
							VariableName = v.vName,
							VariableAddress = "无",
							VariableDataType = v.vDataType,
							VariableDesc = v.vDesc,
							DeviceName = "内部变量"
						}).ToList();
					list.AddRange(collection);
				}
				if (CanSelectVariable)
				{
					IQueryable<scmsPLC> queryable = nodeDbContext.scmsPLC.AsQueryable();
					if (!_deviceId.Equals(default))
					{
						queryable = queryable.Where((scmsPLC p) => p.pId == _deviceId);
					}
					List<VariableDataItem> collection2 = (from p in queryable
						join g in nodeDbContext.scmsVariableArray on p.pId equals g.pId
						join v in nodeDbContext.scmsVariable on g.vArrayId equals v.vArrayId
						orderby v.vAddTime
						select new VariableDataItem
						{
							ArrayID = g.vArrayId,
							VariableID = v.vId,
							VariableName = v.vName,
							VariableAddress = v.vAddress,
							VariableDataType = v.vDataType,
							VariableDesc = v.vDesc,
							DeviceName = p.pName
						}).ToList();
					list.AddRange(collection2);
				}
			}
			else if (DeviceSelectedItem.ID == -1)
			{
				List<VariableDataItem> collection3 = (from g in nodeDbContext.scmsInnerVariableArray
					join v in nodeDbContext.scmsInnerVariable on g.vArrayId equals v.vArrayId
					orderby v.vAddTime
					select new VariableDataItem
					{
						ArrayID = g.vArrayId,
						VariableID = v.vId,
						VariableName = v.vName,
						VariableAddress = "无",
						VariableDataType = v.vDataType,
						VariableDesc = v.vDesc,
						DeviceName = "内部变量"
					}).ToList();
				list.AddRange(collection3);
			}
			else if (DeviceSelectedItem.ID == 1)
			{
				List<VariableDataItem> collection4 = (from p in nodeDbContext.scmsPLC
					join g in nodeDbContext.scmsVariableArray on p.pId equals g.pId
					join v in nodeDbContext.scmsVariable on g.vArrayId equals v.vArrayId
					where p.pId == DeviceSelectedItem.PID
					orderby v.vAddTime
					select new VariableDataItem
					{
						ArrayID = g.vArrayId,
						VariableID = v.vId,
						VariableName = v.vName,
						VariableAddress = v.vAddress,
						VariableDataType = v.vDataType,
						VariableDesc = v.vDesc,
						DeviceName = p.pName
					}).ToList();
				list.AddRange(collection4);
			}
		}
		else if (GroupSelectedItem.ID == -1)
		{
			foreach (scmsInnerVariable item in from l in nodeDbContext.scmsInnerVariable.Where((scmsInnerVariable l) => l.vArrayId == GroupSelectedItem.GID).ToList()
				orderby l.vAddTime
				select l)
			{
				list.Add(new VariableDataItem
				{
					ArrayID = GroupSelectedItem.GID,
					VariableID = item.vId,
					VariableName = item.vName,
					VariableAddress = "无",
					VariableDataType = item.vDataType,
					VariableDesc = item.vDesc,
					DeviceName = "内部变量"
				});
			}
		}
		else if (GroupSelectedItem.ID == 1)
		{
			List<VariableDataItem> collection5 = (from p in nodeDbContext.scmsPLC
				join g in nodeDbContext.scmsVariableArray on p.pId equals g.pId
				join v in nodeDbContext.scmsVariable on g.vArrayId equals v.vArrayId
				where g.vArrayId == GroupSelectedItem.GID
				orderby v.vAddTime
				select new VariableDataItem
				{
					ArrayID = g.vArrayId,
					VariableID = v.vId,
					VariableName = v.vName,
					VariableAddress = v.vAddress,
					VariableDataType = v.vDataType,
					VariableDesc = v.vDesc,
					DeviceName = p.pName
				}).ToList();
			list.AddRange(collection5);
		}
		if (DataTypeSelectedItem != "不限")
		{
			list = list.Where((VariableDataItem l) => l.VariableDataType == DataTypeSelectedItem).ToList();
		}
		else if (dataTypes.Count > 1)
		{
			list = list.Where((VariableDataItem l) => dataTypes.Contains(l.VariableDataType)).ToList();
		}
		if (KeyWord != null && KeyWord.Trim() != "")
		{
			string kw = KeyWord.Trim().ToLower();
			list = list.Where((VariableDataItem l) => l.VariableName.ToLower().Contains(kw) || (l.VariableDesc != null && l.VariableDesc.ToLower().Contains(kw))).ToList();
		}
		DataItems.AddRange(list);
		Query?.Invoke();
	}

	public void Comfirm()
	{
		if (dataGrid.SelectedIndex == -1)
		{
			SYCMessageBox.Show("请选择变量！");
			return;
		}
		SelectedItem = dataGrid.SelectedItem as VariableDataItem;
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			SelectedItems.Add(selectedItem as VariableDataItem);
		}
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableName
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableName descending
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableDataType
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableDataType descending
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridAddress_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableAddress
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridAddress_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableAddress descending
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDesc_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableDesc
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDesc_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableDesc descending
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDevice_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.DeviceName
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDevice_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in DataItems.ToList()
			orderby u.DeviceName descending
			select u;
		DataItems = new ObservableCollection<VariableDataItem>(collection);
	}
}
