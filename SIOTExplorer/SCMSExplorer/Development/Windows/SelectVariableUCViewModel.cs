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
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class SelectVariableUCViewModel : Screen, IHandle<SelectVariableUCScrollToSelectedEvent>, IHandle
{
	private List<string> dataTypes = new List<string>();

	private ComboboxDevice deviceSelectedItem;

	private ComboboxGroup groupSelectedItem;

	private string dataTypeSelectedItem;

	private IEventAggregator EventAggregator;

	private string Mark;

	private bool isNeedWritable;

	private DataGrid dataGrid;

	public ObservableCollection<Tag> DataItems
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

	public Tag DataSelectedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataSelectedItem");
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
				OnPropertyChanged("DataTypeSelectedItem");
				DataTypeChange();
			}
		}
	}

	public ICommand ReturnCommand => new DelegateCommand(() =>
	{
		SelectCommand();
	});

	public SelectVariableUCViewModel(IEventAggregator argEventAggregator, string argMark, List<string> dataTypes, bool isNeedWritable = false)
	{
		DataItems = new ObservableCollection<Tag>();
		DeviceList = new ObservableCollection<ComboboxDevice>();
		GroupList = new ObservableCollection<ComboboxGroup>();
		DataTypeList = new ObservableCollection<string>();
		this.dataTypes.Add("不限");
		this.dataTypes.AddRange(dataTypes);
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		Mark = argMark;
		this.isNeedWritable = isNeedWritable;
		InitDeviceList();
		SelectCommand();
	}

	~SelectVariableUCViewModel()
	{
	}

	public void Handle(SelectVariableUCScrollToSelectedEvent argMessage)
	{
		if (argMessage != null && argMessage.Mark == "ScrollToSelected")
		{
			_ = dataGrid;
		}
	}

	public void PublishSelectVariableUCResultEvent()
	{
		if (EventAggregator != null && DataSelectedItem != null)
		{
			EventAggregator.Publish(new SelectVariableUCResultEvent
			{
				Mark = Mark,
				TagID = DataSelectedItem.TagID,
				TagDataType = DataSelectedItem.TagDataType,
				TagName = DataSelectedItem.TagName,
				TagDesc = DataSelectedItem.TagDesc
			});
		}
	}

	public void PublishTextBoxFocusEvent(int argFalg)
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new SelectVariableUCFocusEvent
			{
				Mark = Mark,
				falg = argFalg
			});
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
		if (Mark.StartsWith("InternalFormula"))
		{
			dataGrid.SelectionMode = DataGridSelectionMode.Single;
		}
	}

	public void DataGrid_SelectionChanged()
	{
		PublishSelectVariableUCResultEvent();
		DataSelectedItem = null;
	}

	public void textBox_GotFocus()
	{
		PublishTextBoxFocusEvent(1);
	}

	public void textBox_LostFocus()
	{
		PublishTextBoxFocusEvent(2);
	}

	public void InitDeviceList()
	{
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
		BaseDbContext baseDbContext = new BaseDbContext();
		var source = (from x in baseDbContext.scmsTree
			where x.nodeType == "SystemVariableArray" || x.nodeType == "TimeStatistics" || x.nodeType == "variablelist" || x.nodeType == "innerVariableList"
			orderby x.createTime
			select new
			{
				IsInner = (x.nodeType == "innerVariableList" || x.nodeType == "SystemVariableArray" || x.nodeType == "TimeStatistics"),
				Id = x.nodeId,
				Name = x.nodeName,
				pid = x.nodeFatherId
			}).ToArray();
		if (DeviceSelectedItem.ID == 0)
		{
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
		if (DeviceSelectedItem != null && GroupSelectedItem != null)
		{
			DataTypeList.Clear();
		}
	}

	private void DataTypeChange()
	{
		DataItems.Clear();
		if (DataTypeSelectedItem != null)
		{
			SelectCommand();
		}
	}

	public void SelectCommand()
	{
		DataItems.Clear();
		new BaseDbContext();
		new List<Tag>();
	}

	public void DataGridDeviceName_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.DeviceName
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridDeviceName_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.DeviceName descending
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagDataType_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagDataType
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagDataType_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagDataType descending
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagName_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagName
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagName_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagName descending
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagDesc_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagDesc
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagDesc_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagDesc descending
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagAddress_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagAddress
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}

	public void DataGridTagAddress_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in DataItems.ToList()
			orderby u.TagAddress descending
			select u;
		DataItems = new ObservableCollection<Tag>(collection);
	}
}
