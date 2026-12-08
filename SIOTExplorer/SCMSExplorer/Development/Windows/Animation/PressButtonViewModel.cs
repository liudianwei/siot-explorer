using System;
using System.Collections.Generic;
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

namespace SCMSExplorer.Development.Windows.Animation;

public class PressButtonViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class ControlType
	{
		public int Type { get; set; }

		public string Name { get; set; }
	}

	private new Window MainWindow;

	private ListBox ColorAreaTypeListBox;

	private ListBox StrokeTypeListBox;

	private ListBox ColorTypeListBox;

	private PressButton DemoControl;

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

	public int CurrentControlType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CurrentControlType");
			}
		}
	}

	public List<ControlType> ControlTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ControlTypeList");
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

	public PressButtonViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, PressButton argPressButton)
	{
		CurrentControlType = 1;
		AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF999999"));
		Mark = "PressButton";
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		RefreshControlTypeList();
		InitColorAreaTypeList();
		InitStrokeTypeList();
		InitColorTypeList();
		LoadTag();
		InitDemo(argPressButton);
		Mark = "PressButton" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, ProtocolDataType.GetBoolDataType().Concat(ProtocolDataType.GetNmericalDataType()).ToList(), isNeedWritable: true);
	}

	~PressButtonViewModel()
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
		}
	}

	public bool LoadTag()
	{
		bool result = false;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			PressButtonItem pressButtonItem = currentDesignerViewModel.PressButtonList.SingleOrDefault((PressButtonItem l) => l.ElementName == ElementName);
			if (pressButtonItem != null)
			{
				result = true;
				CurrentControlType = pressButtonItem.ControlType;
				TagID = pressButtonItem.TagID;
				TagDataType = pressButtonItem.TagDataType;
				TagName = pressButtonItem.TagName;
			}
			else
			{
				TagName = "";
			}
		}
		return result;
	}

	private void RefreshControlTypeList()
	{
		List<ControlType> list = new List<ControlType>();
		list.Add(new ControlType
		{
			Type = 1,
			Name = "按下时下发1，松开时下发0"
		});
		list.Add(new ControlType
		{
			Type = 2,
			Name = "按下时下发0，松开时下发1"
		});
		ControlTypeList = list;
	}

	private void InitDemo(PressButton argPressButton)
	{
		if (argPressButton != null)
		{
			if (argPressButton.Foreground != null)
			{
				AllForeground = argPressButton.Foreground;
			}
			if (argPressButton.Background != null)
			{
				AllBackground = argPressButton.Background;
			}
			if (argPressButton.BorderBrush != null)
			{
				AllBorder = argPressButton.BorderBrush;
			}
			AllCornerRadius = argPressButton.CornerRadius.TopLeft;
			AllBorderThickness = argPressButton.BorderThickness.Left;
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as PressButton;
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
		RequestClose(true);
	}
}
