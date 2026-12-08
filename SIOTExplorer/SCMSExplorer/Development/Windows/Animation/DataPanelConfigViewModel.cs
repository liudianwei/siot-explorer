using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.PopUpControls;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class DataPanelConfigViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class DataListClass
	{
		public Guid ID { get; set; }

		public int NO { get; set; }

		public string DataText { get; set; }

		public string VariableName { get; set; }

		public string Unit { get; set; }

		public string VariableNameForeground { get; set; } = "#46c4ff";

		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;
	}

	private new Window MainWindow;

	private DataGrid dataGrid;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark = "DataPanelConfigSelectVariable";

	public DataPanelItem dataPanelItem;

	private DataListClass m_dataListItem;

	public SelectVariableUCViewModel CurrentSelectVariableUCViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSelectVariableUCViewModel");
			}
		}
	}

	public string ElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ElementName");
			}
		}
	}

	public string VariableJson
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("VariableJson");
			}
		}
	}

	public string ParameterJson
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ParameterJson");
			}
		}
	}

	public string TextColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TextColor");
			}
		}
	}

	public string UnitColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("UnitColor");
			}
		}
	}

	public string VariableColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("VariableColor");
			}
		}
	}

	public string MaxDisplayDigits
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("MaxDisplayDigits");
			}
		}
	}

	public ObservableCollection<DataListClass> DataList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataList");
			}
		}
	}

	public DataListClass DataListItem
	{
		get
		{
			return m_dataListItem;
		}
		set
		{
			if (m_dataListItem != value)
			{
				m_dataListItem = value;
				OnPropertyChanged("DataListItem");
				ClearDataListSelected();
				RefreshTextDataGrid();
			}
		}
	}

	public DataPanelConfigViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, DataPanelItem datapanelitem)
	{
		TextColor = "#fefefe";
		UnitColor = "#fefefe";
		VariableColor = "#fefefe";
		MaxDisplayDigits = "10";
		DataList = new ObservableCollection<DataListClass>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		dataPanelItem = datapanelitem;
		Mark = "DataPanelConfigSelectVariable" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>());
		Init();
	}

	~DataPanelConfigViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage == null || !(argMessage.Mark == Mark))
		{
			return;
		}
		if (DataListItem != null)
		{
			if (DataListItem.VariableName != argMessage.TagName)
			{
				DataListItem.VariableNameForeground = "#a1f85a";
			}
			DataListItem.VariableName = argMessage.TagName;
			RefreshTextDataGrid();
		}
		else
		{
			SYCMessageBox.Show("请选择修改变量点的配置项！");
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
		dataGrid.SelectedIndex = 0;
	}

	public void SelectTextColor()
	{
		ColorPicker.GetSolidColorString(TextColor, (string newColor) =>
		{
			if (newColor != null)
			{
				TextColor = newColor;
			}
		});
	}

	public void SelectUnitColor()
	{
		ColorPicker.GetSolidColorString(UnitColor, (string newColor) =>
		{
			if (newColor != null)
			{
				UnitColor = newColor;
			}
		});
	}

	public void SelectVariableColor()
	{
		ColorPicker.GetSolidColorString(VariableColor, (string newColor) =>
		{
			if (newColor != null)
			{
				VariableColor = newColor;
			}
		});
	}

	public void Confirm()
	{
		DataGridCommitEdit();
		VariableJson = VariableToJson();
		ParameterJson = ParameterToJson();
		RequestClose(true);
	}

	public void SetItemUp(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: DataListClass dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (DataList == null)
		{
			return;
		}
		IEnumerable<DataListClass> enumerable = DataList.Where((DataListClass l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((DataListClass l) => l.NO);
		if (exchangeIndex > 0)
		{
			DataListClass dataListClass = DataList.SingleOrDefault((DataListClass l) => l.NO == index);
			DataListClass dataListClass2 = DataList.SingleOrDefault((DataListClass l) => l.NO == exchangeIndex);
			if (dataListClass != null && dataListClass2 != null)
			{
				dataListClass.NO = exchangeIndex;
				dataListClass2.NO = index;
				RefreshSortButton();
			}
		}
	}

	public void SetItemDown(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: DataListClass dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (DataList == null)
		{
			return;
		}
		IEnumerable<DataListClass> enumerable = DataList.Where((DataListClass l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((DataListClass l) => l.NO);
		if (exchangeIndex > 0)
		{
			DataListClass dataListClass = DataList.SingleOrDefault((DataListClass l) => l.NO == index);
			DataListClass dataListClass2 = DataList.SingleOrDefault((DataListClass l) => l.NO == exchangeIndex);
			if (dataListClass != null && dataListClass2 != null)
			{
				dataListClass.NO = exchangeIndex;
				dataListClass2.NO = index;
				RefreshSortButton();
			}
		}
	}

	public void SetItemTop(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: DataListClass dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (DataList == null)
		{
			return;
		}
		DataListClass dataListClass = DataList.SingleOrDefault((DataListClass l) => l.NO == index);
		if (dataListClass != null)
		{
			IEnumerable<DataListClass> enumerable = DataList.Where((DataListClass l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (DataListClass item in enumerable)
				{
					item.NO++;
				}
			}
			dataListClass.NO = 1;
		}
		RefreshSortButton();
	}

	public void SetItemBottom(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: DataListClass dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (DataList != null)
		{
			int num = DataList.Max((DataListClass l) => l.NO);
			DataListClass dataListClass = DataList.SingleOrDefault((DataListClass l) => l.NO == index);
			if (dataListClass != null)
			{
				dataListClass.NO = num + 1;
			}
			RefreshSortButton();
		}
	}

	public void Delete()
	{
		if (DataListItem != null && SYCMessageBox.Show("确定删除【序号】<" + DataListItem.NO + ">当前选中行？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			DataListClass dataListClass = DataList.SingleOrDefault((DataListClass l) => l.ID == DataListItem.ID);
			if (dataListClass != null)
			{
				DataList.Remove(dataListClass);
				AddDefault();
				RefreshNo();
				RefreshSortButton();
				RefreshTextDataGrid();
			}
		}
	}

	public void Add()
	{
		if (DataList != null)
		{
			if (DataList.Count > 0)
			{
				AddNew();
			}
			else
			{
				AddDefault();
			}
			RefreshTextDataGrid();
		}
	}

	public void Init()
	{
		if (dataPanelItem == null)
		{
			AddDefault();
			return;
		}
		MaxDisplayDigits = dataPanelItem.ParameterList.MaxDigits;
		TextColor = HexConverToColor(dataPanelItem.ParameterList.TextColor);
		VariableColor = HexConverToColor(dataPanelItem.ParameterList.VariableColor);
		UnitColor = HexConverToColor(dataPanelItem.ParameterList.UnitColor);
		DataList.Clear();
		int num = 1;
		foreach (TDTextDataPanelVariable variablel in dataPanelItem.VariablelList)
		{
			DataList.Add(new DataListClass
			{
				NO = num,
				ID = Guid.NewGuid(),
				Up = true,
				Down = true,
				DataText = variablel.DataText,
				Unit = variablel.Unit,
				VariableName = variablel.VariableName
			});
			num++;
		}
		DataList[0].Up = false;
		DataList[DataList.Count() - 1].Down = false;
	}

	public void AddNew()
	{
		if (DataList != null && DataList.Count > 0)
		{
			int listMaxNO = GetListMaxNO();
			DataList.Add(new DataListClass
			{
				NO = listMaxNO + 1,
				ID = Guid.NewGuid(),
				Up = false,
				Down = true,
				DataText = "",
				Unit = "",
				VariableName = "配置变量"
			});
			RefreshSortButton();
			dataGrid.SelectedIndex = 0;
		}
	}

	public void AddDefault()
	{
		if (DataList != null && DataList.Count < 1)
		{
			DataList.Add(new DataListClass
			{
				NO = 1,
				ID = Guid.NewGuid(),
				Up = false,
				Down = true,
				DataText = "温度",
				Unit = "℃",
				VariableName = "配置变量"
			});
			DataList.Add(new DataListClass
			{
				NO = 2,
				ID = Guid.NewGuid(),
				Up = true,
				Down = true,
				DataText = "频率",
				Unit = "kw",
				VariableName = "配置变量"
			});
			DataList.Add(new DataListClass
			{
				NO = 3,
				ID = Guid.NewGuid(),
				Up = true,
				Down = false,
				DataText = "生产数目",
				Unit = "个",
				VariableName = "配置变量"
			});
		}
	}

	public string VariableToJson()
	{
		List<TDTextDataPanelVariable> list = new List<TDTextDataPanelVariable>();
		foreach (DataListClass data in DataList)
		{
			list.Add(new TDTextDataPanelVariable
			{
				DataText = data.DataText,
				VariableName = data.VariableName,
				Unit = data.Unit
			});
		}
		return JsonConvert.SerializeObject(list);
	}

	public string ParameterToJson()
	{
		return JsonConvert.SerializeObject(new TDTextDataPanelParameter
		{
			MaxDigits = MaxDisplayDigits,
			TextColor = ColorConverToHex(TextColor),
			VariableColor = ColorConverToHex(VariableColor),
			UnitColor = ColorConverToHex(UnitColor)
		});
	}

	public string ColorConverToHex(string color)
	{
		color = color.ToUpper();
		string text = color.Substring(color.Length - 6, 6);
		return "0x" + text;
	}

	public string HexConverToColor(string hex)
	{
		string text = hex.Substring(hex.Length - 6, 6);
		return "#" + text;
	}

	public void ClearDataListSelected()
	{
		if (DataList == null)
		{
			return;
		}
		foreach (DataListClass data in DataList)
		{
			data.VariableNameForeground = "#46c4ff";
		}
	}

	public void DataGridCommitEdit()
	{
		if (dataGrid != null)
		{
			dataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshTextDataGrid()
	{
		if (dataGrid != null)
		{
			DataGridCommitEdit();
			dataGrid.Items.Refresh();
		}
	}

	public void RefreshSortButton()
	{
		if (DataList == null || DataList.Count <= 0)
		{
			return;
		}
		int num = DataList.Min((DataListClass l) => l.NO);
		int num2 = DataList.Max((DataListClass l) => l.NO);
		foreach (DataListClass item in DataList.OrderBy((DataListClass l) => l.NO))
		{
			if (item.NO == num)
			{
				item.Up = false;
			}
			else
			{
				item.Up = true;
			}
			if (item.NO == num2)
			{
				item.Down = false;
			}
			else
			{
				item.Down = true;
			}
		}
		List<DataListClass> list = DataList.OrderBy((DataListClass l) => l.NO).ToList();
		DataList = new ObservableCollection<DataListClass>(list);
	}

	public int GetListMaxNO()
	{
		if (DataList == null)
		{
			return 0;
		}
		if (DataList.Count == 0)
		{
			return 0;
		}
		return DataList.Max((DataListClass l) => l.NO);
	}

	public void RefreshNo()
	{
		int num = 1;
		foreach (DataListClass data in DataList)
		{
			data.NO = num;
			num++;
		}
	}
}
