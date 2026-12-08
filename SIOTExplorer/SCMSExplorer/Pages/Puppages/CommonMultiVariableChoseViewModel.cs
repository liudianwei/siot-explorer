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

public class CommonMultiVariableChoseViewModel : AutoScreen
{
	public DataGrid dataGrid;

	private ComboboxDevice deviceSelectedItem;

	private ComboboxGroup groupSelectedItem;

	private string dataTypeSelectedItem;

	private int SelectType;

	private bool _canEmpty;

	private readonly Guid _siotId;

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

	public List<VariableDataItem> VariableSelectedItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("VariableSelectedItems");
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

	public string SelectedNumber
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SelectedNumber");
			}
		}
	}

	public bool AllIsChecked
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllIsChecked");
			}
		}
	}

	public List<VariableDataItem> vSelectedItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("vSelectedItems");
			}
		}
	}

	public ICommand ReturnCommand => new DelegateCommand(() =>
	{
		SelectCommand();
	});

	public CommonMultiVariableChoseViewModel(int argType = 0)
	{
		DataItems = new ObservableCollection<VariableDataItem>();
		VariableSelectedItems = new List<VariableDataItem>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		SelectedNumber = "已选(0)";
		vSelectedItems = new List<VariableDataItem>();
		_scmsTree = new List<scmsTree>();
		InitDeviceList();
		SelectCommand();
		SelectType = argType;
	}

	public CommonMultiVariableChoseViewModel(string argVariables, Guid siotId, Guid systemVariableGroupId, int argType = 0, char splitChar = '；', bool canEmpty = false)
	{
		DataItems = new ObservableCollection<VariableDataItem>();
		VariableSelectedItems = new List<VariableDataItem>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		SelectedNumber = "已选(0)";
		vSelectedItems = new List<VariableDataItem>();
		_scmsTree = new List<scmsTree>();
		_siotId = siotId;
		_systemVariableGroupId = systemVariableGroupId;
		InitTree();
		InitDeviceList();
		SelectCommand();
		SetSelectedVariables(argVariables, splitChar);
		SelectType = argType;
		_canEmpty = canEmpty;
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

	public void InitDeviceList()
	{
		DeviceList.Add(new ComboboxDevice
		{
			ID = 0,
			PID = Guid.Empty,
			PName = "不限"
		});
		DeviceList.Add(new ComboboxDevice
		{
			ID = -1,
			PID = Guid.Empty,
			PName = "内部变量"
		});
		DeviceSelectedItem = DeviceList[0];
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		foreach (scmsPLC item in from p in nodeDbContext.scmsPLC.AsNoTracking().ToList()
			join t in from s in _scmsTree
				where s.nodeType == "array"
				select s on p.pName equals t.nodeName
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
		GroupList.Clear();
		GroupList.Add(new ComboboxGroup
		{
			ID = 0,
			GID = Guid.Empty,
			GName = "不限"
		});
		BaseDbContext baseDbContext = new BaseDbContext();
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
		scmsTree scmsTree2 = _scmsTree.SingleOrDefault((scmsTree p) => p.nodeType == "SystemVariableArray");
		scmsTree scmsTree3 = _scmsTree.SingleOrDefault((scmsTree p) => p.nodeType == "TimeStatistics");
		if (DeviceSelectedItem.ID == 0)
		{
			if (scmsTree2 != null)
			{
				GroupList.Add(new ComboboxGroup
				{
					ID = -1,
					GID = scmsTree2.nodeId,
					GName = scmsTree2.nodeName
				});
			}
			if (scmsTree3 != null)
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
			array = source.Where(x => !x.IsInner).ToArray();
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
		else if (DeviceSelectedItem.ID == -1)
		{
			if (scmsTree2 != null)
			{
				GroupList.Add(new ComboboxGroup
				{
					ID = -1,
					GID = scmsTree2.nodeId,
					GName = scmsTree2.nodeName
				});
			}
			if (scmsTree3 != null)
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
		baseDbContext.Dispose();
	}

	private void GroupChange()
	{
		if (DeviceSelectedItem == null || GroupSelectedItem == null)
		{
			return;
		}
		DataTypeList.Clear();
		NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		if (GroupSelectedItem.ID == 0)
		{
			if (DeviceSelectedItem.ID == 0)
			{
				List<string> list = nodeDbContext.scmsInnerVariable.Select((scmsInnerVariable l) => l.vDataType).Distinct().ToList();
				List<string> list2 = nodeDbContext.scmsVariable.Select((scmsVariable l) => l.vDataType).Distinct().ToList();
				List<string> list3 = new List<string>();
				foreach (string item2 in list)
				{
					list3.Add(item2);
				}
				foreach (string item3 in list2)
				{
					list3.Add(item3);
				}
				list3 = list3.Distinct().ToList();
				foreach (string item4 in list3)
				{
					DataTypeList.Add(item4);
				}
			}
			else if (DeviceSelectedItem.ID == -1)
			{
				foreach (string item5 in nodeDbContext.scmsInnerVariable.Select((scmsInnerVariable l) => l.vDataType).Distinct().ToList())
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
		if (GroupSelectedItem.ID == -1)
		{
			foreach (string item7 in (from l in nodeDbContext.scmsInnerVariable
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
		DataTypeSelectedItem = DataTypeList[0];
		nodeDbContext.Dispose();
	}

	private void DataTypeChange()
	{
		if (DataTypeSelectedItem != null)
		{
			SelectCommand();
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
	}

	public void SelectCommand()
	{
		List<VariableDataItem> list = new List<VariableDataItem>();
		foreach (VariableDataItem dataItem in DataItems)
		{
			if (dataItem.IsChecked)
			{
				list.Add(dataItem);
			}
		}
		DataItems.Clear();
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		List<VariableDataItem> list2 = new List<VariableDataItem>();
		if (DeviceSelectedItem == null || GroupSelectedItem == null || DataTypeSelectedItem == null)
		{
			return;
		}
		if (GroupSelectedItem.ID == 0)
		{
			if (DeviceSelectedItem.ID == 0)
			{
				List<VariableDataItem> collection = (from g in nodeDbContext.scmsInnerVariableArray
					join v in nodeDbContext.scmsInnerVariable on g.vArrayId equals v.vArrayId
					orderby v.vAddTime
					select new VariableDataItem
					{
						VariableID = v.vId,
						VariableName = v.vName,
						VariableAddress = "无",
						VariableDataType = v.vDataType,
						VariableDesc = v.vDesc,
						DeviceName = "内部变量"
					}).ToList();
				list2.AddRange(collection);
				List<VariableDataItem> collection2 = (from p in nodeDbContext.scmsPLC
					join g in nodeDbContext.scmsVariableArray on p.pId equals g.pId
					join v in nodeDbContext.scmsVariable on g.vArrayId equals v.vArrayId
					orderby v.vAddTime
					select new VariableDataItem
					{
						VariableID = v.vId,
						VariableName = v.vName,
						VariableAddress = v.vAddress,
						VariableDataType = v.vDataType,
						VariableDesc = v.vDesc,
						DeviceName = p.pName
					}).ToList();
				list2.AddRange(collection2);
			}
			else if (DeviceSelectedItem.ID == -1)
			{
				List<VariableDataItem> collection3 = (from g in nodeDbContext.scmsInnerVariableArray
					join v in nodeDbContext.scmsInnerVariable on g.vArrayId equals v.vArrayId
					orderby v.vAddTime
					select new VariableDataItem
					{
						VariableID = v.vId,
						VariableName = v.vName,
						VariableAddress = "无",
						VariableDataType = v.vDataType,
						VariableDesc = v.vDesc,
						DeviceName = "内部变量"
					}).ToList();
				list2.AddRange(collection3);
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
						VariableID = v.vId,
						VariableName = v.vName,
						VariableAddress = v.vAddress,
						VariableDataType = v.vDataType,
						VariableDesc = v.vDesc,
						DeviceName = p.pName
					}).ToList();
				list2.AddRange(collection4);
			}
		}
		else if (GroupSelectedItem.ID == -1)
		{
			foreach (scmsInnerVariable item in (from l in nodeDbContext.scmsInnerVariable
				where l.vArrayId == GroupSelectedItem.GID
				orderby l.vAddTime
				select l).ToList())
			{
				list2.Add(new VariableDataItem
				{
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
					VariableID = v.vId,
					VariableName = v.vName,
					VariableAddress = v.vAddress,
					VariableDataType = v.vDataType,
					VariableDesc = v.vDesc,
					DeviceName = p.pName
				}).ToList();
			list2.AddRange(collection5);
		}
		if (DataTypeSelectedItem != "不限")
		{
			list2 = list2.Where((VariableDataItem l) => l.VariableDataType == DataTypeSelectedItem).ToList();
		}
		if (KeyWord != null && KeyWord.Trim() != "")
		{
			string kw = KeyWord.ToLower().Trim();
			list2 = list2.Where((VariableDataItem l) => l.VariableName.ToLower().Contains(kw) || (l.VariableDesc != null && l.VariableDesc.ToLower().Contains(kw))).ToList();
		}
		DataItems.AddRange(list2);
		foreach (VariableDataItem item2 in list)
		{
			int num = 0;
			foreach (VariableDataItem dataItem2 in DataItems)
			{
				if (dataItem2.VariableID == item2.VariableID)
				{
					dataItem2.IsChecked = true;
					num = 1;
				}
			}
			if (num == 0)
			{
				DataItems.Add(item2);
			}
		}
	}

	public void HaveSelectedCommand()
	{
		List<VariableDataItem> list = new List<VariableDataItem>();
		foreach (VariableDataItem dataItem in DataItems)
		{
			if (dataItem.IsChecked)
			{
				list.Add(dataItem);
			}
		}
		DataItems.Clear();
		foreach (VariableDataItem item in list)
		{
			DataItems.Add(item);
		}
		dataGrid.Items.Refresh();
	}

	public void CheckedAll()
	{
		if (AllIsChecked)
		{
			foreach (VariableDataItem dataItem in DataItems)
			{
				dataItem.IsChecked = true;
			}
			SelectedNumber = "已选(" + DataItems.Count() + ")";
		}
		else
		{
			foreach (VariableDataItem dataItem2 in DataItems)
			{
				dataItem2.IsChecked = false;
			}
			SelectedNumber = "已选(" + 0 + ")";
		}
		dataGrid.Items.Refresh();
	}

	public void CheckedClick(object sender, RoutedEventArgs e)
	{
		CheckBox checkBox = sender as CheckBox;
		if (dataGrid.SelectedItems.Count > 1)
		{
			foreach (VariableDataItem dataItem in DataItems)
			{
				foreach (object selectedItem in dataGrid.SelectedItems)
				{
					if (dataItem.VariableID == (selectedItem as VariableDataItem).VariableID)
					{
						dataItem.IsChecked = checkBox.IsChecked.Value;
					}
				}
			}
		}
		AllIsChecked = false;
		int num = 0;
		foreach (VariableDataItem dataItem2 in DataItems)
		{
			if (dataItem2.IsChecked)
			{
				num++;
			}
		}
		SelectedNumber = "已选(" + num + ")";
		dataGrid.Items.Refresh();
	}

	public void Comfirm()
	{
		foreach (VariableDataItem dataItem in DataItems)
		{
			if (dataItem.IsChecked)
			{
				if (SelectType == 0)
				{
					VariableSelectedItems.Add(dataItem);
				}
				else if (SelectType == 1 && (dataItem.VariableDataType.Contains("整型") || dataItem.VariableDataType.Contains("浮点数")))
				{
					VariableSelectedItems.Add(dataItem);
				}
			}
		}
		if (!_canEmpty)
		{
			if (VariableSelectedItems.Count == 0 && SelectType == 1)
			{
				SYCMessageBox.Show("请选择数值类型变量!");
				return;
			}
			if (VariableSelectedItems.Count == 0 && SelectType != 1)
			{
				SYCMessageBox.Show("请选择变量!");
				return;
			}
		}
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	private void SetSelectedVariables(string argVariables, char splitChar)
	{
		if (argVariables == null)
		{
			return;
		}
		string[] array = argVariables.Split(splitChar);
		int num = 0;
		string[] array2 = array;
		foreach (string item in array2)
		{
			VariableDataItem variableDataItem = DataItems.SingleOrDefault((VariableDataItem l) => l.VariableName == item);
			if (variableDataItem != null)
			{
				variableDataItem.IsChecked = true;
				num++;
			}
		}
		SelectedNumber = "已选(" + num + ")";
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
