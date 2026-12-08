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
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class CommonButtonViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class CommonButtonTriggerItem
	{
		public int NO { get; set; }

		public string ID { get; set; }

		public string TagID { get; set; }

		public string TagName { get; set; }

		public string TagDataType { get; set; }

		public string TagValue { get; set; }

		public Brush ConfigureColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
	}

	private new Window MainWindow;

	private DataGrid TagDataGrid;

	private ListBox ColorAreaTypeListBox;

	private ListBox StrokeTypeListBox;

	private ListBox ColorTypeListBox;

	private CornerButton DemoControl;

	private bool m_hasText;

	private string m_windowText;

	private CommonButtonTriggerItem m_currentTrigger;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark;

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

	public Visibility TextBoxVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("TextBoxVisibility");
			}
		}
	}

	public string GroupID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("GroupID");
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

	public bool HasText
	{
		get
		{
			return m_hasText;
		}
		set
		{
			if (m_hasText != value)
			{
				m_hasText = value;
				OnPropertyChanged("HasText");
				if (m_hasText)
				{
					TextBoxVisibility = Visibility.Visible;
				}
				else
				{
					TextBoxVisibility = Visibility.Collapsed;
				}
				if (CurrentTrigger != null)
				{
					CurrentTrigger = null;
				}
			}
		}
	}

	public string WindowText
	{
		get
		{
			return m_windowText;
		}
		set
		{
			if (!string.Equals(m_windowText, value, StringComparison.Ordinal))
			{
				m_windowText = value;
				OnPropertyChanged("WindowText");
				if (CurrentTrigger != null)
				{
					CurrentTrigger = null;
				}
			}
		}
	}

	public CommonButtonTriggerItem CurrentTrigger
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
				RefreshTextDataGrid();
			}
		}
	}

	public ObservableCollection<CommonButtonTriggerItem> TriggerList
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

	public ObservableCollection<ColorAreaType> ColorAreaTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ColorAreaTypeList");
			}
		}
	}

	public ObservableCollection<StrokeType> StrokeTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("StrokeTypeList");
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

	public int AllColorAreaType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllColorAreaType");
			}
		}
	}

	public int AllStrokeType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllStrokeType");
			}
		}
	}

	public double AllCornerRadius
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("AllCornerRadius");
			}
		}
	}

	public double AllBorderThickness
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("AllBorderThickness");
			}
		}
	}

	public int AllColorType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllColorType");
			}
		}
	}

	public Brush AllForeground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllForeground");
			}
		}
	}

	public Brush AllBackground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllBackground");
			}
		}
	}

	public Brush AllBorder
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllBorder");
			}
		}
	}

	public CommonButtonViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, CornerButton argCornerButton)
	{
		TextBoxVisibility = Visibility.Collapsed;
		AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF999999"));
		Mark = "CommonButton";
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		InitColorAreaTypeList();
		InitStrokeTypeList();
		InitColorTypeList();
		LoadTriggerList();
		InitDemo(argCornerButton);
		Mark = "CommonButton" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>(), isNeedWritable: true);
	}

	~CommonButtonViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage == null || !(argMessage.Mark == Mark))
		{
			return;
		}
		if (CurrentTrigger != null)
		{
			if (CurrentTrigger.TagName != argMessage.TagName)
			{
				CurrentTrigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#a1f85a"));
			}
			CurrentTrigger.TagID = argMessage.TagID;
			CurrentTrigger.TagDataType = argMessage.TagDataType;
			CurrentTrigger.TagName = argMessage.TagName;
			RefreshTextDataGrid();
		}
		else
		{
			SYCMessageBox.Show("请选择修改变量点的配置项！");
		}
	}

	public void TagDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		TagDataGrid = sender as DataGrid;
		if (TriggerList.Count == 0)
		{
			AddDefaultTriggerItem();
		}
		TagDataGrid.SelectedIndex = 0;
	}

	public void DataGridCommitEdit()
	{
		if (TagDataGrid != null)
		{
			TagDataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshTextDataGrid()
	{
		if (TagDataGrid != null)
		{
			DataGridCommitEdit();
			TagDataGrid.Items.Refresh();
		}
	}

	public bool LoadTriggerList()
	{
		bool result = false;
		TriggerList = new ObservableCollection<CommonButtonTriggerItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			CommonButtonGroupItem commonButtonGroupItem = currentDesignerViewModel.CommonButtonGroupList.SingleOrDefault((CommonButtonGroupItem l) => l.ElementName == ElementName);
			if (commonButtonGroupItem != null)
			{
				GroupID = commonButtonGroupItem.GroupID;
				WindowText = commonButtonGroupItem.WindowText;
				HasText = commonButtonGroupItem.HasText;
			}
			else
			{
				HasText = false;
				GroupID = Guid.NewGuid().ToString();
				WindowText = "是否确认下发数据？";
			}
			List<CommonButtonItem> list = currentDesignerViewModel.CommonButtonList.Where((CommonButtonItem l) => l.GroupID == GroupID).ToList();
			if (list != null && list.Count > 0)
			{
				result = true;
				foreach (CommonButtonItem item2 in list)
				{
					CommonButtonTriggerItem item = new CommonButtonTriggerItem
					{
						NO = TriggerList.Count + 1,
						ID = item2.ID,
						TagID = item2.TagID,
						TagName = item2.TagName,
						TagDataType = item2.TagDataType,
						TagValue = item2.TagValue
					};
					TriggerList.Add(item);
				}
			}
		}
		return result;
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
		return TriggerList.Max((CommonButtonTriggerItem l) => l.NO);
	}

	public void AddDefaultTriggerItem()
	{
		if (TriggerList != null)
		{
			int triggerListMaxNO = GetTriggerListMaxNO();
			CommonButtonTriggerItem item = new CommonButtonTriggerItem
			{
				NO = triggerListMaxNO + 1,
				ID = Guid.NewGuid().ToString()
			};
			TriggerList.Add(item);
		}
	}

	public void DataGridAdd()
	{
		AddDefaultTriggerItem();
		TagDataGrid.SelectedIndex = GetTriggerListMaxNO() - 1;
	}

	public void Delete()
	{
		if (CurrentTrigger == null || SYCMessageBox.Show($"确定删除【{CurrentTrigger.TagName}】<{CurrentTrigger.TagValue}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		CommonButtonTriggerItem commonButtonTriggerItem = TriggerList.SingleOrDefault((CommonButtonTriggerItem l) => l.ID == CurrentTrigger.ID);
		if (commonButtonTriggerItem != null)
		{
			TriggerList.Remove(commonButtonTriggerItem);
		}
		int num = 1;
		foreach (CommonButtonTriggerItem trigger in TriggerList)
		{
			trigger.NO = num;
			num++;
		}
		RefreshTextDataGrid();
		if (TriggerList.Count == 0)
		{
			AddDefaultTriggerItem();
			TagDataGrid.SelectedIndex = GetTriggerListMaxNO() - 1;
		}
	}

	private void InitDemo(CornerButton argCornerButton)
	{
		if (argCornerButton != null)
		{
			if (argCornerButton.Foreground != null)
			{
				AllForeground = argCornerButton.Foreground;
			}
			if (argCornerButton.Background != null)
			{
				AllBackground = argCornerButton.Background;
			}
			if (argCornerButton.BorderBrush != null)
			{
				AllBorder = argCornerButton.BorderBrush;
			}
			AllCornerRadius = argCornerButton.CornerRadius.TopLeft;
			AllBorderThickness = argCornerButton.BorderThickness.Left;
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as CornerButton;
		RefreshDemoControl();
	}

	public void RefreshDemoControl()
	{
		if (DemoControl == null)
		{
			return;
		}
		try
		{
			DemoControl.CornerRadius = new CornerRadius(AllCornerRadius);
			DemoControl.BorderThickness = new Thickness(AllBorderThickness);
			if (AllColorAreaType == 1)
			{
				AllBackground = AllBorder;
				AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
			}
			else if (AllColorAreaType == 2)
			{
				AllForeground = AllBorder;
				AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
			}
			if (AllForeground != null)
			{
				DemoControl.Foreground = AllForeground;
			}
			if (AllBackground != null)
			{
				DemoControl.Background = AllBackground;
			}
			if (AllBorder != null)
			{
				DemoControl.BorderBrush = AllBorder;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("设置示例控件样式失败", exception);
		}
	}

	public void InitColorAreaTypeList()
	{
		ColorAreaTypeList = new ObservableCollection<ColorAreaType>();
		ColorAreaTypeList.Add(new ColorAreaType
		{
			NO = 1,
			ColorAreaText = "背景"
		});
		ColorAreaTypeList.Add(new ColorAreaType
		{
			NO = 2,
			ColorAreaText = "边线"
		});
	}

	public void ColorAreaTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorAreaTypeListBox = sender as ListBox;
		RefreshColorAreaTypeList();
	}

	public void SetColorAreaType(int argColorAreaType)
	{
		if (ColorAreaTypeList != null)
		{
			ColorAreaType colorAreaType = ColorAreaTypeList.SingleOrDefault((ColorAreaType l) => l.NO == argColorAreaType);
			if (colorAreaType != null)
			{
				AllColorAreaType = colorAreaType.NO;
			}
		}
		RefreshColorAreaTypeList();
	}

	public void RefreshColorAreaTypeList()
	{
		try
		{
			if (ColorAreaTypeList == null)
			{
				return;
			}
			foreach (ColorAreaType colorAreaType in ColorAreaTypeList)
			{
				if (colorAreaType.NO == AllColorAreaType)
				{
					colorAreaType.IsSelected = true;
				}
				else
				{
					colorAreaType.IsSelected = false;
				}
			}
			if (ColorAreaTypeListBox != null)
			{
				ColorAreaTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮颜色范围选中列表失败", exception);
		}
	}

	public void ColorAreaTypeChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorAreaType dataContext })
		{
			AllColorAreaType = dataContext.NO;
			if (CurrentTrigger != null)
			{
				CurrentTrigger = null;
			}
			RefreshDemoControl();
		}
	}

	public void InitStrokeTypeList()
	{
		StrokeTypeList = new ObservableCollection<StrokeType>();
		StrokeTypeList.Add(new StrokeType
		{
			NO = 1,
			StrokeText = "直角",
			CornerRadius = 0.0,
			BorderThickness = 2.0
		});
		StrokeTypeList.Add(new StrokeType
		{
			NO = 2,
			StrokeText = "圆角",
			CornerRadius = 4.0,
			BorderThickness = 2.0
		});
		StrokeTypeList.Add(new StrokeType
		{
			NO = 3,
			StrokeText = "胶囊",
			CornerRadius = 10.0,
			BorderThickness = 2.0
		});
	}

	public void StrokeTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		StrokeTypeListBox = sender as ListBox;
		RefreshStrokeTypeList();
	}

	public void RefreshStrokeTypeList()
	{
		try
		{
			if (StrokeTypeList == null)
			{
				return;
			}
			foreach (StrokeType strokeType in StrokeTypeList)
			{
				if (strokeType.NO == AllStrokeType)
				{
					strokeType.IsSelected = true;
				}
				else
				{
					strokeType.IsSelected = false;
				}
			}
			if (StrokeTypeListBox != null)
			{
				StrokeTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮边框选中列表失败", exception);
		}
	}

	public void SetStrokeType(double argCornerRadius, double argBorderThickness)
	{
		if (StrokeTypeList != null)
		{
			StrokeType strokeType = StrokeTypeList.SingleOrDefault((StrokeType l) => l.CornerRadius == argCornerRadius);
			if (strokeType != null)
			{
				AllStrokeType = strokeType.NO;
				AllCornerRadius = strokeType.CornerRadius;
				AllBorderThickness = strokeType.BorderThickness;
			}
		}
		RefreshStrokeTypeList();
	}

	public void StrokeTypeChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: StrokeType dataContext })
		{
			AllStrokeType = dataContext.NO;
			AllCornerRadius = dataContext.CornerRadius;
			AllBorderThickness = dataContext.BorderThickness;
			if (CurrentTrigger != null)
			{
				CurrentTrigger = null;
			}
			RefreshDemoControl();
		}
	}

	public void InitColorTypeList()
	{
		ColorTypeList = new ObservableCollection<ColorType>();
		ColorTypeList.Add(new ColorType
		{
			NO = 1,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4270E4"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 2,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4BBF0B"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 3,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FFFFA12E"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 4,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4ABFCD"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 5,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FFE5004F"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 6,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF3E3E3E"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 7,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF7E92A2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 8,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF999999"
		});
	}

	public void SetColor(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorType dataContext })
		{
			AllColorType = dataContext.NO;
			AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dataContext.Border));
			if (CurrentTrigger != null)
			{
				CurrentTrigger = null;
			}
			RefreshDemoControl();
		}
	}

	public void ColorTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorTypeListBox = sender as ListBox;
		RefreshColorTypeList();
	}

	public void SetColorType(string argForeground, string argBackground, string argBorder)
	{
		if (ColorTypeList != null)
		{
			ColorType colorType = ColorTypeList.SingleOrDefault((ColorType l) => l.Border == argBorder);
			if (colorType != null)
			{
				AllColorType = colorType.NO;
				AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorType.Border));
			}
		}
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
				if (colorType.NO == AllColorType)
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
			SYCLog.Error("刷新普通按钮颜色选中列表失败", exception);
		}
	}

	public void DataGridNumber_Ascending()
	{
		IOrderedEnumerable<CommonButtonTriggerItem> collection = from u in TriggerList.ToList()
			orderby u.NO
			select u;
		TriggerList = new ObservableCollection<CommonButtonTriggerItem>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<CommonButtonTriggerItem> collection = from u in TriggerList.ToList()
			orderby u.NO descending
			select u;
		TriggerList = new ObservableCollection<CommonButtonTriggerItem>(collection);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<CommonButtonTriggerItem> collection = from u in TriggerList.ToList()
			orderby u.TagName
			select u;
		TriggerList = new ObservableCollection<CommonButtonTriggerItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<CommonButtonTriggerItem> collection = from u in TriggerList.ToList()
			orderby u.TagName descending
			select u;
		TriggerList = new ObservableCollection<CommonButtonTriggerItem>(collection);
	}

	public void DataGridWrite_Ascending()
	{
		IOrderedEnumerable<CommonButtonTriggerItem> collection = from u in TriggerList.ToList()
			orderby u.TagValue
			select u;
		TriggerList = new ObservableCollection<CommonButtonTriggerItem>(collection);
	}

	public void DataGridWrite_Descending()
	{
		IOrderedEnumerable<CommonButtonTriggerItem> collection = from u in TriggerList.ToList()
			orderby u.TagValue descending
			select u;
		TriggerList = new ObservableCollection<CommonButtonTriggerItem>(collection);
	}

	public void TagName_TextChanged()
	{
	}

	public void Confirm()
	{
		DataGridCommitEdit();
		if (TriggerList != null && TriggerList.Count > 0)
		{
			object argResult = null;
			string argInfoMessage = null;
			foreach (CommonButtonTriggerItem trigger in TriggerList)
			{
				if (!string.IsNullOrEmpty(trigger.TagID) || !string.IsNullOrEmpty(trigger.TagValue))
				{
					if (string.IsNullOrEmpty(trigger.TagID))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">不存在（注意区分大小写），请重新输入！");
						return;
					}
					if (string.IsNullOrEmpty(trigger.TagValue))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">写入值不能为空，请重新输入！");
						return;
					}
					if (!ProtocolDataType.DataConvert(trigger.TagDataType, trigger.TagValue, out argResult, out argInfoMessage))
					{
						argInfoMessage = ((argInfoMessage != null) ? $"【序号】<{trigger.NO}>的行写入值与变量类型不匹配！{argInfoMessage}" : $"【序号】<{trigger.NO}>的行写入值与变量类型不匹配！");
						SYCMessageBox.Show(argInfoMessage);
						return;
					}
					trigger.TagValue = argResult.ToString();
				}
			}
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null && TriggerList != null)
		{
			CommonButtonGroupItem commonButtonGroupItem = currentDesignerViewModel.CommonButtonGroupList.SingleOrDefault((CommonButtonGroupItem l) => l.ElementName == ElementName);
			if (TriggerList.Count > 0)
			{
				if (commonButtonGroupItem == null)
				{
					commonButtonGroupItem = new CommonButtonGroupItem
					{
						GroupID = GroupID,
						ElementName = ElementName,
						HasText = HasText,
						WindowText = WindowText
					};
					currentDesignerViewModel.CommonButtonGroupList.Add(commonButtonGroupItem);
				}
				else
				{
					commonButtonGroupItem.HasText = HasText;
					commonButtonGroupItem.WindowText = WindowText;
				}
			}
			else if (commonButtonGroupItem != null)
			{
				currentDesignerViewModel.CommonButtonGroupList.Remove(commonButtonGroupItem);
			}
			List<string> list = TriggerList.Select((CommonButtonTriggerItem l) => l.ID).ToList();
			List<string> list2 = (from l in currentDesignerViewModel.CommonButtonList
				where l.GroupID == GroupID
				select l.ID).ToList();
			List<string> list3 = list2;
			if (list != null && list2 != null)
			{
				list3 = list2.Except(list).ToList();
			}
			foreach (string item in list3)
			{
				CommonButtonItem commonButtonItem = currentDesignerViewModel.CommonButtonList.SingleOrDefault((CommonButtonItem l) => l.ID == item);
				if (commonButtonItem != null)
				{
					currentDesignerViewModel.CommonButtonList.Remove(commonButtonItem);
				}
			}
			foreach (CommonButtonTriggerItem item2 in TriggerList)
			{
				if (!string.IsNullOrEmpty(item2.TagID) && !string.IsNullOrEmpty(item2.TagValue))
				{
					CommonButtonItem commonButtonItem2 = currentDesignerViewModel.CommonButtonList.SingleOrDefault((CommonButtonItem l) => l.ID == item2.ID);
					if (commonButtonItem2 == null)
					{
						commonButtonItem2 = new CommonButtonItem
						{
							ID = item2.ID,
							GroupID = GroupID,
							TagID = item2.TagID,
							TagDataType = item2.TagDataType,
							TagName = item2.TagName,
							TagValue = item2.TagValue
						};
						currentDesignerViewModel.CommonButtonList.Add(commonButtonItem2);
					}
					else
					{
						commonButtonItem2.TagID = item2.TagID;
						commonButtonItem2.TagDataType = item2.TagDataType;
						commonButtonItem2.TagName = item2.TagName;
						commonButtonItem2.TagValue = item2.TagValue;
					}
				}
			}
		}
		RequestClose(true);
	}

	public void ClearTriggerListSelected()
	{
		if (TriggerList == null)
		{
			return;
		}
		foreach (CommonButtonTriggerItem trigger in TriggerList)
		{
			trigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
		}
	}
}
