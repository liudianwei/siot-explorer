using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SCMSExplorerData;
using SYC.LogToFile;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class AssociateOutputButtonViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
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

	private ListBox ColorAreaTypeListBox;

	private ListBox StrokeTypeListBox;

	private ListBox ColorTypeListBox;

	private OutputButton DemoControl;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark;

	private int ButtonType;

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

	public string ButtonContent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ButtonContent");
			}
		}
	}

	public AssociateOutputButtonViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, object argButton)
	{
		AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF999999"));
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		InitColorAreaTypeList();
		InitStrokeTypeList();
		InitColorTypeList();
		if (argButton is OutputButton)
		{
			LoadOutputButton(argButton as OutputButton);
			ButtonType = 1;
			Mark = "OutputButton" + Guid.NewGuid().ToString();
			ButtonContent = "导出";
		}
		else if (argButton is PrintingButton)
		{
			LoadPrintingButton(argButton as PrintingButton);
			ButtonType = 2;
			Mark = "PrintingButton" + Guid.NewGuid().ToString();
			ButtonContent = "打印";
		}
		else if (argButton is QueryButton)
		{
			LoadQueryButton(argButton as QueryButton);
			ButtonType = 3;
			Mark = "QueryButton" + Guid.NewGuid().ToString();
			ButtonContent = "查询";
		}
	}

	~AssociateOutputButtonViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
	}

	public void LoadOutputButton(OutputButton argButton)
	{
		if (argButton != null)
		{
			if (argButton.Foreground != null)
			{
				AllForeground = argButton.Foreground;
			}
			if (argButton.Background != null)
			{
				AllBackground = argButton.Background;
			}
			if (argButton.BorderBrush != null)
			{
				AllBorder = argButton.BorderBrush;
			}
			AllCornerRadius = argButton.CornerRadius.TopLeft;
			AllBorderThickness = argButton.BorderThickness.Left;
		}
	}

	public void LoadPrintingButton(PrintingButton argButton)
	{
		if (argButton != null)
		{
			if (argButton.Foreground != null)
			{
				AllForeground = argButton.Foreground;
			}
			if (argButton.Background != null)
			{
				AllBackground = argButton.Background;
			}
			if (argButton.BorderBrush != null)
			{
				AllBorder = argButton.BorderBrush;
			}
			AllCornerRadius = argButton.CornerRadius.TopLeft;
			AllBorderThickness = argButton.BorderThickness.Left;
		}
	}

	public void LoadQueryButton(QueryButton argButton)
	{
		if (argButton != null)
		{
			if (argButton.Foreground != null)
			{
				AllForeground = argButton.Foreground;
			}
			if (argButton.Background != null)
			{
				AllBackground = argButton.Background;
			}
			if (argButton.BorderBrush != null)
			{
				AllBorder = argButton.BorderBrush;
			}
			AllCornerRadius = argButton.CornerRadius.TopLeft;
			AllBorderThickness = argButton.BorderThickness.Left;
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as OutputButton;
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

	public void Confirm()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			if (ButtonType == 1)
			{
				OutputButtonItem outputButtonItem = currentDesignerViewModel.OutputButtonList.SingleOrDefault((OutputButtonItem l) => l.ElementName == ElementName);
				if (outputButtonItem == null)
				{
					outputButtonItem = new OutputButtonItem
					{
						ID = Guid.NewGuid().ToString(),
						ElementName = ElementName
					};
					currentDesignerViewModel.OutputButtonList.Add(outputButtonItem);
				}
			}
			else if (ButtonType == 2)
			{
				PrintingButtonItem printingButtonItem = currentDesignerViewModel.PrintingButtonList.SingleOrDefault((PrintingButtonItem l) => l.ElementName == ElementName);
				if (printingButtonItem == null)
				{
					printingButtonItem = new PrintingButtonItem
					{
						ID = Guid.NewGuid().ToString(),
						ElementName = ElementName
					};
					currentDesignerViewModel.PrintingButtonList.Add(printingButtonItem);
				}
			}
			else if (ButtonType == 3)
			{
				QueryButtonItem queryButtonItem = currentDesignerViewModel.QueryButtonList.SingleOrDefault((QueryButtonItem l) => l.ElementName == ElementName);
				if (queryButtonItem == null)
				{
					queryButtonItem = new QueryButtonItem
					{
						ID = Guid.NewGuid().ToString(),
						ElementName = ElementName
					};
					currentDesignerViewModel.QueryButtonList.Add(queryButtonItem);
				}
			}
		}
		RequestClose(true);
	}
}
