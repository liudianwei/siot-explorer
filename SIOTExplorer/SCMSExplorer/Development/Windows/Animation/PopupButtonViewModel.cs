using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class PopupButtonViewModel : AutoScreen, IHandle<SelectPopupResultEvent>, IHandle
{
	private ContentControl UCContentControl;

	private SelectPopupViewUCViewModel UCViewModel;

	private System.Windows.Controls.ListBox ColorAreaTypeListBox;

	private System.Windows.Controls.ListBox StrokeTypeListBox;

	private System.Windows.Controls.ListBox ColorTypeListBox;

	private PopupButton DemoControl;

	private string m_viewTitle;

	private string m_ViewLeft;

	private string m_viewTop;

	private string m_viewWidth;

	private string m_viewHeight;

	private bool m_isTopable;

	private bool m_isLeftable;

	private bool m_hasText;

	private Canvas CurrentCanvas;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark;

	private int ScreenX;

	private int ScreenY;

	private string CurrenPath;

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

	public string FilePath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FilePath");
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

	public string ViewName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ViewName");
			}
		}
	}

	public string TagWidth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagWidth");
			}
		}
	}

	public string TagHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagHeight");
			}
		}
	}

	public string ViewTitle
	{
		get
		{
			return m_viewTitle;
		}
		set
		{
			if (m_viewTitle != value)
			{
				m_viewTitle = value;
				OnPropertyChanged("ViewTitle");
			}
		}
	}

	public string ViewLeft
	{
		get
		{
			return m_ViewLeft;
		}
		set
		{
			if (m_ViewLeft != value)
			{
				m_ViewLeft = value;
				OnPropertyChanged("ViewLeft");
			}
		}
	}

	public string ViewTop
	{
		get
		{
			return m_viewTop;
		}
		set
		{
			if (m_viewTop != value)
			{
				m_viewTop = value;
				OnPropertyChanged("ViewTop");
			}
		}
	}

	public string ViewWidth
	{
		get
		{
			return m_viewWidth;
		}
		set
		{
			if (m_viewWidth != value)
			{
				m_viewWidth = value;
				OnPropertyChanged("ViewWidth");
			}
		}
	}

	public string ViewHeight
	{
		get
		{
			return m_viewHeight;
		}
		set
		{
			if (m_viewHeight != value)
			{
				m_viewHeight = value;
				OnPropertyChanged("ViewHeight");
			}
		}
	}

	public bool IsTopable
	{
		get
		{
			return m_isTopable;
		}
		set
		{
			if (m_isTopable != value)
			{
				m_isTopable = value;
				OnPropertyChanged("IsTopable");
			}
		}
	}

	public bool IsLeftable
	{
		get
		{
			return m_isLeftable;
		}
		set
		{
			if (m_isLeftable != value)
			{
				m_isLeftable = value;
				OnPropertyChanged("IsLeftable");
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

	public PopupButtonViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, string argFilePath, PopupButton argCornerButton)
	{
		TextBoxVisibility = Visibility.Collapsed;
		Mark = "PopupButton";
		AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF999999"));
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		FilePath = argFilePath;
		GetScreen();
		IsLeftable = true;
		IsTopable = true;
		InitColorAreaTypeList();
		InitStrokeTypeList();
		InitColorTypeList();
		LoadTag();
		InitDemo(argCornerButton);
	}

	~PopupButtonViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectPopupResultEvent argMessage)
	{
		if (argMessage != null && UCViewModel != null && argMessage.Mark == Mark && argMessage.Result && UCViewModel.CurrentView != null)
		{
			ViewName = UCViewModel.CurrentView.ViewName;
			TagWidth = UCViewModel.CurrentView.ViewWidth;
			TagHeight = (int.Parse(UCViewModel.CurrentView.ViewHeight) + 60).ToString();
		}
	}

	public void UCContentControl_Loaded(object sender, RoutedEventArgs e)
	{
		UCContentControl = sender as ContentControl;
		if (UCContentControl != null)
		{
			SelectPopupViewUCView selectPopupViewUCView = new SelectPopupViewUCView();
			UCViewModel = new SelectPopupViewUCViewModel(EventAggregator, Mark, FilePath);
			ViewManager.BindViewToModel(selectPopupViewUCView, UCViewModel);
			UCContentControl.Content = selectPopupViewUCView;
		}
	}

	public void CheckMiddle()
	{
		if (HasText)
		{
			if (string.IsNullOrEmpty(ViewWidth) || string.IsNullOrEmpty(ViewHeight))
			{
				SYCMessageBox.Show("请先输入【窗体尺寸】再勾选【居中】！");
				HasText = false;
				return;
			}
			int num = int.Parse(ViewWidth);
			int num2 = int.Parse(ViewHeight);
			ViewLeft = ((ScreenX - num) / 2).ToString();
			ViewTop = ((ScreenY - num2) / 2).ToString();
			IsLeftable = false;
			IsTopable = false;
		}
		else
		{
			IsLeftable = true;
			IsTopable = true;
		}
	}

	public bool LoadTag()
	{
		bool result = false;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			PopupButtonItem popupButtonItem = currentDesignerViewModel.PopupButtonList.SingleOrDefault((PopupButtonItem l) => l.ElementName == ElementName);
			if (popupButtonItem != null)
			{
				result = true;
				ViewTitle = popupButtonItem.viewtitle;
				ViewLeft = popupButtonItem.viewpositionX;
				ViewTop = popupButtonItem.viewpositionY;
				ViewWidth = popupButtonItem.viewWidth;
				ViewHeight = popupButtonItem.viewHeight;
				ViewName = popupButtonItem.viewName;
				HasText = popupButtonItem.viewcenter;
				string[] array = FilePath.Split('\\');
				string text = "";
				for (int num = 0; num < array.Length - 1; num++)
				{
					text = text + array[num] + "//";
				}
				ZipHelper zipHelper = new ZipHelper();
				CurrenPath = text;
				if (File.Exists(text + ViewName))
				{
					zipHelper.Load(text + ViewName);
					new BinaryFormatter();
					using Stream stream = zipHelper.GetData("view");
					if (stream != null)
					{
						CurrentCanvas = XamlReader.Load(stream) as Canvas;
						TagWidth = CurrentCanvas.Width.ToString();
						TagHeight = (CurrentCanvas.Height + 60.0).ToString();
					}
				}
			}
			else
			{
				string[] array2 = FilePath.Split('\\');
				string text2 = "";
				for (int num2 = 0; num2 < array2.Length - 1; num2++)
				{
					text2 = text2 + array2[num2] + "//";
				}
				CurrenPath = text2;
				ViewName = "单击选择监控画面";
			}
		}
		return result;
	}

	private void InitDemo(PopupButton argCornerButton)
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
		DemoControl = sender as PopupButton;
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
		ColorAreaTypeListBox = sender as System.Windows.Controls.ListBox;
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
		if (sender is System.Windows.Controls.RadioButton { DataContext: ColorAreaType dataContext })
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
		StrokeTypeListBox = sender as System.Windows.Controls.ListBox;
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
		if (sender is System.Windows.Controls.RadioButton { DataContext: StrokeType dataContext })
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
		if (sender is System.Windows.Controls.RadioButton { DataContext: ColorType dataContext })
		{
			AllColorType = dataContext.NO;
			AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dataContext.Border));
			RefreshDemoControl();
		}
	}

	public void ColorTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorTypeListBox = sender as System.Windows.Controls.ListBox;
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
		if (!File.Exists(CurrenPath + ViewName))
		{
			SYCMessageBox.Show("该监控画面不存在");
			return;
		}
		if (ViewTitle == null || ViewTitle == "")
		{
			SYCMessageBox.Show("请输入【标题】！");
			return;
		}
		if (ViewLeft == null || ViewLeft == "" || ViewTop == null || ViewTop == "")
		{
			SYCMessageBox.Show("请输入【定位信息】");
			return;
		}
		if (ViewWidth == null || ViewWidth == "" || ViewHeight == null || ViewHeight == "")
		{
			SYCMessageBox.Show("请输入窗体大小");
			return;
		}
		bool flag = Regex.IsMatch(ViewLeft, "^\\d+(\\.\\d{1,2})?$");
		bool flag2 = Regex.IsMatch(ViewTop, "^\\d+(\\.\\d{1,2})?$");
		bool flag3 = Regex.IsMatch(ViewWidth, "^([1-9][0-9]*)+(\\.\\d{1,2})?$");
		bool flag4 = Regex.IsMatch(ViewHeight, "^([1-9][0-9]*)+(\\.\\d{1,2})?$");
		if (!flag || !flag2 || !flag3 || !flag4)
		{
			SYCMessageBox.Show("请输入正确的弹窗位置参数和尺寸");
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null && !string.IsNullOrEmpty(ViewName))
		{
			PopupButtonItem popupButtonItem = currentDesignerViewModel.PopupButtonList.SingleOrDefault((PopupButtonItem l) => l.ElementName == ElementName);
			if (popupButtonItem == null)
			{
				popupButtonItem = new PopupButtonItem
				{
					ID = Guid.NewGuid().ToString(),
					ElementName = ElementName,
					viewtitle = ViewTitle,
					viewpositionX = ViewLeft,
					viewpositionY = ViewTop,
					viewWidth = ViewWidth,
					viewHeight = ViewHeight,
					viewName = ViewName,
					viewcenter = HasText
				};
				currentDesignerViewModel.PopupButtonList.Add(popupButtonItem);
			}
			else
			{
				popupButtonItem.viewtitle = ViewTitle;
				popupButtonItem.viewpositionX = ViewLeft;
				popupButtonItem.viewpositionY = ViewTop;
				popupButtonItem.viewWidth = ViewWidth;
				popupButtonItem.viewHeight = ViewHeight;
				popupButtonItem.viewName = ViewName;
				popupButtonItem.viewcenter = HasText;
			}
		}
		RequestClose(true);
	}

	public void GetScreen()
	{
		ScreenY = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height;
		ScreenX = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;
	}
}
