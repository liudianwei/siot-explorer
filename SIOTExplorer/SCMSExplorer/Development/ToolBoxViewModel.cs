using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development;

public class ToolBoxViewModel : Screen
{
	private bool m_isMaxSize = true;

	private string m_selectToolBoxFrameworkElementKey;

	private string m_dragDropToolBoxFrameworkElementKey;

	private IEventAggregator EventAggregator;

	private ScrollViewer scrollViewer;

	public bool IsMaxSize
	{
		get
		{
			return m_isMaxSize;
		}
		set
		{
			if (m_isMaxSize != value)
			{
				m_isMaxSize = value;
				OnPropertyChanged("IsMaxSize");
				RefreshSizeChange();
			}
		}
	}

	public BitmapImage ExpandImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ExpandImage");
			}
		}
	}

	public int ToolBoxWidth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ToolBoxWidth");
			}
		}
	}

	public static List<ToolItem> StandardToolBoxElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentStandardToolBoxElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentStandardToolBoxElement");
			}
		}
	}

	public static List<ToolItem> ButtonToolBoxElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentButtonToolBoxElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentButtonToolBoxElement");
			}
		}
	}

	public static List<ToolItem> TextToolBoxElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentTextToolBoxElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentTextToolBoxElement");
			}
		}
	}

	public static List<ToolItem> DynamicToolBoxElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentDynamicToolBoxElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentDynamicToolBoxElement");
			}
		}
	}

	public static List<ToolItem> EchartsElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentEchartsElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentEchartsElement");
			}
		}
	}

	public static List<ToolItem> ReportElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentReportElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentReportElement");
			}
		}
	}

	public static List<ToolItem> TDElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentTDElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentTDElement");
			}
		}
	}

	public static List<ToolItem> ElseElementList { get; set; } = new List<ToolItem>();

	public ToolItem CurrentElseElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentElseElement");
			}
		}
	}

	public string SelectToolBoxFrameworkElementKey
	{
		get
		{
			return m_selectToolBoxFrameworkElementKey;
		}
		set
		{
			if (!string.Equals(m_selectToolBoxFrameworkElementKey, value, StringComparison.Ordinal))
			{
				m_selectToolBoxFrameworkElementKey = value;
				OnPropertyChanged("SelectToolBoxFrameworkElementKey");
				if (!string.IsNullOrEmpty(m_selectToolBoxFrameworkElementKey))
				{
					PublishSelectEvent(m_selectToolBoxFrameworkElementKey);
				}
			}
		}
	}

	public string DragDropToolBoxFrameworkElementKey
	{
		get
		{
			return m_dragDropToolBoxFrameworkElementKey;
		}
		set
		{
			if (m_dragDropToolBoxFrameworkElementKey != value)
			{
				m_dragDropToolBoxFrameworkElementKey = value;
				OnPropertyChanged("DragDropToolBoxFrameworkElementKey");
				PublishDragDropEvent(m_dragDropToolBoxFrameworkElementKey);
			}
		}
	}

	public ToolBoxViewModel(IEventAggregator argEventAggregator)
	{
		ToolBoxWidth = 150;
		EventAggregator = argEventAggregator;
		RefreshSizeChange();
		InitToolBox();
	}

	public void InitToolBox()
	{
		InitStandardToolBox();
		InitButtonToolBox();
		InitTextToolBox();
		InitDynamicToolBox();
		InitEchartsToolBox();
		InitReportToolBox();
		Init3DViewToolBox();
		InitElseToolBox();
	}

	public void InitStandardToolBox()
	{
		StandardToolBoxElementList.Clear();
		string key = "select";
		BitmapImage bitmapImage = GetBitmapImage("Choice.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "选择"
		};
		StandardToolBoxElementList.Add(item);
		key = "line";
		bitmapImage = GetBitmapImage("StraightLine.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "直线"
		};
		StandardToolBoxElementList.Add(item);
		key = "solidrectangle";
		bitmapImage = GetBitmapImage("Rectangle.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "矩形"
		};
		StandardToolBoxElementList.Add(item);
		key = "solidellipse";
		bitmapImage = GetBitmapImage("Circular.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "圆形"
		};
		StandardToolBoxElementList.Add(item);
		key = "staticimage";
		bitmapImage = GetBitmapImage("Picture.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "图片"
		};
		StandardToolBoxElementList.Add(item);
		key = "statictext";
		bitmapImage = GetBitmapImage("DisplayBox.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "静态文本"
		};
		StandardToolBoxElementList.Add(item);
	}

	public void InitButtonToolBox()
	{
		ButtonToolBoxElementList.Clear();
		string key = "cornerbutton";
		BitmapImage bitmapImage = GetBitmapImage("CommonButton.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "控制按钮"
		};
		ButtonToolBoxElementList.Add(item);
		key = "pressbutton";
		bitmapImage = GetBitmapImage("SwitchButton2.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "点动按钮"
		};
		ButtonToolBoxElementList.Add(item);
		key = "switchinslide";
		bitmapImage = GetBitmapImage("SwitchButton.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "开关"
		};
		ButtonToolBoxElementList.Add(item);
		string key2 = "tabmodulebutton";
		BitmapImage bitmapImage2 = GetBitmapImage("ChangeButton.png", "ComponentBox");
		ToolItem item2 = new ToolItem
		{
			Key = key2,
			BI = bitmapImage2,
			Name = "跳转按钮"
		};
		ButtonToolBoxElementList.Add(item2);
		string key3 = "popupbutton";
		BitmapImage bitmapImage3 = GetBitmapImage("PopupButton.png", "ComponentBox");
		ToolItem item3 = new ToolItem
		{
			Key = key3,
			BI = bitmapImage3,
			Name = "弹窗按钮"
		};
		ButtonToolBoxElementList.Add(item3);
	}

	public void InitTextToolBox()
	{
		TextToolBoxElementList.Clear();
		string key = "datatextbox";
		BitmapImage bitmapImage = GetBitmapImage("input.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "数值输入"
		};
		TextToolBoxElementList.Add(item);
		key = "datatextblock";
		bitmapImage = GetBitmapImage("output.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "数值显示"
		};
		TextToolBoxElementList.Add(item);
		key = "rwtextbox";
		bitmapImage = GetBitmapImage("rw.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "读写框"
		};
		TextToolBoxElementList.Add(item);
		key = "matrixgrid";
		bitmapImage = GetBitmapImage("matrix.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "单点矩阵"
		};
		TextToolBoxElementList.Add(item);
		key = "matrixgridset";
		bitmapImage = GetBitmapImage("setmatrix.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "矩阵设定"
		};
		TextToolBoxElementList.Add(item);
		key = "alarmusercontrol";
		bitmapImage = GetBitmapImage("AlarmInfo.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "报警消息"
		};
		TextToolBoxElementList.Add(item);
	}

	public void InitDynamicToolBox()
	{
		DynamicToolBoxElementList.Clear();
		string key = "flowpipe";
		BitmapImage bitmapImage = GetBitmapImage("FPFlow.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "管道流动"
		};
		DynamicToolBoxElementList.Add(item);
		key = "tank";
		bitmapImage = GetBitmapImage("Tank.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "矩形填充"
		};
		DynamicToolBoxElementList.Add(item);
		key = "productflowwraper";
		bitmapImage = GetBitmapImage("PMFlow.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "产品流动"
		};
		DynamicToolBoxElementList.Add(item);
		key = "movableproductflowwraper";
		bitmapImage = GetBitmapImage("DynamicPMFlow.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "动态产品流动"
		};
		DynamicToolBoxElementList.Add(item);
		key = "ellipselamp";
		bitmapImage = GetBitmapImage("IndicatorLight.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "圆形状态灯"
		};
		DynamicToolBoxElementList.Add(item);
		key = "commonlamp";
		bitmapImage = GetBitmapImage("IndicatorBlock.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "矩形状态灯"
		};
		DynamicToolBoxElementList.Add(item);
		key = "dynamictext";
		bitmapImage = GetBitmapImage("TextBlock.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "动态文本"
		};
		DynamicToolBoxElementList.Add(item);
		key = "image";
		bitmapImage = GetBitmapImage("DynamicPicture.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "动态图"
		};
		DynamicToolBoxElementList.Add(item);
		key = "sycmediaplayer";
		bitmapImage = GetBitmapImage("MediaPlayer.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "视频"
		};
		DynamicToolBoxElementList.Add(item);
	}

	public void InitEchartsToolBox()
	{
		EchartsElementList.Clear();
		string key = "piechart";
		BitmapImage bitmapImage = GetBitmapImage("PieChartIcon.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "饼图"
		};
		EchartsElementList.Add(item);
		key = "dashboardchart";
		bitmapImage = GetBitmapImage("DashBoardIcon.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "仪表盘"
		};
		EchartsElementList.Add(item);
		key = "linechart";
		bitmapImage = GetBitmapImage("LineChartIcon.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "折线图"
		};
		EchartsElementList.Add(item);
		key = "barchart";
		bitmapImage = GetBitmapImage("ColumnChartIcon.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "柱形图"
		};
		EchartsElementList.Add(item);
		key = "linebarchart";
		bitmapImage = GetBitmapImage("PolylineColumnIcon.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "折线柱形图"
		};
		EchartsElementList.Add(item);
	}

	public void InitReportToolBox()
	{
		ReportElementList.Clear();
		string key = "parameterreport";
		BitmapImage bitmapImage = GetBitmapImage("ParameterReportIcon.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "自定义报表"
		};
		ReportElementList.Add(item);
	}

	public void Init3DViewToolBox()
	{
		TDElementList.Clear();
		string key = "tdview";
		BitmapImage bitmapImage = GetBitmapImage("TDWindowIcon.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "三维窗口"
		};
		TDElementList.Add(item);
	}

	public void InitElseToolBox()
	{
		ElseElementList.Clear();
		string key = "shadowcomboxbox";
		BitmapImage bitmapImage = GetBitmapImage("Combobox.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "下拉框"
		};
		ElseElementList.Add(item);
		key = "associatedatetimepicker";
		bitmapImage = GetBitmapImage("Timepicker.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "时间选择器"
		};
		ElseElementList.Add(item);
		key = "textimport";
		bitmapImage = GetBitmapImage("Textimport.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "文本输入"
		};
		ElseElementList.Add(item);
		key = "querybutton";
		bitmapImage = GetBitmapImage("Querybutton.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "查询"
		};
		ElseElementList.Add(item);
		key = "outputbutton";
		bitmapImage = GetBitmapImage("Outputbutton.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "导出"
		};
		ElseElementList.Add(item);
		key = "associatenumerical";
		bitmapImage = GetBitmapImage("AssociateNumerical.png", "ComponentBox");
		item = new ToolItem
		{
			Key = key,
			BI = bitmapImage,
			Name = "数值筛选"
		};
		ElseElementList.Add(item);
	}

	public static string GetToolBoxName(string argKey)
	{
		if (argKey == "switchbutton" || argKey == "switchbutton" || argKey == "switchoutslide" || argKey == "switchtext")
		{
			argKey = "switchinslide";
		}
		ToolItem toolItem = StandardToolBoxElementList.SingleOrDefault((ToolItem l) => l.Key == argKey);
		if (toolItem != null)
		{
			return toolItem.Name;
		}
		toolItem = ButtonToolBoxElementList.SingleOrDefault((ToolItem l) => l.Key == argKey);
		if (toolItem != null)
		{
			return toolItem.Name;
		}
		toolItem = TextToolBoxElementList.SingleOrDefault((ToolItem l) => l.Key == argKey);
		if (toolItem != null)
		{
			return toolItem.Name;
		}
		toolItem = DynamicToolBoxElementList.SingleOrDefault((ToolItem l) => l.Key == argKey);
		if (toolItem != null)
		{
			return toolItem.Name;
		}
		toolItem = EchartsElementList.SingleOrDefault((ToolItem l) => l.Key == argKey);
		if (toolItem != null)
		{
			return toolItem.Name;
		}
		toolItem = ReportElementList.SingleOrDefault((ToolItem l) => l.Key == argKey);
		if (toolItem != null)
		{
			return toolItem.Name;
		}
		toolItem = ElseElementList.SingleOrDefault((ToolItem l) => l.Key == argKey);
		if (toolItem != null)
		{
			return toolItem.Name;
		}
		return string.Empty;
	}

	public BitmapImage GetBitmapImage(string argName, string argCatalog = null)
	{
		try
		{
			string empty = string.Empty;
			empty = ((!string.IsNullOrEmpty(argCatalog)) ? ("pack://application:,,,/Image/" + argCatalog + "/" + argName) : ("pack://application:,,,/Image/" + argName));
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.UriSource = new Uri(empty);
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch (Exception exception)
		{
			SYCLog.Error($"构造{argName}图片BitmapImage失败", exception);
			return null;
		}
	}

	public void PublishSelectEvent(string argName)
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new ToolBoxSelectEvent
			{
				Key = argName
			});
		}
	}

	public void PublishDragDropEvent(string argName)
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new ToolBoxDragDropEvent
			{
				Key = argName
			});
		}
	}

	public void RefreshSizeChange()
	{
		if (IsMaxSize)
		{
			ExpandImage = GetBitmapImage("ComponentBoxConcealment.png", "ComponentBox");
			ToolBoxWidth = 150;
		}
		else
		{
			ExpandImage = GetBitmapImage("ComponentBoxDeployment.png", "ComponentBox");
			ToolBoxWidth = 70;
		}
	}

	public void StandardToolBoxListBox_SelectionChanged()
	{
		if (CurrentStandardToolBoxElement != null)
		{
			CurrentButtonToolBoxElement = null;
			CurrentTextToolBoxElement = null;
			CurrentDynamicToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentEchartsElement = null;
			CurrentReportElement = null;
			CurrentTDElement = null;
			CurrentElseElement = null;
		}
	}

	public void ButtonToolBoxListBox_SelectionChanged()
	{
		if (CurrentButtonToolBoxElement != null)
		{
			CurrentStandardToolBoxElement = null;
			CurrentTextToolBoxElement = null;
			CurrentDynamicToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentEchartsElement = null;
			CurrentReportElement = null;
			CurrentTDElement = null;
			CurrentElseElement = null;
		}
	}

	public void TextToolBoxListBox_SelectionChanged()
	{
		if (CurrentTextToolBoxElement != null)
		{
			CurrentStandardToolBoxElement = null;
			CurrentButtonToolBoxElement = null;
			CurrentDynamicToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentEchartsElement = null;
			CurrentReportElement = null;
			CurrentTDElement = null;
			CurrentElseElement = null;
		}
	}

	public void DynamicToolBoxListBox_SelectionChanged()
	{
		if (CurrentDynamicToolBoxElement != null)
		{
			CurrentStandardToolBoxElement = null;
			CurrentButtonToolBoxElement = null;
			CurrentTextToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentEchartsElement = null;
			CurrentReportElement = null;
			CurrentTDElement = null;
			CurrentElseElement = null;
		}
	}

	public void EchartsListBox_SelectionChanged()
	{
		if (CurrentEchartsElement != null)
		{
			CurrentStandardToolBoxElement = null;
			CurrentButtonToolBoxElement = null;
			CurrentTextToolBoxElement = null;
			CurrentDynamicToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentReportElement = null;
			CurrentTDElement = null;
			CurrentElseElement = null;
		}
	}

	public void TDListBox_SelectionChanged()
	{
		if (CurrentTDElement != null)
		{
			CurrentStandardToolBoxElement = null;
			CurrentButtonToolBoxElement = null;
			CurrentTextToolBoxElement = null;
			CurrentDynamicToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentReportElement = null;
			CurrentEchartsElement = null;
			CurrentElseElement = null;
		}
	}

	public void ReportListBox_SelectionChanged()
	{
		if (CurrentReportElement != null)
		{
			CurrentStandardToolBoxElement = null;
			CurrentButtonToolBoxElement = null;
			CurrentTextToolBoxElement = null;
			CurrentDynamicToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentEchartsElement = null;
			CurrentElseElement = null;
		}
	}

	public void ElseListBox_SelectionChanged()
	{
		if (CurrentElseElement != null)
		{
			CurrentStandardToolBoxElement = null;
			CurrentButtonToolBoxElement = null;
			CurrentTextToolBoxElement = null;
			CurrentDynamicToolBoxElement = null;
			DragDropToolBoxFrameworkElementKey = null;
			CurrentReportElement = null;
			CurrentTDElement = null;
			CurrentEchartsElement = null;
		}
	}

	public void ItemMouseUp(object sender, MouseEventArgs e)
	{
		if (sender != null)
		{
			SelectToolBoxFrameworkElementKey = null;
			if (sender is Label label)
			{
				ToolItem toolItem = label.DataContext as ToolItem;
				SelectToolBoxFrameworkElementKey = toolItem.Key;
			}
		}
	}

	public void ItemMouseMove(object sender, MouseEventArgs e)
	{
		if (sender != null && e.LeftButton == MouseButtonState.Pressed)
		{
			SelectToolBoxFrameworkElementKey = null;
			ToolItem toolItem = (sender as Label).DataContext as ToolItem;
			DragDropToolBoxFrameworkElementKey = toolItem.Key;
			SetToolBoxListNull();
		}
	}

	public void SetToolBoxListNull()
	{
		CurrentStandardToolBoxElement = null;
		CurrentButtonToolBoxElement = null;
		CurrentTextToolBoxElement = null;
		CurrentDynamicToolBoxElement = null;
		CurrentEchartsElement = null;
		CurrentReportElement = null;
		CurrentTDElement = null;
		CurrentElseElement = null;
	}

	public void ChangeSize()
	{
		IsMaxSize = !IsMaxSize;
	}

	public void ScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		scrollViewer = sender as ScrollViewer;
	}

	public void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
		e2.RoutedEvent = UIElement.MouseWheelEvent;
		e2.Source = sender;
		scrollViewer.RaiseEvent(e2);
	}
}
