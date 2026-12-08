using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class RWTextBoxViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class StatusTriggerItem
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Brush ConfigureColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));

		public string ID { get; set; }

		public int ColorType { get; set; }

		public string Color { get; set; }

		public string ComboBoxSelectItem { get; set; }

		public string Compare { get; set; }
	}

	private Grid DataSetGrid;

	private DataGrid DataGrid;

	private ListBox ColorTypeListBox;

	private TextBlock DemoControl;

	private bool m_hasColorEffect;

	private StatusTriggerItem m_currentTrigger;

	private string m_maxValue;

	private string m_minValue;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark = "RWTextBox";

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

	public List<string> ComboBoxList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ComboBoxList");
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

	public string TagID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagID");
			}
		}
	}

	public string TagName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagName");
			}
		}
	}

	public string TagDataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagDataType");
			}
		}
	}

	public string IntegerCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("IntegerCount");
			}
		}
	}

	public string DecimalCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DecimalCount");
			}
		}
	}

	public Visibility ColorEffectButtonVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ColorEffectButtonVisibility");
			}
		}
	}

	public bool HasColorEffect
	{
		get
		{
			return m_hasColorEffect;
		}
		set
		{
			if (m_hasColorEffect != value)
			{
				m_hasColorEffect = value;
				OnPropertyChanged("HasColorEffect");
				if (m_hasColorEffect)
				{
					ColorEffectButtonVisibility = Visibility.Collapsed;
				}
				else
				{
					ColorEffectButtonVisibility = Visibility.Visible;
				}
			}
		}
	}

	public StatusTriggerItem CurrentTrigger
	{
		get
		{
			return m_currentTrigger;
		}
		set
		{
			if (m_currentTrigger != value)
			{
				m_currentTrigger = value;
				OnPropertyChanged("CurrentTrigger");
				ClearTriggerListSelected();
				RefreshDataGrid();
			}
		}
	}

	public ObservableCollection<StatusTriggerItem> TriggerList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TriggerList");
			}
		}
	}

	public ObservableCollection<ColorType> ColorTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ColorTypeList");
			}
		}
	}

	public int DemoColorType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DemoColorType");
			}
		}
	}

	public string DemoForegroundColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DemoForegroundColor");
			}
		}
	}

	public string MaxValue
	{
		get
		{
			return m_maxValue;
		}
		set
		{
			if (m_maxValue != value)
			{
				m_maxValue = value;
				OnPropertyChanged("MaxValue");
			}
		}
	}

	public string MinValue
	{
		get
		{
			return m_minValue;
		}
		set
		{
			if (m_minValue != value)
			{
				m_minValue = value;
				OnPropertyChanged("MinValue");
			}
		}
	}

	public RWTextBoxViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		LoadTag();
		LoadTriggerList();
		InitColorTypeList();
		Mark = "RWTextBox" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>(), isNeedWritable: true);
	}

	~RWTextBoxViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage != null && argMessage.Mark == Mark)
		{
			TagID = argMessage.TagID;
			TagDataType = argMessage.TagDataType;
			TagName = argMessage.TagName;
			TagChanged();
		}
	}

	public void DataRangeGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataSetGrid = sender as Grid;
		if (!ProtocolDataType.IsNmericalDataType(TagDataType))
		{
			HideDataRangeGrid();
			IntegerCount = null;
			DecimalCount = null;
			MaxValue = null;
			MinValue = null;
		}
		else
		{
			ShowDataRangeGrid();
		}
	}

	public void ShowDataRangeGrid()
	{
		if (DataSetGrid != null && DataSetGrid.Visibility == Visibility.Collapsed)
		{
			DataSetGrid.Visibility = Visibility.Visible;
		}
	}

	public void HideDataRangeGrid()
	{
		if (DataSetGrid != null && DataSetGrid.Visibility == Visibility.Visible)
		{
			DataSetGrid.Visibility = Visibility.Collapsed;
		}
	}

	public void LoadTag()
	{
		TriggerList = new ObservableCollection<StatusTriggerItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			RWDataItem rWDataItem = currentDesignerViewModel.RWDataList.SingleOrDefault((RWDataItem l) => l.ElementName == ElementName);
			if (rWDataItem != null)
			{
				IntegerCount = rWDataItem.IntegerCount;
				DecimalCount = rWDataItem.DecimalCount;
				MaxValue = rWDataItem.MaxValue;
				MinValue = rWDataItem.MinValue;
				TagID = rWDataItem.TagID;
				TagDataType = rWDataItem.TagDataType;
				TagName = rWDataItem.TagName;
				HasColorEffect = rWDataItem.HasColorEffect;
				ComboBoxList = ConditionHelper.GetConditionList(rWDataItem.TagDataType);
			}
			else
			{
				IntegerCount = null;
				DecimalCount = null;
				MaxValue = null;
				MinValue = null;
				TagName = "";
				HasColorEffect = false;
				ComboBoxList = ConditionHelper.GetConditionList();
			}
		}
	}

	private void TagChanged()
	{
	}

	public void TagName_TextChanged()
	{
		if (!ProtocolDataType.IsNmericalDataType(TagDataType))
		{
			HideDataRangeGrid();
			IntegerCount = null;
			DecimalCount = null;
			MaxValue = null;
			MinValue = null;
		}
		else
		{
			ShowDataRangeGrid();
		}
	}

	public void TagName_LostFocus()
	{
		TagChanged();
	}

	public bool Judge_uint(string value)
	{
		if (uint.TryParse(value, out var _))
		{
			return true;
		}
		return false;
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
		DataGrid.SelectedIndex = 0;
	}

	public void DataGrid_SelectionChanged()
	{
		if (CurrentTrigger != null)
		{
			DemoColorType = CurrentTrigger.ColorType;
			DemoForegroundColor = CurrentTrigger.Color;
			RefreshColorTypeList();
			RefreshDemoControl();
		}
	}

	public void LoadTriggerList()
	{
		TriggerList = new ObservableCollection<StatusTriggerItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		List<DataStatusTextColorEffectAnimationItem> list = currentDesignerViewModel.DataStatusTextColorEffectAnimationList.Where((DataStatusTextColorEffectAnimationItem l) => l.ElementName == ElementName).ToList();
		if (list != null && list.Count > 0)
		{
			int num = TriggerList.Count;
			foreach (DataStatusTextColorEffectAnimationItem item in list.OrderBy((DataStatusTextColorEffectAnimationItem l) => l.NO))
			{
				num++;
				StatusTriggerItem statusTriggerItem = new StatusTriggerItem
				{
					NO = num,
					ComboBoxSelectItem = item.Condition,
					ID = item.ID,
					Color = item.Color,
					Compare = item.Compare
				};
				if (statusTriggerItem.NO == 1)
				{
					statusTriggerItem.Up = false;
				}
				else if (statusTriggerItem.NO == list.Count)
				{
					statusTriggerItem.Down = false;
				}
				TriggerList.Add(statusTriggerItem);
			}
		}
		else
		{
			LoadDefaultTriggerList();
		}
		RefreshTriggerList();
	}

	public void LoadDefaultTriggerList()
	{
		if (TriggerList != null)
		{
			StatusTriggerItem item = new StatusTriggerItem
			{
				NO = TriggerList.Count + 1,
				ComboBoxSelectItem = "==",
				ID = Guid.NewGuid().ToString(),
				ColorType = 1,
				Color = "#4DC21F",
				Compare = "1"
			};
			TriggerList.Add(item);
		}
	}

	public void DataGridCommitEdit()
	{
		if (DataGrid != null)
		{
			DataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshDataGrid()
	{
		if (DataGrid != null)
		{
			DataGridCommitEdit();
			DataGrid.Items.Refresh();
		}
	}

	public void ClearTriggerListSelected()
	{
		if (TriggerList == null)
		{
			return;
		}
		foreach (StatusTriggerItem trigger in TriggerList)
		{
			trigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
		}
	}

	public int GetTriggerListMaxNO()
	{
		if (TriggerList == null)
		{
			return 0;
		}
		if (TriggerList.Count == 0)
		{
			return 0;
		}
		return TriggerList.Max((StatusTriggerItem l) => l.NO);
	}

	public void AddDefaultTriggerItem()
	{
		if (TriggerList != null)
		{
			int triggerListMaxNO = GetTriggerListMaxNO();
			StatusTriggerItem statusTriggerItem = new StatusTriggerItem
			{
				NO = triggerListMaxNO + 1,
				ID = Guid.NewGuid().ToString(),
				ColorType = 1,
				Color = "#4DC21F"
			};
			if (ComboBoxList != null)
			{
				statusTriggerItem.ComboBoxSelectItem = ComboBoxList.FirstOrDefault();
			}
			TriggerList.Add(statusTriggerItem);
		}
	}

	public void ShowColorEffectInfo()
	{
		SYCMessageBox.Show("请激活<字体颜色按条件变色>后进行编辑！");
	}

	public void DataGridAdd()
	{
		AddDefaultTriggerItem();
		RefreshTriggerList();
		int selectedIndex = -1;
		if (TriggerList != null)
		{
			int count = TriggerList.Count;
			if (count > 1)
			{
				selectedIndex = count - 1;
			}
		}
		DataGrid.SelectedIndex = selectedIndex;
	}

	public void RefreshTriggerList()
	{
		if (TriggerList == null || TriggerList.Count <= 0)
		{
			return;
		}
		int num = TriggerList.Min((StatusTriggerItem l) => l.NO);
		int num2 = TriggerList.Max((StatusTriggerItem l) => l.NO);
		foreach (StatusTriggerItem item in TriggerList.OrderBy((StatusTriggerItem l) => l.NO))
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
		List<StatusTriggerItem> list = TriggerList.OrderBy((StatusTriggerItem l) => l.NO).ToList();
		TriggerList = new ObservableCollection<StatusTriggerItem>(list);
	}

	public void SetItemUp(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<StatusTriggerItem> enumerable = TriggerList.Where((StatusTriggerItem l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((StatusTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
			StatusTriggerItem statusTriggerItem2 = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == exchangeIndex);
			if (statusTriggerItem != null && statusTriggerItem2 != null)
			{
				statusTriggerItem.NO = exchangeIndex;
				statusTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemDown(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<StatusTriggerItem> enumerable = TriggerList.Where((StatusTriggerItem l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((StatusTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
			StatusTriggerItem statusTriggerItem2 = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == exchangeIndex);
			if (statusTriggerItem != null && statusTriggerItem2 != null)
			{
				statusTriggerItem.NO = exchangeIndex;
				statusTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemTop(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
		if (statusTriggerItem != null)
		{
			IEnumerable<StatusTriggerItem> enumerable = TriggerList.Where((StatusTriggerItem l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (StatusTriggerItem item in enumerable)
				{
					item.NO++;
				}
			}
			statusTriggerItem.NO = 1;
		}
		RefreshTriggerList();
	}

	public void SetItemBottom(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList != null)
		{
			int num = TriggerList.Max((StatusTriggerItem l) => l.NO);
			StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
			if (statusTriggerItem != null)
			{
				statusTriggerItem.NO = num + 1;
			}
			RefreshTriggerList();
		}
	}

	public void Delete()
	{
		if (CurrentTrigger == null || SYCMessageBox.Show($"确定删除<{CurrentTrigger.ComboBoxSelectItem}{CurrentTrigger.Compare}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.ID == CurrentTrigger.ID);
		if (statusTriggerItem != null)
		{
			TriggerList.Remove(statusTriggerItem);
			RefreshTriggerList();
		}
		int num = 1;
		foreach (StatusTriggerItem trigger in TriggerList)
		{
			trigger.NO = num;
			num++;
		}
		RefreshDataGrid();
		if (TriggerList.Count == 0)
		{
			AddDefaultTriggerItem();
			DataGrid.SelectedIndex = 0;
		}
	}

	public void InitColorTypeList()
	{
		ColorTypeList = new ObservableCollection<ColorType>();
		ColorTypeList.Add(new ColorType
		{
			NO = 1,
			Fill = "#4DC21F"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 2,
			Fill = "#FFD200"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 3,
			Fill = "#F33C3C"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 4,
			Fill = "#808080"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 5,
			Fill = "#3480EB"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 6,
			Fill = "#844CB0"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 7,
			Fill = "#FF8144"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 8,
			Fill = "#F0F0F0"
		});
	}

	public void SetColor(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorType dataContext })
		{
			DemoColorType = dataContext.NO;
			DemoForegroundColor = dataContext.Fill;
			RefreshDemoControl();
			SetSelectItemStyle();
		}
	}

	public void ColorTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorTypeListBox = sender as ListBox;
		RefreshColorTypeList();
	}

	public void RefreshColorTypeList()
	{
		try
		{
			if (ColorTypeList == null)
			{
				return;
			}
			foreach (ColorType colorType in ColorTypeList)
			{
				if (colorType.NO == DemoColorType)
				{
					colorType.IsSelected = true;
				}
				else
				{
					colorType.IsSelected = false;
				}
			}
			if (ColorTypeListBox != null)
			{
				ColorTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新数值显示颜色选中列表失败", exception);
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as TextBlock;
		RefreshDemoControl();
	}

	public void RefreshDemoControl()
	{
		if (DemoControl != null && !string.IsNullOrEmpty(DemoForegroundColor))
		{
			try
			{
				DemoControl.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(DemoForegroundColor));
			}
			catch (Exception exception)
			{
				SYCLog.Error("设置示例控件样式失败", exception);
			}
		}
	}

	public void SetSelectItemStyle()
	{
		if (CurrentTrigger != null)
		{
			CurrentTrigger.ColorType = DemoColorType;
			CurrentTrigger.Color = DemoForegroundColor;
			RefreshDataGrid();
		}
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
