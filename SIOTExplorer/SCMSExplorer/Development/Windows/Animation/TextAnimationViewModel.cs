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

public class TextAnimationViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class TextTriggerItem
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Brush ConfigureColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));

		public List<string> ComboBoxList { get; set; }

		public string ID { get; set; }

		public string ElementName { get; set; }

		public int ColorType { get; set; }

		public string ForegroundColor { get; set; }

		public string BackgroundColor { get; set; }

		public string BorderColor { get; set; }

		public string Text { get; set; }

		public string ComboBoxSelectItem { get; set; }

		public string Compare { get; set; }

		public string TagID { get; set; }

		public string TagName { get; set; }

		public string TagDataType { get; set; }
	}

	private ListBox StrokeTypeListBox;

	private DataGrid TextDataGrid;

	private ListBox ColorTypeListBox;

	private DynamicText DemoControl;

	private TextTriggerItem m_currentTrigger;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark = "TextAnimation";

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

	public string CurrentElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentElementName");
			}
		}
	}

	public TextTriggerItem CurrentTrigger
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

	public string DefaultTextAnimationItemForegroundColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DefaultTextAnimationItemForegroundColor");
			}
		}
	}

	public string DefaultTextAnimationItemText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DefaultTextAnimationItemText");
			}
		}
	}

	public TextAnimationItem DefaultTextAnimationItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DefaultTextAnimationItem");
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

	public string DemoBackgroundColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DemoBackgroundColor");
			}
		}
	}

	public string DemoBorderColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DemoBorderColor");
			}
		}
	}

	public ObservableCollection<TextTriggerItem> TriggerList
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

	public TextAnimationViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		SYCLog.Info($"【{argElementName}】动态文本控件进行动画配置");
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		InitStrokeTypeList();
		InitColorTypeList();
		LoadTriggerList();
		RefreshStrokeTypeList();
		Mark = "TextAnimation" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>());
	}

	~TextAnimationViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	protected override void OnClose()
	{
		base.OnClose();
		SYCLog.Info($"【{CurrentElementName}】动态文本控件退出动画配置");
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
			CurrentTrigger.ComboBoxList = ConditionHelper.GetConditionList(argMessage.TagDataType);
			RefreshTextDataGrid();
		}
		else
		{
			SYCMessageBox.Show("请选择修改变量点的配置项！");
		}
	}

	public void InitStrokeTypeList()
	{
		StrokeTypeList = new ObservableCollection<StrokeType>();
		StrokeTypeList.Add(new StrokeType
		{
			NO = 1,
			StrokeText = "胶囊",
			CornerRadius = 10.0,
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
			StrokeText = "直角",
			CornerRadius = 0.0,
			BorderThickness = 2.0
		});
		StrokeTypeList.Add(new StrokeType
		{
			NO = 4,
			StrokeText = "无边框",
			CornerRadius = 0.0,
			BorderThickness = 0.0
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
			SYCLog.Error("刷新动态文本边框选中列表失败", exception);
		}
	}

	public void SetStrokeType(int argStrokeType)
	{
		AllStrokeType = 0;
		if (StrokeTypeList != null)
		{
			StrokeType strokeType = StrokeTypeList.SingleOrDefault((StrokeType l) => l.NO == argStrokeType);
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
			if (CurrentTrigger != null)
			{
				CurrentTrigger = null;
			}
			AllStrokeType = dataContext.NO;
			AllCornerRadius = dataContext.CornerRadius;
			AllBorderThickness = dataContext.BorderThickness;
			RefreshDemoControl();
		}
	}

	public void TextDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		TextDataGrid = sender as DataGrid;
		TextDataGrid.SelectedIndex = 0;
	}

	public void DataGridCommitEdit()
	{
		if (TextDataGrid != null)
		{
			TextDataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshTextDataGrid()
	{
		if (TextDataGrid != null)
		{
			DataGridCommitEdit();
			TextDataGrid.Items.Refresh();
		}
	}

	public void DataGrid_SelectionChanged()
	{
		if (CurrentTrigger != null)
		{
			DemoColorType = CurrentTrigger.ColorType;
			DemoForegroundColor = CurrentTrigger.ForegroundColor;
			DemoBackgroundColor = CurrentTrigger.BackgroundColor;
			DemoBorderColor = CurrentTrigger.BorderColor;
			RefreshColorTypeList();
			RefreshDemoControl();
		}
	}

	public void ClearTriggerListSelected()
	{
		if (TriggerList == null)
		{
			return;
		}
		foreach (TextTriggerItem trigger in TriggerList)
		{
			trigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
		}
	}

	public void LoadTriggerList()
	{
		TriggerList = new ObservableCollection<TextTriggerItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		List<TextAnimationItem> list = currentDesignerViewModel.TextAnimationList.Where((TextAnimationItem l) => l.ElementName == CurrentElementName && !l.IsDefault).ToList();
		if (list != null && list.Count > 0)
		{
			int num = TriggerList.Count;
			foreach (TextAnimationItem item in list.OrderBy((TextAnimationItem l) => l.NO))
			{
				num++;
				List<string> conditionList = ConditionHelper.GetConditionList(item.TagDataType);
				TextTriggerItem textTriggerItem = new TextTriggerItem
				{
					NO = num,
					ComboBoxList = conditionList,
					ComboBoxSelectItem = item.Condition,
					ID = item.ID,
					ElementName = item.ElementName,
					ColorType = item.ColorType,
					ForegroundColor = item.ForegroundColor,
					BackgroundColor = item.BackgroundColor,
					BorderColor = item.BorderColor,
					Text = item.Text,
					Compare = item.Compare,
					TagID = item.TagID,
					TagName = item.TagName,
					TagDataType = item.TagDataType
				};
				if (textTriggerItem.NO == 1)
				{
					textTriggerItem.Up = false;
				}
				else if (textTriggerItem.NO == list.Count)
				{
					textTriggerItem.Down = false;
				}
				TriggerList.Add(textTriggerItem);
			}
		}
		else
		{
			LoadDefaultTriggerList();
		}
		RefreshTriggerList();
		DefaultTextAnimationItem = currentDesignerViewModel.TextAnimationList.SingleOrDefault((TextAnimationItem l) => l.ElementName == CurrentElementName && l.IsDefault);
		if (DefaultTextAnimationItem != null)
		{
			SetStrokeType(DefaultTextAnimationItem.StrokeType);
			DefaultTextAnimationItemForegroundColor = DefaultTextAnimationItem.ForegroundColor;
			DefaultTextAnimationItemText = DefaultTextAnimationItem.Text;
			return;
		}
		SetStrokeType(1);
		ColorType colorType = null;
		if (ColorTypeList.Count > 0)
		{
			colorType = ColorTypeList[3];
			DefaultTextAnimationItemForegroundColor = colorType.Foreground;
			DefaultTextAnimationItemText = "默认";
			DefaultTextAnimationItem = new TextAnimationItem
			{
				IsDefault = true,
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				StrokeType = 1,
				ColorType = 4,
				ForegroundColor = colorType.Foreground,
				BackgroundColor = colorType.Background,
				BorderColor = colorType.Border,
				Text = DefaultTextAnimationItemText
			};
		}
		else
		{
			SYCLog.Warn("动态文本无法构造默认项");
		}
	}

	public void LoadDefaultTriggerList()
	{
		if (TriggerList != null)
		{
			if (ColorTypeList.Count >= 4)
			{
				int num = 1;
				ColorType colorType = ColorTypeList[num - 1];
				TextTriggerItem item = new TextTriggerItem
				{
					NO = TriggerList.Count + 1,
					ComboBoxList = ConditionHelper.GetConditionList(),
					ComboBoxSelectItem = "==",
					ID = Guid.NewGuid().ToString(),
					ElementName = CurrentElementName,
					ColorType = num,
					ForegroundColor = colorType.Foreground,
					BackgroundColor = colorType.Background,
					BorderColor = colorType.Border,
					Text = "设备启动",
					Compare = "1",
					TagName = "配置变量"
				};
				TriggerList.Add(item);
				num = 4;
				colorType = ColorTypeList[num - 1];
				item = new TextTriggerItem
				{
					NO = TriggerList.Count + 1,
					ComboBoxList = ConditionHelper.GetConditionList(),
					ComboBoxSelectItem = "==",
					ID = Guid.NewGuid().ToString(),
					ElementName = CurrentElementName,
					ColorType = num,
					ForegroundColor = colorType.Foreground,
					BackgroundColor = colorType.Background,
					BorderColor = colorType.Border,
					Text = "设备关闭",
					Compare = "0",
					TagName = "配置变量"
				};
				TriggerList.Add(item);
				num = 3;
				colorType = ColorTypeList[num - 1];
				item = new TextTriggerItem
				{
					NO = TriggerList.Count + 1,
					ComboBoxList = ConditionHelper.GetConditionList(),
					ComboBoxSelectItem = "==",
					ID = Guid.NewGuid().ToString(),
					ElementName = CurrentElementName,
					ColorType = num,
					ForegroundColor = colorType.Foreground,
					BackgroundColor = colorType.Background,
					BorderColor = colorType.Border,
					Text = "设备故障",
					Compare = "1",
					TagName = "配置变量"
				};
				TriggerList.Add(item);
			}
			else
			{
				SYCLog.Warn("样式颜色选中列表初始值有误，动态文本构造初始值失败");
			}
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
		return TriggerList.Max((TextTriggerItem l) => l.NO);
	}

	public void AddDefaultTriggerItem()
	{
		if (TriggerList != null && ColorTypeList.Count >= 1)
		{
			int num = 1;
			ColorType colorType = ColorTypeList[num - 1];
			int triggerListMaxNO = GetTriggerListMaxNO();
			List<string> conditionList = ConditionHelper.GetConditionList();
			TextTriggerItem textTriggerItem = new TextTriggerItem
			{
				NO = triggerListMaxNO + 1,
				ComboBoxList = conditionList,
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				ColorType = num,
				ForegroundColor = colorType.Foreground,
				BackgroundColor = colorType.Background,
				BorderColor = colorType.Border
			};
			if (conditionList != null && conditionList.Count > 0)
			{
				textTriggerItem.ComboBoxSelectItem = conditionList.FirstOrDefault();
			}
			TriggerList.Add(textTriggerItem);
		}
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
		TextDataGrid.SelectedIndex = selectedIndex;
	}

	public void RefreshTriggerList()
	{
		if (TriggerList == null || TriggerList.Count <= 0)
		{
			return;
		}
		int num = TriggerList.Min((TextTriggerItem l) => l.NO);
		int num2 = TriggerList.Max((TextTriggerItem l) => l.NO);
		foreach (TextTriggerItem item in TriggerList.OrderBy((TextTriggerItem l) => l.NO))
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
		List<TextTriggerItem> list = TriggerList.OrderBy((TextTriggerItem l) => l.NO).ToList();
		TriggerList = new ObservableCollection<TextTriggerItem>(list);
	}

	public void SetItemUp(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TextTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<TextTriggerItem> enumerable = TriggerList.Where((TextTriggerItem l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((TextTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			TextTriggerItem textTriggerItem = TriggerList.SingleOrDefault((TextTriggerItem l) => l.NO == index);
			TextTriggerItem textTriggerItem2 = TriggerList.SingleOrDefault((TextTriggerItem l) => l.NO == exchangeIndex);
			if (textTriggerItem != null && textTriggerItem2 != null)
			{
				textTriggerItem.NO = exchangeIndex;
				textTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemDown(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TextTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<TextTriggerItem> enumerable = TriggerList.Where((TextTriggerItem l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((TextTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			TextTriggerItem textTriggerItem = TriggerList.SingleOrDefault((TextTriggerItem l) => l.NO == index);
			TextTriggerItem textTriggerItem2 = TriggerList.SingleOrDefault((TextTriggerItem l) => l.NO == exchangeIndex);
			if (textTriggerItem != null && textTriggerItem2 != null)
			{
				textTriggerItem.NO = exchangeIndex;
				textTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemTop(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TextTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		TextTriggerItem textTriggerItem = TriggerList.SingleOrDefault((TextTriggerItem l) => l.NO == index);
		if (textTriggerItem != null)
		{
			IEnumerable<TextTriggerItem> enumerable = TriggerList.Where((TextTriggerItem l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (TextTriggerItem item in enumerable)
				{
					item.NO++;
				}
			}
			textTriggerItem.NO = 1;
		}
		RefreshTriggerList();
	}

	public void SetItemBottom(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TextTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList != null)
		{
			int num = TriggerList.Max((TextTriggerItem l) => l.NO);
			TextTriggerItem textTriggerItem = TriggerList.SingleOrDefault((TextTriggerItem l) => l.NO == index);
			if (textTriggerItem != null)
			{
				textTriggerItem.NO = num + 1;
			}
			RefreshTriggerList();
		}
	}

	public void Delete()
	{
		if (CurrentTrigger == null || SYCMessageBox.Show($"确定删除【{CurrentTrigger.Text}】<{CurrentTrigger.TagName}{CurrentTrigger.ComboBoxSelectItem}{CurrentTrigger.Compare}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		TextTriggerItem textTriggerItem = TriggerList.SingleOrDefault((TextTriggerItem l) => l.ID == CurrentTrigger.ID);
		if (textTriggerItem != null)
		{
			TriggerList.Remove(textTriggerItem);
			RefreshTriggerList();
		}
		int num = 1;
		foreach (TextTriggerItem trigger in TriggerList)
		{
			trigger.NO = num;
			num++;
		}
		RefreshTextDataGrid();
		if (TriggerList.Count == 0)
		{
			AddDefaultTriggerItem();
			TextDataGrid.SelectedIndex = 0;
		}
	}

	public void SelectDefaultColorStyle()
	{
		if (DefaultTextAnimationItem != null)
		{
			CurrentTrigger = null;
			DemoColorType = DefaultTextAnimationItem.ColorType;
			DemoForegroundColor = DefaultTextAnimationItem.ForegroundColor;
			DemoBackgroundColor = DefaultTextAnimationItem.BackgroundColor;
			DemoBorderColor = DefaultTextAnimationItem.BorderColor;
			RefreshColorTypeList();
			RefreshDemoControl();
		}
	}

	public void InitColorTypeList()
	{
		ColorTypeList = new ObservableCollection<ColorType>();
		ColorTypeList.Add(new ColorType
		{
			NO = 1,
			Foreground = "#257800",
			Background = "#CAF5BC",
			Border = "#D2D2D2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 2,
			Foreground = "#E88E00",
			Background = "#F8EEB4",
			Border = "#D2D2D2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 3,
			Foreground = "#D20b0b",
			Background = "#FACDD2",
			Border = "#D2D2D2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 4,
			Foreground = "#555555",
			Background = "#D2D2D2",
			Border = "#D2D2D2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 5,
			Foreground = "#0966BC",
			Background = "#B0E0F4",
			Border = "#D2D2D2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 6,
			Foreground = "#4725AA",
			Background = "#B6ABF7",
			Border = "#D2D2D2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 7,
			Foreground = "#D64C0f",
			Background = "#F6B789",
			Border = "#D2D2D2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 8,
			Foreground = "#D5D5D5",
			Background = "#4B4B4B",
			Border = "#D2D2D2"
		});
	}

	public void SetColor(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorType dataContext })
		{
			DemoColorType = dataContext.NO;
			DemoForegroundColor = dataContext.Foreground;
			DemoBackgroundColor = dataContext.Background;
			DemoBorderColor = dataContext.Border;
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
			SYCLog.Error("刷新动态文本颜色选中列表失败", exception);
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as DynamicText;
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
			if (!string.IsNullOrEmpty(DemoForegroundColor))
			{
				DemoControl.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(DemoForegroundColor));
			}
			if (AllBorderThickness > 0.0)
			{
				if (!string.IsNullOrEmpty(DemoBackgroundColor))
				{
					DemoControl.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(DemoBackgroundColor));
				}
				if (!string.IsNullOrEmpty(DemoBorderColor))
				{
					DemoControl.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(DemoBorderColor));
				}
			}
			else
			{
				DemoControl.Background = Brushes.Transparent;
				DemoControl.BorderBrush = Brushes.Transparent;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("设置示例控件样式失败", exception);
		}
	}

	public void SetSelectItemStyle()
	{
		if (CurrentTrigger != null)
		{
			CurrentTrigger.ColorType = DemoColorType;
			CurrentTrigger.ForegroundColor = DemoForegroundColor;
			CurrentTrigger.BackgroundColor = DemoBackgroundColor;
			CurrentTrigger.BorderColor = DemoBorderColor;
			RefreshTextDataGrid();
		}
		else if (DefaultTextAnimationItem != null)
		{
			DefaultTextAnimationItem.ColorType = DemoColorType;
			DefaultTextAnimationItem.ForegroundColor = DemoForegroundColor;
			DefaultTextAnimationItem.BackgroundColor = DemoBackgroundColor;
			DefaultTextAnimationItem.BorderColor = DemoBorderColor;
			DefaultTextAnimationItemForegroundColor = DemoForegroundColor;
		}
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
			foreach (TextTriggerItem trigger in TriggerList)
			{
				if (!string.IsNullOrEmpty(trigger.TagID) || !string.IsNullOrEmpty(trigger.Compare))
				{
					if (string.IsNullOrEmpty(trigger.TagID))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">不存在（注意区分大小写），请重新输入！");
						return;
					}
					if (string.IsNullOrEmpty(trigger.Compare))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">数值不能为空，请重新输入！");
						return;
					}
					if (string.IsNullOrEmpty(trigger.Text))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">状态文本不能为空，请重新输入！");
						return;
					}
					if (!ProtocolDataType.DataConvert(trigger.TagDataType, trigger.Compare, out argResult, out argInfoMessage))
					{
						argInfoMessage = ((argInfoMessage != null) ? $"【序号】<{trigger.NO}>的行比较值与变量类型不匹配！{argInfoMessage}" : $"【序号】<{trigger.NO}>的行比较值与变量类型不匹配！");
						SYCMessageBox.Show(argInfoMessage);
						return;
					}
					if (argResult != null)
					{
						trigger.Compare = argResult.ToString();
					}
				}
			}
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			if (TriggerList != null)
			{
				List<string> list = TriggerList.Select((TextTriggerItem l) => l.ID).ToList();
				List<string> list2 = (from l in currentDesignerViewModel.TextAnimationList
					where l.ElementName == CurrentElementName && !l.IsDefault
					select l.ID).ToList();
				List<string> list3 = list2;
				if (list != null && list2 != null)
				{
					list3 = list2.Except(list).ToList();
				}
				foreach (string item in list3)
				{
					TextAnimationItem textAnimationItem = currentDesignerViewModel.TextAnimationList.SingleOrDefault((TextAnimationItem l) => l.ID == item);
					if (textAnimationItem != null)
					{
						currentDesignerViewModel.TextAnimationList.Remove(textAnimationItem);
					}
				}
				foreach (TextTriggerItem item2 in TriggerList)
				{
					if (item2.ColorType >= 1 && !string.IsNullOrEmpty(item2.Text) && !string.IsNullOrEmpty(item2.ComboBoxSelectItem) && !string.IsNullOrEmpty(item2.Compare) && !string.IsNullOrEmpty(item2.TagID))
					{
						TextAnimationItem textAnimationItem2 = currentDesignerViewModel.TextAnimationList.SingleOrDefault((TextAnimationItem l) => l.ID == item2.ID);
						if (textAnimationItem2 == null)
						{
							textAnimationItem2 = new TextAnimationItem
							{
								ID = item2.ID,
								NO = item2.NO,
								ElementName = item2.ElementName,
								StrokeType = AllStrokeType,
								ColorType = item2.ColorType,
								ForegroundColor = item2.ForegroundColor,
								BackgroundColor = item2.BackgroundColor,
								BorderColor = item2.BorderColor,
								Text = item2.Text,
								Condition = item2.ComboBoxSelectItem,
								Compare = item2.Compare,
								TagID = item2.TagID,
								TagDataType = item2.TagDataType,
								TagName = item2.TagName
							};
							currentDesignerViewModel.TextAnimationList.Add(textAnimationItem2);
						}
						else
						{
							textAnimationItem2.NO = item2.NO;
							textAnimationItem2.StrokeType = AllStrokeType;
							textAnimationItem2.ColorType = item2.ColorType;
							textAnimationItem2.ForegroundColor = item2.ForegroundColor;
							textAnimationItem2.BackgroundColor = item2.BackgroundColor;
							textAnimationItem2.BorderColor = item2.BorderColor;
							textAnimationItem2.Text = item2.Text;
							textAnimationItem2.Condition = item2.ComboBoxSelectItem;
							textAnimationItem2.Compare = item2.Compare;
							textAnimationItem2.TagID = item2.TagID;
							textAnimationItem2.TagDataType = item2.TagDataType;
							textAnimationItem2.TagName = item2.TagName;
						}
					}
				}
			}
			TextAnimationItem textAnimationItem3 = currentDesignerViewModel.TextAnimationList.SingleOrDefault((TextAnimationItem l) => l.ElementName == CurrentElementName && l.IsDefault);
			if (textAnimationItem3 != null)
			{
				textAnimationItem3.StrokeType = AllStrokeType;
				textAnimationItem3.ColorType = DefaultTextAnimationItem.ColorType;
				textAnimationItem3.ForegroundColor = DefaultTextAnimationItem.ForegroundColor;
				textAnimationItem3.BackgroundColor = DefaultTextAnimationItem.BackgroundColor;
				textAnimationItem3.BorderColor = DefaultTextAnimationItem.BorderColor;
				textAnimationItem3.Text = DefaultTextAnimationItemText;
			}
			else
			{
				DefaultTextAnimationItem.StrokeType = AllStrokeType;
				DefaultTextAnimationItem.BackgroundColor = DefaultTextAnimationItem.BackgroundColor;
				DefaultTextAnimationItem.BorderColor = DefaultTextAnimationItem.BorderColor;
				DefaultTextAnimationItem.Text = DefaultTextAnimationItemText;
				currentDesignerViewModel.TextAnimationList.Add(DefaultTextAnimationItem);
			}
		}
		RequestClose(true);
	}
}
