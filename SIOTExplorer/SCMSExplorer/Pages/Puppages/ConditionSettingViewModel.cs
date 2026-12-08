using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BaseDataBase;
using Newtonsoft.Json;
using Prism.Commands;
using SCMSExplorer.Model;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.SelfAdaption;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class ConditionSettingViewModel : AutoScreen
{
	private Guid _siotId;

	private ConditionalSetting _sourceSetting;

	private List<string> _allowDataTypes;

	private List<scmsTree> _scmsTree = new List<scmsTree>();

	public Dictionary<int, DataGrid> dataGrids = new Dictionary<int, DataGrid>();

	private ComboboxDevice deviceSelectedItem;

	private ComboboxGroup groupSelectedItem;

	private string dataTypeSelectedItem;

	private VariableDataItem _selectedVariableDataItem;

	public ConditionalSetting Result
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Result");
			}
		}
	}

	public ObservableCollection<ComboBoxItem<LogicalOperationEnum>> Relationships
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Relationships");
			}
		}
	}

	public ConditionalSettingContext ConditionalSettingContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ConditionalSettingContext");
			}
		}
	}

	public ObservableCollection<ComboBoxItem<ConditionalTriggerType>> ConditionalTriggerTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ConditionalTriggerTypeList");
			}
		}
	}

	public ObservableCollection<ComboBoxItem<ConditionalTimeUnit>> ConditionalTimeUnitList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ConditionalTimeUnitList");
			}
		}
	}

	public ObservableCollection<ConditionalSettingGroupContext> ConditionalSettingGroups
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ConditionalSettingGroups");
			}
		}
	}

	public ObservableCollection<ComboBoxItem<ConditionalEnum?>> Conditionals
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Conditionals");
			}
		}
	}

	public ConditionalSettingItemContext SelectedConditionalSettingItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedConditionalSettingItem");
			}
		}
	}

	public ObservableCollection<VariableDataItem> VariableDataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("VariableDataItems");
			}
		}
	}

	public VariableDataItem SelectedVariableDataItem
	{
		get
		{
			return _selectedVariableDataItem;
		}
		set
		{
			if (!object.Equals(_selectedVariableDataItem, value))
			{
				_selectedVariableDataItem = value;
				OnPropertyChanged("SelectedVariableDataItem");
				SelectVariable();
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

	public ICommand ReturnCommand => new DelegateCommand(() =>
	{
		QueryVariablesCommand();
	});

	public ConditionSettingViewModel(Guid siotId, ConditionalSetting conditionalSetting)
	{
		Relationships = new ObservableCollection<ComboBoxItem<LogicalOperationEnum>>();
		ConditionalTriggerTypeList = new ObservableCollection<ComboBoxItem<ConditionalTriggerType>>();
		ConditionalTimeUnitList = new ObservableCollection<ComboBoxItem<ConditionalTimeUnit>>();
		ConditionalSettingGroups = new ObservableCollection<ConditionalSettingGroupContext>();
		Conditionals = new ObservableCollection<ComboBoxItem<ConditionalEnum?>>();
		VariableDataItems = new ObservableCollection<VariableDataItem>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		_siotId = siotId;
		_sourceSetting = conditionalSetting;
		InitConditional();
		InitSetting(conditionalSetting);
		InitConditionalData(conditionalSetting);
		InitTree();
		InitDeviceList();
		QueryVariablesCommand();
	}

	public void InitConditional()
	{
		_allowDataTypes = new List<string>();
		_allowDataTypes.AddRange(ProtocolDataType.GetBoolDataType());
		_allowDataTypes.AddRange(ProtocolDataType.GetNmericalDataType());
		foreach (ConditionalEnum value in Enum.GetValues(typeof(ConditionalEnum)))
		{
			Conditionals.Add(new ComboBoxItem<ConditionalEnum?>
			{
				Value = value,
				Text = value.GetDescription()
			});
		}
		foreach (LogicalOperationEnum value2 in Enum.GetValues(typeof(LogicalOperationEnum)))
		{
			Relationships.Add(new ComboBoxItem<LogicalOperationEnum>
			{
				Value = value2,
				Text = value2.GetDescription()
			});
		}
		foreach (ConditionalTriggerType value3 in Enum.GetValues(typeof(ConditionalTriggerType)))
		{
			ConditionalTriggerTypeList.Add(new ComboBoxItem<ConditionalTriggerType>
			{
				Value = value3,
				Text = value3.GetDescription()
			});
		}
		foreach (ConditionalTimeUnit value4 in Enum.GetValues(typeof(ConditionalTimeUnit)))
		{
			ConditionalTimeUnitList.Add(new ComboBoxItem<ConditionalTimeUnit>
			{
				Value = value4,
				Text = value4.GetDescription()
			});
		}
	}

	public void InitSetting(ConditionalSetting conditionalSettin)
	{
		ConditionalSettingContext = new ConditionalSettingContext();
		ConditionalSettingContext.GroupRelationship = Relationships[0];
		ConditionalSettingContext.TriggerType = ConditionalTriggerTypeList[0];
		ConditionalSettingContext.TriggerValueUnit = ConditionalTimeUnitList[2];
		ConditionalSettingContext.RangeValueUnit = ConditionalTimeUnitList[2];
		if (conditionalSettin != null)
		{
			ConditionalSettingContext.GroupRelationship = Relationships.FirstOrDefault((ComboBoxItem<LogicalOperationEnum> p) => p.Value == conditionalSettin.GroupRelation);
			ConditionalSettingContext.TriggerType = ConditionalTriggerTypeList.FirstOrDefault((ComboBoxItem<ConditionalTriggerType> p) => p.Value == conditionalSettin.TriggerType);
			ConditionalSettingContext.TriggerValueUnit = ConditionalTimeUnitList.FirstOrDefault((ComboBoxItem<ConditionalTimeUnit> p) => p.Value == ConditionalTimeUnitConvert.ToEnum(conditionalSettin.TriggerUnit));
			ConditionalSettingContext.RangeValueUnit = ConditionalTimeUnitList.FirstOrDefault((ComboBoxItem<ConditionalTimeUnit> p) => p.Value == ConditionalTimeUnitConvert.ToEnum(conditionalSettin.RangeUnit));
			ConditionalSettingContext.TriggerValue = conditionalSettin.TriggerValue;
			ConditionalSettingContext.RangeValue = conditionalSettin.RangeValue;
		}
	}

	public void InitConditionalData(ConditionalSetting conditionalSettin)
	{
		if (conditionalSettin != null && conditionalSettin.Group.Count > 0)
		{
			List<scmsInnerVariable> innerVariables = new List<scmsInnerVariable>();
			List<scmsVariable> variables = new List<scmsVariable>();
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				innerVariables = nodeDbContext.scmsInnerVariable.ToList();
				variables = nodeDbContext.scmsVariable.ToList();
			}
			{
				foreach (ConditionalSettingGroup g in conditionalSettin.Group)
				{
					List<ConditionalSettingItemContext> list = (from t in g.Item
						select new ConditionalSettingItemContext
						{
							Number = t.Sort,
							VariableName = t.VariableName,
							Value = t.Value,
							Conditional = Conditionals.FirstOrDefault((ComboBoxItem<ConditionalEnum?> c) => c.Text == t.Condition),
							DataType = (variables.FirstOrDefault((scmsVariable v) => v.vName == t.VariableName)?.vDataType ?? innerVariables.FirstOrDefault((scmsInnerVariable v) => v.vName == t.VariableName)?.vDataType),
							ZoomStr = variables.FirstOrDefault((scmsVariable v) => v.vName == t.VariableName)?.vZoom
						} into t
						orderby t.Number
						select t).ToList();
					ConditionalSettingGroupContext item = new ConditionalSettingGroupContext
					{
						Number = g.Sort,
						Relationship = Relationships.FirstOrDefault((ComboBoxItem<LogicalOperationEnum> r) => r.Value == g.Relation),
						DataItems = new ObservableCollection<ConditionalSettingItemContext>(list)
					};
					ConditionalSettingGroups.Add(item);
				}
				return;
			}
		}
		AddGroupCommand();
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
		List<scmsPLC> outer = nodeDbContext.scmsPLC.AsNoTracking().ToList();
		List<scmsTree> source = _scmsTree.Where((scmsTree s) => s.nodeType == "array").ToList();
		foreach (scmsPLC item in from p in outer
			join t in from s in source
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
		NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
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
		nodeDbContext.Dispose();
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
		foreach (string item9 in DataTypeList.Where((string p) => p != "不限" && !_allowDataTypes.Contains(p)).ToList())
		{
			DataTypeList.Remove(item9);
		}
		DataTypeSelectedItem = DataTypeList[0];
		nodeDbContext.Dispose();
	}

	private void DataTypeChange()
	{
		if (DataTypeSelectedItem != null)
		{
			QueryVariablesCommand();
		}
	}

	public void DataGrid_Initialized(object sender, EventArgs e)
	{
		DataGrid dataGrid = sender as DataGrid;
		ConditionalSettingGroupContext conditionalSettingGroupContext = dataGrid.DataContext as ConditionalSettingGroupContext;
		dataGrids[conditionalSettingGroupContext.Number] = dataGrid;
		dataGrid.SelectedIndex = 0;
	}

	public void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		IList addedItems = e.AddedItems;
		if (addedItems == null || addedItems.Count <= 0 || !(e.AddedItems[0] is ConditionalSettingItemContext selectedConditionalSettingItem))
		{
			return;
		}
		SelectedConditionalSettingItem = selectedConditionalSettingItem;
		ConditionalSettingGroupContext conditionalSettingGroupContext = (sender as DataGrid).DataContext as ConditionalSettingGroupContext;
		foreach (KeyValuePair<int, DataGrid> dataGrid in dataGrids)
		{
			if (dataGrid.Key != conditionalSettingGroupContext.Number)
			{
				dataGrid.Value.UnselectAll();
			}
		}
	}

	public void SelectVariable()
	{
		if (_selectedVariableDataItem != null && SelectedConditionalSettingItem != null)
		{
			SelectedConditionalSettingItem.VariableName = _selectedVariableDataItem.VariableName;
			SelectedConditionalSettingItem.DataType = _selectedVariableDataItem.VariableDataType;
			SelectedConditionalSettingItem.ZoomStr = _selectedVariableDataItem.Zoom;
		}
	}

	public void AddGroupCommand()
	{
		int num = 0;
		if (ConditionalSettingGroups.Count > 0)
		{
			num = ConditionalSettingGroups.Max((ConditionalSettingGroupContext t) => t.Number);
		}
		ConditionalSettingGroupContext conditionalSettingGroupContext = new ConditionalSettingGroupContext
		{
			Relationship = Relationships[0]
		};
		num = (conditionalSettingGroupContext.Number = num + 1);
		conditionalSettingGroupContext.DataItems = new ObservableCollection<ConditionalSettingItemContext> { CreateItem(1) };
		ConditionalSettingGroupContext item = conditionalSettingGroupContext;
		ConditionalSettingGroups.Add(item);
	}

	public void QueryVariablesCommand()
	{
		VariableDataItems.Clear();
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
				list.AddRange(collection);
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
						DeviceName = p.pName,
						Zoom = v.vZoom
					}).ToList();
				list.AddRange(collection2);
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
						VariableID = v.vId,
						VariableName = v.vName,
						VariableAddress = v.vAddress,
						VariableDataType = v.vDataType,
						VariableDesc = v.vDesc,
						DeviceName = p.pName,
						Zoom = v.vZoom
					}).ToList();
				list.AddRange(collection4);
			}
		}
		else if (GroupSelectedItem.ID == -1)
		{
			foreach (scmsInnerVariable item in (from l in nodeDbContext.scmsInnerVariable
				where l.vArrayId == GroupSelectedItem.GID
				orderby l.vAddTime
				select l).ToList())
			{
				list.Add(new VariableDataItem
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
					DeviceName = p.pName,
					Zoom = v.vZoom
				}).ToList();
			list.AddRange(collection5);
		}
		if (DataTypeSelectedItem != "不限")
		{
			list = list.Where((VariableDataItem l) => l.VariableDataType == DataTypeSelectedItem).ToList();
		}
		else if (_allowDataTypes.Count > 1)
		{
			list = list.Where((VariableDataItem l) => _allowDataTypes.Contains(l.VariableDataType)).ToList();
		}
		if (KeyWord != null && KeyWord.Trim() != "")
		{
			string kw = KeyWord.ToLower().Trim();
			list = list.Where((VariableDataItem l) => l.VariableName.ToLower().Contains(kw) || (l.VariableDesc != null && l.VariableDesc.ToLower().Contains(kw))).ToList();
		}
		int num = 0;
		foreach (VariableDataItem item2 in list)
		{
			num = (item2.NO = num + 1);
		}
		VariableDataItems.AddRange(list);
	}

	public void Comfirm()
	{
		if (!ConditionalSettingContext.ValidationCheck(out var msg))
		{
			SYCMessageBox.Show(msg);
			return;
		}
		foreach (ConditionalSettingGroupContext conditionalSettingGroup in ConditionalSettingGroups)
		{
			if (conditionalSettingGroup.DataItems.Count == 0)
			{
				SYCMessageBox.Show("请补充完整信息");
				return;
			}
			foreach (ConditionalSettingItemContext dataItem in conditionalSettingGroup.DataItems)
			{
				if (string.IsNullOrEmpty(dataItem.VariableName) || !dataItem.Conditional.Value.HasValue || (dataItem.Conditional.Value != ConditionalEnum.DataChange && string.IsNullOrEmpty(dataItem.Value)))
				{
					SYCMessageBox.Show("请补充完整信息");
					return;
				}
				if (dataItem.Conditional.Value != ConditionalEnum.DataChange && !ProtocolDataType.CheckData(dataItem.DataType, dataItem.Value, out var errorMessage, dataItem.Zoom))
				{
					SYCMessageBox.Show($"第{conditionalSettingGroup.Number}个分组第{dataItem.Number}行限值输入有误，{errorMessage}");
					return;
				}
			}
		}
		Result = new ConditionalSetting
		{
			GroupRelation = ConditionalSettingContext.GroupRelationship.Value,
			TriggerType = ConditionalSettingContext.TriggerType.Value,
			TriggerValue = ConditionalSettingContext.TriggerValue,
			TriggerUnit = ConditionalSettingContext.GetTriggerValueUnitString(),
			RangeValue = ConditionalSettingContext.RangeValue,
			RangeUnit = ConditionalSettingContext.GetRangeValueUnitString()
		};
		Result.Group = ConditionalSettingGroups.Select((ConditionalSettingGroupContext group) => new ConditionalSettingGroup
		{
			Relation = group.Relationship.Value,
			Sort = group.Number,
			Item = group.DataItems.Select((ConditionalSettingItemContext item) => new ConditionalSettingItem
			{
				Sort = item.Number,
				Condition = item.Conditional.Text,
				VariableName = item.VariableName,
				Value = item.Value
			}).ToList()
		}).ToList();
		Result.IsChange = true;
		if (_sourceSetting != null && !_sourceSetting.IsChange)
		{
			Result.IsChange = false;
			string value = JsonConvert.SerializeObject(_sourceSetting);
			if (!JsonConvert.SerializeObject(Result).Equals(value))
			{
				Result.IsChange = true;
			}
		}
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void AddDefaultItem(object sender, RoutedEventArgs e)
	{
		ConditionalSettingGroupContext conditionalSettingGroupContext = (sender as Button).DataContext as ConditionalSettingGroupContext;
		int num = 0;
		if (conditionalSettingGroupContext.DataItems.Count > 0)
		{
			num = conditionalSettingGroupContext.DataItems.Max((ConditionalSettingItemContext t) => t.Number);
		}
		conditionalSettingGroupContext.DataItems.Add(CreateItem(++num));
	}

	public ConditionalSettingItemContext CreateItem(int num)
	{
		return new ConditionalSettingItemContext
		{
			Conditional = Conditionals.FirstOrDefault((ComboBoxItem<ConditionalEnum?> p) => p.Value == ConditionalEnum.GreaterThan),
			Number = num
		};
	}

	public void DeleteGroup(object sender, RoutedEventArgs e)
	{
		if (SYCMessageBox.Show("是否删除该分组？", MessageBoxButton.YesNo) != MessageBoxResult.Yes || !(sender is Control { DataContext: ConditionalSettingGroupContext dataContext }))
		{
			return;
		}
		ConditionalSettingGroups.Remove(dataContext);
		int num = 0;
		foreach (ConditionalSettingGroupContext conditionalSettingGroup in ConditionalSettingGroups)
		{
			num = (conditionalSettingGroup.Number = num + 1);
		}
	}

	public void DeleteItem(object sender, RoutedEventArgs e)
	{
		if (!(sender is MenuItem { DataContext: ConditionalSettingGroupContext dataContext }) || SelectedConditionalSettingItem == null)
		{
			return;
		}
		if (dataContext.DataItems.Count <= 1)
		{
			SYCMessageBox.Show("至少保留一条数据");
		}
		else
		{
			if (SYCMessageBox.Show("是否删除该条件？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			ConditionalSettingItemContext conditionalSettingItemContext = dataContext.DataItems.FirstOrDefault((ConditionalSettingItemContext t) => t.Number == SelectedConditionalSettingItem.Number);
			if (conditionalSettingItemContext == null)
			{
				return;
			}
			dataContext.DataItems.Remove(conditionalSettingItemContext);
			int num = 0;
			foreach (ConditionalSettingItemContext dataItem in dataContext.DataItems)
			{
				num = (dataItem.Number = num + 1);
			}
		}
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableName
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableName descending
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableDataType
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableDataType descending
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridAddress_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableAddress
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridAddress_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableAddress descending
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDesc_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableDesc
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridDesc_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.VariableDesc descending
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridNO_Ascending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.NO
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}

	public void DataGridNO_Descending()
	{
		IOrderedEnumerable<VariableDataItem> collection = from u in VariableDataItems.ToList()
			orderby u.NO descending
			select u;
		VariableDataItems = new ObservableCollection<VariableDataItem>(collection);
	}
}
