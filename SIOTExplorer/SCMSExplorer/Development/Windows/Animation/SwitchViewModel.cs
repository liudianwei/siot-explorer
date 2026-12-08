using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SCMSExplorerData;
using SYC.LogToFile;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class SwitchViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class ModeStyle
	{
		public int NO { get; set; }

		public bool IsSelected { get; set; }

		public string Text { get; set; }
	}

	public class FormStyle
	{
		public int NO { get; set; }

		public bool IsSelected { get; set; }

		public string Text { get; set; }
	}

	public class ColorStyle
	{
		public int NO { get; set; }

		public bool IsSelected { get; set; }

		public string OnColor { get; set; }

		public string OffColor { get; set; }
	}

	private ListBox ModeStyleListBox;

	private ListBox FormStyleListBox;

	private ListBox ColorStyleListBox;

	private ContentControl OnContentControl;

	private Control OnContentControlContent;

	private ContentControl OffContentControl;

	private Control OffContentControlContent;

	private string m_onText = "On";

	private string m_offText = "Off";

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark;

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

	public string OnText
	{
		get
		{
			return m_onText;
		}
		set
		{
			if (m_onText != value)
			{
				m_onText = value;
				OnPropertyChanged("OnText");
				if (OnContentControlContent != null)
				{
					string argKey = $"{ModeType}{FormType}";
					RefreshSwitchControlStyle(argKey, OnContentControlContent, OnColor, OffColor, CornerRadius, OnText, OffText);
				}
			}
		}
	}

	public string OffText
	{
		get
		{
			return m_offText;
		}
		set
		{
			if (m_offText != value)
			{
				m_offText = value;
				OnPropertyChanged("OffText");
				if (OffContentControlContent != null)
				{
					string argKey = $"{ModeType}{FormType}";
					RefreshSwitchControlStyle(argKey, OffContentControlContent, OnColor, OffColor, CornerRadius, OnText, OffText, argIsChecked: false);
				}
			}
		}
	}

	public Brush OnColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("OnColor");
			}
		}
	}

	public string OffColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("OffColor");
			}
		}
	}

	public double CornerRadius
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("CornerRadius");
			}
		}
	}

	public int ModeType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ModeType");
			}
		}
	}

	public int FormType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("FormType");
			}
		}
	}

	public int ColorType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ColorType");
			}
		}
	}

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

	public List<ModeStyle> ModeStyleList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModeStyleList");
			}
		}
	}

	public List<FormStyle> FormStyleList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("FormStyleList");
			}
		}
	}

	public List<ColorStyle> ColorStyleList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ColorStyleList");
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

	public SwitchViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, BaseSwitch argSwitch)
	{
		OnColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#999999"));
		OffColor = "#AAAAAA";
		ModeType = 2;
		FormType = 1;
		Mark = "Switch";
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		RefreshModeStyleList();
		RefreshColorStyleList();
		LoadInfo();
		OnColor = argSwitch.GetValue(BaseSwitch.OnBackgroundProperty) as Brush;
		RefreshFormStyleList();
		Mark = "Switch" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, ProtocolDataType.GetBoolDataType().Concat(ProtocolDataType.GetNmericalDataType()).ToList(), isNeedWritable: true);
	}

	~SwitchViewModel()
	{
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

	public void PublishSelectVariableUCScrollToSelectedEvent()
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new SelectVariableUCScrollToSelectedEvent
			{
				Mark = "ScrollToSelected",
				SelectedTagName = TagName
			});
		}
	}

	public void LoadInfo()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			SwitchItem switchItem = currentDesignerViewModel.SwitchList.SingleOrDefault((SwitchItem l) => l.ElementName == ElementName);
			if (switchItem != null)
			{
				TagID = switchItem.TagID;
				TagDataType = switchItem.TagDataType;
				TagName = switchItem.TagName;
				OnText = switchItem.OnText;
				OffText = switchItem.OffText;
				OffColor = switchItem.OffColor;
				CornerRadius = switchItem.CornerRadius;
				ModeType = switchItem.ModeType;
				FormType = switchItem.FormType;
			}
			else
			{
				TagName = "";
			}
		}
	}

	public void TagName_TextChanged()
	{
	}

	private void RefreshModeStyleList()
	{
		ModeStyleList = new List<ModeStyle>
		{
			new ModeStyle
			{
				NO = 1,
				IsSelected = true,
				Text = "原位切换"
			},
			new ModeStyle
			{
				NO = 2,
				Text = "左右切换"
			}
		};
	}

	public void ModeStyleListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ModeStyleListBox = sender as ListBox;
		RefreshModeStyleListSelected();
		RefreshFormStyleList();
	}

	public void RefreshModeStyleListSelected()
	{
		try
		{
			if (ModeStyleList == null)
			{
				return;
			}
			foreach (ModeStyle modeStyle in ModeStyleList)
			{
				if (modeStyle.NO == ModeType)
				{
					modeStyle.IsSelected = true;
				}
				else
				{
					modeStyle.IsSelected = false;
				}
			}
			if (ModeStyleListBox != null)
			{
				ModeStyleListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新开关开关方式选中列表失败", exception);
		}
	}

	public void ModeStyleChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ModeStyle dataContext })
		{
			ModeType = dataContext.NO;
			FormType = 1;
			RefreshFormStyleList();
		}
	}

	private void RefreshFormStyleList()
	{
		if (ModeType != 2)
		{
			FormStyleList = new List<FormStyle>
			{
				new FormStyle
				{
					NO = 1,
					IsSelected = true,
					Text = "直角"
				},
				new FormStyle
				{
					NO = 2,
					Text = "圆角"
				},
				new FormStyle
				{
					NO = 3,
					Text = "胶囊"
				},
				new FormStyle
				{
					NO = 5,
					Text = "文字"
				}
			};
		}
		else
		{
			FormStyleList = new List<FormStyle>
			{
				new FormStyle
				{
					NO = 1,
					IsSelected = true,
					Text = "直角"
				},
				new FormStyle
				{
					NO = 2,
					Text = "圆角"
				},
				new FormStyle
				{
					NO = 3,
					Text = "胶囊"
				},
				new FormStyle
				{
					NO = 6,
					Text = "其它"
				}
			};
		}
		RefreshFormStyleListSelected();
		RefreshContentControl();
	}

	public void FormStyleListBox_Loaded(object sender, RoutedEventArgs e)
	{
		FormStyleListBox = sender as ListBox;
		RefreshFormStyleListSelected();
	}

	public void RefreshFormStyleListSelected()
	{
		try
		{
			if (FormStyleList == null)
			{
				return;
			}
			foreach (FormStyle formStyle in FormStyleList)
			{
				if (formStyle.NO == FormType)
				{
					formStyle.IsSelected = true;
				}
				else
				{
					formStyle.IsSelected = false;
				}
			}
			if (FormStyleListBox != null)
			{
				FormStyleListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新开关样式选中列表失败", exception);
		}
	}

	public void FormStyleChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: FormStyle dataContext })
		{
			if (ModeType == 0)
			{
				ModeType = 1;
				RefreshModeStyleListSelected();
			}
			FormType = dataContext.NO;
			RefreshContentControl();
		}
	}

	private void RefreshColorStyleList()
	{
		ColorStyleList = new List<ColorStyle>
		{
			new ColorStyle
			{
				NO = 1,
				IsSelected = true,
				OnColor = "#4270E4",
				OffColor = "#AAAAAA"
			},
			new ColorStyle
			{
				NO = 2,
				OnColor = "#4BBF0b",
				OffColor = "#AAAAAA"
			},
			new ColorStyle
			{
				NO = 3,
				OnColor = "#FFA12E",
				OffColor = "#AAAAAA"
			},
			new ColorStyle
			{
				NO = 4,
				OnColor = "#4ABFCD",
				OffColor = "#AAAAAA"
			},
			new ColorStyle
			{
				NO = 5,
				OnColor = "#E5004F",
				OffColor = "#AAAAAA"
			},
			new ColorStyle
			{
				NO = 6,
				OnColor = "#3E3E3E",
				OffColor = "#AAAAAA"
			},
			new ColorStyle
			{
				NO = 7,
				OnColor = "#7E92A2",
				OffColor = "#AAAAAA"
			},
			new ColorStyle
			{
				NO = 8,
				OnColor = "#999999",
				OffColor = "#AAAAAA"
			}
		};
	}

	public void ColorStyleListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorStyleListBox = sender as ListBox;
		RefreshColorStyleListSelected();
	}

	public void ColorStyleChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorStyle dataContext })
		{
			if (ModeType == 0)
			{
				ModeType = 1;
			}
			if (FormType == 0)
			{
				FormType = 1;
			}
			ColorType = dataContext.NO;
			OnColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dataContext.OnColor));
			OffColor = dataContext.OffColor;
			RefreshModeStyleListSelected();
			RefreshFormStyleListSelected();
			RefreshContentControl();
		}
	}

	public void RefreshColorStyleListSelected()
	{
		try
		{
			if (ColorStyleList == null)
			{
				return;
			}
			foreach (ColorStyle colorStyle in ColorStyleList)
			{
				if (colorStyle.NO == ColorType)
				{
					colorStyle.IsSelected = true;
				}
				else
				{
					colorStyle.IsSelected = false;
				}
			}
			if (ColorStyleListBox != null)
			{
				ColorStyleListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新开关颜色选中列表失败", exception);
		}
	}

	public Control GetDemoControl(string argKey)
	{
		CornerRadius = 0.0;
		Control result = null;
		if (!string.IsNullOrEmpty(argKey))
		{
			switch (argKey)
			{
			case "11":
				result = new SwitchButton
				{
					CornerRadius = new CornerRadius(CornerRadius)
				};
				break;
			case "12":
				CornerRadius = 4.0;
				result = new SwitchButton
				{
					CornerRadius = new CornerRadius(CornerRadius)
				};
				break;
			case "13":
				CornerRadius = 10.0;
				result = new SwitchButton
				{
					CornerRadius = new CornerRadius(CornerRadius)
				};
				break;
			case "15":
				result = new SwitchText();
				break;
			case "21":
				result = new SwitchInSlide();
				break;
			case "22":
				CornerRadius = 4.0;
				result = new SwitchInSlide
				{
					CornerRadius = new CornerRadius(CornerRadius)
				};
				break;
			case "23":
				CornerRadius = 12.0;
				result = new SwitchInSlide
				{
					CornerRadius = new CornerRadius(CornerRadius)
				};
				break;
			case "26":
				result = new SwitchOutSlide();
				break;
			}
		}
		return result;
	}

	public void OnContentControl_Loaded(object sender, RoutedEventArgs e)
	{
		OnContentControl = sender as ContentControl;
		RefreshContentControl();
	}

	public void OffContentControl_Loaded(object sender, RoutedEventArgs e)
	{
		OffContentControl = sender as ContentControl;
		RefreshContentControl();
	}

	public void RefreshContentControl()
	{
		string argKey = $"{ModeType}{FormType}";
		if (OnContentControl != null)
		{
			OnContentControlContent = GetDemoControl(argKey);
			OnContentControl.Content = OnContentControlContent;
		}
		if (OffContentControl != null)
		{
			OffContentControlContent = GetDemoControl(argKey);
			OffContentControl.Content = OffContentControlContent;
		}
		RefreshContentControlContentStyle();
	}

	private void RefreshContentControlContentStyle()
	{
		string argKey = $"{ModeType}{FormType}";
		if (OnContentControlContent != null && OffContentControlContent != null)
		{
			RefreshSwitchControlStyle(argKey, OnContentControlContent, OnColor, OffColor, CornerRadius, OnText, OffText);
			RefreshSwitchControlStyle(argKey, OffContentControlContent, OnColor, OffColor, CornerRadius, OnText, OffText, argIsChecked: false);
		}
	}

	public void RefreshSwitchControlStyle(string argKey, Control argControl, Brush argOnColor, string argOffColor, double argCornerRadius, string argOnText, string argOffText, bool argIsChecked = true)
	{
		if (argControl != null && !string.IsNullOrEmpty(argKey) && argOnColor != null && !string.IsNullOrEmpty(argOffColor))
		{
			switch (argKey)
			{
			case "11":
				argControl.SetValue(BaseSwitch.OnBackgroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffBackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			case "12":
				argControl.SetValue(BaseSwitch.OnBackgroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffBackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(SwitchButton.CornerRadiusProperty, new CornerRadius(argCornerRadius));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			case "13":
				argControl.SetValue(BaseSwitch.OnBackgroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffBackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(SwitchButton.CornerRadiusProperty, new CornerRadius(argCornerRadius));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			case "15":
				argControl.SetValue(BaseSwitch.OnForegroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffForegroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			case "21":
				argControl.SetValue(BaseSwitch.OnBackgroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffBackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			case "22":
				argControl.SetValue(BaseSwitch.OnBackgroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffBackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(SwitchInSlide.CornerRadiusProperty, new CornerRadius(argCornerRadius));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			case "23":
				argControl.SetValue(BaseSwitch.OnBackgroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffBackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(SwitchInSlide.CornerRadiusProperty, new CornerRadius(argCornerRadius));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			case "26":
				argControl.SetValue(BaseSwitch.OnBackgroundProperty, argOnColor);
				argControl.SetValue(BaseSwitch.OffBackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString(argOffColor)));
				argControl.SetValue(ToggleButton.IsCheckedProperty, argIsChecked);
				argControl.SetValue(BaseSwitch.OnTextProperty, argOnText);
				argControl.SetValue(BaseSwitch.OffTextProperty, argOffText);
				break;
			}
		}
	}

	public void Confirm()
	{
	}
}
