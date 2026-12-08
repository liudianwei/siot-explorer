using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Chart.Bar.Data;
using Chart.Dashboard.Data;
using Chart.Line.Data;
using Chart.LineBar.Data;
using Chart.Model.Helpers;
using Chart.Pie.Data;
using ProductFlow;
using ProductFlow.Settings;
using ProductFlow.Settings.Information;
using SCMSDataBase;
using SCMSExplorer.Development.Windows;
using SCMSExplorer.Development.Windows.Animation;
using SCMSExplorer.Development.Windows.Animation.Alarm;
using SCMSExplorer.Pages;
using SCMSExplorerData;
using SCMSExplorerData.ControlEntities;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.HMIControlProperty;
using SYC.LogToFile;
using SYCCustomControl;
using SYCUserControl;
using Stylet;
using WpfAnimatedGif;

namespace SCMSExplorer.Development;

public class DesignerViewModel : Screen, IHandle<ToolBoxSelectEvent>, IHandle, IHandle<ToolBoxDragDropEvent>, IHandle<ChartAddControlEvent>
{
	[Serializable]
	public class ContentControlClipboardItem
	{
		public int ZIndex { get; set; }

		public string Control { get; set; }

		public object Data { get; set; }
	}

	public enum LineType
	{
		VerticalLeft,
		HorizontalTop,
		VerticalRight,
		HorizontalBottom
	}

	public class ElementLocation
	{
		public string ElementName { get; set; }

		public LineType LineType { get; set; }

		public double Value { get; set; }

		public double StartValue { get; set; }

		public double EndValue { get; set; }
	}

	private ControlProperty CP;

	private int CanCombine;

	private int CanSplit;

	private double AddContentControlRightMove = 20.0;

	private double AddContentControlBottomMove = 20.0;

	private double ReferenceLineExtendLength = 10.0;

	public int ElementCount;

	private int MinZIndex;

	private int MaxZIndex;

	public ViewInfos ViewInfoItem;

	public List<ControlGroupItem> ControlGroupList;

	public List<ControlGroupItem> SelectControlGroupList;

	public List<ControlGroupItem> AddSelectControlGroupList;

	private List<Line> GroupLineList;

	public List<ImageInfo> ImageList;

	public List<MediaInfo> MediaList;

	public List<DataAnimationItem> DataAnimationList;

	public List<DataStatusTextColorEffectAnimationItem> DataStatusTextColorEffectAnimationList;

	public List<InputDataItem> InputDataList;

	public List<RWDataItem> RWDataList;

	public List<CommonButtonGroupItem> CommonButtonGroupList;

	public List<CommonButtonItem> CommonButtonList;

	public List<PressButtonItem> PressButtonList;

	public List<TabModuleButtonParaItem> TabModuleButtonParaList;

	public List<TabModuleButtonItem> TabModuleButtonList;

	public List<PopupButtonItem> PopupButtonList;

	public List<SwitchItem> SwitchList;

	public List<StatusAnimationItem> StatusAnimationList;

	public List<TextAnimationItem> TextAnimationList;

	public List<ImageAnimationItem> ImageAnimationList;

	public List<PieChartElement> PieChartItemList;

	public List<DashboardChartElement> DashBoardChartItemList;

	public List<LineChartElement> LineChartItemList;

	public List<BarChartElement> BarChartItemList;

	public List<LineBarChartElement> LineBarChartItemList;

	public List<ScatterPlotChartDesignerItem> ScatterPlotChartItemList;

	public List<ElementItem> ElementList;

	public List<EventScriptItem> EventScriptList;

	public List<ParameterReportItem> ParameterReportItemtList;

	public List<TDDesignerItem> TDDesignerItemList;

	public List<AlarmGroupItem> AlarmGroupItemList;

	public List<AlarmTagItem> AlarmTagItemList;

	public List<AssociateComboBoxItem> ComboBoxList;

	public List<AssociateDateTimePickerItem> AssociateDateTimePickerList;

	public List<OutputButtonItem> OutputButtonList;

	public List<TextImportItem> TextImportList;

	public List<PrintingButtonItem> PrintingButtonList;

	public List<QueryButtonItem> QueryButtonList;

	public List<AssociateNumericalEntity> AssociateNumericalList;

	public List<ProductFlowElement> ProductFlowElementList;

	public List<MovableProductFlowElement> MovableProductFlowElementList;

	public List<FlowPipeAnimationItem> FlowPipeAnimationList;

	public List<TankAnimationItem> TankAnimationList;

	public List<MatrixGridAnimationItem> MatrixGridAnimationList;

	public List<MatrixGridSetAnimationItem> MatrixGridSetAnimationList;

	public List<AuthorityControlClass> AuthorityControlList;

	public List<KeyboardControl> KeyboardControlList;

	public List<UIElement> UIElementList;

	private Canvas m_currentCanvas;

	private double m_ViewHeight;

	private double m_ViewWidth;

	private Thickness m_ViewMargin;

	private bool AddSelectToolBoxFrameworkElementSignal;

	private System.Windows.Point CreateEleStartPos;

	private bool IsDragSelectAll;

	private System.Windows.Point SelectAllStartPos;

	public bool HasSelectAllRectangle;

	public double SelectAllRectangleLeft;

	public double SelectAllRectangleTop;

	public double SelectAllRectangleRight;

	public double SelectAllRectangleBottom;

	public Line SelectAllRectangleLeftLine;

	public Line SelectAllRectangleTopLine;

	public Line SelectAllRectangleRightLine;

	public Line SelectAllRectangleBottomLine;

	private System.Windows.Point SelectAllRectangleStartMovePos;

	private System.Windows.Point SelectStartMovePos;

	private bool CanCtrlCopy;

	private List<ElementLocation> ElementLocationList;

	private Line VerticalLeftLine;

	private Line HorizontalTopLine;

	private Line VerticalRightLine;

	private Line HorizontalBottomLine;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string ViewImagesDirectory;

	private bool HasCanvasContentControlMouseMove;

	private bool IsCanvasContentControlMouseMoveStart;

	private readonly TimeSpan rootKeyDownTime;

	private DateTime rootLastDateTime;

	private object rootSender;

	private Key rootKey;

	public static Dictionary<string, UIElement> ToolBoxElementList { get; set; } = new Dictionary<string, UIElement>();

	public bool ModifiedState
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ModifiedState");
			}
		}
	}

	public string FileName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FileName");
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

	public BasicUndoBuffer UndoBuff
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UndoBuff");
			}
		}
	}

	public Canvas CurrentCanvas
	{
		get
		{
			return m_currentCanvas;
		}
		set
		{
			if (m_currentCanvas != value)
			{
				m_currentCanvas = value;
				OnPropertyChanged("CurrentCanvas");
				UndoBuff = new BasicUndoBuffer(m_currentCanvas);
			}
		}
	}

	public ScrollViewer ViewScrollViewer
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ViewScrollViewer");
			}
		}
	}

	public double ViewHeight
	{
		get
		{
			return m_ViewHeight;
		}
		set
		{
			if (!(m_ViewHeight == value))
			{
				SetAndNotify(ref m_ViewHeight, value, "ViewHeight");
				OnPropertyChanged("ViewHeight");
			}
		}
	}

	public double ViewWidth
	{
		get
		{
			return m_ViewWidth;
		}
		set
		{
			if (!(m_ViewWidth == value))
			{
				SetAndNotify(ref m_ViewWidth, value, "ViewWidth");
				OnPropertyChanged("ViewWidth");
			}
		}
	}

	public Thickness ViewMargin
	{
		get
		{
			return m_ViewMargin;
		}
		set
		{
			if (!(m_ViewMargin == value))
			{
				SetAndNotify(ref m_ViewMargin, value, "ViewMargin");
				OnPropertyChanged("ViewMargin");
			}
		}
	}

	public double ViewZoomLevel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ViewZoomLevel");
			}
		}
	}

	public bool HasCutElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HasCutElement");
			}
		}
	}

	private bool HasSelectElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HasSelectElement");
			}
		}
	}

	public ContentControl CurrentSelectCanvasContentControl
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSelectCanvasContentControl");
			}
		}
	}

	public List<ContentControl> ContentControlList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ContentControlList");
			}
		}
	}

	public bool IsEditContentControl
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsEditContentControl");
			}
		}
	}

	public bool IsCanvasContentControlLeftButtonDown
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsCanvasContentControlLeftButtonDown");
			}
		}
	}

	public FrameworkElement SelectToolBoxFrameworkElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectToolBoxFrameworkElement");
			}
		}
	}

	public FrameworkElement DragDropToolBoxFrameworkElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DragDropToolBoxFrameworkElement");
			}
		}
	}

	public Type DragToolBoxFrameworkElementType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("DragToolBoxFrameworkElementType");
			}
		}
	}

	public static Action<Line> AddLineAction { get; set; }

	public static Action<Line> DeleteLineAction { get; set; }

	public event CanCombineEventHandler OnCanCombine;

	public event CanSplitEventHandler OnCanSplit;

	public event CanSelectAmountEventHandler OnSelectAmount;

	public DesignerViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argFileName, string argSourceFilePath, string argSaveFilePath, bool argHasModified = true)
	{
		FileName = string.Empty;
		FilePath = string.Empty;
		ViewInfoItem = new ViewInfos();
		ControlGroupList = new List<ControlGroupItem>();
		SelectControlGroupList = new List<ControlGroupItem>();
		AddSelectControlGroupList = new List<ControlGroupItem>();
		GroupLineList = new List<Line>();
		ImageList = new List<ImageInfo>();
		MediaList = new List<MediaInfo>();
		DataAnimationList = new List<DataAnimationItem>();
		DataStatusTextColorEffectAnimationList = new List<DataStatusTextColorEffectAnimationItem>();
		InputDataList = new List<InputDataItem>();
		RWDataList = new List<RWDataItem>();
		CommonButtonGroupList = new List<CommonButtonGroupItem>();
		CommonButtonList = new List<CommonButtonItem>();
		PressButtonList = new List<PressButtonItem>();
		TabModuleButtonParaList = new List<TabModuleButtonParaItem>();
		TabModuleButtonList = new List<TabModuleButtonItem>();
		PopupButtonList = new List<PopupButtonItem>();
		SwitchList = new List<SwitchItem>();
		StatusAnimationList = new List<StatusAnimationItem>();
		TextAnimationList = new List<TextAnimationItem>();
		ImageAnimationList = new List<ImageAnimationItem>();
		PieChartItemList = new List<PieChartElement>();
		DashBoardChartItemList = new List<DashboardChartElement>();
		LineChartItemList = new List<LineChartElement>();
		BarChartItemList = new List<BarChartElement>();
		LineBarChartItemList = new List<LineBarChartElement>();
		ScatterPlotChartItemList = new List<ScatterPlotChartDesignerItem>();
		ElementList = new List<ElementItem>();
		EventScriptList = new List<EventScriptItem>();
		ParameterReportItemtList = new List<ParameterReportItem>();
		TDDesignerItemList = new List<TDDesignerItem>();
		AlarmGroupItemList = new List<AlarmGroupItem>();
		AlarmTagItemList = new List<AlarmTagItem>();
		ComboBoxList = new List<AssociateComboBoxItem>();
		AssociateDateTimePickerList = new List<AssociateDateTimePickerItem>();
		OutputButtonList = new List<OutputButtonItem>();
		TextImportList = new List<TextImportItem>();
		PrintingButtonList = new List<PrintingButtonItem>();
		QueryButtonList = new List<QueryButtonItem>();
		AssociateNumericalList = new List<AssociateNumericalEntity>();
		ProductFlowElementList = new List<ProductFlowElement>();
		MovableProductFlowElementList = new List<MovableProductFlowElement>();
		FlowPipeAnimationList = new List<FlowPipeAnimationItem>();
		TankAnimationList = new List<TankAnimationItem>();
		MatrixGridAnimationList = new List<MatrixGridAnimationItem>();
		MatrixGridSetAnimationList = new List<MatrixGridSetAnimationItem>();
		AuthorityControlList = new List<AuthorityControlClass>();
		KeyboardControlList = new List<KeyboardControl>();
		UIElementList = new List<UIElement>();
		ViewZoomLevel = 1.0;
		ContentControlList = new List<ContentControl>();
		CanCtrlCopy = true;
		ElementLocationList = new List<ElementLocation>();
		ViewImagesDirectory = AppDomain.CurrentDomain.BaseDirectory + "ViewImages\\";
		rootKeyDownTime = TimeSpan.FromMilliseconds(50.0);
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		FilePath = argSaveFilePath;
		FileName = argFileName;
		ModifiedState = argHasModified;
		if (!string.IsNullOrEmpty(argSourceFilePath))
		{
			OpenView(argSourceFilePath);
		}
		else
		{
			SYCMessageBox.Show($"打开的界面<{argSourceFilePath}>不存在！");
		}
	}

	public DesignerViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argFileName, string argSaveFilePath, bool argHasModified = true)
	{
		FileName = string.Empty;
		FilePath = string.Empty;
		ViewInfoItem = new ViewInfos();
		ControlGroupList = new List<ControlGroupItem>();
		SelectControlGroupList = new List<ControlGroupItem>();
		AddSelectControlGroupList = new List<ControlGroupItem>();
		GroupLineList = new List<Line>();
		ImageList = new List<ImageInfo>();
		MediaList = new List<MediaInfo>();
		DataAnimationList = new List<DataAnimationItem>();
		DataStatusTextColorEffectAnimationList = new List<DataStatusTextColorEffectAnimationItem>();
		InputDataList = new List<InputDataItem>();
		RWDataList = new List<RWDataItem>();
		CommonButtonGroupList = new List<CommonButtonGroupItem>();
		CommonButtonList = new List<CommonButtonItem>();
		PressButtonList = new List<PressButtonItem>();
		TabModuleButtonParaList = new List<TabModuleButtonParaItem>();
		TabModuleButtonList = new List<TabModuleButtonItem>();
		PopupButtonList = new List<PopupButtonItem>();
		SwitchList = new List<SwitchItem>();
		StatusAnimationList = new List<StatusAnimationItem>();
		TextAnimationList = new List<TextAnimationItem>();
		ImageAnimationList = new List<ImageAnimationItem>();
		PieChartItemList = new List<PieChartElement>();
		DashBoardChartItemList = new List<DashboardChartElement>();
		LineChartItemList = new List<LineChartElement>();
		BarChartItemList = new List<BarChartElement>();
		LineBarChartItemList = new List<LineBarChartElement>();
		ScatterPlotChartItemList = new List<ScatterPlotChartDesignerItem>();
		ElementList = new List<ElementItem>();
		EventScriptList = new List<EventScriptItem>();
		ParameterReportItemtList = new List<ParameterReportItem>();
		TDDesignerItemList = new List<TDDesignerItem>();
		AlarmGroupItemList = new List<AlarmGroupItem>();
		AlarmTagItemList = new List<AlarmTagItem>();
		ComboBoxList = new List<AssociateComboBoxItem>();
		AssociateDateTimePickerList = new List<AssociateDateTimePickerItem>();
		OutputButtonList = new List<OutputButtonItem>();
		TextImportList = new List<TextImportItem>();
		PrintingButtonList = new List<PrintingButtonItem>();
		QueryButtonList = new List<QueryButtonItem>();
		AssociateNumericalList = new List<AssociateNumericalEntity>();
		ProductFlowElementList = new List<ProductFlowElement>();
		MovableProductFlowElementList = new List<MovableProductFlowElement>();
		FlowPipeAnimationList = new List<FlowPipeAnimationItem>();
		TankAnimationList = new List<TankAnimationItem>();
		MatrixGridAnimationList = new List<MatrixGridAnimationItem>();
		MatrixGridSetAnimationList = new List<MatrixGridSetAnimationItem>();
		AuthorityControlList = new List<AuthorityControlClass>();
		KeyboardControlList = new List<KeyboardControl>();
		UIElementList = new List<UIElement>();
		ViewZoomLevel = 1.0;
		ContentControlList = new List<ContentControl>();
		CanCtrlCopy = true;
		ElementLocationList = new List<ElementLocation>();
		ViewImagesDirectory = AppDomain.CurrentDomain.BaseDirectory + "ViewImages\\";
		rootKeyDownTime = TimeSpan.FromMilliseconds(50.0);
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		FilePath = argSaveFilePath;
		FileName = argFileName;
		ModifiedState = argHasModified;
		OpenView(argSaveFilePath);
		LoadToolBoxUIElementList();
		AddLineAction = (Line a) =>
		{
			AddLine(a);
		};
		DeleteLineAction = (Line a) =>
		{
			DeleteLine(a);
		};
	}

	public DesignerViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argFileName, string argSaveFilePath, int argHeight, int argWidth, System.Windows.Media.Brush argBrush, bool argHasModified = true)
	{
		FileName = string.Empty;
		FilePath = string.Empty;
		ViewInfoItem = new ViewInfos();
		ControlGroupList = new List<ControlGroupItem>();
		SelectControlGroupList = new List<ControlGroupItem>();
		AddSelectControlGroupList = new List<ControlGroupItem>();
		GroupLineList = new List<Line>();
		ImageList = new List<ImageInfo>();
		MediaList = new List<MediaInfo>();
		DataAnimationList = new List<DataAnimationItem>();
		DataStatusTextColorEffectAnimationList = new List<DataStatusTextColorEffectAnimationItem>();
		InputDataList = new List<InputDataItem>();
		RWDataList = new List<RWDataItem>();
		CommonButtonGroupList = new List<CommonButtonGroupItem>();
		CommonButtonList = new List<CommonButtonItem>();
		PressButtonList = new List<PressButtonItem>();
		TabModuleButtonParaList = new List<TabModuleButtonParaItem>();
		TabModuleButtonList = new List<TabModuleButtonItem>();
		PopupButtonList = new List<PopupButtonItem>();
		SwitchList = new List<SwitchItem>();
		StatusAnimationList = new List<StatusAnimationItem>();
		TextAnimationList = new List<TextAnimationItem>();
		ImageAnimationList = new List<ImageAnimationItem>();
		PieChartItemList = new List<PieChartElement>();
		DashBoardChartItemList = new List<DashboardChartElement>();
		LineChartItemList = new List<LineChartElement>();
		BarChartItemList = new List<BarChartElement>();
		LineBarChartItemList = new List<LineBarChartElement>();
		ScatterPlotChartItemList = new List<ScatterPlotChartDesignerItem>();
		ElementList = new List<ElementItem>();
		EventScriptList = new List<EventScriptItem>();
		ParameterReportItemtList = new List<ParameterReportItem>();
		TDDesignerItemList = new List<TDDesignerItem>();
		AlarmGroupItemList = new List<AlarmGroupItem>();
		AlarmTagItemList = new List<AlarmTagItem>();
		ComboBoxList = new List<AssociateComboBoxItem>();
		AssociateDateTimePickerList = new List<AssociateDateTimePickerItem>();
		OutputButtonList = new List<OutputButtonItem>();
		TextImportList = new List<TextImportItem>();
		PrintingButtonList = new List<PrintingButtonItem>();
		QueryButtonList = new List<QueryButtonItem>();
		AssociateNumericalList = new List<AssociateNumericalEntity>();
		ProductFlowElementList = new List<ProductFlowElement>();
		MovableProductFlowElementList = new List<MovableProductFlowElement>();
		FlowPipeAnimationList = new List<FlowPipeAnimationItem>();
		TankAnimationList = new List<TankAnimationItem>();
		MatrixGridAnimationList = new List<MatrixGridAnimationItem>();
		MatrixGridSetAnimationList = new List<MatrixGridSetAnimationItem>();
		AuthorityControlList = new List<AuthorityControlClass>();
		KeyboardControlList = new List<KeyboardControl>();
		UIElementList = new List<UIElement>();
		ViewZoomLevel = 1.0;
		ContentControlList = new List<ContentControl>();
		CanCtrlCopy = true;
		ElementLocationList = new List<ElementLocation>();
		ViewImagesDirectory = AppDomain.CurrentDomain.BaseDirectory + "ViewImages\\";
		rootKeyDownTime = TimeSpan.FromMilliseconds(50.0);
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		FilePath = argSaveFilePath;
		FileName = argFileName;
		ModifiedState = argHasModified;
		OpenView(argHeight, argWidth, argBrush);
		LoadToolBoxUIElementList();
		AddLineAction = (Line a) =>
		{
			AddLine(a);
		};
		DeleteLineAction = (Line a) =>
		{
			DeleteLine(a);
		};
	}

	public void Handle(ToolBoxSelectEvent argMessage)
	{
		if (argMessage != null && !string.IsNullOrEmpty(argMessage.Key))
		{
			string key = argMessage.Key;
			if (ToolBoxElementList.ContainsKey(key))
			{
				DragDropToolBoxFrameworkElement = null;
				SelectToolBoxFrameworkElement = (FrameworkElement)ToolBoxElementList[key];
			}
			ClearContentControlList();
		}
	}

	public void Handle(ToolBoxDragDropEvent argMessage)
	{
		if (argMessage == null || string.IsNullOrEmpty(argMessage.Key))
		{
			return;
		}
		string key = argMessage.Key;
		if (ToolBoxElementList.ContainsKey(key))
		{
			SelectToolBoxFrameworkElement = null;
			DragDropToolBoxFrameworkElement = (FrameworkElement)ToolBoxElementList[key];
			if (DragDropToolBoxFrameworkElement != null)
			{
				DragToolBoxFrameworkElementType = DragDropToolBoxFrameworkElement.GetType();
				DataObject data = new DataObject(DragToolBoxFrameworkElementType, DragDropToolBoxFrameworkElement);
				DragDrop.DoDragDrop(DragDropToolBoxFrameworkElement, data, DragDropEffects.Copy | DragDropEffects.Move);
			}
			else
			{
				DragToolBoxFrameworkElementType = null;
			}
		}
	}

	public void Handle(ChartAddControlEvent argMessage)
	{
		if (argMessage == null || DevelopmentViewModel.CurrentDesignerViewModel.FileName != FileName)
		{
			return;
		}
		string key = argMessage.Type.ToString().ToLower();
		if (ToolBoxElementList.ContainsKey(key))
		{
			DragDropToolBoxFrameworkElement = null;
			SelectToolBoxFrameworkElement = (FrameworkElement)ToolBoxElementList[key];
			System.Windows.Point position = default;
			if (CurrentSelectCanvasContentControl != null)
			{
				position.X = Canvas.GetLeft(CurrentSelectCanvasContentControl);
				position.Y = Canvas.GetTop(CurrentSelectCanvasContentControl);
			}
			else
			{
				position.X = CurrentCanvas.Width / 2.0;
				position.Y = CurrentCanvas.Height / 2.0;
			}
			CheckCanvasControlPosition(ref position);
			AddSelectToolBoxFrameworkElement(position, position, argMessage.EleName);
		}
	}

	public void InitCanCombineSplit()
	{
		SetCanCombine(1);
		SetCanSplit(1);
	}

	private void SetCanCombine(int argCanCombine)
	{
		if (OnCanCombine != null)
		{
			CanCombine = argCanCombine;
			bool argCanDo = argCanCombine == 0;
			OnCanCombine(this, new CanDoEventArgs(argCanDo));
		}
	}

	private void SetCanSplit(int argCanSplit)
	{
		if (OnCanSplit != null)
		{
			CanSplit = argCanSplit;
			bool argCanDo = argCanSplit == 0;
			OnCanSplit(this, new CanDoEventArgs(argCanDo));
		}
	}

	private void OnRaiseSelectAmount(int argAmount)
	{
		OnSelectAmount?.Invoke(this, new SelectAmountEventArgs(argAmount));
	}

	public void LoadToolBoxUIElementList()
	{
		ToolBoxElementList.Clear();
		ToolBoxElementList.Add("select", null);
		Line line = new Line();
		line.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxLineStyle"]);
		ToolBoxElementList.Add("line", line);
		System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle();
		rectangle.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxRectangleStyle"]);
		ToolBoxElementList.Add("rectangle", rectangle);
		Ellipse ellipse = new Ellipse();
		ellipse.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxEllipseStyle"]);
		ToolBoxElementList.Add("ellipse", ellipse);
		SolidRectangle solidRectangle = new SolidRectangle();
		solidRectangle.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxSolidRectangleStyle"]);
		ToolBoxElementList.Add("solidrectangle", solidRectangle);
		SolidEllipse solidEllipse = new SolidEllipse();
		solidEllipse.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxSolidEllipseStyle"]);
		ToolBoxElementList.Add("solidellipse", solidEllipse);
		StaticImage staticImage = new StaticImage();
		BitmapImage value = new BitmapImage(new Uri("/Image/Picture.png", UriKind.Relative));
		ImageBehavior.SetAnimatedSource(staticImage, value);
		ToolBoxElementList.Add("staticimage", staticImage);
		CornerButton cornerButton = new CornerButton();
		cornerButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxCornerButtonStyle"]);
		cornerButton.Content = "控制按钮";
		ToolBoxElementList.Add("cornerbutton", cornerButton);
		PressButton pressButton = new PressButton();
		pressButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxPressButtonStyle"]);
		pressButton.Content = "点动按钮";
		ToolBoxElementList.Add("pressbutton", pressButton);
		TabModuleButton tabModuleButton = new TabModuleButton();
		tabModuleButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxTabModuleButtonStyle"]);
		tabModuleButton.Content = "跳转按钮";
		ToolBoxElementList.Add("tabmodulebutton", tabModuleButton);
		PopupButton popupButton = new PopupButton();
		popupButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxPopupButtonStyle"]);
		popupButton.Content = "弹窗按钮";
		ToolBoxElementList.Add("popupbutton", popupButton);
		SwitchInSlide value2 = new SwitchInSlide();
		ToolBoxElementList.Add("switchinslide", value2);
		StaticTextBlock staticTextBlock = new StaticTextBlock();
		staticTextBlock.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxStaticTextBlockStyle"]);
		staticTextBlock.Text = "静态文本";
		ToolBoxElementList.Add("statictextblock", staticTextBlock);
		StaticText staticText = new StaticText();
		staticText.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxStaticTextStyle"]);
		staticText.Text = "静态文本";
		ToolBoxElementList.Add("statictext", staticText);
		TextBox textBox = new TextBox();
		textBox.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxTextBoxStyle"]);
		ToolBoxElementList.Add("textbox", textBox);
		DataTextBox dataTextBox = new DataTextBox();
		dataTextBox.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxDataTextBoxStyle"]);
		ToolBoxElementList.Add("datatextbox", dataTextBox);
		DataTextBlock dataTextBlock = new DataTextBlock();
		dataTextBlock.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxDataTextBlockStyle"]);
		ToolBoxElementList.Add("datatextblock", dataTextBlock);
		RWTextBox rWTextBox = new RWTextBox();
		rWTextBox.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxRWTextBoxStyle"]);
		ToolBoxElementList.Add("rwtextbox", rWTextBox);
		MatrixGrid matrixGrid = new MatrixGrid();
		matrixGrid.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxMatrixGridStyle"]);
		ToolBoxElementList.Add("matrixgrid", matrixGrid);
		MatrixGridSet matrixGridSet = new MatrixGridSet();
		matrixGridSet.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxMatrixGridSetStyle"]);
		ToolBoxElementList.Add("matrixgridset", matrixGridSet);
		AlarmUserControl alarmUserControl = new AlarmUserControl();
		alarmUserControl.AlarmAmount = 0;
		alarmUserControl.WraperBorderBrush = ((LinearGradientBrush)alarmUserControl.WraperBorderBrush).Clone();
		ToolBoxElementList.Add("alarmusercontrol", alarmUserControl);
		CommonLamp value3 = new CommonLamp();
		ToolBoxElementList.Add("commonlamp", value3);
		EllipseLamp value4 = new EllipseLamp();
		ToolBoxElementList.Add("ellipselamp", value4);
		DynamicText dynamicText = new DynamicText();
		dynamicText.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxDynamicTextStyle"]);
		ToolBoxElementList.Add("dynamictext", dynamicText);
		System.Windows.Controls.Image image = new System.Windows.Controls.Image();
		BitmapImage value5 = new BitmapImage(new Uri("/Image/DynamicPicture.png", UriKind.Relative));
		ImageBehavior.SetAnimatedSource(image, value5);
		ToolBoxElementList.Add("image", image);
		SYCMediaPlayer sYCMediaPlayer = new SYCMediaPlayer();
		sYCMediaPlayer.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxSYCMediaPlayerStyle"]);
		ToolBoxElementList.Add("sycmediaplayer", sYCMediaPlayer);
		PieChart pieChart = new PieChart();
		pieChart.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxPieChartStyle"]);
		ToolBoxElementList.Add("piechart", pieChart);
		DashBoardChart dashBoardChart = new DashBoardChart();
		dashBoardChart.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxDashBoardStyle"]);
		ToolBoxElementList.Add("dashboardchart", dashBoardChart);
		LineChart lineChart = new LineChart();
		lineChart.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxLineChartStyle"]);
		ToolBoxElementList.Add("linechart", lineChart);
		BarChart barChart = new BarChart();
		barChart.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxBarChartStyle"]);
		ToolBoxElementList.Add("barchart", barChart);
		ScatterPlotChart scatterPlotChart = new ScatterPlotChart();
		scatterPlotChart.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxScatterPlotStyle"]);
		ToolBoxElementList.Add("scatterplotchart", scatterPlotChart);
		LineBarChart lineBarChart = new LineBarChart();
		lineBarChart.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxLineBarChartStyle"]);
		ToolBoxElementList.Add("linebarchart", lineBarChart);
		ParameterReport parameterReport = new ParameterReport();
		parameterReport.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxParameterReportStyle"]);
		ToolBoxElementList.Add("parameterreport", parameterReport);
		TDView tDView = new TDView();
		tDView.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxTDViewStyle"]);
		ToolBoxElementList.Add("tdview", tDView);
		ShadowComboxBox value6 = new ShadowComboxBox();
		ToolBoxElementList.Add("shadowcomboxbox", value6);
		ToolBoxElementList.Add("combobox", value6);
		AssociateDateTimePicker associateDateTimePicker = new AssociateDateTimePicker();
		associateDateTimePicker.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxAssociateDateTimePickerStyle"]);
		associateDateTimePicker.SelectedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		ToolBoxElementList.Add("associatedatetimepicker", associateDateTimePicker);
		OutputButton outputButton = new OutputButton();
		outputButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxOutputButtonStyle"]);
		outputButton.Content = "导出";
		ToolBoxElementList.Add("outputbutton", outputButton);
		TextImport textImport = new TextImport();
		textImport.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxTextImportStyle"]);
		textImport.HitText = "请输入关键字查询";
		ToolBoxElementList.Add("textimport", textImport);
		PrintingButton printingButton = new PrintingButton();
		printingButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxPrintingButtonStyle"]);
		printingButton.Content = "打印";
		ToolBoxElementList.Add("printingbutton", printingButton);
		QueryButton queryButton = new QueryButton();
		queryButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxQueryButtonStyle"]);
		queryButton.Content = "查询";
		ToolBoxElementList.Add("querybutton", queryButton);
		AssociateNumerical associateNumerical = new AssociateNumerical();
		associateNumerical.SetAllEnable(enable: false);
		ToolBoxElementList.Add("associatenumerical", associateNumerical);
		ProductFlowWraper value7 = new ProductFlowWraper();
		ToolBoxElementList.Add("productflowwraper", value7);
		MovableProductFlowWraper value8 = new MovableProductFlowWraper();
		ToolBoxElementList.Add("movableproductflowwraper", value8);
		FlowPipe value9 = new FlowPipe();
		ToolBoxElementList.Add("flowpipe", value9);
		Tank value10 = new Tank();
		ToolBoxElementList.Add("tank", value10);
	}

	public void MainCanvasBorder_Loaded(object sender, RoutedEventArgs e)
	{
		if (CurrentCanvas != null)
		{
			(sender as Border).Child = CurrentCanvas;
			UpdateDisplayZoomView();
			CurrentCanvas.SizeChanged += (object s, SizeChangedEventArgs a) =>
			{
				UpdateDisplayZoomView();
			};
		}
	}

	public void MainScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		ViewScrollViewer = sender as ScrollViewer;
	}

	public void UpdateDisplayZoomView(bool focusCursor = false)
	{
		if (CurrentCanvas == null)
		{
			return;
		}
		ViewHeight = CurrentCanvas.Height * ViewZoomLevel;
		ViewWidth = CurrentCanvas.Width * ViewZoomLevel;
		int num = 0;
		int num2 = 0;
		int num5;
		int num6;
		if (focusCursor)
		{
			System.Windows.Point position = Mouse.GetPosition(CurrentCanvas);
			System.Windows.Point position2 = Mouse.GetPosition(View);
			double num3 = position.X * ViewZoomLevel;
			double num4 = position.Y * ViewZoomLevel;
			num5 = (int)(position2.X - num3);
			num6 = (int)(position2.Y - num4);
			if (num5 < 0)
			{
				num = Math.Abs(num5);
				num5 = 0;
				ViewScrollViewer.ScrollToHorizontalOffset(num);
			}
			if (num6 < 0)
			{
				num2 = Math.Abs(num6);
				num6 = 0;
				ViewScrollViewer.ScrollToVerticalOffset(num2);
			}
		}
		else
		{
			num5 = (int)(((View as UserControl).ActualWidth - CurrentCanvas.Width) / 2.0 * ViewZoomLevel);
			num6 = (int)(((View as UserControl).ActualHeight - CurrentCanvas.Height) / 2.0 * ViewZoomLevel);
			num5 = ((num5 > 0) ? num5 : 0);
			num6 = ((num6 > 0) ? num6 : 0);
		}
		ViewMargin = new Thickness(num5, num6, num, num2);
	}

	public string MainCanvasAddFrameworkElement(FrameworkElement argEle, double argCanvasLeft, double argCanvasTop, double argElementWidth = 100.0, double argElementHeight = 30.0, bool argIsNeedClearContentControlList = true, string argEleName = null)
	{
		int num = (int)argCanvasLeft;
		int num2 = (int)argCanvasTop;
		int num3 = (int)argElementWidth;
		int num4 = (int)argElementHeight;
		ModifiedState = true;
		ElementCount++;
		string text = argEle.GetType().Name;
		if (text.StartsWith("Switch"))
		{
			text = "Switch";
		}
		string text2 = text + ElementCount;
		if (text.StartsWith("ShadowComboxBox"))
		{
			text2 = "ComboBox" + ElementCount;
			text = "ComboBox";
		}
		if (argEleName != null)
		{
			text2 = argEleName;
		}
		argEle.Name = text2;
		ElementList.Add(new ElementItem
		{
			EleName = text2,
			EleType = text
		});
		switch (text)
		{
		case "TextImport":
			TextImportList.Add(new TextImportItem
			{
				ElementName = text2
			});
			break;
		case "ComboBox":
			ComboBoxList.Add(new AssociateComboBoxItem
			{
				ElementName = text2
			});
			break;
		case "AssociateDateTimePicker":
			AssociateDateTimePickerList.Add(new AssociateDateTimePickerItem
			{
				ElementName = text2
			});
			break;
		case "QueryButton":
			QueryButtonList.Add(new QueryButtonItem
			{
				ElementName = text2
			});
			break;
		case "PrintingButton":
			PrintingButtonList.Add(new PrintingButtonItem
			{
				ElementName = text2
			});
			break;
		case "OutputButton":
			OutputButtonList.Add(new OutputButtonItem
			{
				ElementName = text2
			});
			break;
		case "AssociateNumerical":
			AssociateNumericalList.Add(new AssociateNumericalEntity
			{
				ElementName = text2
			});
			if (num3 == 100)
			{
				num3 = 300;
				num4 = 36;
			}
			break;
		case "Line":
			num4 = 6;
			break;
		}
		if (argIsNeedClearContentControlList)
		{
			ClearContentControlList(argIsNeedClearCurrentSelectCanvasContentControl: false);
		}
		Grid grid = new Grid();
		grid.Children.Add(argEle);
		if (CurrentSelectCanvasContentControl != null)
		{
			DevelopmentViewModel.EditorViewModel.SaveChange();
		}
		CurrentSelectCanvasContentControl = new ContentControl();
		MaxZIndex++;
		Panel.SetZIndex(CurrentSelectCanvasContentControl, MaxZIndex);
		CurrentSelectCanvasContentControl.Width = num3;
		CurrentSelectCanvasContentControl.Height = num4;
		CurrentSelectCanvasContentControl.Tag = text;
		if (argEle is Line)
		{
			Line obj = argEle as Line;
			double y = (obj.Y2 = num4 / 2);
			obj.Y1 = y;
			obj.X2 = num3;
		}
		else if (argEle is FlowPipe)
		{
			(argEle as FlowPipe).LineLength = num3;
		}
		CurrentSelectCanvasContentControl.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["DesignerItemStyle"]);
		CurrentSelectCanvasContentControl.SetValue(Canvas.LeftProperty, (double)num);
		CurrentSelectCanvasContentControl.SetValue(Canvas.TopProperty, (double)num2);
		CurrentSelectCanvasContentControl.Content = grid;
		UndoBuff.AddCommand(new AddGraphicsObject(CurrentSelectCanvasContentControl)
		{
			DeletedAction = (UIElement u) =>
			{
				DeleteFrameworkElementName(GetContentControlName(u as ContentControl));
			}
		});
		MainCanvasAddContentControlEvent(CurrentSelectCanvasContentControl);
		Selector.SetIsSelected(CurrentSelectCanvasContentControl, isSelected: true);
		DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(CurrentSelectCanvasContentControl);
		UpdateAndAddElementLocationList(CurrentSelectCanvasContentControl);
		ContentControlList.Add(CurrentSelectCanvasContentControl);
		int count = ContentControlList.Count;
		OnRaiseSelectAmount(count);
		if (count > 1)
		{
			SetCanCombine(0);
		}
		else if (count > 0)
		{
			SetCanCombine(2);
		}
		return text2;
	}

	public void MainCanvasAddCopyContentControls(List<ContentControl> argContentControls, double argAddContentControlRightMove = 0.0, double argAddContentControlBottomMove = 0.0)
	{
		int num = (int)argAddContentControlRightMove;
		int num2 = (int)argAddContentControlBottomMove;
		if (argContentControls == null)
		{
			return;
		}
		ModifiedState = true;
		foreach (ContentControl argContentControl in argContentControls)
		{
			if (argContentControl == null)
			{
				continue;
			}
			FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement(argContentControl);
			if (contentControlFrameworkElement == null)
			{
				continue;
			}
			string sourceEleName = GetContentControlName(argContentControl);
			FrameworkElement frameworkElement = null;
			if (contentControlFrameworkElement is AssociateNumerical)
			{
				AssociateNumerical associateNumerical = new AssociateNumerical
				{
					Name = typeof(AssociateNumerical).Name
				};
				associateNumerical.ViewModel = new AssociateNumericalEntity();
				((AssociateNumerical)contentControlFrameworkElement).StyleCopy(associateNumerical);
				frameworkElement = associateNumerical;
			}
			else if (contentControlFrameworkElement is AlarmUserControl)
			{
				AlarmUserControl obj = contentControlFrameworkElement as AlarmUserControl;
				AlarmUserControl alarmUserControl = new AlarmUserControl
				{
					Name = typeof(AlarmUserControl).Name
				};
				obj.StyleCopyTo(alarmUserControl);
				frameworkElement = alarmUserControl;
			}
			else
			{
				frameworkElement = XamlCloneFrameworkElement(contentControlFrameworkElement);
			}
			PasteImage(frameworkElement);
			double left = Canvas.GetLeft(argContentControl);
			double top = Canvas.GetTop(argContentControl);
			left += (double)num;
			top += (double)num2;
			double width = argContentControl.Width;
			double height = argContentControl.Height;
			ElementCount++;
			string text = frameworkElement.GetType().Name;
			if (text.StartsWith("Switch"))
			{
				text = "Switch";
			}
			string eleName = frameworkElement.Name;
			if (eleName.StartsWith(text))
			{
				eleName = text + ElementCount;
			}
			else if (ElementList.Where((ElementItem p) => p.EleName == eleName).Count() > 0)
			{
				int num3 = eleName.Length - 1;
				while (num3 >= 0 && char.IsDigit(eleName[num3]))
				{
					num3--;
				}
				eleName = eleName.Substring(0, num3 + 1) + ElementCount;
			}
			frameworkElement.Name = eleName;
			ElementList.Add(new ElementItem
			{
				EleName = eleName,
				EleType = text
			});
			Grid grid = new Grid();
			grid.Children.Add(frameworkElement);
			CurrentSelectCanvasContentControl = XamlCloneFrameworkElement(argContentControl);
			MaxZIndex++;
			Panel.SetZIndex(CurrentSelectCanvasContentControl, MaxZIndex);
			CurrentSelectCanvasContentControl.Width = width;
			CurrentSelectCanvasContentControl.Height = height;
			CurrentSelectCanvasContentControl.Tag = text;
			if (frameworkElement is Line)
			{
				Line obj2 = frameworkElement as Line;
				double y = (obj2.Y2 = height / 2.0);
				obj2.Y1 = y;
				obj2.X2 = width;
			}
			else if (frameworkElement is FlowPipe)
			{
				(frameworkElement as FlowPipe).LineLength = width;
			}
			CurrentSelectCanvasContentControl.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["DesignerItemStyle"]);
			CurrentSelectCanvasContentControl.SetValue(Canvas.LeftProperty, left);
			CurrentSelectCanvasContentControl.SetValue(Canvas.TopProperty, top);
			CurrentSelectCanvasContentControl.Content = grid;
			EventScriptItem[] array = DevelopmentViewModel.SourceDesignerViewModel.EventScriptList.Where((EventScriptItem x) => x.ElementName == sourceEleName).ToArray();
			if (array != null && array.Length != 0)
			{
				List<EventScriptItem> eventScriptList = DevelopmentViewModel.CurrentDesignerViewModel.EventScriptList;
				EventScriptItem[] array2 = array;
				foreach (EventScriptItem eventScriptItem in array2)
				{
					eventScriptList.Add(new EventScriptItem
					{
						ID = Guid.NewGuid().ToString(),
						ElementName = frameworkElement.Name,
						EventType = eventScriptItem.EventType,
						NO = eventScriptItem.NO,
						Period = eventScriptItem.Period,
						Script = eventScriptItem.Script,
						ScriptName = eventScriptItem.ScriptName
					});
				}
			}
			MainCanvasAddContentControlEvent(CurrentSelectCanvasContentControl);
			Selector.SetIsSelected(CurrentSelectCanvasContentControl, isSelected: true);
			UpdateAndAddElementLocationList(CurrentSelectCanvasContentControl);
			ContentControlList.Add(CurrentSelectCanvasContentControl);
			int count = ContentControlList.Count;
			OnRaiseSelectAmount(count);
			if (count > 1)
			{
				SetCanCombine(0);
			}
			else if (count > 0)
			{
				SetCanCombine(2);
			}
			CopyAnimationInfo(contentControlFrameworkElement, eleName, frameworkElement);
		}
		if (DevelopmentViewModel.SourceDesignerViewModel.HasCutElement)
		{
			foreach (ContentControl argContentControl2 in argContentControls)
			{
				string contentControlName = GetContentControlName(argContentControl2);
				if (!string.IsNullOrEmpty(contentControlName))
				{
					DevelopmentViewModel.SourceDesignerViewModel.DeleteFrameworkElementName(contentControlName);
				}
			}
			DevelopmentViewModel.SourceDesignerViewModel.HasCutElement = false;
		}
		DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(ContentControlList);
		if (ContentControlList != null && ContentControlList.Count > 0)
		{
			List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			UndoBuff.AddCommand(new AddGraphicsObject(els)
			{
				DeletedAction = (UIElement u) =>
				{
					DeleteFrameworkElementName(GetContentControlName(u as ContentControl));
				}
			});
		}
	}

	public string MainCanvasAddFrameworkElementUnSelect(FrameworkElement argEle, ContentControl argContentControl, double argCanvasLeft, double argCanvasTop, double argElementWidth = 100.0, double argElementHeight = 30.0)
	{
		int num = (int)argCanvasLeft;
		int num2 = (int)argCanvasTop;
		int num3 = (int)argElementWidth;
		int num4 = (int)argElementHeight;
		ModifiedState = true;
		ElementCount++;
		string text = argEle.GetType().Name;
		if (text.StartsWith("Switch"))
		{
			text = "Switch";
		}
		string text2 = (argEle.Name = text + ElementCount);
		ElementList.Add(new ElementItem
		{
			EleName = text2,
			EleType = text
		});
		Grid grid = new Grid();
		grid.Children.Add(argEle);
		ContentControl contentControl = XamlCloneFrameworkElement(argContentControl);
		MaxZIndex++;
		Panel.SetZIndex(contentControl, MaxZIndex);
		contentControl.Width = num3;
		contentControl.Height = num4;
		contentControl.Tag = text;
		if (argEle is Line)
		{
			Line obj = argEle as Line;
			double y = (obj.Y2 = num4 / 2);
			obj.Y1 = y;
			obj.X2 = num3;
		}
		else if (argEle is FlowPipe)
		{
			(argEle as FlowPipe).LineLength = num3;
		}
		contentControl.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["DesignerItemStyle"]);
		contentControl.SetValue(Canvas.LeftProperty, num);
		contentControl.SetValue(Canvas.TopProperty, num2);
		contentControl.Content = grid;
		UndoBuff.AddCommand(new AddGraphicsObject(contentControl)
		{
			DeletedAction = (UIElement u) =>
			{
				DeleteFrameworkElementName(GetContentControlName(u as ContentControl));
			}
		});
		MainCanvasAddContentControlEvent(contentControl);
		Selector.SetIsSelected(contentControl, isSelected: false);
		UpdateAndAddElementLocationList(contentControl);
		return text2;
	}

	public void MainCanvasAddContentControlEvent(ContentControl argContentControl)
	{
		argContentControl.PreviewMouseLeftButtonDown += CanvasContentControl_PreviewMouseLeftButtonDown;
		argContentControl.PreviewMouseLeftButtonUp += CanvasContentControl_PreviewMouseLeftButtonUp;
		argContentControl.SizeChanged += CanvasContentControl_SizeChanged;
		argContentControl.MouseDoubleClick += CanvasContentControl_MouseDoubleClick;
		argContentControl.LostFocus += (object sender, RoutedEventArgs e) =>
		{
			IsEditContentControl = false;
		};
	}

	public void CanvasContentControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (CurrentSelectCanvasContentControl == null)
		{
			return;
		}
		double actualWidth = CurrentSelectCanvasContentControl.ActualWidth;
		double actualHeight = CurrentSelectCanvasContentControl.ActualHeight;
		FrameworkElement ele = GetContentControlFrameworkElement(CurrentSelectCanvasContentControl);
		if (ele == null || string.IsNullOrEmpty(ele.Name))
		{
			return;
		}
		string text = ele.GetType().Name.ToLower();
		switch (text)
		{
		case "statictext":
			IsEditContentControl = true;
			break;
		case "datatextblock":
		{
			DataAnimationViewModel dataAnimationViewModel = new DataAnimationViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(dataAnimationViewModel) ?? true)
			{
				(ele as DataTextBlock).Text = dataAnimationViewModel.TagName;
			}
			break;
		}
		case "textbox":
		{
			InputDataViewModel viewModel3 = new InputDataViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			WindowManager.ShowDialog(viewModel3);
			break;
		}
		case "datatextbox":
		{
			InputDataViewModel inputDataViewModel = new InputDataViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(inputDataViewModel) ?? true)
			{
				(ele as DataTextBox).Text = inputDataViewModel.TagName;
			}
			break;
		}
		case "rwtextbox":
		{
			RWTextBoxViewModel rWTextBoxViewModel = new RWTextBoxViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(rWTextBoxViewModel) ?? true)
			{
				(ele as RWTextBox).Text = rWTextBoxViewModel.TagName;
			}
			break;
		}
		case "matrixgrid":
		{
			MatrixGridViewModel viewModel = new MatrixGridViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(viewModel) ?? true)
			{
				MatrixGrid argMatrixGrid = ele as MatrixGrid;
				BuildMatrixGrid(argMatrixGrid);
			}
			break;
		}
		case "matrixgridset":
		{
			MatrixGridSetViewModel viewModel7 = new MatrixGridSetViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(viewModel7) ?? true)
			{
				MatrixGridSet argMatrixGrid2 = ele as MatrixGridSet;
				BuildMatrixGridSet(argMatrixGrid2);
			}
			break;
		}
		case "alarmusercontrol":
		{
			AlarmControlViewModel viewModel6 = new AlarmControlViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(viewModel6) ?? false)
			{
				AlarmGroupItemList.FirstOrDefault((AlarmGroupItem x) => x.ElementName == ele.Name);
			}
			break;
		}
		case "dynamictext":
		{
			DynamicText argDynamicText = ele as DynamicText;
			TextAnimationViewModel textAnimationViewModel = new TextAnimationViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(textAnimationViewModel) ?? true)
			{
				SetDynamicTextFirstStyle(ele.Name, argDynamicText, textAnimationViewModel.AllCornerRadius, textAnimationViewModel.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "cornerbutton":
		{
			CornerButton argCornerButton2 = ele as CornerButton;
			CommonButtonViewModel commonButtonViewModel = new CommonButtonViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, argCornerButton2);
			if (WindowManager.ShowDialog(commonButtonViewModel) ?? true)
			{
				SetCornerButtonFirstStyle(ele.Name, argCornerButton2, commonButtonViewModel.AllForeground, commonButtonViewModel.AllBackground, commonButtonViewModel.AllBorder, commonButtonViewModel.AllCornerRadius, commonButtonViewModel.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "pressbutton":
		{
			PressButton argPressButton = ele as PressButton;
			PressButtonViewModel pressButtonViewModel = new PressButtonViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, argPressButton);
			if (WindowManager.ShowDialog(pressButtonViewModel) ?? true)
			{
				SetPressButtonFirstStyle(ele.Name, argPressButton, pressButtonViewModel.AllForeground, pressButtonViewModel.AllBackground, pressButtonViewModel.AllBorder, pressButtonViewModel.AllCornerRadius, pressButtonViewModel.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "tabmodulebutton":
		{
			TabModuleButton argCornerButton = ele as TabModuleButton;
			TabModuleViewModel tabModuleViewModel = new TabModuleViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, argCornerButton);
			if (WindowManager.ShowDialog(tabModuleViewModel) ?? true)
			{
				SetTabModuleButtonFirstStyle(ele.Name, argCornerButton, tabModuleViewModel.AllForeground, tabModuleViewModel.AllBackground, tabModuleViewModel.AllBorder, tabModuleViewModel.AllCornerRadius, tabModuleViewModel.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "popupbutton":
		{
			PopupButton argCornerButton3 = ele as PopupButton;
			PopupButtonViewModel popupButtonViewModel = new PopupButtonViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, FilePath, argCornerButton3);
			if (WindowManager.ShowDialog(popupButtonViewModel) ?? true)
			{
				SetPopupButtonFirstStyle(ele.Name, argCornerButton3, popupButtonViewModel.AllForeground, popupButtonViewModel.AllBackground, popupButtonViewModel.AllBorder, popupButtonViewModel.AllCornerRadius, popupButtonViewModel.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "switchbutton":
		case "switchtext":
		case "switchinslide":
		case "switchoutslide":
		{
			BaseSwitch argSwitch = ele as BaseSwitch;
			object value = ele.GetValue(Control.FontFamilyProperty);
			object value2 = ele.GetValue(Control.FontSizeProperty);
			object value3 = ele.GetValue(Control.FontWeightProperty);
			SwitchViewModel switchViewModel = new SwitchViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, argSwitch);
			if (!(WindowManager.ShowDialog(switchViewModel) ?? true))
			{
				break;
			}
			if (string.IsNullOrEmpty(switchViewModel.TagID))
			{
				SwitchInSlide switchInSlide = new SwitchInSlide();
				switchInSlide.Name = ele.Name;
				switchInSlide.SetValue(Control.FontFamilyProperty, value);
				switchInSlide.SetValue(Control.FontSizeProperty, value2);
				switchInSlide.SetValue(Control.FontWeightProperty, value3);
				Grid grid = new Grid();
				grid.Children.Add(switchInSlide);
				CurrentSelectCanvasContentControl.Content = grid;
				DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(CurrentSelectCanvasContentControl);
				break;
			}
			string argKey = $"{switchViewModel.ModeType}{switchViewModel.FormType}";
			Control demoControl = switchViewModel.GetDemoControl(argKey);
			if (demoControl != null)
			{
				demoControl.Name = ele.Name;
				demoControl.SetValue(Control.FontFamilyProperty, value);
				demoControl.SetValue(Control.FontSizeProperty, value2);
				demoControl.SetValue(Control.FontWeightProperty, value3);
				Grid grid2 = new Grid();
				grid2.Children.Add(demoControl);
				CurrentSelectCanvasContentControl.Content = grid2;
				switchViewModel.RefreshSwitchControlStyle(argKey, demoControl, switchViewModel.OnColor, switchViewModel.OffColor, switchViewModel.CornerRadius, switchViewModel.OnText, switchViewModel.OffText);
				DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(CurrentSelectCanvasContentControl);
			}
			break;
		}
		case "ellipselamp":
		{
			EllipseLampAnimationViewModel viewModel5 = new EllipseLampAnimationViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, 1, null);
			if (WindowManager.ShowDialog(viewModel5) ?? true)
			{
				EllipseLamp argEllipseLamp = ele as EllipseLamp;
				SetEllipseLampFirstStyle(ele.Name, argEllipseLamp);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "commonlamp":
		{
			CommonLampAnimationViewModel viewModel4 = new CommonLampAnimationViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(viewModel4) ?? true)
			{
				CommonLamp argCommonLamp = ele as CommonLamp;
				SetCommonLampFirstStyle(ele.Name, argCommonLamp);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "image":
		{
			ImageAnimationViewModel viewModel2 = new ImageAnimationViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			if (WindowManager.ShowDialog(viewModel2) ?? true)
			{
				System.Windows.Controls.Image argImage = ele as System.Windows.Controls.Image;
				SetImageFirstStyle(ele.Name, argImage);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "piechart":
		{
			Charts charts3 = ele as Charts;
			PieChartViewModel pieChartViewModel = new PieChartViewModel(WindowManager, ViewManager, EventAggregator, FileName, ele.Name);
			if (WindowManager.ShowDialog(pieChartViewModel) ?? true)
			{
				charts3.oVisibility = Visibility.Visible;
				BitmapImage bitmapImage3 = new BitmapImage();
				bitmapImage3.BeginInit();
				bitmapImage3.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage3.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage3.UriSource = new Uri(pieChartViewModel.CurrentImagePath);
				charts3.ImageSource2 = bitmapImage3.UriSource;
				DevelopmentViewModel.EditorViewModel.Load();
				bitmapImage3.EndInit();
			}
			break;
		}
		case "dashboardchart":
		{
			Charts charts2 = ele as Charts;
			DashBoardChartViewModel dashBoardChartViewModel = new DashBoardChartViewModel(WindowManager, ViewManager, EventAggregator, FileName, ele.Name);
			if (WindowManager.ShowDialog(dashBoardChartViewModel) ?? true)
			{
				charts2.oVisibility = Visibility.Visible;
				BitmapImage bitmapImage2 = new BitmapImage();
				bitmapImage2.BeginInit();
				bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage2.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage2.UriSource = new Uri(dashBoardChartViewModel.CurrentImagePath);
				charts2.ImageSource2 = bitmapImage2.UriSource;
				DevelopmentViewModel.EditorViewModel.Load();
				bitmapImage2.EndInit();
			}
			break;
		}
		case "linechart":
		{
			Charts charts = ele as Charts;
			LineChartViewModel lineChartViewModel = new LineChartViewModel(WindowManager, ViewManager, EventAggregator, FileName, ele.Name);
			if (WindowManager.ShowDialog(lineChartViewModel) ?? true)
			{
				charts.oVisibility = Visibility.Visible;
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage.UriSource = new Uri(lineChartViewModel.CurrentImagePath);
				charts.ImageSource2 = bitmapImage.UriSource;
				DevelopmentViewModel.EditorViewModel.Load();
				bitmapImage.EndInit();
			}
			break;
		}
		case "barchart":
		{
			Charts charts5 = ele as Charts;
			BarChartViewModel barChartViewModel = new BarChartViewModel(WindowManager, ViewManager, EventAggregator, FileName, ele.Name);
			if (WindowManager.ShowDialog(barChartViewModel) ?? true)
			{
				charts5.oVisibility = Visibility.Visible;
				BitmapImage bitmapImage5 = new BitmapImage();
				bitmapImage5.BeginInit();
				bitmapImage5.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage5.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage5.UriSource = new Uri(barChartViewModel.CurrentImagePath);
				charts5.ImageSource2 = bitmapImage5.UriSource;
				DevelopmentViewModel.EditorViewModel.Load();
				bitmapImage5.EndInit();
			}
			break;
		}
		case "linebarchart":
		{
			Charts charts4 = ele as Charts;
			LineBarChartViewModel lineBarChartViewModel = new LineBarChartViewModel(WindowManager, ViewManager, EventAggregator, FileName, ele.Name);
			if (WindowManager.ShowDialog(lineBarChartViewModel) ?? true)
			{
				charts4.oVisibility = Visibility.Visible;
				BitmapImage bitmapImage4 = new BitmapImage();
				bitmapImage4.BeginInit();
				bitmapImage4.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage4.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage4.UriSource = new Uri(lineBarChartViewModel.CurrentImagePath);
				charts4.ImageSource2 = bitmapImage4.UriSource;
				DevelopmentViewModel.EditorViewModel.Load();
				bitmapImage4.EndInit();
			}
			break;
		}
		case "parameterreport":
		{
			ParameterReportViewModel viewModel9 = new ParameterReportViewModel(WindowManager, ViewManager, EventAggregator, FileName, ele.Name, actualWidth, actualHeight);
			_ = WindowManager.ShowDialog(viewModel9) ?? true;
			break;
		}
		case "tdview":
		{
			TDViewViewModel viewModel8 = new TDViewViewModel(WindowManager, ViewManager, EventAggregator, FileName, ele.Name, actualWidth, actualHeight);
			_ = WindowManager.ShowDialog(viewModel8) ?? true;
			break;
		}
		case "outputbutton":
		{
			OutputButton outputButton = ele as OutputButton;
			AssociateOutputButtonViewModel associateOutputButtonViewModel2 = new AssociateOutputButtonViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, outputButton);
			if (WindowManager.ShowDialog(associateOutputButtonViewModel2) ?? true)
			{
				SetOutputButtonFirstStyle(ele.Name, outputButton, associateOutputButtonViewModel2.AllForeground, associateOutputButtonViewModel2.AllBackground, associateOutputButtonViewModel2.AllBorder, associateOutputButtonViewModel2.AllCornerRadius, associateOutputButtonViewModel2.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "printingbutton":
		{
			PrintingButton printingButton = ele as PrintingButton;
			AssociateOutputButtonViewModel associateOutputButtonViewModel = new AssociateOutputButtonViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, printingButton);
			if (WindowManager.ShowDialog(associateOutputButtonViewModel) ?? true)
			{
				SetPrintingButtonFirstStyle(ele.Name, printingButton, associateOutputButtonViewModel.AllForeground, associateOutputButtonViewModel.AllBackground, associateOutputButtonViewModel.AllBorder, associateOutputButtonViewModel.AllCornerRadius, associateOutputButtonViewModel.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "querybutton":
		{
			QueryButton argQueryButton = ele as QueryButton;
			QueryButtonViewModel queryButtonViewModel = new QueryButtonViewModel(WindowManager, ViewManager, EventAggregator, ele.Name, argQueryButton);
			if (WindowManager.ShowDialog(queryButtonViewModel) ?? true)
			{
				SetQueryButtonFirstStyle(ele.Name, argQueryButton, queryButtonViewModel.AllForeground, queryButtonViewModel.AllBackground, queryButtonViewModel.AllBorder, queryButtonViewModel.AllCornerRadius, queryButtonViewModel.AllBorderThickness);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "productflowwraper":
		case "movableproductflowwraper":
		{
			ProductFlowWraper productFlowWraper = (ProductFlowWraper)ele;
			IndexProductFlowViewModel indexProductFlowViewModel = null;
			bool flag = productFlowWraper is MovableProductFlowWraper;
			if (productFlowWraper.DataContext is IndexProductFlowViewModel)
			{
				indexProductFlowViewModel = productFlowWraper.DataContext as IndexProductFlowViewModel;
			}
			else if (productFlowWraper.Content is FrameworkElement frameworkElement)
			{
				indexProductFlowViewModel = frameworkElement.DataContext as IndexProductFlowViewModel;
			}
			ProductFlowElement productFlowElement = null;
			productFlowElement = ((!flag) ? DevelopmentViewModel.CurrentDesignerViewModel.ProductFlowElementList.FirstOrDefault((ProductFlowElement x) => x.ElementName == ele.Name) : DevelopmentViewModel.CurrentDesignerViewModel.MovableProductFlowElementList.FirstOrDefault((MovableProductFlowElement x) => x.ElementName == ele.Name));
			ProductFlowSettingViewModel productFlowSettingViewModel = new ProductFlowSettingViewModel(WindowManager, ViewManager, EventAggregator, productFlowElement, ele is MovableProductFlowWraper);
			if (text == "movableproductflowwraper")
			{
				productFlowSettingViewModel.Title = "动态产品流动控件";
			}
			productFlowSettingViewModel.Element.Left = Canvas.GetLeft(ele);
			productFlowSettingViewModel.Element.Top = Canvas.GetLeft(ele);
			productFlowSettingViewModel.Element.Width = ele.ActualWidth;
			productFlowSettingViewModel.Element.Height = ele.ActualHeight;
			double boxWidth = (productFlowSettingViewModel.ProcuctFlowView.Width = productFlowSettingViewModel.Element.Width * 260.0 / 238.0);
			productFlowSettingViewModel.BoxWidth = boxWidth;
			boxWidth = (productFlowSettingViewModel.ProcuctFlowView.Height = productFlowSettingViewModel.Element.Height * 374.0 / 352.0);
			productFlowSettingViewModel.BoxHeight = boxWidth;
			if (productFlowElement == null && productFlowSettingViewModel.Element != null)
			{
				productFlowSettingViewModel.Element.ElementName = ele.Name;
			}
			if (WindowManager.ShowDialog(productFlowSettingViewModel) ?? true)
			{
				indexProductFlowViewModel.DataContainer = productFlowSettingViewModel.ProcuctFlowViewModel.DataContainer;
				indexProductFlowViewModel.Element = CloneHelper.CloneByBinary(productFlowSettingViewModel.Element);
				if (productFlowWraper.Content is FrameworkElement)
				{
					((FrameworkElement)productFlowWraper.Content).Margin = new Thickness(indexProductFlowViewModel.Element.StartPoint.X.Value, indexProductFlowViewModel.Element.StartPoint.Y.Value, 0.0, 0.0);
				}
			}
			break;
		}
		case "flowpipe":
		{
			FlowPipe flowPipe = ele as FlowPipe;
			FlowPipeAnimationViewModel flowPipeAnimationViewModel = new FlowPipeAnimationViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			flowPipeAnimationViewModel.DemoFill = flowPipe.Fill;
			flowPipeAnimationViewModel.LineVisibility = flowPipe.LineVisibility;
			flowPipeAnimationViewModel.DefaultColor = flowPipe.LineStroke.ToString();
			if (WindowManager.ShowDialog(flowPipeAnimationViewModel) ?? true)
			{
				flowPipe.LineVisibility = flowPipeAnimationViewModel.LineVisibility;
				SetFlowPipeFirstStyle(ele.Name, flowPipe, flowPipeAnimationViewModel.DefaultColor);
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		case "tank":
		{
			Tank tank = ele as Tank;
			TankAnimationViewModel tankAnimationViewModel = new TankAnimationViewModel(WindowManager, ViewManager, EventAggregator, ele.Name);
			tankAnimationViewModel.TankLiquidHeight = tank.TankLiquidHeight;
			tankAnimationViewModel.TankLiquidMin = tank.TankLiquidMin;
			tankAnimationViewModel.TankLiquidMax = tank.TankLiquidMax;
			tankAnimationViewModel.CornerRadius = tank.CornerRadius.BottomLeft;
			tankAnimationViewModel.Fill = tank.Fill;
			tankAnimationViewModel.TankWall = tank.TankWall;
			tankAnimationViewModel.TankWallFill = tank.TankWallFill;
			tankAnimationViewModel.FontColor = tank.TankTextForeground.ToString();
			tankAnimationViewModel.FontSize = tank.TankTextFontSize;
			tankAnimationViewModel.TankOrientation = tank.TankOrientation;
			if (WindowManager.ShowDialog(tankAnimationViewModel) ?? true)
			{
				SetTankFirstStyle(ele.Name, tank, tankAnimationViewModel.DefaultColor);
				tank.TankTextForeground = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(tankAnimationViewModel.FontColor));
				tank.TankTextFontSize = tankAnimationViewModel.FontSize;
				tank.TankOrientation = tankAnimationViewModel.TankOrientation;
				tank.TankText = tankAnimationViewModel.TankText;
				tank.TankLiquidHeight = tankAnimationViewModel.TankLiquidHeight;
				tank.TankLiquidMin = tankAnimationViewModel.TankLiquidMin;
				tank.TankLiquidMax = tankAnimationViewModel.TankLiquidMax;
				DevelopmentViewModel.EditorViewModel.Load();
			}
			break;
		}
		}
	}

	private void SetDynamicTextFirstStyle(string argElementName, DynamicText argDynamicText, double argCornerRadius, double argBorderThickness)
	{
		if (argDynamicText == null)
		{
			return;
		}
		List<TextAnimationItem> list = TextAnimationList.Where((TextAnimationItem l) => l.ElementName == argElementName && !l.IsDefault).ToList();
		if (list != null && list.Count > 0)
		{
			TextAnimationItem textAnimationItem = list.OrderBy((TextAnimationItem l) => l.NO).First();
			if (textAnimationItem != null)
			{
				argDynamicText.CornerRadius = new CornerRadius(argCornerRadius);
				argDynamicText.BorderThickness = new Thickness(argBorderThickness);
				argDynamicText.Text = textAnimationItem.Text;
				if (!string.IsNullOrEmpty(textAnimationItem.ForegroundColor))
				{
					argDynamicText.Foreground = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(textAnimationItem.ForegroundColor));
				}
				if (argBorderThickness > 0.0 && !string.IsNullOrEmpty(textAnimationItem.BackgroundColor))
				{
					argDynamicText.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(textAnimationItem.BackgroundColor));
				}
				else
				{
					argDynamicText.Background = System.Windows.Media.Brushes.Transparent;
				}
				if (argBorderThickness > 0.0 && !string.IsNullOrEmpty(textAnimationItem.BorderColor))
				{
					argDynamicText.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(textAnimationItem.BorderColor));
				}
				else
				{
					argDynamicText.BorderBrush = System.Windows.Media.Brushes.Transparent;
				}
			}
		}
		else
		{
			DynamicText dynamicText = new DynamicText();
			dynamicText.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxDynamicTextStyle"]);
			argDynamicText.Text = "动态文本";
			argDynamicText.CornerRadius = dynamicText.CornerRadius;
			argDynamicText.BorderThickness = new Thickness(1.0);
			argDynamicText.Foreground = dynamicText.Foreground;
			argDynamicText.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argDynamicText.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetCornerButtonFirstStyle(string argElementName, CornerButton argCornerButton, System.Windows.Media.Brush argForeground, System.Windows.Media.Brush argBackground, System.Windows.Media.Brush argBorder, double argCornerRadius, double argBorderThickness)
	{
		if (argCornerButton == null)
		{
			return;
		}
		CommonButtonGroupItem item = CommonButtonGroupList.SingleOrDefault((CommonButtonGroupItem l) => l.ElementName == argElementName);
		List<CommonButtonItem> list = new List<CommonButtonItem>();
		if (item != null)
		{
			list = CommonButtonList.Where((CommonButtonItem l) => l.GroupID == item.GroupID).ToList();
		}
		if (list != null && list.Count > 0)
		{
			argCornerButton.CornerRadius = new CornerRadius(argCornerRadius);
			argCornerButton.BorderThickness = new Thickness(argBorderThickness);
			if (argForeground != null)
			{
				argCornerButton.Foreground = argForeground;
			}
			if (argBackground != null)
			{
				argCornerButton.Background = argBackground;
			}
			if (argBorder != null)
			{
				argCornerButton.BorderBrush = argBorder;
			}
		}
		else
		{
			CornerButton cornerButton = new CornerButton();
			cornerButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxCornerButtonStyle"]);
			argCornerButton.Content = "控制按钮";
			argCornerButton.CornerRadius = cornerButton.CornerRadius;
			argCornerButton.BorderThickness = new Thickness(1.0);
			argCornerButton.Foreground = cornerButton.Foreground;
			argCornerButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argCornerButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetPressButtonFirstStyle(string argElementName, PressButton argPressButton, System.Windows.Media.Brush argForeground, System.Windows.Media.Brush argBackground, System.Windows.Media.Brush argBorder, double argCornerRadius, double argBorderThickness)
	{
		if (argPressButton == null)
		{
			return;
		}
		List<PressButtonItem> list = PressButtonList.Where((PressButtonItem l) => l.ElementName == argElementName).ToList();
		if (list != null && list.Count > 0)
		{
			argPressButton.CornerRadius = new CornerRadius(argCornerRadius);
			argPressButton.BorderThickness = new Thickness(argBorderThickness);
			if (argForeground != null)
			{
				argPressButton.Foreground = argForeground;
			}
			if (argBackground != null)
			{
				argPressButton.Background = argBackground;
			}
			if (argBorder != null)
			{
				argPressButton.BorderBrush = argBorder;
			}
		}
		else
		{
			PressButton pressButton = new PressButton();
			pressButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxPressButtonStyle"]);
			argPressButton.Content = "点动按钮";
			argPressButton.CornerRadius = pressButton.CornerRadius;
			argPressButton.BorderThickness = new Thickness(1.0);
			argPressButton.Foreground = pressButton.Foreground;
			argPressButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argPressButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetPopupButtonFirstStyle(string argElementName, PopupButton argCornerButton, System.Windows.Media.Brush argForeground, System.Windows.Media.Brush argBackground, System.Windows.Media.Brush argBorder, double argCornerRadius, double argBorderThickness)
	{
		if (argCornerButton == null)
		{
			return;
		}
		List<PopupButtonItem> list = PopupButtonList.Where((PopupButtonItem l) => l.ElementName == argElementName).ToList();
		if (list != null && list.Count > 0)
		{
			argCornerButton.CornerRadius = new CornerRadius(argCornerRadius);
			argCornerButton.BorderThickness = new Thickness(argBorderThickness);
			if (argForeground != null)
			{
				argCornerButton.Foreground = argForeground;
			}
			if (argBackground != null)
			{
				argCornerButton.Background = argBackground;
			}
			if (argBorder != null)
			{
				argCornerButton.BorderBrush = argBorder;
			}
		}
		else
		{
			PopupButton popupButton = new PopupButton();
			popupButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxPopupButtonStyle"]);
			argCornerButton.Content = "弹窗按钮";
			argCornerButton.CornerRadius = popupButton.CornerRadius;
			argCornerButton.BorderThickness = new Thickness(1.0);
			argCornerButton.Foreground = popupButton.Foreground;
			argCornerButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argCornerButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetTabModuleButtonFirstStyle(string argElementName, TabModuleButton argCornerButton, System.Windows.Media.Brush argForeground, System.Windows.Media.Brush argBackground, System.Windows.Media.Brush argBorder, double argCornerRadius, double argBorderThickness)
	{
		if (argCornerButton == null)
		{
			return;
		}
		List<TabModuleButtonItem> list = TabModuleButtonList.Where((TabModuleButtonItem l) => l.ElementName == argElementName).ToList();
		if (list != null && list.Count > 0)
		{
			argCornerButton.CornerRadius = new CornerRadius(argCornerRadius);
			argCornerButton.BorderThickness = new Thickness(argBorderThickness);
			if (argForeground != null)
			{
				argCornerButton.Foreground = argForeground;
			}
			if (argBackground != null)
			{
				argCornerButton.Background = argBackground;
			}
			if (argBorder != null)
			{
				argCornerButton.BorderBrush = argBorder;
			}
		}
		else
		{
			TabModuleButton tabModuleButton = new TabModuleButton();
			tabModuleButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxTabModuleButtonStyle"]);
			argCornerButton.Content = "切换按钮";
			argCornerButton.CornerRadius = tabModuleButton.CornerRadius;
			argCornerButton.BorderThickness = new Thickness(1.0);
			argCornerButton.Foreground = tabModuleButton.Foreground;
			argCornerButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argCornerButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetEllipseLampFirstStyle(string argElementName, EllipseLamp argEllipseLamp)
	{
		if (argEllipseLamp == null)
		{
			return;
		}
		List<StatusAnimationItem> list = StatusAnimationList.Where((StatusAnimationItem l) => l.ElementName == argElementName && !l.IsDefault).ToList();
		if (list != null && list.Count > 0)
		{
			StatusAnimationItem statusAnimationItem = list.OrderBy((StatusAnimationItem l) => l.NO).First();
			if (statusAnimationItem != null && !string.IsNullOrEmpty(statusAnimationItem.Color))
			{
				argEllipseLamp.Fill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(statusAnimationItem.Color));
			}
		}
		else
		{
			EllipseLamp ellipseLamp = new EllipseLamp();
			ellipseLamp.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxEllipseLampStyle"]);
			argEllipseLamp.Fill = ellipseLamp.Fill;
		}
	}

	private void SetCommonLampFirstStyle(string argElementName, CommonLamp argCommonLamp)
	{
		if (argCommonLamp == null)
		{
			return;
		}
		List<StatusAnimationItem> list = StatusAnimationList.Where((StatusAnimationItem l) => l.ElementName == argElementName && !l.IsDefault).ToList();
		if (list != null && list.Count > 0)
		{
			StatusAnimationItem statusAnimationItem = list.OrderBy((StatusAnimationItem l) => l.NO).First();
			if (statusAnimationItem != null && !string.IsNullOrEmpty(statusAnimationItem.Color))
			{
				argCommonLamp.Fill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(statusAnimationItem.Color));
			}
		}
		else
		{
			CommonLamp commonLamp = new CommonLamp();
			commonLamp.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxCommonLampStyle"]);
			argCommonLamp.Fill = commonLamp.Fill;
		}
	}

	private void SetImageFirstStyle(string argElementName, System.Windows.Controls.Image argImage)
	{
		if (argImage == null)
		{
			return;
		}
		List<ImageAnimationItem> list = ImageAnimationList.Where((ImageAnimationItem l) => l.ElementName == argElementName && !l.IsDefault).ToList();
		if (list != null && list.Count > 0)
		{
			ImageAnimationItem item = list.OrderBy((ImageAnimationItem l) => l.NO).First();
			if (item != null)
			{
				ImageInfo imageInfo = ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == item.ImageName);
				if (imageInfo != null)
				{
					BitmapImage value = new BitmapImage(new Uri(imageInfo.Uri, UriKind.Absolute));
					ImageBehavior.SetAnimatedSource(argImage, value);
					argImage.SetValue(FrameworkElement.TagProperty, imageInfo.ImageName);
				}
			}
		}
		else
		{
			BitmapImage value2 = new BitmapImage(new Uri("/Image/DynamicPicture.png", UriKind.Relative));
			ImageBehavior.SetAnimatedSource(argImage, value2);
			argImage.SetValue(FrameworkElement.TagProperty, "");
		}
	}

	private void SetOutputButtonFirstStyle(string argElementName, OutputButton argOutputButton, System.Windows.Media.Brush argForeground, System.Windows.Media.Brush argBackground, System.Windows.Media.Brush argBorder, double argCornerRadius, double argBorderThickness)
	{
		if (argOutputButton == null)
		{
			return;
		}
		if (OutputButtonList.SingleOrDefault((OutputButtonItem l) => l.ElementName == argElementName) != null)
		{
			argOutputButton.CornerRadius = new CornerRadius(argCornerRadius);
			argOutputButton.BorderThickness = new Thickness(argBorderThickness);
			if (argForeground != null)
			{
				argOutputButton.Foreground = argForeground;
			}
			if (argBackground != null)
			{
				argOutputButton.Background = argBackground;
			}
			if (argBorder != null)
			{
				argOutputButton.BorderBrush = argBorder;
			}
		}
		else
		{
			OutputButton outputButton = new OutputButton();
			outputButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxOutputButtonStyle"]);
			argOutputButton.Content = "导出";
			argOutputButton.CornerRadius = outputButton.CornerRadius;
			argOutputButton.BorderThickness = new Thickness(1.0);
			argOutputButton.Foreground = outputButton.Foreground;
			argOutputButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argOutputButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetPrintingButtonFirstStyle(string argElementName, PrintingButton argPrintingButton, System.Windows.Media.Brush argForeground, System.Windows.Media.Brush argBackground, System.Windows.Media.Brush argBorder, double argCornerRadius, double argBorderThickness)
	{
		if (argPrintingButton == null)
		{
			return;
		}
		if (PrintingButtonList.SingleOrDefault((PrintingButtonItem l) => l.ElementName == argElementName) != null)
		{
			argPrintingButton.CornerRadius = new CornerRadius(argCornerRadius);
			argPrintingButton.BorderThickness = new Thickness(argBorderThickness);
			if (argForeground != null)
			{
				argPrintingButton.Foreground = argForeground;
			}
			if (argBackground != null)
			{
				argPrintingButton.Background = argBackground;
			}
			if (argBorder != null)
			{
				argPrintingButton.BorderBrush = argBorder;
			}
		}
		else
		{
			PrintingButton printingButton = new PrintingButton();
			printingButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxPrintingButtonStyle"]);
			argPrintingButton.Content = "打印";
			argPrintingButton.CornerRadius = printingButton.CornerRadius;
			argPrintingButton.BorderThickness = new Thickness(1.0);
			argPrintingButton.Foreground = printingButton.Foreground;
			argPrintingButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argPrintingButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetQueryButtonFirstStyle(string argElementName, QueryButton argQueryButton, System.Windows.Media.Brush argForeground, System.Windows.Media.Brush argBackground, System.Windows.Media.Brush argBorder, double argCornerRadius, double argBorderThickness)
	{
		if (argQueryButton == null)
		{
			return;
		}
		if (QueryButtonList.SingleOrDefault((QueryButtonItem l) => l.ElementName == argElementName) != null)
		{
			argQueryButton.CornerRadius = new CornerRadius(argCornerRadius);
			argQueryButton.BorderThickness = new Thickness(argBorderThickness);
			if (argForeground != null)
			{
				argQueryButton.Foreground = argForeground;
			}
			if (argBackground != null)
			{
				argQueryButton.Background = argBackground;
			}
			if (argBorder != null)
			{
				argQueryButton.BorderBrush = argBorder;
			}
		}
		else
		{
			QueryButton queryButton = new QueryButton();
			queryButton.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["ToolBoxQueryButtonStyle"]);
			argQueryButton.Content = "查询";
			argQueryButton.CornerRadius = queryButton.CornerRadius;
			argQueryButton.BorderThickness = new Thickness(1.0);
			argQueryButton.Foreground = queryButton.Foreground;
			argQueryButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFDDDDDD"));
			argQueryButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF707070"));
		}
	}

	private void SetFlowPipeFirstStyle(string argElementName, FlowPipe argFlowPipe, string argDefaultColor)
	{
		if (argFlowPipe != null)
		{
			if (!string.IsNullOrEmpty(argDefaultColor))
			{
				argFlowPipe.LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(argDefaultColor));
				return;
			}
			FlowPipe flowPipe = new FlowPipe();
			argFlowPipe.LineStroke = flowPipe.LineStroke;
		}
	}

	private void SetTankFirstStyle(string argElementName, Tank argTank, string argDefaultColor)
	{
		if (argTank != null)
		{
			if (!string.IsNullOrEmpty(argDefaultColor))
			{
				argTank.LiquidFill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(argDefaultColor));
				return;
			}
			Tank tank = new Tank();
			argTank.LiquidFill = tank.LiquidFill;
		}
	}

	private void MainCanvas_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			return;
		}
		if (!HasSelectAllRectangle)
		{
			if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
			{
				System.Windows.Point position = e.GetPosition(CurrentCanvas);
				double num = position.X - SelectStartMovePos.X;
				double num2 = position.Y - SelectStartMovePos.Y;
				if ((num != 0.0 || num2 != 0.0) && !HasCanvasContentControlMouseMove)
				{
					num = (num2 = 0.0);
					HasCanvasContentControlMouseMove = true;
				}
				if ((Math.Abs(num) > 0.0 || Math.Abs(num2) > 0.0) && CanCtrlCopy && CurrentSelectCanvasContentControl != null)
				{
					CanCtrlCopy = false;
					CopySingle(CurrentSelectCanvasContentControl);
					PasteSingle(argIsNeedMove: false);
					SetTop();
				}
				ModifiedState = true;
				CurrentCanvas.Cursor = Cursors.SizeAll;
				if (Math.Abs(num) > 1.0 || Math.Abs(num2) > 1.0)
				{
					ManualMoveElement(ContentControlList, num, num2);
					SelectStartMovePos = position;
				}
			}
			if (CurrentSelectCanvasContentControl != null)
			{
				ModifiedState = true;
				DevelopmentViewModel.EditorViewModel.Load();
			}
		}
		else if (HasSelectAllRectangle && IsCanvasContentControlLeftButtonDown)
		{
			System.Windows.Point position2 = e.GetPosition(CurrentCanvas);
			double num3 = position2.X - SelectAllRectangleStartMovePos.X;
			double num4 = position2.Y - SelectAllRectangleStartMovePos.Y;
			if ((num3 != 0.0 || num4 != 0.0) && !HasCanvasContentControlMouseMove)
			{
				num3 = (num4 = 0.0);
				HasCanvasContentControlMouseMove = true;
			}
			if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && (Math.Abs(num3) > 0.0 || Math.Abs(num4) > 0.0) && CanCtrlCopy)
			{
				CanCtrlCopy = false;
				Copy();
				Paste(argIsNeedMove: false);
				SetTop();
			}
			ModifiedState = true;
			CurrentCanvas.Cursor = Cursors.SizeAll;
			if (Math.Abs(num3) > 1.0 || Math.Abs(num4) > 1.0)
			{
				ManualMoveElement(ContentControlList, num3, num4);
				SelectAllRectangleStartMovePos = position2;
			}
		}
		if (IsDragSelectAll)
		{
			_ = SelectAllStartPos;
			if (CurrentCanvas != null)
			{
				System.Windows.Point position3 = e.GetPosition(CurrentCanvas);
				double x = SelectAllStartPos.X;
				if (position3.X < SelectAllStartPos.X)
				{
					x = position3.X;
				}
				double y = SelectAllStartPos.Y;
				if (position3.Y < SelectAllStartPos.Y)
				{
					y = position3.Y;
				}
				double num5 = Math.Abs(SelectAllStartPos.X - position3.X);
				double num6 = Math.Abs(SelectAllStartPos.Y - position3.Y);
				if (num5 > 5.0 && num6 > 5.0)
				{
					RefreshSelectAllRectangle(x, y, num5, num6);
				}
			}
		}
		ShowReferenceLine();
	}

	private void MainCanvas_MouseLeave(object sender, MouseEventArgs e)
	{
		HasSelectElement = false;
		RemoveReferenceLines();
		if (CurrentCanvas != null)
		{
			CurrentCanvas.Cursor = Cursors.Arrow;
			if (IsDragSelectAll)
			{
				_ = SelectAllStartPos;
				System.Windows.Point position = e.GetPosition(CurrentCanvas);
				SetSelectAllContentControl(SelectAllStartPos.X, SelectAllStartPos.Y, position.X, position.Y);
				IsDragSelectAll = false;
			}
		}
	}

	public void MainCanvasBorder_MouseLeave(object sender, MouseEventArgs e)
	{
		MainCanvas_MouseLeave(sender, e);
	}

	private void RemoveGroupRectangle()
	{
		if (GroupLineList.Count <= 0)
		{
			return;
		}
		foreach (Line groupLine in GroupLineList)
		{
			CurrentCanvas.Children.Remove(groupLine);
		}
		GroupLineList.Clear();
		SelectControlGroupList.Clear();
		SetCanSplit(1);
	}

	private void AddGroupRectangle(double argLeft, double argTop, double argWidth, double argHeight)
	{
		Line line = new Line
		{
			Width = 1.0,
			Height = argHeight,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			X1 = 0.0,
			X2 = 0.0,
			Y1 = 0.0,
			Y2 = argHeight
		};
		line.SetValue(Canvas.LeftProperty, argLeft);
		line.SetValue(Canvas.TopProperty, argTop);
		CurrentCanvas.Children.Add(line);
		Panel.SetZIndex(line, MaxZIndex);
		GroupLineList.Add(line);
		Line line2 = new Line
		{
			Width = argWidth,
			Height = 1.0,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			X1 = 0.0,
			X2 = argWidth,
			Y1 = 0.0,
			Y2 = 0.0
		};
		line2.SetValue(Canvas.LeftProperty, argLeft);
		line2.SetValue(Canvas.TopProperty, argTop);
		CurrentCanvas.Children.Add(line2);
		Panel.SetZIndex(line2, MaxZIndex);
		GroupLineList.Add(line2);
		Line line3 = new Line
		{
			Width = 1.0,
			Height = argHeight,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			X1 = 0.0,
			X2 = 0.0,
			Y1 = 0.0,
			Y2 = argHeight
		};
		line3.SetValue(Canvas.LeftProperty, argLeft + argWidth);
		line3.SetValue(Canvas.TopProperty, argTop);
		CurrentCanvas.Children.Add(line3);
		Panel.SetZIndex(line3, MaxZIndex);
		GroupLineList.Add(line3);
		Line line4 = new Line
		{
			Width = argWidth,
			Height = 1.0,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			X1 = 0.0,
			X2 = argWidth,
			Y1 = 0.0,
			Y2 = 0.0
		};
		line4.SetValue(Canvas.LeftProperty, argLeft);
		line4.SetValue(Canvas.TopProperty, argTop + argHeight);
		CurrentCanvas.Children.Add(line4);
		Panel.SetZIndex(line4, MaxZIndex);
		GroupLineList.Add(line4);
	}

	private void RemoveSelectAllRectangle()
	{
		if (HasSelectAllRectangle)
		{
			HasSelectAllRectangle = false;
			SelectAllRectangleLeft = 0.0;
			SelectAllRectangleTop = 0.0;
			SelectAllRectangleRight = 0.0;
			SelectAllRectangleBottom = 0.0;
			CurrentCanvas.Children.Remove(SelectAllRectangleLeftLine);
			SelectAllRectangleLeftLine = null;
			CurrentCanvas.Children.Remove(SelectAllRectangleTopLine);
			SelectAllRectangleTopLine = null;
			CurrentCanvas.Children.Remove(SelectAllRectangleRightLine);
			SelectAllRectangleRightLine = null;
			CurrentCanvas.Children.Remove(SelectAllRectangleBottomLine);
			SelectAllRectangleBottomLine = null;
		}
	}

	private void AddSelectAllRectangle(double argLeft, double argTop, double argWidth, double argHeight)
	{
		HasSelectAllRectangle = true;
		SelectAllRectangleLeft = argLeft;
		SelectAllRectangleTop = argTop;
		SelectAllRectangleRight = argLeft + argWidth;
		SelectAllRectangleBottom = argTop + argHeight;
		SelectAllRectangleLeftLine = new Line
		{
			Width = 1.0,
			Height = argHeight,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection(new List<double> { 4.0, 4.0 }),
			X1 = 0.0,
			X2 = 0.0,
			Y1 = 0.0,
			Y2 = argHeight
		};
		SelectAllRectangleLeftLine.SetValue(Canvas.LeftProperty, argLeft);
		SelectAllRectangleLeftLine.SetValue(Canvas.TopProperty, argTop);
		CurrentCanvas.Children.Add(SelectAllRectangleLeftLine);
		Panel.SetZIndex(SelectAllRectangleLeftLine, MaxZIndex);
		SelectAllRectangleTopLine = new Line
		{
			Width = argWidth,
			Height = 1.0,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection(new List<double> { 4.0, 4.0 }),
			X1 = 0.0,
			X2 = argWidth,
			Y1 = 0.0,
			Y2 = 0.0
		};
		SelectAllRectangleTopLine.SetValue(Canvas.LeftProperty, argLeft);
		SelectAllRectangleTopLine.SetValue(Canvas.TopProperty, argTop);
		CurrentCanvas.Children.Add(SelectAllRectangleTopLine);
		Panel.SetZIndex(SelectAllRectangleTopLine, MaxZIndex);
		SelectAllRectangleRightLine = new Line
		{
			Width = 1.0,
			Height = argHeight,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection(new List<double> { 4.0, 4.0 }),
			X1 = 0.0,
			X2 = 0.0,
			Y1 = 0.0,
			Y2 = argHeight
		};
		SelectAllRectangleRightLine.SetValue(Canvas.LeftProperty, argLeft + argWidth);
		SelectAllRectangleRightLine.SetValue(Canvas.TopProperty, argTop);
		CurrentCanvas.Children.Add(SelectAllRectangleRightLine);
		Panel.SetZIndex(SelectAllRectangleRightLine, MaxZIndex);
		SelectAllRectangleBottomLine = new Line
		{
			Width = argWidth,
			Height = 1.0,
			Stroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27C7EF")),
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection(new List<double> { 4.0, 4.0 }),
			X1 = 0.0,
			X2 = argWidth,
			Y1 = 0.0,
			Y2 = 0.0
		};
		SelectAllRectangleBottomLine.SetValue(Canvas.LeftProperty, argLeft);
		SelectAllRectangleBottomLine.SetValue(Canvas.TopProperty, argTop + argHeight);
		CurrentCanvas.Children.Add(SelectAllRectangleBottomLine);
		Panel.SetZIndex(SelectAllRectangleBottomLine, MaxZIndex);
	}

	private void RefreshSelectAllRectangle(double argLeft, double argTop, double argWidth, double argHeight)
	{
		if (!HasSelectAllRectangle)
		{
			AddSelectAllRectangle(argLeft, argTop, argWidth, argHeight);
			return;
		}
		SelectAllRectangleLeft = argLeft;
		SelectAllRectangleTop = argTop;
		SelectAllRectangleRight = argLeft + argWidth;
		SelectAllRectangleBottom = argTop + argHeight;
		SelectAllRectangleLeftLine.Y2 = argHeight;
		SelectAllRectangleLeftLine.Height = argHeight;
		SelectAllRectangleLeftLine.SetValue(Canvas.LeftProperty, argLeft);
		SelectAllRectangleLeftLine.SetValue(Canvas.TopProperty, argTop);
		SelectAllRectangleTopLine.X2 = argWidth;
		SelectAllRectangleTopLine.Width = argWidth;
		SelectAllRectangleTopLine.SetValue(Canvas.LeftProperty, argLeft);
		SelectAllRectangleTopLine.SetValue(Canvas.TopProperty, argTop);
		SelectAllRectangleRightLine.Y2 = argHeight;
		SelectAllRectangleRightLine.Height = argHeight;
		SelectAllRectangleRightLine.SetValue(Canvas.LeftProperty, argLeft + argWidth);
		SelectAllRectangleRightLine.SetValue(Canvas.TopProperty, argTop);
		SelectAllRectangleBottomLine.X2 = argWidth;
		SelectAllRectangleBottomLine.Width = argWidth;
		SelectAllRectangleBottomLine.SetValue(Canvas.LeftProperty, argLeft);
		SelectAllRectangleBottomLine.SetValue(Canvas.TopProperty, argTop + argHeight);
	}

	public void RefreshSelectAllRectangle()
	{
		if (ContentControlList.Count > 1)
		{
			double argLeft = 0.0;
			double argTop = 0.0;
			double argWidth = 0.0;
			double argHeight = 0.0;
			GetRectangle(ContentControlList, ref argLeft, ref argTop, ref argWidth, ref argHeight);
			RefreshSelectAllRectangle(argLeft, argTop, argWidth, argHeight);
		}
	}

	private System.Windows.Point GetRotatePoint(System.Windows.Point argPoint, double argAngle)
	{
		double num = argAngle / 180.0 * Math.PI;
		double x = argPoint.X;
		double y = argPoint.Y;
		double x2 = x * Math.Cos(num) + y * Math.Sin(num);
		double y2 = (0.0 - x) * Math.Sin(num) + y * Math.Cos(num);
		return new System.Windows.Point(x2, y2);
	}

	private System.Windows.Point GetNewPoint(System.Windows.Point argCentrePoint, System.Windows.Point argRelativePoint, double argAngle)
	{
		System.Windows.Point rotatePoint = GetRotatePoint(argRelativePoint, 0.0 - argAngle);
		double x = argCentrePoint.X + rotatePoint.X;
		double y = argCentrePoint.Y - rotatePoint.Y;
		return new System.Windows.Point(x, y);
	}

	public void GetRectangle(List<ContentControl> argContentControlList, ref double argLeft, ref double argTop, ref double argWidth, ref double argHeight)
	{
		if (CurrentCanvas == null || argContentControlList.Count <= 1)
		{
			return;
		}
		double num = CurrentCanvas.Width;
		double num2 = CurrentCanvas.Height;
		double num3 = 0.0;
		double num4 = 0.0;
		foreach (ContentControl argContentControl in argContentControlList)
		{
			double num5 = Canvas.GetLeft(argContentControl);
			double num6 = Canvas.GetTop(argContentControl);
			double width = argContentControl.Width;
			double num7 = num5 + width;
			double height = argContentControl.Height;
			double num8 = num6 + height;
			double num9 = 0.0;
			if (argContentControl.RenderTransform is RotateTransform { Angle: var angle })
			{
				System.Windows.Point argCentrePoint = new System.Windows.Point(num5 + width / 2.0, num6 + height / 2.0);
				List<System.Windows.Point> list = new List<System.Windows.Point>();
				if (argContentControl.Tag.ToString() != "Line")
				{
					System.Windows.Point argRelativePoint = new System.Windows.Point((0.0 - width) / 2.0, height / 2.0);
					System.Windows.Point newPoint = GetNewPoint(argCentrePoint, argRelativePoint, angle);
					list.Add(newPoint);
					System.Windows.Point argRelativePoint2 = new System.Windows.Point(width / 2.0, height / 2.0);
					System.Windows.Point newPoint2 = GetNewPoint(argCentrePoint, argRelativePoint2, angle);
					list.Add(newPoint2);
					System.Windows.Point argRelativePoint3 = new System.Windows.Point((0.0 - width) / 2.0, (0.0 - height) / 2.0);
					System.Windows.Point newPoint3 = GetNewPoint(argCentrePoint, argRelativePoint3, angle);
					list.Add(newPoint3);
					System.Windows.Point argRelativePoint4 = new System.Windows.Point(width / 2.0, (0.0 - height) / 2.0);
					System.Windows.Point newPoint4 = GetNewPoint(argCentrePoint, argRelativePoint4, angle);
					list.Add(newPoint4);
				}
				else
				{
					num7 = num5 + width * Math.Cos(angle / 180.0 * Math.PI);
					num8 = num6 + width * Math.Sin(angle / 180.0 * Math.PI);
					double num10 = 90.0 - angle;
					double val = num5;
					double val2 = num6;
					double val3 = num7;
					double val4 = num8;
					double val5 = (0.0 - Math.Cos(num10 / 180.0 * Math.PI)) * height + num5;
					double val6 = Math.Sin(num10 / 180.0 * Math.PI) * height + num6;
					double val7 = (0.0 - Math.Cos(num10 / 180.0 * Math.PI)) * height + num7;
					double val8 = Math.Sin(num10 / 180.0 * Math.PI) * height + num8;
					num5 = Math.Min(val, val5);
					num6 = Math.Min(val2, val6);
					num7 = Math.Max(val3, val7);
					num8 = Math.Max(val4, val8);
					System.Windows.Point item = new System.Windows.Point(num5, num6);
					System.Windows.Point item2 = new System.Windows.Point(num7, num8);
					list.Add(item);
					list.Add(item2);
				}
				num5 = list.Select((System.Windows.Point l) => l.X).Min();
				num6 = list.Select((System.Windows.Point l) => l.Y).Min();
				num7 = list.Select((System.Windows.Point l) => l.X).Max();
				num8 = list.Select((System.Windows.Point l) => l.Y).Max();
			}
			if (num5 < num)
			{
				num = num5;
			}
			if (num6 < num2)
			{
				num2 = num6;
			}
			if (num3 < num7)
			{
				num3 = num7;
			}
			if (num4 < num8)
			{
				num4 = num8;
			}
		}
		argLeft = num;
		argTop = num2;
		argWidth = Math.Abs(num - num3);
		argHeight = Math.Abs(num2 - num4);
	}

	public void GetRectangle(ContentControl argContentControl, ref double argLeft, ref double argTop, ref double argWidth, ref double argHeight)
	{
		if (CurrentCanvas == null || argContentControl == null)
		{
			return;
		}
		double num = CurrentCanvas.Width;
		double num2 = CurrentCanvas.Height;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = Canvas.GetLeft(argContentControl);
		double num6 = Canvas.GetTop(argContentControl);
		double width = argContentControl.Width;
		double num7 = num5 + width;
		double height = argContentControl.Height;
		double num8 = num6 + height;
		double num9 = 0.0;
		if (argContentControl.RenderTransform is RotateTransform { Angle: var angle })
		{
			System.Windows.Point argCentrePoint = new System.Windows.Point(num5 + width / 2.0, num6 + height / 2.0);
			List<System.Windows.Point> list = new List<System.Windows.Point>();
			if (argContentControl.Tag.ToString() != "Line")
			{
				System.Windows.Point argRelativePoint = new System.Windows.Point((0.0 - width) / 2.0, height / 2.0);
				System.Windows.Point newPoint = GetNewPoint(argCentrePoint, argRelativePoint, angle);
				list.Add(newPoint);
				System.Windows.Point argRelativePoint2 = new System.Windows.Point(width / 2.0, height / 2.0);
				System.Windows.Point newPoint2 = GetNewPoint(argCentrePoint, argRelativePoint2, angle);
				list.Add(newPoint2);
				System.Windows.Point argRelativePoint3 = new System.Windows.Point((0.0 - width) / 2.0, (0.0 - height) / 2.0);
				System.Windows.Point newPoint3 = GetNewPoint(argCentrePoint, argRelativePoint3, angle);
				list.Add(newPoint3);
				System.Windows.Point argRelativePoint4 = new System.Windows.Point(width / 2.0, (0.0 - height) / 2.0);
				System.Windows.Point newPoint4 = GetNewPoint(argCentrePoint, argRelativePoint4, angle);
				list.Add(newPoint4);
			}
			else
			{
				num7 = num5 + width * Math.Cos(angle / 180.0 * Math.PI);
				num8 = num6 + width * Math.Sin(angle / 180.0 * Math.PI);
				double num10 = 90.0 - angle;
				double val = num5;
				double val2 = num6;
				double val3 = num7;
				double val4 = num8;
				double val5 = (0.0 - Math.Cos(num10 / 180.0 * Math.PI)) * height + num5;
				double val6 = Math.Sin(num10 / 180.0 * Math.PI) * height + num6;
				double val7 = (0.0 - Math.Cos(num10 / 180.0 * Math.PI)) * height + num7;
				double val8 = Math.Sin(num10 / 180.0 * Math.PI) * height + num8;
				num5 = Math.Min(val, val5);
				num6 = Math.Min(val2, val6);
				num7 = Math.Max(val3, val7);
				num8 = Math.Max(val4, val8);
				System.Windows.Point item = new System.Windows.Point(num5, num6);
				System.Windows.Point item2 = new System.Windows.Point(num7, num8);
				list.Add(item);
				list.Add(item2);
			}
			num5 = list.Select((System.Windows.Point l) => l.X).Min();
			num6 = list.Select((System.Windows.Point l) => l.Y).Min();
			num7 = list.Select((System.Windows.Point l) => l.X).Max();
			num8 = list.Select((System.Windows.Point l) => l.Y).Max();
		}
		if (num5 < num)
		{
			num = num5;
		}
		if (num6 < num2)
		{
			num2 = num6;
		}
		if (num3 < num7)
		{
			num3 = num7;
		}
		if (num4 < num8)
		{
			num4 = num8;
		}
		argLeft = num;
		argTop = num2;
		argWidth = Math.Abs(num - num3);
		argHeight = Math.Abs(num2 - num4);
	}

	private void SetSelectAllContentControl(double StartX, double StartY, double EndX, double EndY)
	{
		if (CurrentCanvas == null)
		{
			return;
		}
		double num = Math.Abs(StartX - EndX);
		double num2 = Math.Abs(StartY - EndY);
		if (!(num > 10.0) || !(num2 > 10.0))
		{
			return;
		}
		ClearContentControlList();
		double num3 = StartX;
		double num4 = EndX;
		if (EndX < StartX)
		{
			num3 = EndX;
			num4 = StartX;
		}
		double num5 = StartY;
		double num6 = EndY;
		if (EndY < StartY)
		{
			num5 = EndY;
			num6 = StartY;
		}
		foreach (object child in CurrentCanvas.Children)
		{
			if (!(child is ContentControl))
			{
				continue;
			}
			ContentControl contentControl = child as ContentControl;
			FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement(contentControl);
			double num7 = Canvas.GetLeft(contentControl);
			double num8 = Canvas.GetTop(contentControl);
			double width = contentControl.Width;
			double height = contentControl.Height;
			double num9 = num7 + width;
			double num10 = num8 + height;
			if (contentControlFrameworkElement is Line)
			{
				RotateTransform rotateTransform = contentControl.RenderTransform as RotateTransform;
				double num11 = 0.0;
				if (rotateTransform != null)
				{
					num11 = rotateTransform.Angle;
				}
				if (rotateTransform != null)
				{
					num9 = num7 + width * Math.Cos(num11 / 180.0 * Math.PI);
					num10 = num8 + width * Math.Sin(num11 / 180.0 * Math.PI);
					double num12 = 90.0 - num11;
					double val = Math.Cos(num12 / 180.0 * Math.PI) * height / 2.0 + num7;
					double val2 = (0.0 - Math.Sin(num12 / 180.0 * Math.PI)) * height / 2.0 + num8;
					double val3 = Math.Cos(num12 / 180.0 * Math.PI) * height / 2.0 + num9;
					double val4 = (0.0 - Math.Sin(num12 / 180.0 * Math.PI)) * height / 2.0 + num10;
					double val5 = (0.0 - Math.Cos(num12 / 180.0 * Math.PI)) * height / 2.0 + num7;
					double val6 = Math.Sin(num12 / 180.0 * Math.PI) * height / 2.0 + num8;
					double val7 = (0.0 - Math.Cos(num12 / 180.0 * Math.PI)) * height / 2.0 + num9;
					double val8 = Math.Sin(num12 / 180.0 * Math.PI) * height / 2.0 + num10;
					num7 = Math.Min(val, val5);
					num8 = Math.Min(val2, val6);
					num9 = Math.Max(val3, val7);
					num10 = Math.Max(val4, val8);
				}
			}
			else
			{
				double argLeft = 0.0;
				double argTop = 0.0;
				double argWidth = 0.0;
				double argHeight = 0.0;
				GetRectangle(contentControl, ref argLeft, ref argTop, ref argWidth, ref argHeight);
				num7 = argLeft;
				num8 = argTop;
				num9 = argLeft + argWidth;
				num10 = argTop + argHeight;
			}
			if (num7 >= num3 && num8 >= num5 && num9 <= num4 && num10 <= num6)
			{
				Selector.SetIsSelected(contentControl, isSelected: true);
				ContentControlList.Add(contentControl);
			}
		}
		BubbleSort();
		int count = ContentControlList.Count;
		OnRaiseSelectAmount(count);
		if (count > 1)
		{
			SetCanCombine(0);
		}
		else if (count > 0)
		{
			SetCanCombine(2);
		}
		List<string> selectContentControlListNameWithoutInParameter = GetSelectContentControlListNameWithoutInParameter(ContentControlList);
		SetContentControlSelected(selectContentControlListNameWithoutInParameter);
		RefreshContentControlListSelectAllRectangle();
		RefreshGroupRectangle(AddSelectControlGroupList);
	}

	private void SetContentControlSelected(List<string> argList)
	{
		if (CurrentCanvas == null || argList == null)
		{
			return;
		}
		foreach (object child in CurrentCanvas.Children)
		{
			if (child is ContentControl)
			{
				ContentControl contentControl = child as ContentControl;
				string contentControlName = GetContentControlName(contentControl);
				if (argList.Contains(contentControlName))
				{
					Selector.SetIsSelected(contentControl, isSelected: true);
					ContentControlList.Add(contentControl);
				}
			}
		}
		int count = ContentControlList.Count;
		OnRaiseSelectAmount(count);
		if (count > 1)
		{
			SetCanCombine(0);
		}
		else if (count > 0)
		{
			SetCanCombine(2);
		}
	}

	private List<string> GetSelectContentControlListName(List<ContentControl> argContentControls)
	{
		List<string> contentControlNameList = GetContentControlListName(argContentControls);
		List<string> list = new List<string>();
		foreach (ControlGroupItem controlGroup in ControlGroupList)
		{
			if (controlGroup.ElementNameList.Where((string l) => contentControlNameList.Contains(l)).Count() > 0)
			{
				list.AddRange(controlGroup.ElementNameList);
			}
		}
		list.AddRange(contentControlNameList);
		return list.Distinct().ToList();
	}

	private List<string> GetSelectContentControlListNameWithoutInParameter(List<ContentControl> argContentControls)
	{
		AddSelectControlGroupList.Clear();
		List<string> contentControlNameList = GetContentControlListName(argContentControls);
		List<string> list = new List<string>();
		foreach (ControlGroupItem g in ControlGroupList)
		{
			if (g.ElementNameList.Where((string l) => contentControlNameList.Contains(l)).Count() > 0)
			{
				list.AddRange(g.ElementNameList);
				if (SelectControlGroupList.Count((ControlGroupItem l) => l.GroupID == g.GroupID) == 0)
				{
					AddSelectControlGroupList.Add(g);
					SelectControlGroupList.Add(g);
				}
			}
		}
		if (SelectControlGroupList.Count > 0)
		{
			SetCanSplit(0);
		}
		list = list.Distinct().ToList();
		return list.Where((string l) => !contentControlNameList.Contains(l)).ToList();
	}

	private void RefreshGroupRectangle(List<ControlGroupItem> argList)
	{
		foreach (ControlGroupItem arg in argList)
		{
			List<ContentControl> contentControl = GetContentControl(arg.ElementNameList);
			double argLeft = 0.0;
			double argTop = 0.0;
			double argWidth = 0.0;
			double argHeight = 0.0;
			GetRectangle(contentControl, ref argLeft, ref argTop, ref argWidth, ref argHeight);
			AddGroupRectangle(argLeft, argTop, argWidth, argHeight);
		}
	}

	private void RefreshContentControlListSelectAllRectangle()
	{
		if (ContentControlList != null)
		{
			if (ContentControlList.Count == 1)
			{
				CurrentSelectCanvasContentControl = ContentControlList.FirstOrDefault();
				DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(CurrentSelectCanvasContentControl);
				RemoveSelectAllRectangle();
				RemoveGroupRectangle();
			}
			else if (ContentControlList.Count > 1)
			{
				CurrentSelectCanvasContentControl = null;
				DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(ContentControlList);
				RefreshSelectAllRectangle();
			}
		}
	}

	public void CanvasContentControl_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		System.Windows.Point selectAllRectangleStartMovePos = (SelectStartMovePos = e.GetPosition(CurrentCanvas));
		CanCtrlCopy = true;
		if (CurrentSelectCanvasContentControl != null)
		{
			DevelopmentViewModel.EditorViewModel.SaveChange();
		}
		if (SelectToolBoxFrameworkElement != null)
		{
			AddSelectToolBoxFrameworkElementSignal = true;
			RemoveSelectAllRectangle();
			RemoveGroupRectangle();
			CreateEleStartPos = e.GetPosition(CurrentCanvas);
		}
		else if (sender is ContentControl && (CurrentSelectCanvasContentControl == null || sender.GetHashCode() != CurrentSelectCanvasContentControl.GetHashCode()))
		{
			SelectAllRectangleStartMovePos = selectAllRectangleStartMovePos;
			IsCanvasContentControlLeftButtonDown = true;
			HasCanvasContentControlMouseMove = false;
			IsCanvasContentControlMouseMoveStart = false;
		}
	}

	public void CanvasContentControl_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		HasSelectElement = false;
		RemoveReferenceLines();
		if (SelectToolBoxFrameworkElement != null && AddSelectToolBoxFrameworkElementSignal)
		{
			System.Windows.Point position = e.GetPosition(CurrentCanvas);
			AddSelectToolBoxFrameworkElement(CreateEleStartPos, position);
			AddSelectToolBoxFrameworkElementSignal = false;
		}
		else if (IsCanvasContentControlLeftButtonDown)
		{
			if (CurrentSelectCanvasContentControl != null && sender.GetHashCode() == CurrentSelectCanvasContentControl.GetHashCode())
			{
				return;
			}
			if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
			{
				HasSelectElement = true;
				ContentControl cc = sender as ContentControl;
				if (Selector.GetIsSelected(cc))
				{
					if (CanCtrlCopy)
					{
						Selector.SetIsSelected(cc, isSelected: false);
						ContentControl contentControl = ContentControlList.Where((ContentControl p) => p.GetHashCode() == cc.GetHashCode()).FirstOrDefault();
						if (contentControl != null)
						{
							ContentControlList.Remove(contentControl);
						}
					}
				}
				else
				{
					Selector.SetIsSelected(cc, isSelected: true);
					ContentControlList.Add(cc);
				}
				int count = ContentControlList.Count;
				OnRaiseSelectAmount(count);
				if (count > 1)
				{
					SetCanCombine(0);
				}
				else if (count > 0)
				{
					SetCanCombine(2);
				}
				List<string> selectContentControlListNameWithoutInParameter = GetSelectContentControlListNameWithoutInParameter(ContentControlList);
				SetContentControlSelected(selectContentControlListNameWithoutInParameter);
				RefreshContentControlListSelectAllRectangle();
				RefreshGroupRectangle(AddSelectControlGroupList);
				if (ContentControlList.Count > 1)
				{
					CurrentSelectCanvasContentControl = null;
					DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(ContentControlList);
				}
			}
			else
			{
				if (HasCanvasContentControlMouseMove)
				{
					HasCanvasContentControlMouseMove = false;
					IsCanvasContentControlLeftButtonDown = false;
					IsCanvasContentControlMouseMoveStart = false;
					return;
				}
				ClearContentControlList();
				HasSelectElement = true;
				CurrentSelectCanvasContentControl = sender as ContentControl;
				if (CurrentSelectCanvasContentControl != null)
				{
					Selector.SetIsSelected(CurrentSelectCanvasContentControl, isSelected: true);
					ContentControlList.Add(CurrentSelectCanvasContentControl);
					int count2 = ContentControlList.Count;
					OnRaiseSelectAmount(count2);
					if (count2 > 1)
					{
						SetCanCombine(0);
					}
					else if (count2 > 0)
					{
						SetCanCombine(2);
					}
					List<string> selectContentControlListNameWithoutInParameter2 = GetSelectContentControlListNameWithoutInParameter(ContentControlList);
					SetContentControlSelected(selectContentControlListNameWithoutInParameter2);
					RefreshContentControlListSelectAllRectangle();
					RefreshGroupRectangle(AddSelectControlGroupList);
					DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(CurrentSelectCanvasContentControl);
				}
			}
			IsCanvasContentControlLeftButtonDown = false;
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && CurrentSelectCanvasContentControl != null && sender.GetHashCode() == CurrentSelectCanvasContentControl.GetHashCode())
		{
			ClearContentControlList();
		}
		if (sender is ContentControl)
		{
			UpdateAndAddElementLocationList((ContentControl)sender);
		}
	}

	public void CanvasContentControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (sender is ContentControl && CurrentSelectCanvasContentControl != null)
		{
			ModifiedState = true;
			DevelopmentViewModel.EditorViewModel.Load();
		}
	}

	public void ClearContentControlList(bool argIsNeedClearCurrentSelectCanvasContentControl = true)
	{
		if (CurrentSelectCanvasContentControl != null)
		{
			DevelopmentViewModel.EditorViewModel.SaveChange();
			if (argIsNeedClearCurrentSelectCanvasContentControl)
			{
				CurrentSelectCanvasContentControl = null;
			}
		}
		foreach (ContentControl contentControl in ContentControlList)
		{
			Selector.SetIsSelected(contentControl, isSelected: false);
		}
		ContentControlList.Clear();
		OnRaiseSelectAmount(0);
		SetCanCombine(1);
		SelectControlGroupList.Clear();
		SetCanSplit(1);
		RemoveSelectAllRectangle();
		RemoveGroupRectangle();
	}

	public void MainCanvasRemoveFrameworkElement()
	{
		ModifiedState = true;
		DevelopmentViewModel.EditorViewModel.SaveChange();
		if (CurrentSelectCanvasContentControl != null)
		{
			string contentControlName = GetContentControlName(CurrentSelectCanvasContentControl);
			if (!string.IsNullOrEmpty(contentControlName))
			{
				DeleteFrameworkElementName(contentControlName);
				RemoveElementFromElementLocationList(contentControlName);
			}
		}
		UndoBuff.AddCommand(new DeleteGraphicsObject(CurrentSelectCanvasContentControl));
		ClearContentControlList();
		DevelopmentViewModel.EditorViewModel.HideEditor();
	}

	public void MainCanvasRemoveFrameworkElement(ContentControl argContentControl)
	{
		try
		{
			ModifiedState = true;
			DevelopmentViewModel.EditorViewModel.SaveChange();
			if (argContentControl != null)
			{
				string contentControlName = GetContentControlName(argContentControl);
				if (!string.IsNullOrEmpty(contentControlName))
				{
					DeleteFrameworkElementName(contentControlName);
					RemoveElementFromElementLocationList(contentControlName);
				}
			}
			UndoBuff.AddCommand(new DeleteGraphicsObject(argContentControl));
			CurrentSelectCanvasContentControl = null;
			DevelopmentViewModel.EditorViewModel.HideEditor();
		}
		catch (Exception exception)
		{
			SYCLog.Error("删除控件出现异常", exception);
		}
	}

	public void MainCanvasRemoveFrameworkElement(List<ContentControl> argContentControls)
	{
		try
		{
			ModifiedState = true;
			DevelopmentViewModel.EditorViewModel.SaveChange();
			if (argContentControls != null)
			{
				foreach (ContentControl argContentControl in argContentControls)
				{
					string contentControlName = GetContentControlName(argContentControl);
					if (!string.IsNullOrEmpty(contentControlName))
					{
						if (!HasCutElement)
						{
							DeleteFrameworkElementName(contentControlName);
						}
						RemoveElementFromElementLocationList(contentControlName);
					}
				}
				List<UIElement> els = ((IEnumerable<ContentControl>)argContentControls).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
				UndoBuff.AddCommand(new DeleteGraphicsObject(els));
			}
			CurrentSelectCanvasContentControl = null;
			DevelopmentViewModel.EditorViewModel.HideEditor();
			ClearContentControlList();
		}
		catch (Exception exception)
		{
			SYCLog.Error("删除控件出现异常", exception);
		}
	}

	private bool IsBeginWithLetter(string argStr)
	{
		return new Regex("^[A-Za-z]+.*$").IsMatch(argStr);
	}

	public bool ChangeFrameworkElementName(string argOldName, string argNewName)
	{
		if (string.IsNullOrEmpty(argNewName))
		{
			SYCMessageBox.Show("操作无效，控件名不能为空！");
			return false;
		}
		if (!new Regex("^[\\u4e00-\\u9fa5a-zA-Z_][\\u4e00-\\u9fa5a-zA-Z0-9_]*$").Match(argNewName).Success)
		{
			SYCMessageBox.Show("操作无效，只能输入中英文、数字或下划线，并且只能以中文、字母或下划线开头！");
			return false;
		}
		if (argOldName == argNewName)
		{
			return false;
		}
		ElementItem elementItem = ElementList.FirstOrDefault((ElementItem l) => l.EleName == argNewName);
		if (elementItem != null)
		{
			SYCMessageBox.Show($"操作无效，当前界面已经存在<{argNewName}>的控件！");
			return false;
		}
		elementItem = ElementList.FirstOrDefault((ElementItem l) => l.EleName == argOldName);
		if (elementItem != null)
		{
			elementItem.EleName = argNewName;
		}
		DataAnimationItem dataAnimationItem = DataAnimationList.SingleOrDefault((DataAnimationItem l) => l.ElementName == argOldName);
		if (dataAnimationItem != null)
		{
			dataAnimationItem.ElementName = argNewName;
		}
		foreach (DataStatusTextColorEffectAnimationItem item in DataStatusTextColorEffectAnimationList.Where((DataStatusTextColorEffectAnimationItem l) => l.ElementName == argOldName))
		{
			item.ElementName = argNewName;
		}
		InputDataItem inputDataItem = InputDataList.SingleOrDefault((InputDataItem l) => l.ElementName == argOldName);
		if (inputDataItem != null)
		{
			inputDataItem.ElementName = argNewName;
		}
		RWDataItem rWDataItem = RWDataList.SingleOrDefault((RWDataItem l) => l.ElementName == argOldName);
		if (rWDataItem != null)
		{
			rWDataItem.ElementName = argNewName;
		}
		CommonButtonGroupItem commonButtonGroupItem = CommonButtonGroupList.SingleOrDefault((CommonButtonGroupItem l) => l.ElementName == argOldName);
		if (commonButtonGroupItem != null)
		{
			commonButtonGroupItem.ElementName = argNewName;
		}
		PressButtonItem pressButtonItem = PressButtonList.SingleOrDefault((PressButtonItem l) => l.ElementName == argOldName);
		if (pressButtonItem != null)
		{
			pressButtonItem.ElementName = argNewName;
		}
		SwitchItem switchItem = SwitchList.SingleOrDefault((SwitchItem l) => l.ElementName == argOldName);
		if (switchItem != null)
		{
			switchItem.ElementName = argNewName;
		}
		TabModuleButtonItem tabModuleButtonItem = TabModuleButtonList.SingleOrDefault((TabModuleButtonItem l) => l.ElementName == argOldName);
		if (tabModuleButtonItem != null)
		{
			tabModuleButtonItem.ElementName = argNewName;
		}
		PopupButtonItem popupButtonItem = PopupButtonList.SingleOrDefault((PopupButtonItem l) => l.ElementName == argOldName);
		if (popupButtonItem != null)
		{
			popupButtonItem.ElementName = argNewName;
		}
		foreach (StatusAnimationItem item2 in StatusAnimationList.Where((StatusAnimationItem l) => l.ElementName == argOldName))
		{
			item2.ElementName = argNewName;
		}
		foreach (TextAnimationItem item3 in TextAnimationList.Where((TextAnimationItem l) => l.ElementName == argOldName))
		{
			item3.ElementName = argNewName;
		}
		foreach (ImageAnimationItem item4 in ImageAnimationList.Where((ImageAnimationItem l) => l.ElementName == argOldName))
		{
			item4.ElementName = argNewName;
		}
		foreach (EventScriptItem item5 in EventScriptList.Where((EventScriptItem l) => l.ElementName == argOldName))
		{
			item5.ElementName = argNewName;
		}
		foreach (ElementLocation item6 in ElementLocationList.Where((ElementLocation l) => l.ElementName == argOldName))
		{
			item6.ElementName = argNewName;
		}
		PieChartElement pieChartElement = PieChartItemList.SingleOrDefault((PieChartElement l) => l.ElementName == argOldName);
		if (pieChartElement != null)
		{
			pieChartElement.ElementName = argNewName;
		}
		DashboardChartElement dashboardChartElement = DashBoardChartItemList.SingleOrDefault((DashboardChartElement l) => l.ElementName == argOldName);
		if (dashboardChartElement != null)
		{
			dashboardChartElement.ElementName = argNewName;
		}
		LineChartElement lineChartElement = LineChartItemList.SingleOrDefault((LineChartElement l) => l.ElementName == argOldName);
		if (lineChartElement != null)
		{
			lineChartElement.ElementName = argNewName;
		}
		BarChartElement barChartElement = BarChartItemList.SingleOrDefault((BarChartElement l) => l.ElementName == argOldName);
		if (barChartElement != null)
		{
			barChartElement.ElementName = argNewName;
		}
		LineBarChartElement lineBarChartElement = LineBarChartItemList.SingleOrDefault((LineBarChartElement l) => l.ElementName == argOldName);
		if (lineBarChartElement != null)
		{
			lineBarChartElement.ElementName = argNewName;
		}
		ScatterPlotChartDesignerItem scatterPlotChartDesignerItem = ScatterPlotChartItemList.SingleOrDefault((ScatterPlotChartDesignerItem l) => l.ElementName == argOldName);
		if (scatterPlotChartDesignerItem != null)
		{
			scatterPlotChartDesignerItem.ElementName = argNewName;
		}
		ParameterReportItem parameterReportItem = ParameterReportItemtList.SingleOrDefault((ParameterReportItem l) => l.ElementName == argOldName);
		if (parameterReportItem != null)
		{
			parameterReportItem.ElementName = argNewName;
		}
		TDDesignerItem tDDesignerItem = TDDesignerItemList.SingleOrDefault((TDDesignerItem l) => l.ElementName == argOldName);
		if (tDDesignerItem != null)
		{
			tDDesignerItem.ElementName = argNewName;
		}
		AuthorityControlClass authorityControlClass = AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == argOldName);
		if (authorityControlClass != null)
		{
			authorityControlClass.ElementName = argNewName;
		}
		AssociateComboBoxItem associateComboBoxItem = ComboBoxList.SingleOrDefault((AssociateComboBoxItem l) => l.ElementName == argOldName);
		if (associateComboBoxItem != null)
		{
			associateComboBoxItem.ElementName = argNewName;
		}
		AssociateDateTimePickerItem associateDateTimePickerItem = AssociateDateTimePickerList.SingleOrDefault((AssociateDateTimePickerItem l) => l.ElementName == argOldName);
		if (associateDateTimePickerItem != null)
		{
			associateDateTimePickerItem.ElementName = argNewName;
		}
		AssociateNumericalEntity associateNumericalEntity = AssociateNumericalList.SingleOrDefault((AssociateNumericalEntity l) => l.ElementName == argOldName);
		if (associateNumericalEntity != null)
		{
			associateNumericalEntity.ElementName = argNewName;
		}
		ProductFlowElement productFlowElement = ProductFlowElementList.SingleOrDefault((ProductFlowElement l) => l.ElementName == argOldName);
		if (productFlowElement != null)
		{
			productFlowElement.ElementName = argNewName;
		}
		MovableProductFlowElement movableProductFlowElement = MovableProductFlowElementList.SingleOrDefault((MovableProductFlowElement l) => l.ElementName == argOldName);
		if (movableProductFlowElement != null)
		{
			movableProductFlowElement.ElementName = argNewName;
		}
		OutputButtonItem outputButtonItem = OutputButtonList.SingleOrDefault((OutputButtonItem l) => l.ElementName == argOldName);
		if (outputButtonItem != null)
		{
			outputButtonItem.ElementName = argNewName;
		}
		TextImportItem textImportItem = TextImportList.SingleOrDefault((TextImportItem l) => l.ElementName == argOldName);
		if (textImportItem != null)
		{
			textImportItem.ElementName = argNewName;
		}
		QueryButtonItem queryButtonItem = QueryButtonList.SingleOrDefault((QueryButtonItem l) => l.ElementName == argOldName);
		if (queryButtonItem != null)
		{
			queryButtonItem.ElementName = argNewName;
		}
		PrintingButtonItem printingButtonItem = PrintingButtonList.SingleOrDefault((PrintingButtonItem l) => l.ElementName == argOldName);
		if (printingButtonItem != null)
		{
			printingButtonItem.ElementName = argNewName;
		}
		FlowPipeAnimationItem flowPipeAnimationItem = FlowPipeAnimationList.SingleOrDefault((FlowPipeAnimationItem l) => l.ElementName == argOldName);
		if (flowPipeAnimationItem != null)
		{
			flowPipeAnimationItem.ElementName = argNewName;
		}
		TankAnimationItem tankAnimationItem = TankAnimationList.SingleOrDefault((TankAnimationItem l) => l.ElementName == argOldName);
		if (tankAnimationItem != null)
		{
			tankAnimationItem.ElementName = argNewName;
		}
		MatrixGridAnimationItem matrixGridAnimationItem = MatrixGridAnimationList.SingleOrDefault((MatrixGridAnimationItem l) => l.ElementName == argOldName);
		if (matrixGridAnimationItem != null)
		{
			matrixGridAnimationItem.ElementName = argNewName;
			foreach (MatrixGridSetAnimationItem item7 in MatrixGridSetAnimationList.Where((MatrixGridSetAnimationItem l) => l.MatrixGridElementName == argOldName).ToList())
			{
				item7.ElementName = argNewName;
			}
		}
		MatrixGridSetAnimationItem matrixGridSetAnimationItem = MatrixGridSetAnimationList.SingleOrDefault((MatrixGridSetAnimationItem l) => l.ElementName == argOldName);
		if (matrixGridSetAnimationItem != null)
		{
			matrixGridSetAnimationItem.ElementName = argNewName;
		}
		using (ScmsDbContext scmsDbContext = new ScmsDbContext())
		{
			IQueryable<SCMSRight> queryable = from r in scmsDbContext.SCMSRight
				join cm in scmsDbContext.SCMSChildMenu on r.SCMSChildMenuID equals cm.SCMSChildMenuID
				where cm.SCMSChildMenuKey == FileName && r.SCMSChildMenuID != r.SCMSModelRightID && r.SCMSModelRightName == argOldName
				select r;
			if (queryable != null)
			{
				foreach (SCMSRight item8 in queryable)
				{
					item8.SCMSModelRightName = argNewName;
					item8.SCMSModelRightDescribe = argNewName;
				}
				scmsDbContext.SaveChanges();
			}
		}
		return true;
	}

	public bool CopyMovableProductFlow(string argSourceName, string argTargetName, FrameworkElement fe)
	{
		bool result = true;
		try
		{
			MovableProductFlowElement movableProductFlowElement = DevelopmentViewModel.SourceDesignerViewModel.MovableProductFlowElementList.SingleOrDefault((MovableProductFlowElement l) => l.ElementName == argSourceName);
			if (movableProductFlowElement != null)
			{
				MovableProductFlowElement movableProductFlowElement2 = CopyHelper.DeepCopyByBin(movableProductFlowElement);
				movableProductFlowElement2.ElementName = argTargetName;
				MovableProductFlowElementList.Add(movableProductFlowElement2);
				ProductFlowFlush(fe, movableProductFlowElement2);
			}
			else
			{
				MovableProductFlowElement movableProductFlowElement3 = new MovableProductFlowElement
				{
					ElementName = argTargetName,
					Direction = ProductFlowDirections.Bottom,
					ProductCount = 4
				};
				movableProductFlowElement3.ShowInfos.Add(new ShowInfo());
				movableProductFlowElement3.Build();
				movableProductFlowElement3.FlushCorrelationInfos();
				ProductFlowFlush(fe, movableProductFlowElement3);
				MovableProductFlowElementList.Add(movableProductFlowElement3);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-动态流动控件数据失败", exception);
		}
		return result;
	}

	private void ProductFlowFlush(FrameworkElement fe, ProductFlowElement copyItem)
	{
		if (fe is ProductFlowWraper)
		{
			ProductFlowWraper productFlowWraper = (ProductFlowWraper)fe;
			if (productFlowWraper.Content != null && productFlowWraper.Content is Viewbox)
			{
				Viewbox viewbox = (Viewbox)productFlowWraper.Content;
				ProductFlowView child = new ProductFlowView();
				viewbox.Child = child;
				IndexProductFlowViewModel indexProductFlowViewModel = IndexProductFlowViewModel.FromDefault(copyItem);
				copyItem.Build();
				copyItem.ShowInfos.Add(new ShowInfo());
				indexProductFlowViewModel.FlushData();
				fe.DataContext = indexProductFlowViewModel;
			}
		}
	}

	public bool CopyProductFlow(string argSourceName, string argTargetName, FrameworkElement fe)
	{
		bool result = true;
		try
		{
			ProductFlowElement productFlowElement = DevelopmentViewModel.SourceDesignerViewModel.ProductFlowElementList.SingleOrDefault((ProductFlowElement l) => l.ElementName == argSourceName);
			if (productFlowElement != null)
			{
				ProductFlowElement productFlowElement2 = CopyHelper.DeepCopyByBin(productFlowElement);
				productFlowElement2.ElementName = argTargetName;
				ProductFlowElementList.Add(productFlowElement2);
				ProductFlowFlush(fe, productFlowElement2);
			}
			else
			{
				ProductFlowElement productFlowElement3 = new ProductFlowElement
				{
					ElementName = argTargetName
				};
				productFlowElement3.ShowInfos.Add(new ShowInfo());
				productFlowElement3.Build();
				productFlowElement3.FlushCorrelationInfos();
				ProductFlowFlush(fe, productFlowElement3);
				ProductFlowElementList.Add(productFlowElement3);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-流动控件数据失败", exception);
		}
		return result;
	}

	public bool CopyAssociateNumericalInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			AssociateNumericalEntity associateNumericalEntity = DevelopmentViewModel.SourceDesignerViewModel.AssociateNumericalList.SingleOrDefault((AssociateNumericalEntity l) => l.ElementName == argSourceName);
			if (associateNumericalEntity != null)
			{
				AssociateNumericalEntity associateNumericalEntity2 = CopyHelper.DeepCopyByBin(associateNumericalEntity);
				associateNumericalEntity2.ElementName = argTargetName;
				AssociateNumericalList.Add(associateNumericalEntity2);
			}
			else
			{
				AssociateNumericalList.Add(new AssociateNumericalEntity
				{
					ElementName = argTargetName
				});
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-数值筛选数据失败", exception);
		}
		return result;
	}

	public string GetOtherImage()
	{
		ImageManageViewModel imageManageViewModel = new ImageManageViewModel();
		if ((WindowManager.ShowDialog(imageManageViewModel) ?? true) && imageManageViewModel.CurrentImage != null)
		{
			return imageManageViewModel.CurrentImage.ImageName;
		}
		return null;
	}

	public string GetOtherMedia()
	{
		MediaManageViewModel mediaManageViewModel = new MediaManageViewModel();
		if ((WindowManager.ShowDialog(mediaManageViewModel) ?? true) && mediaManageViewModel.CurrentMedia != null)
		{
			return mediaManageViewModel.CurrentMedia.MediaName;
		}
		return null;
	}

	public bool DeleteFrameworkElementName(string argName)
	{
		if (string.IsNullOrEmpty(argName))
		{
			return false;
		}
		ElementList.RemoveAll((ElementItem l) => l.EleName == argName);
		ProductFlowElementList.RemoveAll((ProductFlowElement l) => l.ElementName == argName);
		MovableProductFlowElementList.RemoveAll((MovableProductFlowElement l) => l.ElementName == argName);
		DataAnimationList.RemoveAll((DataAnimationItem l) => l.ElementName == argName);
		DataStatusTextColorEffectAnimationList.RemoveAll((DataStatusTextColorEffectAnimationItem l) => l.ElementName == argName);
		InputDataList.RemoveAll((InputDataItem l) => l.ElementName == argName);
		RWDataList.RemoveAll((RWDataItem l) => l.ElementName == argName);
		SwitchList.RemoveAll((SwitchItem l) => l.ElementName == argName);
		TabModuleButtonItem tab = TabModuleButtonList.FirstOrDefault((TabModuleButtonItem l) => l.ElementName == argName);
		if (tab != null)
		{
			TabModuleButtonParaList.RemoveAll((TabModuleButtonParaItem l) => l.TabModuleButtonID == tab.TabModuleButtonID);
			TabModuleButtonList.Remove(tab);
		}
		PopupButtonList.RemoveAll((PopupButtonItem l) => l.ElementName == argName);
		CommonButtonGroupItem[] array = CommonButtonGroupList.Where((CommonButtonGroupItem l) => l.ElementName == argName).ToArray();
		foreach (CommonButtonGroupItem group in array)
		{
			IEnumerable<string> list = from l in CommonButtonList
				where l.GroupID == @group.GroupID
				select l.ID;
			CommonButtonList.RemoveAll((CommonButtonItem l) => list.Count((string m) => m == l.ID) > 0);
			CommonButtonGroupList.Remove(group);
		}
		AssociateNumericalList.RemoveAll((AssociateNumericalEntity l) => l.ElementName == argName);
		PressButtonList.RemoveAll((PressButtonItem l) => l.ElementName == argName);
		IEnumerable<StatusAnimationItem> enumerable = StatusAnimationList.Where((StatusAnimationItem l) => l.ElementName == argName);
		if (enumerable != null && enumerable.Count() > 0)
		{
			IEnumerable<string> list2 = enumerable.Select((StatusAnimationItem l) => l.ID);
			StatusAnimationList.RemoveAll((StatusAnimationItem l) => list2.Count((string m) => m == l.ID) > 0);
		}
		IEnumerable<TextAnimationItem> enumerable2 = TextAnimationList.Where((TextAnimationItem l) => l.ElementName == argName);
		if (enumerable2 != null && enumerable2.Count() > 0)
		{
			IEnumerable<string> list3 = enumerable2.Select((TextAnimationItem l) => l.ID);
			TextAnimationList.RemoveAll((TextAnimationItem l) => list3.Count((string m) => m == l.ID) > 0);
		}
		IEnumerable<ImageAnimationItem> enumerable3 = ImageAnimationList.Where((ImageAnimationItem l) => l.ElementName == argName);
		if (enumerable3 != null && enumerable3.Count() > 0)
		{
			IEnumerable<string> list4 = enumerable3.Select((ImageAnimationItem l) => l.ID);
			ImageAnimationList.RemoveAll((ImageAnimationItem l) => list4.Count((string m) => m == l.ID) > 0);
		}
		IEnumerable<string> eslist = from l in EventScriptList
			where l.ElementName == argName
			select l.ID;
		EventScriptList = EventScriptList.Where((EventScriptItem l) => !eslist.Contains(l.ID)).ToList();
		PieChartItemList.RemoveAll((PieChartElement l) => l.ElementName == argName);
		DashBoardChartItemList.RemoveAll((DashboardChartElement l) => l.ElementName == argName);
		LineChartItemList.RemoveAll((LineChartElement l) => l.ElementName == argName);
		BarChartItemList.RemoveAll((BarChartElement l) => l.ElementName == argName);
		LineBarChartItemList.RemoveAll((LineBarChartElement l) => l.ElementName == argName);
		ScatterPlotChartItemList.RemoveAll((ScatterPlotChartDesignerItem l) => l.ElementName == argName);
		ParameterReportItemtList.RemoveAll((ParameterReportItem l) => l.ElementName == argName);
		TDDesignerItemList.RemoveAll((TDDesignerItem l) => l.ElementName == argName);
		AlarmGroupItem alarm = AlarmGroupItemList.FirstOrDefault((AlarmGroupItem l) => l.ElementName == argName);
		if (alarm != null)
		{
			AlarmTagItemList.RemoveAll((AlarmTagItem l) => l.GroupID == alarm.GroupID);
			AlarmGroupItemList.Remove(alarm);
		}
		AuthorityControlList.RemoveAll((AuthorityControlClass l) => l.ElementName == argName);
		KeyboardControlList.RemoveAll((KeyboardControl l) => l.ElementName == argName);
		ComboBoxList.RemoveAll((AssociateComboBoxItem l) => l.ElementName == argName);
		AssociateDateTimePickerList.RemoveAll((AssociateDateTimePickerItem l) => l.ElementName == argName);
		OutputButtonList.RemoveAll((OutputButtonItem l) => l.ElementName == argName);
		TextImportList.RemoveAll((TextImportItem l) => l.ElementName == argName);
		QueryButtonList.RemoveAll((QueryButtonItem l) => l.ElementName == argName);
		PrintingButtonList.RemoveAll((PrintingButtonItem l) => l.ElementName == argName);
		FlowPipeAnimationList.RemoveAll((FlowPipeAnimationItem l) => l.ElementName == argName);
		TankAnimationList.RemoveAll((TankAnimationItem l) => l.ElementName == argName);
		MatrixGridAnimationList.RemoveAll((MatrixGridAnimationItem l) => l.ElementName == argName);
		MatrixGridSetAnimationList.RemoveAll((MatrixGridSetAnimationItem l) => l.ElementName == argName);
		return true;
	}

	public int GetFrameworkElementImageRef(string argImageName)
	{
		int num = ImageAnimationList.Count((ImageAnimationItem l) => l.ImageName == argImageName);
		if (CurrentCanvas != null)
		{
			foreach (object child in CurrentCanvas.Children)
			{
				if (child is ContentControl)
				{
					FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement((ContentControl)child);
					if (contentControlFrameworkElement != null && contentControlFrameworkElement.Tag != null && contentControlFrameworkElement.Tag.ToString() == argImageName)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public int GetFrameworkElementMediaRef(string argMediaName)
	{
		int num = 0;
		if (CurrentCanvas != null)
		{
			foreach (object child in CurrentCanvas.Children)
			{
				if (child is ContentControl)
				{
					FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement((ContentControl)child);
					if (contentControlFrameworkElement != null && contentControlFrameworkElement.Tag != null && contentControlFrameworkElement.Tag.ToString() == argMediaName)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	private void LoadCanvas(Canvas argCanvas)
	{
		argCanvas.AllowDrop = true;
		argCanvas.DragOver += MainCanvas_DragOver;
		argCanvas.Drop += MainCanvas_Drop;
		argCanvas.PreviewKeyDown += MainCanvas_PreviewKeyDown;
		ElementLocationList.Clear();
		foreach (ContentControl child in argCanvas.Children)
		{
			if (child != null)
			{
				MainCanvasAddContentControlEvent(child);
				child.SetValue(FrameworkElement.StyleProperty, Application.Current.Resources["DesignerItemStyle"]);
				UpdateAndAddElementLocationList(child);
			}
		}
		argCanvas.PreviewMouseMove += MainCanvas_PreviewMouseMove;
		argCanvas.MouseLeave += MainCanvas_MouseLeave;
		argCanvas.MouseLeftButtonDown += MainCanvas_MouseLeftButtonDown;
		argCanvas.MouseLeftButtonUp += MainCanvas_MouseLeftButtonUp;
	}

	private void MainCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		CanCtrlCopy = true;
		if (CurrentSelectCanvasContentControl != null)
		{
			DevelopmentViewModel.EditorViewModel.SaveChange();
		}
		if (SelectToolBoxFrameworkElement != null)
		{
			AddSelectToolBoxFrameworkElementSignal = true;
			RemoveSelectAllRectangle();
			RemoveGroupRectangle();
			IsDragSelectAll = false;
			CreateEleStartPos = e.GetPosition(CurrentCanvas);
		}
		else if (sender is Canvas)
		{
			IsDragSelectAll = true;
			SelectAllStartPos = e.GetPosition(CurrentCanvas);
			if ((Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.Control)
			{
				ClearContentControlList();
			}
		}
	}

	private void MainCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		RemoveReferenceLines();
		if (CurrentCanvas != null)
		{
			CurrentCanvas.Cursor = Cursors.Arrow;
		}
		if (SelectToolBoxFrameworkElement != null && AddSelectToolBoxFrameworkElementSignal)
		{
			System.Windows.Point position = e.GetPosition(CurrentCanvas);
			AddSelectToolBoxFrameworkElement(CreateEleStartPos, position);
			AddSelectToolBoxFrameworkElementSignal = false;
		}
		else if (IsDragSelectAll)
		{
			_ = SelectAllStartPos;
			System.Windows.Point position2 = e.GetPosition(CurrentCanvas);
			SetSelectAllContentControl(SelectAllStartPos.X, SelectAllStartPos.Y, position2.X, position2.Y);
		}
		if (ContentControlList.Count == 0)
		{
			DevelopmentViewModel.EditorViewModel.RefreshEditFrameworkElement(CurrentCanvas);
		}
		IsDragSelectAll = false;
	}

	private void AddSelectToolBoxFrameworkElement(System.Windows.Point argStart, System.Windows.Point argEnd, string argEleName = null)
	{
		if (SelectToolBoxFrameworkElement == null)
		{
			return;
		}
		FrameworkElement frameworkElement = null;
		if (SelectToolBoxFrameworkElement is AlarmUserControl)
		{
			AlarmUserControl obj = SelectToolBoxFrameworkElement as AlarmUserControl;
			AlarmUserControl alarmUserControl = new AlarmUserControl
			{
				Name = typeof(AlarmUserControl).Name
			};
			obj.StyleCopyTo(alarmUserControl);
			frameworkElement = alarmUserControl;
		}
		else
		{
			frameworkElement = XamlCloneFrameworkElement(SelectToolBoxFrameworkElement);
		}
		System.Windows.Point point = new System.Windows.Point
		{
			X = ((argStart.X >= argEnd.X) ? argEnd.X : argStart.X),
			Y = ((argStart.Y >= argEnd.Y) ? argEnd.Y : argStart.Y)
		};
		double num = Math.Abs(argStart.X - argEnd.X);
		double num2 = ((num > 100.0) ? num : 100.0);
		num = Math.Abs(argStart.Y - argEnd.Y);
		double num3 = ((num > 30.0) ? num : 30.0);
		if (frameworkElement is SolidEllipse)
		{
			num2 = 100.0;
			num3 = 100.0;
		}
		else if (frameworkElement is Charts)
		{
			num2 = 600.0;
			num3 = 400.0;
		}
		else if (frameworkElement is AssociateNumerical)
		{
			((AssociateNumerical)frameworkElement).ViewModel = null;
		}
		else if (frameworkElement is AlarmUserControl)
		{
			num2 = 710.0;
			num3 = 250.0;
		}
		else if (frameworkElement is SYCMediaPlayer)
		{
			num2 = 600.0;
			num3 = 400.0;
		}
		else if (frameworkElement is AssociateDateTimePicker)
		{
			num2 = 200.0;
			num3 = 36.0;
		}
		else if (frameworkElement is ComboBox || frameworkElement is TextImport)
		{
			num2 = 180.0;
			num3 = 36.0;
		}
		else if (frameworkElement is QueryButton || frameworkElement is OutputButton)
		{
			num2 = 100.0;
			num3 = 36.0;
		}
		else if (frameworkElement is EllipseLamp)
		{
			if (num2 > num3)
			{
				num2 = num3;
			}
			else
			{
				num3 = num2;
			}
		}
		else if (frameworkElement is ProductFlowWraper || frameworkElement is MovableProductFlowWraper)
		{
			num2 = (num3 = 400.0);
			ProductFlowWraper productFlowWraper = (ProductFlowWraper)frameworkElement;
			productFlowWraper.Content = new Viewbox
			{
				Child = new ProductFlowView(),
				Stretch = Stretch.None
			};
			IndexProductFlowViewModel indexProductFlowViewModel = null;
			indexProductFlowViewModel = ((!(frameworkElement is MovableProductFlowWraper)) ? IndexProductFlowViewModel.FromDefault() : new IndexProductFlowViewModel(new MovableProductFlowElement
			{
				ProductCount = 4,
				Direction = ProductFlowDirections.Bottom
			}));
			indexProductFlowViewModel.Element.ShowInfos.Add(new ShowInfo());
			indexProductFlowViewModel.Element.Build();
			indexProductFlowViewModel.Element.FlushCorrelationInfos();
			indexProductFlowViewModel.FlushDataAsync().GetAwaiter().GetResult();
			productFlowWraper.DataContext = indexProductFlowViewModel;
		}
		else if (frameworkElement is FlowPipe)
		{
			num2 = 180.0;
			num3 = 12.0;
		}
		else if (frameworkElement is Tank)
		{
			num2 = 206.0;
			num3 = 322.0;
		}
		else if (frameworkElement is MatrixGridSet)
		{
			num2 = 520.0;
			num3 = 38.0;
			if (frameworkElement is MatrixGridSet matrixGridSet)
			{
				matrixGridSet.SetDefaultMatrixGridDatas(1);
			}
		}
		else if (frameworkElement is MatrixGrid)
		{
			num2 = 520.0;
			num3 = 152.0;
			if (frameworkElement is MatrixGrid matrixGrid)
			{
				matrixGrid.SetDefaultMatrixGridDatas();
			}
		}
		double argCanvasLeft = CheckElementCanvasLeft(point.X, num2);
		double argCanvasTop = CheckElementCanvasTop(point.Y, num3);
		if (argEleName != null)
		{
			MainCanvasAddFrameworkElement(frameworkElement, argCanvasLeft, argCanvasTop, num2, num3, argIsNeedClearContentControlList: true, argEleName);
		}
		else
		{
			MainCanvasAddFrameworkElement(frameworkElement, argCanvasLeft, argCanvasTop, num2, num3);
		}
		SelectToolBoxFrameworkElement = null;
	}

	private void CheckCanvasControlPosition(ref System.Windows.Point position)
	{
		foreach (object child in CurrentCanvas.Children)
		{
			if (child is ContentControl)
			{
				ContentControl element = child as ContentControl;
				double left = Canvas.GetLeft(element);
				double top = Canvas.GetTop(element);
				if (position.X == left || position.Y == top)
				{
					position.X += AddContentControlRightMove;
					position.Y += AddContentControlBottomMove;
					CheckCanvasControlPosition(ref position);
				}
			}
		}
	}

	private async void MainCanvas_Drop(object sender, DragEventArgs e)
	{
		if (DragToolBoxFrameworkElementType == null)
		{
			return;
		}
		new DataObject();
		if (!e.Data.GetDataPresent(DragToolBoxFrameworkElementType))
		{
			return;
		}
		string text = DragToolBoxFrameworkElementType.Name.ToLower();
		if (!string.IsNullOrEmpty(text) && ToolBoxElementList.ContainsKey(text))
		{
			FrameworkElement frameworkElement = (FrameworkElement)ToolBoxElementList[text];
			if (frameworkElement != null)
			{
				FrameworkElement cloner;
				if (frameworkElement is AlarmUserControl)
				{
					AlarmUserControl obj = frameworkElement as AlarmUserControl;
					AlarmUserControl alarmUserControl = new AlarmUserControl
					{
						Name = typeof(AlarmUserControl).Name
					};
					obj.StyleCopyTo(alarmUserControl);
					cloner = alarmUserControl;
				}
				else
				{
					cloner = XamlCloneFrameworkElement(frameworkElement);
				}
				System.Windows.Point canvaspos = e.GetPosition(CurrentCanvas);
				double width = 100.0;
				double height = 30.0;
				if (cloner is SolidEllipse)
				{
					width = 100.0;
					height = 100.0;
				}
				else if (cloner is Charts)
				{
					width = 600.0;
					height = 400.0;
				}
				else if (cloner is AlarmUserControl)
				{
					width = 710.0;
					height = 250.0;
				}
				else if (cloner is SYCMediaPlayer)
				{
					width = 600.0;
					height = 400.0;
				}
				else if (cloner is AssociateDateTimePicker)
				{
					width = 200.0;
					height = 36.0;
				}
				else if (cloner is ComboBox || cloner is TextImport)
				{
					width = 180.0;
					height = 36.0;
				}
				else if (cloner is QueryButton || cloner is OutputButton)
				{
					width = 100.0;
					height = 36.0;
				}
				else if (cloner is ProductFlowWraper)
				{
					width = 400.0;
					height = 400.0;
					ProductFlowWraper view = (ProductFlowWraper)cloner;
					view.Content = new Viewbox
					{
						Child = new ProductFlowView(),
						Stretch = Stretch.None
					};
					IndexProductFlowViewModel vm = ((!(cloner is MovableProductFlowWraper)) ? IndexProductFlowViewModel.FromDefault() : new IndexProductFlowViewModel(new MovableProductFlowElement
					{
						ProductCount = 4,
						Direction = ProductFlowDirections.Bottom
					}));
					vm.Element.ShowInfos.Add(new ShowInfo());
					vm.Element.Build();
					vm.Element.FlushCorrelationInfos();
					await vm.FlushDataAsync();
					view.DataContext = vm;
				}
				else if (cloner is EllipseLamp)
				{
					if (width > height)
					{
						width = height;
					}
					else
					{
						height = width;
					}
				}
				else if (cloner is AssociateNumerical)
				{
					((AssociateNumerical)cloner).ViewModel = null;
				}
				else if (cloner is FlowPipe)
				{
					width = 180.0;
					height = 12.0;
				}
				else if (cloner is Tank)
				{
					width = 206.0;
					height = 322.0;
				}
				else if (cloner is MatrixGridSet)
				{
					width = 520.0;
					height = 38.0;
					if (cloner is MatrixGridSet matrixGridSet)
					{
						matrixGridSet.SetDefaultMatrixGridDatas(1);
					}
				}
				else if (cloner is MatrixGrid)
				{
					width = 520.0;
					height = 152.0;
					if (cloner is MatrixGrid matrixGrid)
					{
						matrixGrid.SetDefaultMatrixGridDatas();
					}
				}
				double argCanvasLeft = CheckElementCanvasLeft(canvaspos.X, width);
				double argCanvasTop = CheckElementCanvasTop(canvaspos.Y, height);
				MainCanvasAddFrameworkElement(cloner, argCanvasLeft, argCanvasTop, width, height);
			}
		}
		DragToolBoxFrameworkElementType = null;
	}

	private void MainCanvas_DragOver(object sender, DragEventArgs e)
	{
		if (!(DragToolBoxFrameworkElementType == null) && !e.Data.GetDataPresent(DragToolBoxFrameworkElementType))
		{
			e.Effects = DragDropEffects.None;
			e.Handled = true;
		}
	}

	public T XamlCloneFrameworkElement<T>(T argEle) where T : FrameworkElement
	{
		object dataContext = argEle.DataContext;
		argEle.DataContext = null;
		string xamlText = XamlWriter.Save(argEle);
		argEle.DataContext = dataContext;
		return (T)XamlReader.Parse(xamlText);
	}

	public double CheckElementCanvasLeft(double argLeft, double argWidth)
	{
		return argLeft;
	}

	public double CheckElementCanvasTop(double argTop, double argHeight)
	{
		return argTop;
	}

	public void ManualMoveElement(FrameworkElement argEle, double argHorizontalAlignmentMove, double argVerticalAlignmentMove, bool IsNeedCheckedCanMove = true)
	{
		if (argEle != null)
		{
			ModifiedState = true;
			double num = (double)argEle.GetValue(Canvas.LeftProperty) + argHorizontalAlignmentMove;
			double num2 = (double)argEle.GetValue(Canvas.TopProperty) + argVerticalAlignmentMove;
			argEle.SetValue(Canvas.LeftProperty, num);
			argEle.SetValue(Canvas.TopProperty, num2);
			DevelopmentViewModel.EditorViewModel.SaveChange();
			DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(ContentControlList);
		}
	}

	public void ManualMoveElement(List<ContentControl> argEles, double argHorizontalAlignmentMove, double argVerticalAlignmentMove)
	{
		if (!HasSelectAllRectangle)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[2]
			{
				Canvas.LeftProperty,
				Canvas.TopProperty
			};
			List<UIElement> els = ((IEnumerable<ContentControl>)argEles).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
			{
				foreach (ContentControl argEle in argEles)
				{
					ManualMoveElement(argEle, argHorizontalAlignmentMove, argVerticalAlignmentMove);
					UpdateAndAddElementLocationList(argEle);
				}
				return;
			}
		}
		if (!HasSelectAllRectangle || CurrentCanvas == null)
		{
			return;
		}
		_ = SelectAllRectangleLeft;
		_ = SelectAllRectangleTop;
		Math.Abs(SelectAllRectangleRight - SelectAllRectangleLeft);
		Math.Abs(SelectAllRectangleBottom - SelectAllRectangleTop);
		if (!IsCanvasContentControlMouseMoveStart)
		{
			DependencyProperty[] argDependencyProperty2 = new DependencyProperty[2]
			{
				Canvas.LeftProperty,
				Canvas.TopProperty
			};
			List<UIElement> els2 = ((IEnumerable<ContentControl>)argEles).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			UndoBuff.AddCommand(new ModifyGraphicsObject(els2, argDependencyProperty2));
			IsCanvasContentControlMouseMoveStart = true;
		}
		ManualMoveElement(SelectAllRectangleLeftLine, argHorizontalAlignmentMove, argVerticalAlignmentMove, IsNeedCheckedCanMove: false);
		ManualMoveElement(SelectAllRectangleTopLine, argHorizontalAlignmentMove, argVerticalAlignmentMove, IsNeedCheckedCanMove: false);
		ManualMoveElement(SelectAllRectangleRightLine, argHorizontalAlignmentMove, argVerticalAlignmentMove, IsNeedCheckedCanMove: false);
		ManualMoveElement(SelectAllRectangleBottomLine, argHorizontalAlignmentMove, argVerticalAlignmentMove, IsNeedCheckedCanMove: false);
		SelectAllRectangleLeft += argHorizontalAlignmentMove;
		SelectAllRectangleTop += argVerticalAlignmentMove;
		SelectAllRectangleRight += argHorizontalAlignmentMove;
		SelectAllRectangleBottom += argVerticalAlignmentMove;
		foreach (Line groupLine in GroupLineList)
		{
			ManualMoveElement(groupLine, argHorizontalAlignmentMove, argVerticalAlignmentMove, IsNeedCheckedCanMove: false);
		}
		foreach (ContentControl argEle2 in argEles)
		{
			ManualMoveElement(argEle2, argHorizontalAlignmentMove, argVerticalAlignmentMove, IsNeedCheckedCanMove: false);
			UpdateAndAddElementLocationList(argEle2);
		}
	}

	public void MainGrid_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if ((DevelopmentViewModel.EditorViewModel == null || !DevelopmentViewModel.EditorViewModel.HasFocus) && (e.Key == Key.Delete || e.Key == Key.Left || e.Key == Key.Up || e.Key == Key.Right || e.Key == Key.Down || e.Key == Key.C || e.Key == Key.V || e.Key == Key.X || e.Key == Key.Z || e.Key == Key.Y || e.Key == Key.A || e.Key == Key.S))
		{
			MainCanvas_PreviewKeyDown(sender, e);
		}
	}

	public void MainGrid_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		if ((e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl) && ContentControlList != null && ContentControlList.Count > 1)
		{
			DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(ContentControlList);
			RefreshSelectAllRectangle();
		}
	}

	public void MainCanvas_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (DevelopmentViewModel.EditorViewModel != null && DevelopmentViewModel.EditorViewModel.HasFocus)
		{
			return;
		}
		DateTime now = DateTime.Now;
		if (rootKey == e.Key && sender != rootSender && now - rootLastDateTime <= rootKeyDownTime)
		{
			return;
		}
		rootKey = e.Key;
		rootSender = sender;
		rootLastDateTime = now;
		if (ContentControlList != null && ContentControlList.Count > 0)
		{
			if (e.Key == Key.Delete)
			{
				e.Handled = true;
				if (SYCMessageBox.Show("是否确定删除选中控件，以及控件相关配置信息？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.No)
				{
					MainCanvasRemoveFrameworkElement(ContentControlList);
				}
			}
			int num = 20;
			int num2 = 1;
			IsCanvasContentControlMouseMoveStart = false;
			if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.Left)
			{
				if (!IsEditContentControl)
				{
					e.Handled = true;
					ManualMoveElement(ContentControlList, -num2, 0.0);
				}
			}
			else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.Up)
			{
				if (!IsEditContentControl)
				{
					e.Handled = true;
					ManualMoveElement(ContentControlList, 0.0, -num2);
				}
			}
			else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.Right)
			{
				if (!IsEditContentControl)
				{
					e.Handled = true;
					ManualMoveElement(ContentControlList, num2, 0.0);
				}
			}
			else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.Down)
			{
				if (!IsEditContentControl)
				{
					e.Handled = true;
					ManualMoveElement(ContentControlList, 0.0, num2);
				}
			}
			else if (e.Key == Key.Left)
			{
				if (!IsEditContentControl)
				{
					e.Handled = true;
					ManualMoveElement(ContentControlList, -num, 0.0);
				}
			}
			else if (e.Key == Key.Up)
			{
				if (!IsEditContentControl)
				{
					e.Handled = true;
					ManualMoveElement(ContentControlList, 0.0, -num);
				}
			}
			else if (e.Key == Key.Right)
			{
				if (!IsEditContentControl)
				{
					e.Handled = true;
					ManualMoveElement(ContentControlList, num, 0.0);
				}
			}
			else if (e.Key == Key.Down && !IsEditContentControl)
			{
				e.Handled = true;
				ManualMoveElement(ContentControlList, 0.0, num);
			}
		}
		if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.A)
		{
			if (!IsEditContentControl)
			{
				e.Handled = true;
				SelectAll();
			}
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.S)
		{
			e.Handled = true;
			ClearContentControlList();
			string messageBoxText = "保存成功！";
			if (!SaveView())
			{
				messageBoxText = "保存失败！";
			}
			SYCMessageBox.Show(messageBoxText);
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.C)
		{
			if (!IsEditContentControl && Copy())
			{
				e.Handled = true;
			}
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.X)
		{
			if (!IsEditContentControl && Cut())
			{
				e.Handled = true;
			}
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.V)
		{
			if (!IsEditContentControl && Paste())
			{
				e.Handled = true;
			}
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.Z)
		{
			if (!IsEditContentControl)
			{
				ModifiedState = true;
				Undo();
			}
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.Y)
		{
			if (!IsEditContentControl)
			{
				ModifiedState = true;
				Redo();
			}
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift && e.Key == Key.G)
		{
			ModifiedState = true;
			SetSplit();
		}
		else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.G)
		{
			ModifiedState = true;
			SetCombine();
		}
	}

	public void MainCanvas_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		if ((DevelopmentViewModel.EditorViewModel == null || !DevelopmentViewModel.EditorViewModel.HasFocus) && (e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl) && ContentControlList != null && ContentControlList.Count > 1)
		{
			DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(ContentControlList);
			RefreshSelectAllRectangle();
		}
	}

	public void CopyToClipboard(List<ContentControl> argContentControlList, bool argIsCut = false)
	{
		try
		{
			if (HasCutElement)
			{
				foreach (ContentControl item in GetContentControlListPasteFromClipboard())
				{
					string contentControlName = GetContentControlName(item);
					if (!string.IsNullOrEmpty(contentControlName))
					{
						DeleteFrameworkElementName(contentControlName);
					}
				}
			}
			HasCutElement = argIsCut;
			if (argContentControlList == null)
			{
				return;
			}
			new BinaryFormatter();
			using (new MemoryStream())
			{
				List<ContentControlClipboardItem> list = new List<ContentControlClipboardItem>();
				foreach (ContentControl argContentControl in argContentControlList)
				{
					object dataContext = null;
					FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement(argContentControl);
					if (contentControlFrameworkElement != null)
					{
						dataContext = contentControlFrameworkElement.DataContext;
						contentControlFrameworkElement.DataContext = null;
					}
					ContentControlClipboardItem contentControlClipboardItem = new ContentControlClipboardItem();
					contentControlClipboardItem.ZIndex = Panel.GetZIndex(argContentControl);
					using (Stream stream = new MemoryStream())
					{
						XamlWriter.Save(argContentControl, stream);
						string control = SYCConvert.StreamToString(stream);
						contentControlClipboardItem.Control = control;
						if (contentControlFrameworkElement != null)
						{
							contentControlFrameworkElement.DataContext = dataContext;
						}
					}
					list.Add(contentControlClipboardItem);
				}
				Clipboard.SetDataObject(new DataObject(typeof(List<ContentControlClipboardItem>), list), copy: false);
				DevelopmentViewModel.SourceDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("复制多个控件CopyToClipboard出现异常", exception);
		}
	}

	public void CopyToClipboard(ContentControl argContentControl)
	{
		try
		{
			if (HasCutElement)
			{
				foreach (ContentControl item in GetContentControlListPasteFromClipboard())
				{
					string contentControlName = GetContentControlName(item);
					if (!string.IsNullOrEmpty(contentControlName))
					{
						DeleteFrameworkElementName(contentControlName);
					}
				}
				HasCutElement = false;
			}
			if (argContentControl == null)
			{
				return;
			}
			using (Stream stream = new MemoryStream())
			{
				object dataContext = null;
				FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement(argContentControl);
				if (contentControlFrameworkElement != null)
				{
					dataContext = contentControlFrameworkElement.DataContext;
					contentControlFrameworkElement.DataContext = null;
				}
				XamlWriter.Save(argContentControl, stream);
				string data = SYCConvert.StreamToString(stream);
				DataObject dataObject = new DataObject();
				((IDataObject)dataObject).SetData(DataFormats.Text, (object)data);
				Clipboard.SetDataObject(dataObject, copy: false);
				if (contentControlFrameworkElement != null)
				{
					contentControlFrameworkElement.DataContext = dataContext;
				}
			}
			DevelopmentViewModel.SourceDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		}
		catch (Exception exception)
		{
			SYCLog.Error("复制单个控件CopyToClipboard出现异常", exception);
		}
	}

	public List<ContentControl> GetContentControlListPasteFromClipboard()
	{
		List<ContentControl> list = new List<ContentControl>();
		try
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject == null)
			{
				return null;
			}
			Type typeFromHandle = typeof(List<ContentControlClipboardItem>);
			if (dataObject.GetData(typeFromHandle) is List<ContentControlClipboardItem> source)
			{
				foreach (ContentControlClipboardItem item2 in source.OrderBy((ContentControlClipboardItem l) => l.ZIndex))
				{
					using Stream stream = SYCConvert.StringToStream(item2.Control);
					ContentControl item = XamlReader.Load(stream) as ContentControl;
					list.Add(item);
				}
				int count = ContentControlList.Count;
				OnRaiseSelectAmount(count);
				if (count > 1)
				{
					SetCanCombine(0);
				}
				else if (count > 0)
				{
					SetCanCombine(2);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("从系统粘贴板获取粘贴控件集合出现异常", exception);
		}
		return list;
	}

	public ContentControl GetContentControlPasteFromClipboard()
	{
		try
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject == null)
			{
				return null;
			}
			using Stream stream = SYCConvert.StringToStream((string)dataObject.GetData(DataFormats.Text));
			return XamlReader.Load(stream) as ContentControl;
		}
		catch (Exception exception)
		{
			SYCLog.Error("从系统粘贴板获取粘贴控件出现异常", exception);
		}
		return null;
	}

	public bool CopyAnimationInfo(FrameworkElement argEle, string argNewControlName, FrameworkElement source)
	{
		bool flag = true;
		string name = argEle.Name;
		flag = CopyDataAuthorityControlList(name, argNewControlName);
		if (!flag)
		{
			return flag;
		}
		switch (argEle.GetType().Name)
		{
		case "CornerButton":
			flag = CopyCornerButtonInfo(name, argNewControlName);
			break;
		case "PressButton":
			flag = CopyPressButtonInfo(name, argNewControlName);
			break;
		case "SwitchButton":
		case "SwitchText":
		case "SwitchInSlide":
		case "SwitchOutSlide":
			flag = CopySwitchInfo(name, argNewControlName);
			break;
		case "TabModuleButton":
			flag = CopyTabModuleButtonInfo(name, argNewControlName);
			break;
		case "PopupButton":
			flag = CopyPopupButtonInfo(name, argNewControlName);
			break;
		case "DataTextBox":
			flag = CopyTextBoxInfo(name, argNewControlName);
			break;
		case "RWTextBox":
			flag = CopyRWTextBoxInfo(name, argNewControlName);
			break;
		case "DataTextBlock":
			flag = CopyDataTextBlockInfo(name, argNewControlName);
			break;
		case "CommonLamp":
			flag = CopyCommonLampInfo(name, argNewControlName);
			break;
		case "EllipseLamp":
			flag = CopyEllipseLampInfo(name, argNewControlName);
			break;
		case "DynamicText":
			flag = CopyDynamicTextInfo(name, argNewControlName);
			break;
		case "Image":
			flag = CopyImageInfo(name, argNewControlName);
			break;
		case "SYCMediaPlayer":
		{
			List<MediaInfo> mediaList = MediaManageViewModel.GetMediaList();
			DevelopmentViewModel.CurrentDesignerViewModel.MediaList = mediaList;
			break;
		}
		case "PieChart":
			CopyDataPieChartInfo(name, argNewControlName);
			break;
		case "DashBoardChart":
			CopyDataDashBoardChartInfo(name, argNewControlName);
			break;
		case "LineChart":
			CopyDataLineChartInfo(name, argNewControlName);
			break;
		case "BarChart":
			CopyDataBarChartInfo(name, argNewControlName);
			break;
		case "LineBarChart":
			CopyDataLineBarChartInfo(name, argNewControlName);
			break;
		case "ScatterPlotChart":
			CopyDataScatterPlotChartInfo(name, argNewControlName);
			break;
		case "ParameterReport":
			CopyDataParameterReportInfo(name, argNewControlName);
			break;
		case "TDView":
			CopyDataTDDesignerItemListInfo(name, argNewControlName);
			break;
		case "AlarmUserControl":
			CopyDataAlarmInfoInfo(name, argNewControlName);
			break;
		case "ShadowComboxBox":
			flag = CopyComboBoxInfo(name, argNewControlName);
			break;
		case "AssociateDateTimePicker":
			flag = CopyAssociateDateTimePickerInfo(name, argNewControlName);
			break;
		case "OutputButton":
			flag = CopyOutputButtonInfo(name, argNewControlName);
			break;
		case "TextImport":
			flag = CopyTextImportInfo(name, argNewControlName);
			break;
		case "PrintingButton":
			flag = CopyPrintingButtonInfo(name, argNewControlName);
			break;
		case "QueryButton":
			flag = CopyQueryButtonInfo(name, argNewControlName);
			break;
		case "AssociateNumerical":
			flag = CopyAssociateNumericalInfo(name, argNewControlName);
			break;
		case "ProductFlowWraper":
			flag = CopyProductFlow(name, argNewControlName, source);
			break;
		case "MovableProductFlowWraper":
			flag = CopyMovableProductFlow(name, argNewControlName, source);
			break;
		case "FlowPipe":
			flag = CopyFlowPipeInfo(name, argNewControlName);
			break;
		case "Tank":
			flag = CopyTankInfo(name, argNewControlName);
			break;
		case "MatrixGrid":
			flag = CopyMatrixGridInfo(name, argNewControlName);
			break;
		}
		return flag;
	}

	public bool CopyCornerButtonInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			CommonButtonGroupItem group = DevelopmentViewModel.SourceDesignerViewModel.CommonButtonGroupList.SingleOrDefault((CommonButtonGroupItem l) => l.ElementName == argSourceName);
			if (group != null)
			{
				CommonButtonGroupItem commonButtonGroupItem = CopyHelper.DeepCopyByBin(group);
				commonButtonGroupItem.GroupID = Guid.NewGuid().ToString();
				commonButtonGroupItem.ElementName = argTargetName;
				CommonButtonGroupList.Add(commonButtonGroupItem);
				List<CommonButtonItem> list = DevelopmentViewModel.SourceDesignerViewModel.CommonButtonList.Where((CommonButtonItem l) => l.GroupID == group.GroupID).ToList();
				if (list != null && list.Count > 0)
				{
					foreach (CommonButtonItem item in list)
					{
						CommonButtonItem commonButtonItem = CopyHelper.DeepCopyByBin(item);
						commonButtonItem.ID = Guid.NewGuid().ToString();
						commonButtonItem.GroupID = commonButtonGroupItem.GroupID;
						CommonButtonList.Add(commonButtonItem);
					}
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝CornerButton动画数据失败", exception);
		}
		return result;
	}

	public bool CopyPressButtonInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			PressButtonItem pressButtonItem = DevelopmentViewModel.SourceDesignerViewModel.PressButtonList.SingleOrDefault((PressButtonItem l) => l.ElementName == argSourceName);
			if (pressButtonItem != null)
			{
				PressButtonItem pressButtonItem2 = CopyHelper.DeepCopyByBin(pressButtonItem);
				pressButtonItem2.ID = Guid.NewGuid().ToString();
				pressButtonItem2.ElementName = argTargetName;
				PressButtonList.Add(pressButtonItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝PressButton动画数据失败", exception);
		}
		return result;
	}

	public bool CopyTextBoxInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			InputDataItem inputDataItem = DevelopmentViewModel.SourceDesignerViewModel.InputDataList.SingleOrDefault((InputDataItem l) => l.ElementName == argSourceName);
			if (inputDataItem != null)
			{
				InputDataItem inputDataItem2 = CopyHelper.DeepCopyByBin(inputDataItem);
				inputDataItem2.ID = Guid.NewGuid().ToString();
				inputDataItem2.ElementName = argTargetName;
				InputDataList.Add(inputDataItem2);
			}
			CopyDataKeyboardControlList(argSourceName, argTargetName);
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝TextBox动画数据失败", exception);
		}
		return result;
	}

	public bool CopyRWTextBoxInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			RWDataItem rWDataItem = DevelopmentViewModel.SourceDesignerViewModel.RWDataList.SingleOrDefault((RWDataItem l) => l.ElementName == argSourceName);
			if (rWDataItem != null)
			{
				RWDataItem rWDataItem2 = CopyHelper.DeepCopyByBin(rWDataItem);
				rWDataItem2.ID = Guid.NewGuid().ToString();
				rWDataItem2.ElementName = argTargetName;
				RWDataList.Add(rWDataItem2);
			}
			CopyDataKeyboardControlList(argSourceName, argTargetName);
			List<DataStatusTextColorEffectAnimationItem> list = DataStatusTextColorEffectAnimationList.Where((DataStatusTextColorEffectAnimationItem l) => l.ElementName == argSourceName).ToList();
			if (list != null)
			{
				foreach (DataStatusTextColorEffectAnimationItem item in list)
				{
					DataStatusTextColorEffectAnimationItem dataStatusTextColorEffectAnimationItem = CopyHelper.DeepCopyByBin(item);
					dataStatusTextColorEffectAnimationItem.ID = Guid.NewGuid().ToString();
					dataStatusTextColorEffectAnimationItem.ElementName = argTargetName;
					DataStatusTextColorEffectAnimationList.Add(dataStatusTextColorEffectAnimationItem);
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝RWTextBox动画数据失败", exception);
		}
		return result;
	}

	public bool CopySwitchInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			SwitchItem switchItem = DevelopmentViewModel.SourceDesignerViewModel.SwitchList.SingleOrDefault((SwitchItem l) => l.ElementName == argSourceName);
			if (switchItem != null)
			{
				SwitchItem switchItem2 = CopyHelper.DeepCopyByBin(switchItem);
				switchItem2.ID = Guid.NewGuid().ToString();
				switchItem2.ElementName = argTargetName;
				SwitchList.Add(switchItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝开关数据失败", exception);
		}
		return result;
	}

	public bool CopyTabModuleButtonInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			TabModuleButtonItem item = DevelopmentViewModel.SourceDesignerViewModel.TabModuleButtonList.SingleOrDefault((TabModuleButtonItem l) => l.ElementName == argSourceName);
			if (item != null)
			{
				string tabModuleButtonID = Guid.NewGuid().ToString();
				TabModuleButtonItem tabModuleButtonItem = CopyHelper.DeepCopyByBin(item);
				tabModuleButtonItem.TabModuleButtonID = tabModuleButtonID;
				tabModuleButtonItem.ElementName = argTargetName;
				TabModuleButtonList.Add(tabModuleButtonItem);
				foreach (TabModuleButtonParaItem item2 in DevelopmentViewModel.SourceDesignerViewModel.TabModuleButtonParaList.Where((TabModuleButtonParaItem l) => l.TabModuleButtonID == item.TabModuleButtonID))
				{
					TabModuleButtonParaItem tabModuleButtonParaItem = CopyHelper.DeepCopyByBin(item2);
					tabModuleButtonParaItem.ID = Guid.NewGuid().ToString();
					TabModuleButtonParaList.Add(tabModuleButtonParaItem);
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝跳转按钮数据失败", exception);
		}
		return result;
	}

	public bool CopyPopupButtonInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			PopupButtonItem popupButtonItem = DevelopmentViewModel.SourceDesignerViewModel.PopupButtonList.SingleOrDefault((PopupButtonItem l) => l.ElementName == argSourceName);
			if (popupButtonItem != null)
			{
				PopupButtonItem popupButtonItem2 = CopyHelper.DeepCopyByBin(popupButtonItem);
				popupButtonItem2.ID = Guid.NewGuid().ToString();
				popupButtonItem2.ElementName = argTargetName;
				PopupButtonList.Add(popupButtonItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝弹窗按钮数据失败", exception);
		}
		return result;
	}

	public bool CopyDataTextBlockInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			DataAnimationItem dataAnimationItem = DevelopmentViewModel.SourceDesignerViewModel.DataAnimationList.SingleOrDefault((DataAnimationItem l) => l.ElementName == argSourceName);
			if (dataAnimationItem != null)
			{
				DataAnimationItem dataAnimationItem2 = CopyHelper.DeepCopyByBin(dataAnimationItem);
				dataAnimationItem2.ID = Guid.NewGuid().ToString();
				dataAnimationItem2.ElementName = argTargetName;
				DataAnimationList.Add(dataAnimationItem2);
			}
			List<DataStatusTextColorEffectAnimationItem> list = DevelopmentViewModel.SourceDesignerViewModel.DataStatusTextColorEffectAnimationList.Where((DataStatusTextColorEffectAnimationItem l) => l.ElementName == argSourceName).ToList();
			if (list != null)
			{
				foreach (DataStatusTextColorEffectAnimationItem item in list)
				{
					DataStatusTextColorEffectAnimationItem dataStatusTextColorEffectAnimationItem = CopyHelper.DeepCopyByBin(item);
					dataStatusTextColorEffectAnimationItem.ID = Guid.NewGuid().ToString();
					dataStatusTextColorEffectAnimationItem.ElementName = argTargetName;
					DataStatusTextColorEffectAnimationList.Add(dataStatusTextColorEffectAnimationItem);
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝DataTextBlock动画数据失败", exception);
		}
		return result;
	}

	public bool CopyCommonLampInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			List<StatusAnimationItem> list = DevelopmentViewModel.SourceDesignerViewModel.StatusAnimationList.Where((StatusAnimationItem l) => l.ElementName == argSourceName).ToList();
			if (list != null && list.Count > 0)
			{
				foreach (StatusAnimationItem item in list)
				{
					StatusAnimationItem statusAnimationItem = CopyHelper.DeepCopyByBin(item);
					statusAnimationItem.ID = Guid.NewGuid().ToString();
					statusAnimationItem.ElementName = argTargetName;
					StatusAnimationList.Add(statusAnimationItem);
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝CommonLamp动画数据失败", exception);
		}
		return result;
	}

	public bool CopyEllipseLampInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			List<StatusAnimationItem> list = DevelopmentViewModel.SourceDesignerViewModel.StatusAnimationList.Where((StatusAnimationItem l) => l.ElementName == argSourceName).ToList();
			if (list != null && list.Count > 0)
			{
				foreach (StatusAnimationItem item in list)
				{
					StatusAnimationItem statusAnimationItem = CopyHelper.DeepCopyByBin(item);
					statusAnimationItem.ID = Guid.NewGuid().ToString();
					statusAnimationItem.ElementName = argTargetName;
					StatusAnimationList.Add(statusAnimationItem);
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝EllipseLamp动画数据失败", exception);
		}
		return result;
	}

	public bool CopyDynamicTextInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			List<TextAnimationItem> list = DevelopmentViewModel.SourceDesignerViewModel.TextAnimationList.Where((TextAnimationItem l) => l.ElementName == argSourceName).ToList();
			if (list != null && list.Count > 0)
			{
				foreach (TextAnimationItem item in list)
				{
					TextAnimationItem textAnimationItem = CopyHelper.DeepCopyByBin(item);
					textAnimationItem.ID = Guid.NewGuid().ToString();
					textAnimationItem.ElementName = argTargetName;
					TextAnimationList.Add(textAnimationItem);
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝DynamicText动画数据失败", exception);
		}
		return result;
	}

	public bool CopyImageInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			List<ImageAnimationItem> list = DevelopmentViewModel.SourceDesignerViewModel.ImageAnimationList.Where((ImageAnimationItem l) => l.ElementName == argSourceName).ToList();
			if (list != null && list.Count > 0)
			{
				foreach (ImageAnimationItem item in list)
				{
					ImageAnimationItem imageAnimationItem = CopyHelper.DeepCopyByBin(item);
					imageAnimationItem.ID = Guid.NewGuid().ToString();
					imageAnimationItem.ElementName = argTargetName;
					ImageAnimationList.Add(imageAnimationItem);
					try
					{
						if (ImageList != null && ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == item.ImageName) == null)
						{
							FileInfo fileInfo = FileHelper.GetFile(AppDomain.CurrentDomain.BaseDirectory + "./Images/", ".*").SingleOrDefault((FileInfo l) => System.IO.Path.GetFileNameWithoutExtension(l.Name) == item.ImageName);
							if (fileInfo != null)
							{
								PasteAddImageToImageList(fileInfo.FullName);
							}
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝数据失败", exception);
		}
		return result;
	}

	public bool CopyDataPieChartInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			PieChartElement pieChartElement = DevelopmentViewModel.SourceDesignerViewModel.PieChartItemList.SingleOrDefault((PieChartElement l) => l.ElementName == argSourceName);
			if (pieChartElement != null)
			{
				PieChartElement pieChartElement2 = CopyHelper.DeepCopyByBin(pieChartElement);
				pieChartElement2.ElementName = argTargetName;
				PieChartItemList.Add(pieChartElement2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝饼图数据失败", exception);
		}
		return result;
	}

	public bool CopyDataDashBoardChartInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			DashboardChartElement dashboardChartElement = DevelopmentViewModel.SourceDesignerViewModel.DashBoardChartItemList.SingleOrDefault((DashboardChartElement l) => l.ElementName == argSourceName);
			if (dashboardChartElement != null)
			{
				DashboardChartElement dashboardChartElement2 = CopyHelper.DeepCopyByBin(dashboardChartElement);
				dashboardChartElement2.ElementName = argTargetName;
				DashBoardChartItemList.Add(dashboardChartElement2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝仪表盘数据失败", exception);
		}
		return result;
	}

	public bool CopyDataLineChartInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			LineChartElement lineChartElement = DevelopmentViewModel.SourceDesignerViewModel.LineChartItemList.SingleOrDefault((LineChartElement l) => l.ElementName == argSourceName);
			if (lineChartElement != null)
			{
				LineChartElement lineChartElement2 = CopyHelper.DeepCopyByBin(lineChartElement);
				lineChartElement2.ElementName = argTargetName;
				LineChartItemList.Add(lineChartElement2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝折线图数据失败", exception);
		}
		return result;
	}

	public bool CopyDataBarChartInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			BarChartElement barChartElement = DevelopmentViewModel.SourceDesignerViewModel.BarChartItemList.SingleOrDefault((BarChartElement l) => l.ElementName == argSourceName);
			if (barChartElement != null)
			{
				BarChartElement barChartElement2 = CopyHelper.DeepCopyByBin(barChartElement);
				barChartElement2.ElementName = argTargetName;
				BarChartItemList.Add(barChartElement2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝柱形图数据失败", exception);
		}
		return result;
	}

	public bool CopyDataLineBarChartInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			LineBarChartElement lineBarChartElement = DevelopmentViewModel.SourceDesignerViewModel.LineBarChartItemList.SingleOrDefault((LineBarChartElement l) => l.ElementName == argSourceName);
			if (lineBarChartElement != null)
			{
				LineBarChartElement lineBarChartElement2 = CopyHelper.DeepCopyByBin(lineBarChartElement);
				lineBarChartElement2.ElementName = argTargetName;
				LineBarChartItemList.Add(lineBarChartElement2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝折线柱形图数据失败", exception);
		}
		return result;
	}

	public bool CopyDataScatterPlotChartInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			ScatterPlotChartDesignerItem scatterPlotChartDesignerItem = DevelopmentViewModel.SourceDesignerViewModel.ScatterPlotChartItemList.SingleOrDefault((ScatterPlotChartDesignerItem l) => l.ElementName == argSourceName);
			if (scatterPlotChartDesignerItem != null)
			{
				ScatterPlotChartDesignerItem scatterPlotChartDesignerItem2 = CopyHelper.DeepCopyByBin(scatterPlotChartDesignerItem);
				scatterPlotChartDesignerItem2.ElementName = argTargetName;
				ScatterPlotChartItemList.Add(scatterPlotChartDesignerItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝散点图数据失败", exception);
		}
		return result;
	}

	public bool CopyDataParameterReportInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			ParameterReportItem parameterReportItem = DevelopmentViewModel.SourceDesignerViewModel.ParameterReportItemtList.SingleOrDefault((ParameterReportItem l) => l.ElementName == argSourceName);
			if (parameterReportItem != null)
			{
				ParameterReportItem parameterReportItem2 = CopyHelper.DeepCopyByBin(parameterReportItem);
				parameterReportItem2.ElementName = argTargetName;
				ParameterReportItemtList.Add(parameterReportItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝参数报表数据失败", exception);
		}
		return result;
	}

	public bool CopyDataTDDesignerItemListInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			TDDesignerItem tDDesignerItem = DevelopmentViewModel.SourceDesignerViewModel.TDDesignerItemList.SingleOrDefault((TDDesignerItem l) => l.ElementName == argSourceName);
			if (tDDesignerItem != null)
			{
				TDDesignerItem tDDesignerItem2 = CopyHelper.DeepCopyByBin(tDDesignerItem);
				tDDesignerItem2.ElementName = argTargetName;
				TDDesignerItemList.Add(tDDesignerItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝3D数据失败", exception);
		}
		return result;
	}

	public bool CopyDataAlarmInfoInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			AlarmGroupItem item = DevelopmentViewModel.SourceDesignerViewModel.AlarmGroupItemList.SingleOrDefault((AlarmGroupItem l) => l.ElementName == argSourceName);
			if (item != null)
			{
				AlarmGroupItem alarmGroupItem = CopyHelper.DeepCopyByBin(item);
				alarmGroupItem.GroupID = Guid.NewGuid().ToString();
				alarmGroupItem.ElementName = argTargetName;
				AlarmGroupItemList.Add(alarmGroupItem);
				List<AlarmTagItem> list = DevelopmentViewModel.SourceDesignerViewModel.AlarmTagItemList.Where((AlarmTagItem l) => l.GroupID == item.GroupID).ToList();
				if (list != null && list.Count > 0)
				{
					foreach (AlarmTagItem item2 in list)
					{
						AlarmTagItem alarmTagItem = CopyHelper.DeepCopyByBin(item2);
						alarmTagItem.GroupID = alarmGroupItem.GroupID;
						AlarmTagItemList.Add(alarmTagItem);
					}
				}
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝报警信息数据失败", exception);
		}
		return result;
	}

	public bool CopyDataAuthorityControlList(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			AuthorityControlClass authorityControlClass = DevelopmentViewModel.SourceDesignerViewModel.AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == argSourceName);
			if (authorityControlClass != null)
			{
				AuthorityControlClass authorityControlClass2 = CopyHelper.DeepCopyByBin(authorityControlClass);
				authorityControlClass2.ElementName = argTargetName;
				AuthorityControlList.Add(authorityControlClass2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝控制权限数据失败", exception);
		}
		return result;
	}

	public bool CopyDataKeyboardControlList(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			KeyboardControl keyboardControl = DevelopmentViewModel.SourceDesignerViewModel.KeyboardControlList.SingleOrDefault((KeyboardControl l) => l.ElementName == argSourceName);
			if (keyboardControl != null)
			{
				KeyboardControl keyboardControl2 = CopyHelper.DeepCopyByBin(keyboardControl);
				keyboardControl2.ElementName = argTargetName;
				KeyboardControlList.Add(keyboardControl2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝数字键盘数据失败", exception);
		}
		return result;
	}

	public bool CopyComboBoxInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			AssociateComboBoxItem associateComboBoxItem = DevelopmentViewModel.SourceDesignerViewModel.ComboBoxList.SingleOrDefault((AssociateComboBoxItem l) => l.ElementName == argSourceName) ?? new AssociateComboBoxItem
			{
				ElementName = argTargetName
			};
			if (associateComboBoxItem != null)
			{
				AssociateComboBoxItem associateComboBoxItem2 = CopyHelper.DeepCopyByBin(associateComboBoxItem);
				associateComboBoxItem2.ElementName = argTargetName;
				ComboBoxList.Add(associateComboBoxItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-下拉框数据失败", exception);
		}
		return result;
	}

	public bool CopyAssociateDateTimePickerInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			AssociateDateTimePickerItem associateDateTimePickerItem = DevelopmentViewModel.SourceDesignerViewModel.AssociateDateTimePickerList.SingleOrDefault((AssociateDateTimePickerItem l) => l.ElementName == argSourceName) ?? new AssociateDateTimePickerItem
			{
				ElementName = argTargetName
			};
			if (associateDateTimePickerItem != null)
			{
				AssociateDateTimePickerItem associateDateTimePickerItem2 = CopyHelper.DeepCopyByBin(associateDateTimePickerItem);
				associateDateTimePickerItem2.ElementName = argTargetName;
				AssociateDateTimePickerList.Add(associateDateTimePickerItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-时间选择器数据失败", exception);
		}
		return result;
	}

	public bool CopyOutputButtonInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			OutputButtonItem outputButtonItem = DevelopmentViewModel.SourceDesignerViewModel.OutputButtonList.SingleOrDefault((OutputButtonItem l) => l.ElementName == argSourceName) ?? new OutputButtonItem
			{
				ElementName = argTargetName
			};
			if (outputButtonItem != null)
			{
				OutputButtonItem outputButtonItem2 = CopyHelper.DeepCopyByBin(outputButtonItem);
				outputButtonItem2.ElementName = argTargetName;
				OutputButtonList.Add(outputButtonItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-导出按钮数据失败", exception);
		}
		return result;
	}

	public bool CopyTextImportInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			TextImportItem textImportItem = DevelopmentViewModel.SourceDesignerViewModel.TextImportList.SingleOrDefault((TextImportItem l) => l.ElementName == argSourceName) ?? new TextImportItem
			{
				ElementName = argTargetName
			};
			if (textImportItem != null)
			{
				TextImportItem textImportItem2 = CopyHelper.DeepCopyByBin(textImportItem);
				textImportItem2.ElementName = argTargetName;
				TextImportList.Add(textImportItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-文本输入数据失败", exception);
		}
		return result;
	}

	public bool CopyQueryButtonInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			QueryButtonItem queryButtonItem = DevelopmentViewModel.SourceDesignerViewModel.QueryButtonList.SingleOrDefault((QueryButtonItem l) => l.ElementName == argSourceName) ?? new QueryButtonItem
			{
				ElementName = argTargetName
			};
			if (queryButtonItem != null)
			{
				QueryButtonItem queryButtonItem2 = CopyHelper.DeepCopyByBin(queryButtonItem);
				queryButtonItem2.ElementName = argTargetName;
				QueryButtonList.Add(queryButtonItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-查询按钮数据失败", exception);
		}
		return result;
	}

	public bool CopyPrintingButtonInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			PrintingButtonItem printingButtonItem = DevelopmentViewModel.SourceDesignerViewModel.PrintingButtonList.SingleOrDefault((PrintingButtonItem l) => l.ElementName == argSourceName) ?? new PrintingButtonItem
			{
				ElementName = argTargetName
			};
			if (printingButtonItem != null)
			{
				PrintingButtonItem printingButtonItem2 = CopyHelper.DeepCopyByBin(printingButtonItem);
				printingButtonItem2.ElementName = argTargetName;
				PrintingButtonList.Add(printingButtonItem2);
			}
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝关联控件-打印按钮数据失败", exception);
		}
		return result;
	}

	public bool CopyFlowPipeInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			FlowPipeAnimationItem flowPipeAnimationItem = DevelopmentViewModel.SourceDesignerViewModel.FlowPipeAnimationList.SingleOrDefault((FlowPipeAnimationItem l) => l.ElementName == argSourceName);
			if (flowPipeAnimationItem != null)
			{
				FlowPipeAnimationItem flowPipeAnimationItem2 = CopyHelper.DeepCopyByBin(flowPipeAnimationItem);
				flowPipeAnimationItem2.ElementName = argTargetName;
				FlowPipeAnimationList.Add(flowPipeAnimationItem2);
			}
			CopyDataKeyboardControlList(argSourceName, argTargetName);
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝FlowPipe动画数据失败", exception);
		}
		return result;
	}

	public bool CopyTankInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			TankAnimationItem tankAnimationItem = DevelopmentViewModel.SourceDesignerViewModel.TankAnimationList.SingleOrDefault((TankAnimationItem l) => l.ElementName == argSourceName);
			if (tankAnimationItem != null)
			{
				TankAnimationItem tankAnimationItem2 = CopyHelper.DeepCopyByBin(tankAnimationItem);
				tankAnimationItem2.ElementName = argTargetName;
				TankAnimationList.Add(tankAnimationItem2);
			}
			CopyDataKeyboardControlList(argSourceName, argTargetName);
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝Tank动画数据失败", exception);
		}
		return result;
	}

	public bool CopyMatrixGridInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			MatrixGridAnimationItem matrixGridAnimationItem = DevelopmentViewModel.SourceDesignerViewModel.MatrixGridAnimationList.SingleOrDefault((MatrixGridAnimationItem l) => l.ElementName == argSourceName);
			if (matrixGridAnimationItem != null)
			{
				MatrixGridAnimationItem matrixGridAnimationItem2 = CopyHelper.DeepCopyByBin(matrixGridAnimationItem);
				matrixGridAnimationItem2.ElementName = argTargetName;
				MatrixGridAnimationList.Add(matrixGridAnimationItem2);
			}
			CopyDataKeyboardControlList(argSourceName, argTargetName);
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝单点矩阵配置数据失败", exception);
		}
		return result;
	}

	public bool CopyMatrixGridSetInfo(string argSourceName, string argTargetName)
	{
		bool result = true;
		try
		{
			MatrixGridSetAnimationItem matrixGridSetAnimationItem = DevelopmentViewModel.SourceDesignerViewModel.MatrixGridSetAnimationList.SingleOrDefault((MatrixGridSetAnimationItem l) => l.ElementName == argSourceName);
			if (matrixGridSetAnimationItem != null)
			{
				MatrixGridSetAnimationItem matrixGridSetAnimationItem2 = CopyHelper.DeepCopyByBin(matrixGridSetAnimationItem);
				matrixGridSetAnimationItem2.ElementName = argTargetName;
				MatrixGridSetAnimationList.Add(matrixGridSetAnimationItem2);
			}
			CopyDataKeyboardControlList(argSourceName, argTargetName);
		}
		catch (Exception exception)
		{
			result = false;
			SYCLog.Error("拷贝矩阵设定配置数据失败", exception);
		}
		return result;
	}

	private void NewView(int argHeight, int argWidth, System.Windows.Media.Brush argBrush)
	{
		ModifiedState = true;
		CurrentCanvas = new Canvas
		{
			Name = "MainCanvas",
			Height = argHeight,
			Width = argWidth,
			Background = argBrush
		};
		LoadCanvas(CurrentCanvas);
		ElementCount++;
		ElementList.Add(new ElementItem
		{
			EleName = CurrentCanvas.Name,
			EleType = "Canvas"
		});
	}

	private bool LoadView(string argFilePath)
	{
		bool result = true;
		ZipHelper zipHelper = new ZipHelper();
		zipHelper.Load(argFilePath);
		string path = AppDomain.CurrentDomain.BaseDirectory + "/Images";
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using (Stream stream = zipHelper.GetData("image"))
		{
			if (stream != null)
			{
				foreach (ImageItem item in (List<ImageItem>)binaryFormatter.Deserialize(stream))
				{
					string path2 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + item.FileName;
					try
					{
						File.WriteAllBytes(path2, item.DataByte);
					}
					catch (Exception exception)
					{
						if (!File.Exists(path2))
						{
							SYCLog.Error($"复制{item.FileName}图片到Images目录出错", exception);
						}
					}
					Bitmap bitmap = SYCConvert.ConvertByteArrayToBitmap(item.DataByte);
					string uri = "pack://siteoforigin:,,,/Images/" + item.FileName;
					string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(item.FileName);
					ImageList.Add(new ImageInfo
					{
						ImageName = fileNameWithoutExtension,
						FileName = item.FileName,
						Uri = uri,
						Bitmap = bitmap
					});
				}
			}
		}
		using (Stream stream2 = zipHelper.GetData("imagelist"))
		{
			if (stream2 != null)
			{
				foreach (string item2 in (List<string>)binaryFormatter.Deserialize(stream2))
				{
					using Stream stream3 = zipHelper.GetData(item2);
					if (stream3 == null)
					{
						continue;
					}
					ImageItem imageItem = (ImageItem)binaryFormatter.Deserialize(stream3);
					string path3 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + imageItem.FileName;
					try
					{
						File.WriteAllBytes(path3, imageItem.DataByte);
					}
					catch (Exception exception2)
					{
						if (!File.Exists(path3))
						{
							SYCLog.Error($"复制{imageItem.FileName}图片到Images目录出错", exception2);
						}
					}
					Bitmap bitmap2 = SYCConvert.ConvertByteArrayToBitmap(imageItem.DataByte);
					string uri2 = "pack://siteoforigin:,,,/Images/" + imageItem.FileName;
					string fileNameWithoutExtension2 = System.IO.Path.GetFileNameWithoutExtension(imageItem.FileName);
					ImageList.Add(new ImageInfo
					{
						ImageName = fileNameWithoutExtension2,
						FileName = imageItem.FileName,
						Uri = uri2,
						Bitmap = bitmap2
					});
				}
			}
		}
		BinaryFormatter binaryFormatter2 = new BinaryFormatter();
		using (Stream stream4 = zipHelper.GetData("medialist"))
		{
			if (stream4 != null)
			{
				foreach (string item3 in (List<string>)binaryFormatter2.Deserialize(stream4))
				{
					string text = ShellViewModel.ProjectPath + "/Medias/" + item3;
					if (File.Exists(text))
					{
						string fileNameWithoutExtension3 = System.IO.Path.GetFileNameWithoutExtension(text);
						Bitmap thumbnail = WindowsThumbnailProvider.GetThumbnail(text);
						string text2 = AppDomain.CurrentDomain.BaseDirectory + "./Medias/" + FileName;
						if (!Directory.Exists(text2))
						{
							Directory.CreateDirectory(text2);
						}
						string filePath = text2 + "/" + fileNameWithoutExtension3 + ".png";
						try
						{
							SYCConvert.SaveBitmapIntoFile(thumbnail, filePath);
						}
						catch (Exception exception3)
						{
							if (!File.Exists(text))
							{
								SYCLog.Error($"视频【{text}】保存缩略图出错！", exception3);
								continue;
							}
						}
						string uri3 = "pack://siteoforigin:,,,/Medias/" + FileName + "/" + fileNameWithoutExtension3 + ".png";
						MediaList.Add(new MediaInfo
						{
							MediaName = fileNameWithoutExtension3,
							FileName = item3,
							Uri = uri3,
							Bitmap = thumbnail
						});
					}
					else
					{
						string fileNameWithoutExtension4 = System.IO.Path.GetFileNameWithoutExtension(item3);
						text = "pack://application:,,,/Image/MediaPlayer.png";
						BitmapImage bitmapImage = new BitmapImage();
						bitmapImage.BeginInit();
						bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
						bitmapImage.UriSource = new Uri(text);
						bitmapImage.EndInit();
						bitmapImage.Freeze();
						string filePath2 = AppDomain.CurrentDomain.BaseDirectory + "./Medias/" + FileName + "/" + fileNameWithoutExtension4 + ".png";
						try
						{
							SYCConvert.SaveBitmapImageIntoFile(bitmapImage, filePath2);
						}
						catch (Exception exception4)
						{
							SYCLog.Error($"视频【{text}】保存默认缩略图出错！", exception4);
						}
						SYCLog.Error($"加载视频【{text}】不存在，使用默认视频图片替代！");
					}
				}
			}
		}
		BinaryFormatter binaryFormatter3 = new BinaryFormatter();
		using (Stream stream5 = zipHelper.GetData("viewinfoitem"))
		{
			if (stream5 != null)
			{
				ViewInfoItem = (ViewInfos)binaryFormatter3.Deserialize(stream5);
			}
		}
		BinaryFormatter binaryFormatter4 = new BinaryFormatter();
		using (Stream stream6 = zipHelper.GetData("element"))
		{
			if (stream6 != null)
			{
				ElementList = (List<ElementItem>)binaryFormatter4.Deserialize(stream6);
			}
		}
		using (Stream stream7 = zipHelper.GetData("elementcount"))
		{
			if (stream7 != null)
			{
				byte[] value = SYCConvert.StreamToBytes(stream7);
				ElementCount = BitConverter.ToInt32(value, 0);
			}
		}
		using (Stream stream8 = zipHelper.GetData("minzindex"))
		{
			if (stream8 != null)
			{
				byte[] value2 = SYCConvert.StreamToBytes(stream8);
				MinZIndex = BitConverter.ToInt32(value2, 0);
			}
		}
		using (Stream stream9 = zipHelper.GetData("maxzindex"))
		{
			if (stream9 != null)
			{
				byte[] value3 = SYCConvert.StreamToBytes(stream9);
				MaxZIndex = BitConverter.ToInt32(value3, 0);
			}
		}
		BinaryFormatter binaryFormatter5 = new BinaryFormatter();
		using (Stream stream10 = zipHelper.GetData("controlgroup"))
		{
			if (stream10 != null)
			{
				ControlGroupList = (List<ControlGroupItem>)binaryFormatter5.Deserialize(stream10);
			}
		}
		BinaryFormatter binaryFormatter6 = new BinaryFormatter();
		using (Stream stream11 = zipHelper.GetData("statusanimation"))
		{
			if (stream11 != null)
			{
				StatusAnimationList = (List<StatusAnimationItem>)binaryFormatter6.Deserialize(stream11);
			}
		}
		BinaryFormatter binaryFormatter7 = new BinaryFormatter();
		using (Stream stream12 = zipHelper.GetData("textanimation"))
		{
			if (stream12 != null)
			{
				TextAnimationList = (List<TextAnimationItem>)binaryFormatter7.Deserialize(stream12);
			}
		}
		BinaryFormatter binaryFormatter8 = new BinaryFormatter();
		using (Stream stream13 = zipHelper.GetData("imageanimation"))
		{
			if (stream13 != null)
			{
				ImageAnimationList = (List<ImageAnimationItem>)binaryFormatter8.Deserialize(stream13);
			}
		}
		BinaryFormatter binaryFormatter9 = new BinaryFormatter();
		using (Stream stream14 = zipHelper.GetData("dataanimation"))
		{
			if (stream14 != null)
			{
				DataAnimationList = (List<DataAnimationItem>)binaryFormatter9.Deserialize(stream14);
			}
		}
		BinaryFormatter binaryFormatter10 = new BinaryFormatter();
		using (Stream stream15 = zipHelper.GetData("datastatustextcoloreffectanimation"))
		{
			if (stream15 != null)
			{
				DataStatusTextColorEffectAnimationList = (List<DataStatusTextColorEffectAnimationItem>)binaryFormatter10.Deserialize(stream15);
			}
		}
		BinaryFormatter binaryFormatter11 = new BinaryFormatter();
		using (Stream stream16 = zipHelper.GetData("inputdata"))
		{
			if (stream16 != null)
			{
				InputDataList = (List<InputDataItem>)binaryFormatter11.Deserialize(stream16);
			}
		}
		BinaryFormatter binaryFormatter12 = new BinaryFormatter();
		using (Stream stream17 = zipHelper.GetData("rwdata"))
		{
			if (stream17 != null)
			{
				RWDataList = (List<RWDataItem>)binaryFormatter12.Deserialize(stream17);
			}
		}
		BinaryFormatter binaryFormatter13 = new BinaryFormatter();
		using (Stream stream18 = zipHelper.GetData("commonbuttongroup"))
		{
			if (stream18 != null)
			{
				CommonButtonGroupList = (List<CommonButtonGroupItem>)binaryFormatter13.Deserialize(stream18);
			}
		}
		BinaryFormatter binaryFormatter14 = new BinaryFormatter();
		using (Stream stream19 = zipHelper.GetData("productflows"))
		{
			if (stream19 != null)
			{
				ProductFlowElementList = (List<ProductFlowElement>)binaryFormatter14.Deserialize(stream19);
			}
		}
		BinaryFormatter binaryFormatter15 = new BinaryFormatter();
		using (Stream stream20 = zipHelper.GetData("movableproductflows"))
		{
			if (stream20 != null)
			{
				MovableProductFlowElementList = (List<MovableProductFlowElement>)binaryFormatter15.Deserialize(stream20);
			}
		}
		BinaryFormatter binaryFormatter16 = new BinaryFormatter();
		using (Stream stream21 = zipHelper.GetData("commonbutton"))
		{
			if (stream21 != null)
			{
				CommonButtonList = (List<CommonButtonItem>)binaryFormatter16.Deserialize(stream21);
			}
		}
		BinaryFormatter binaryFormatter17 = new BinaryFormatter();
		using (Stream stream22 = zipHelper.GetData("pressbutton"))
		{
			if (stream22 != null)
			{
				PressButtonList = (List<PressButtonItem>)binaryFormatter17.Deserialize(stream22);
			}
		}
		BinaryFormatter binaryFormatter18 = new BinaryFormatter();
		using (Stream stream23 = zipHelper.GetData("switch"))
		{
			if (stream23 != null)
			{
				SwitchList = (List<SwitchItem>)binaryFormatter18.Deserialize(stream23);
			}
		}
		BinaryFormatter binaryFormatter19 = new BinaryFormatter();
		using (Stream stream24 = zipHelper.GetData("tabmodulepara"))
		{
			if (stream24 != null)
			{
				TabModuleButtonParaList = (List<TabModuleButtonParaItem>)binaryFormatter19.Deserialize(stream24);
			}
		}
		BinaryFormatter binaryFormatter20 = new BinaryFormatter();
		using (Stream stream25 = zipHelper.GetData("tabmodulebutton"))
		{
			if (stream25 != null)
			{
				TabModuleButtonList = (List<TabModuleButtonItem>)binaryFormatter20.Deserialize(stream25);
			}
		}
		BinaryFormatter binaryFormatter21 = new BinaryFormatter();
		using (Stream stream26 = zipHelper.GetData("popupbutton"))
		{
			if (stream26 != null)
			{
				PopupButtonList = (List<PopupButtonItem>)binaryFormatter21.Deserialize(stream26);
			}
		}
		BinaryFormatter binaryFormatter22 = new BinaryFormatter();
		using (Stream stream27 = zipHelper.GetData("eventscript"))
		{
			if (stream27 != null)
			{
				EventScriptList = (List<EventScriptItem>)binaryFormatter22.Deserialize(stream27);
			}
		}
		BinaryFormatter binaryFormatter23 = new BinaryFormatter();
		using (Stream stream28 = zipHelper.GetData("piechart"))
		{
			if (stream28 != null)
			{
				PieChartItemList = (List<PieChartElement>)binaryFormatter23.Deserialize(stream28);
			}
		}
		BinaryFormatter binaryFormatter24 = new BinaryFormatter();
		using (Stream stream29 = zipHelper.GetData("dashboard"))
		{
			if (stream29 != null)
			{
				DashBoardChartItemList = (List<DashboardChartElement>)binaryFormatter24.Deserialize(stream29);
			}
		}
		BinaryFormatter binaryFormatter25 = new BinaryFormatter();
		using (Stream stream30 = zipHelper.GetData("linechart"))
		{
			if (stream30 != null)
			{
				LineChartItemList = (List<LineChartElement>)binaryFormatter25.Deserialize(stream30);
			}
		}
		BinaryFormatter binaryFormatter26 = new BinaryFormatter();
		using (Stream stream31 = zipHelper.GetData("barchart"))
		{
			if (stream31 != null)
			{
				BarChartItemList = (List<BarChartElement>)binaryFormatter26.Deserialize(stream31);
			}
		}
		BinaryFormatter binaryFormatter27 = new BinaryFormatter();
		using (Stream stream32 = zipHelper.GetData("linebarchart"))
		{
			if (stream32 != null)
			{
				LineBarChartItemList = (List<LineBarChartElement>)binaryFormatter27.Deserialize(stream32);
			}
		}
		BinaryFormatter binaryFormatter28 = new BinaryFormatter();
		using (Stream stream33 = zipHelper.GetData("scatterplotchart"))
		{
			if (stream33 != null)
			{
				ScatterPlotChartItemList = (List<ScatterPlotChartDesignerItem>)binaryFormatter28.Deserialize(stream33);
			}
		}
		BinaryFormatter binaryFormatter29 = new BinaryFormatter();
		using (Stream stream34 = zipHelper.GetData("parameterreport"))
		{
			if (stream34 != null)
			{
				ParameterReportItemtList = (List<ParameterReportItem>)binaryFormatter29.Deserialize(stream34);
			}
		}
		BinaryFormatter binaryFormatter30 = new BinaryFormatter();
		using (Stream stream35 = zipHelper.GetData("tdview"))
		{
			if (stream35 != null)
			{
				TDDesignerItemList = (List<TDDesignerItem>)binaryFormatter30.Deserialize(stream35);
			}
		}
		BinaryFormatter binaryFormatter31 = new BinaryFormatter();
		using (Stream stream36 = zipHelper.GetData("alarmgroup"))
		{
			if (stream36 != null)
			{
				AlarmGroupItemList = (List<AlarmGroupItem>)binaryFormatter31.Deserialize(stream36);
			}
		}
		BinaryFormatter binaryFormatter32 = new BinaryFormatter();
		using (Stream stream37 = zipHelper.GetData("alarmtag"))
		{
			if (stream37 != null)
			{
				AlarmTagItemList = (List<AlarmTagItem>)binaryFormatter32.Deserialize(stream37);
			}
		}
		BinaryFormatter binaryFormatter33 = new BinaryFormatter();
		using (Stream stream38 = zipHelper.GetData("authoritycontrollist"))
		{
			if (stream38 != null)
			{
				AuthorityControlList = (List<AuthorityControlClass>)binaryFormatter33.Deserialize(stream38);
			}
		}
		BinaryFormatter binaryFormatter34 = new BinaryFormatter();
		using (Stream stream39 = zipHelper.GetData("keyboardcontrollist"))
		{
			if (stream39 != null)
			{
				KeyboardControlList = (List<KeyboardControl>)binaryFormatter34.Deserialize(stream39);
			}
		}
		BinaryFormatter binaryFormatter35 = new BinaryFormatter();
		using (Stream stream40 = zipHelper.GetData("comboboxlist"))
		{
			if (stream40 != null)
			{
				ComboBoxList = (List<AssociateComboBoxItem>)binaryFormatter35.Deserialize(stream40);
			}
		}
		BinaryFormatter binaryFormatter36 = new BinaryFormatter();
		using (Stream stream41 = zipHelper.GetData("associatedatetimepickerlist"))
		{
			if (stream41 != null)
			{
				AssociateDateTimePickerList = (List<AssociateDateTimePickerItem>)binaryFormatter36.Deserialize(stream41);
			}
		}
		BinaryFormatter binaryFormatter37 = new BinaryFormatter();
		using (Stream stream42 = zipHelper.GetData("outputbuttonlist"))
		{
			if (stream42 != null)
			{
				OutputButtonList = (List<OutputButtonItem>)binaryFormatter37.Deserialize(stream42);
			}
		}
		BinaryFormatter binaryFormatter38 = new BinaryFormatter();
		using (Stream stream43 = zipHelper.GetData("textimportlist"))
		{
			if (stream43 != null)
			{
				TextImportList = (List<TextImportItem>)binaryFormatter38.Deserialize(stream43);
			}
		}
		BinaryFormatter binaryFormatter39 = new BinaryFormatter();
		using (Stream stream44 = zipHelper.GetData("querybuttonlist"))
		{
			if (stream44 != null)
			{
				QueryButtonList = (List<QueryButtonItem>)binaryFormatter39.Deserialize(stream44);
			}
		}
		BinaryFormatter binaryFormatter40 = new BinaryFormatter();
		using (Stream stream45 = zipHelper.GetData("printingbuttonlist"))
		{
			if (stream45 != null)
			{
				PrintingButtonList = (List<PrintingButtonItem>)binaryFormatter40.Deserialize(stream45);
			}
		}
		BinaryFormatter binaryFormatter41 = new BinaryFormatter();
		using (Stream stream46 = zipHelper.GetData("numericals"))
		{
			if (stream46 != null)
			{
				AssociateNumericalList = (List<AssociateNumericalEntity>)binaryFormatter41.Deserialize(stream46);
			}
		}
		BinaryFormatter binaryFormatter42 = new BinaryFormatter();
		using (Stream stream47 = zipHelper.GetData("flowpipe"))
		{
			if (stream47 != null)
			{
				FlowPipeAnimationList = (List<FlowPipeAnimationItem>)binaryFormatter42.Deserialize(stream47);
			}
		}
		BinaryFormatter binaryFormatter43 = new BinaryFormatter();
		using (Stream stream48 = zipHelper.GetData("tank"))
		{
			if (stream48 != null)
			{
				TankAnimationList = (List<TankAnimationItem>)binaryFormatter43.Deserialize(stream48);
			}
		}
		BinaryFormatter binaryFormatter44 = new BinaryFormatter();
		using (Stream stream49 = zipHelper.GetData("matrixgrid"))
		{
			if (stream49 != null)
			{
				MatrixGridAnimationList = (List<MatrixGridAnimationItem>)binaryFormatter44.Deserialize(stream49);
			}
		}
		BinaryFormatter binaryFormatter45 = new BinaryFormatter();
		using (Stream stream50 = zipHelper.GetData("matrixgridset"))
		{
			if (stream50 != null)
			{
				MatrixGridSetAnimationList = (List<MatrixGridSetAnimationItem>)binaryFormatter45.Deserialize(stream50);
			}
		}
		new BinaryFormatter();
		using (Stream stream51 = zipHelper.GetData("view"))
		{
			if (stream51 != null)
			{
				try
				{
					ParserContext parserContext = new ParserContext();
					parserContext.XmlnsDictionary.Add("gif", "http://wpfanimatedgif.codeplex.com");
					parserContext.XamlTypeMapper = new XamlTypeMapper(new string[0]);
					parserContext.XamlTypeMapper.AddMappingProcessingInstruction("http://wpfanimatedgif.codeplex.com", "WpfAnimatedGif", "WpfAnimatedGif");
					CurrentCanvas = XamlReader.Load(stream51, parserContext) as Canvas;
					LoadCanvas(CurrentCanvas);
				}
				catch (Exception exception5)
				{
					SYCLog.Error($"加载界面文件<{argFilePath}>界面失败", exception5);
					result = false;
				}
			}
		}
		foreach (object child in CurrentCanvas.Children)
		{
			if (!(child is ContentControl))
			{
				continue;
			}
			ContentControl contentControl = (ContentControl)child;
			if (!(contentControl.Content is Grid))
			{
				continue;
			}
			Grid grid = (Grid)contentControl.Content;
			foreach (PressButton item4 in grid.Children.OfType<PressButton>())
			{
				item4.IsHitTestVisible = true;
			}
			foreach (ProductFlowWraper f in grid.Children.OfType<ProductFlowWraper>())
			{
				ProductFlowElement productFlowElement = null;
				productFlowElement = ((!(f is MovableProductFlowWraper)) ? ProductFlowElementList.FirstOrDefault((ProductFlowElement x) => x.ElementName == f.Name) : MovableProductFlowElementList.FirstOrDefault((MovableProductFlowElement x) => x.ElementName == f.Name));
				IndexProductFlowViewModel indexProductFlowViewModel = IndexProductFlowViewModel.FromDefault(productFlowElement);
				if (productFlowElement == null)
				{
					indexProductFlowViewModel.Element.ShowInfos.Add(new ShowInfo());
				}
				indexProductFlowViewModel.Element.Build();
				indexProductFlowViewModel.Element.FlushCorrelationInfos();
				indexProductFlowViewModel.FlushData();
				f.DataContext = indexProductFlowViewModel;
				f.Content = new Viewbox
				{
					Child = new ProductFlowView(),
					Stretch = Stretch.None,
					Margin = new Thickness(indexProductFlowViewModel.Element.StartPoint.X.Value, indexProductFlowViewModel.Element.StartPoint.Y.Value, 0.0, 0.0)
				};
			}
			var array = (from x in grid.Children.OfType<AlarmUserControl>()
				select new
				{
					Index = grid.Children.IndexOf(x),
					Value = x
				}).ToArray();
			foreach (var anon in array)
			{
				AlarmUserControl alarmUserControl = new AlarmUserControl();
				anon.Value.StyleCopyTo(alarmUserControl);
				alarmUserControl.DataContext = alarmUserControl;
				grid.Children.RemoveAt(anon.Index);
				grid.Children.Insert(anon.Index, alarmUserControl);
			}
			foreach (AssociateNumerical item5 in grid.Children.OfType<AssociateNumerical>())
			{
				item5.SetAllEnable(enable: false);
				item5.ViewModel = new AssociateNumericalEntity();
			}
			foreach (DataTextBox item6 in grid.Children.OfType<DataTextBox>())
			{
				if (item6.GetType().Equals(typeof(DataTextBox)))
				{
					item6.IsReadOnly = true;
				}
			}
			foreach (RWTextBox item7 in grid.Children.OfType<RWTextBox>())
			{
				item7.IsReadOnly = true;
			}
			foreach (MatrixGrid item8 in grid.Children.OfType<MatrixGrid>())
			{
				item8.UseCellFill = true;
				if (item8 is MatrixGridSet)
				{
					MatrixGridSet argMatrixGrid = item8 as MatrixGridSet;
					BuildMatrixGridSet(argMatrixGrid);
				}
				else
				{
					BuildMatrixGrid(item8);
				}
				item8.IsEnabled = false;
			}
			foreach (StaticText item9 in grid.Children.OfType<StaticText>())
			{
				item9.IsReadOnly = false;
			}
		}
		return result;
	}

	private void OpenView(string argFilePath)
	{
		if (!string.IsNullOrEmpty(argFilePath) && File.Exists(argFilePath) && !LoadView(argFilePath))
		{
			SYCMessageBox.Show($"打开的界面<{argFilePath}>失败！", "提示", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void OpenView(int argHeight, int argWidth, System.Windows.Media.Brush argBrush)
	{
		NewView(argHeight, argWidth, argBrush);
	}

	public bool SaveView(string argPath = null)
	{
		ModifiedState = false;
		bool result = false;
		ClearContentControlList();
		try
		{
			foreach (UIElement child in CurrentCanvas.Children)
			{
				if (!(child is ContentControl))
				{
					continue;
				}
				ContentControl contentControl = child as ContentControl;
				GetContentControlName(contentControl);
				object content = contentControl.Content;
				if (content == null)
				{
					continue;
				}
				Grid grid = (Grid)content;
				if (grid == null)
				{
					continue;
				}
				FrameworkElement frameworkElement = (FrameworkElement)grid.Children[0];
				string name = frameworkElement.GetType().Name;
				string name2 = frameworkElement.Name;
				System.Windows.Point point = contentControl.TranslatePoint(default, CurrentCanvas);
				switch (name)
				{
				case "PieChart":
				{
					PieChartElement pieChartElement = PieChartItemList.SingleOrDefault((PieChartElement l) => l.ElementName == name2);
					if (pieChartElement != null)
					{
						pieChartElement.Left = point.X;
						pieChartElement.Top = point.Y;
						pieChartElement.Width = contentControl.Width;
						pieChartElement.Height = contentControl.Height;
					}
					break;
				}
				case "DashBoardChart":
				{
					DashboardChartElement dashboardChartElement = DashBoardChartItemList.SingleOrDefault((DashboardChartElement l) => l.ElementName == name2);
					if (dashboardChartElement != null)
					{
						dashboardChartElement.Left = point.X;
						dashboardChartElement.Top = point.Y;
						dashboardChartElement.Width = contentControl.Width;
						dashboardChartElement.Height = contentControl.Height;
					}
					break;
				}
				case "LineChart":
				{
					LineChartElement lineChartElement = LineChartItemList.SingleOrDefault((LineChartElement l) => l.ElementName == name2);
					if (lineChartElement != null)
					{
						lineChartElement.Left = point.X;
						lineChartElement.Top = point.Y;
						lineChartElement.Width = contentControl.Width;
						lineChartElement.Height = contentControl.Height;
					}
					break;
				}
				case "BarChart":
				{
					BarChartElement barChartElement = BarChartItemList.SingleOrDefault((BarChartElement l) => l.ElementName == name2);
					if (barChartElement != null)
					{
						barChartElement.Left = point.X;
						barChartElement.Top = point.Y;
						barChartElement.Width = contentControl.Width;
						barChartElement.Height = contentControl.Height;
					}
					break;
				}
				case "LineBarChart":
				{
					LineBarChartElement lineBarChartElement = LineBarChartItemList.SingleOrDefault((LineBarChartElement l) => l.ElementName == name2);
					if (lineBarChartElement != null)
					{
						lineBarChartElement.Left = point.X;
						lineBarChartElement.Top = point.Y;
						lineBarChartElement.Width = contentControl.Width;
						lineBarChartElement.Height = contentControl.Height;
					}
					break;
				}
				case "ScatterPlotChart":
				{
					ScatterPlotChartDesignerItem scatterPlotChartDesignerItem = ScatterPlotChartItemList.SingleOrDefault((ScatterPlotChartDesignerItem l) => l.ElementName == name2);
					if (scatterPlotChartDesignerItem != null)
					{
						scatterPlotChartDesignerItem.ScatterPlotEchartAttribute.PageWidth = contentControl.Width + "px";
						scatterPlotChartDesignerItem.ScatterPlotEchartAttribute.PageHeight = contentControl.Height + "px";
						scatterPlotChartDesignerItem.ScatterPlotEchartAttribute.PageTop = point.Y;
						scatterPlotChartDesignerItem.ScatterPlotEchartAttribute.PageLeft = point.X;
					}
					break;
				}
				case "tdview":
				{
					DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
					if (currentDesignerViewModel != null)
					{
						TDDesignerItem tDDesignerItem = currentDesignerViewModel.TDDesignerItemList.SingleOrDefault((TDDesignerItem l) => l.ElementName == name2);
						if (tDDesignerItem != null)
						{
							tDDesignerItem.PageWidth = contentControl.Width - 3.0 + "px";
							tDDesignerItem.PageHeight = contentControl.Height - 3.0 + "px";
						}
					}
					break;
				}
				}
			}
			GetChartList();
			CalculateLayer();
			GetChartListReport();
			CalculateLayerReport();
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			foreach (object child2 in CurrentCanvas.Children)
			{
				if (!(child2 is ContentControl))
				{
					continue;
				}
				ContentControl contentControl2 = (ContentControl)child2;
				if (!(contentControl2.Content is Grid))
				{
					continue;
				}
				Grid grid2 = (Grid)contentControl2.Content;
				foreach (ProductFlowWraper item in grid2.Children.OfType<ProductFlowWraper>())
				{
					dictionary.Add(item, item.DataContext);
					item.DataContext = null;
				}
				foreach (AlarmUserControl item2 in grid2.Children.OfType<AlarmUserControl>())
				{
					dictionary.Add(item2, item2.DataContext);
					item2.DataContext = null;
				}
				foreach (DataTextBox item3 in grid2.Children.OfType<DataTextBox>())
				{
					if (item3.GetType().Equals(typeof(DataTextBox)))
					{
						item3.IsReadOnly = false;
					}
				}
				foreach (RWTextBox item4 in grid2.Children.OfType<RWTextBox>())
				{
					item4.IsReadOnly = false;
				}
				foreach (AssociateNumerical item5 in grid2.Children.OfType<AssociateNumerical>())
				{
					item5.SetAllEnable(enable: true);
				}
				foreach (MatrixGrid item6 in grid2.Children.OfType<MatrixGrid>())
				{
					item6.ClearMatrixGridDatas();
					item6.IsEnabled = true;
				}
				foreach (StaticText item7 in grid2.Children.OfType<StaticText>())
				{
					item7.IsReadOnly = true;
				}
			}
			using (FileStream stream = new FileStream("PicData.dat", FileMode.Create))
			{
				XamlWriter.Save(CurrentCanvas, stream);
			}
			ZipHelper zipHelper = new ZipHelper();
			using (Stream stream2 = new MemoryStream())
			{
				XamlWriter.Save(CurrentCanvas, stream2);
				zipHelper.SetData("view", stream2);
			}
			using (Stream data_block = SYCConvert.BytesToStream(BitConverter.GetBytes(ElementCount)))
			{
				zipHelper.SetData("elementcount", data_block);
			}
			using (Stream data_block2 = SYCConvert.BytesToStream(BitConverter.GetBytes(MinZIndex)))
			{
				zipHelper.SetData("minzindex", data_block2);
			}
			using (Stream data_block3 = SYCConvert.BytesToStream(BitConverter.GetBytes(MaxZIndex)))
			{
				zipHelper.SetData("maxzindex", data_block3);
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			Stream stream3 = new MemoryStream();
			binaryFormatter.Serialize(stream3, ControlGroupList);
			zipHelper.SetData("controlgroup", stream3);
			BinaryFormatter binaryFormatter2 = new BinaryFormatter();
			Stream stream4 = new MemoryStream();
			binaryFormatter2.Serialize(stream4, ElementList);
			zipHelper.SetData("element", stream4);
			ViewInfoItem.ViewHeight = CurrentCanvas.ActualHeight;
			ViewInfoItem.ViewWidth = CurrentCanvas.ActualWidth;
			BinaryFormatter binaryFormatter3 = new BinaryFormatter();
			Stream stream5 = new MemoryStream();
			binaryFormatter3.Serialize(stream5, ViewInfoItem);
			zipHelper.SetData("viewinfoitem", stream5);
			BinaryFormatter binaryFormatter4 = new BinaryFormatter();
			Stream stream6 = new MemoryStream();
			binaryFormatter4.Serialize(stream6, StatusAnimationList);
			zipHelper.SetData("statusanimation", stream6);
			BinaryFormatter binaryFormatter5 = new BinaryFormatter();
			Stream stream7 = new MemoryStream();
			binaryFormatter5.Serialize(stream7, TextAnimationList);
			zipHelper.SetData("textanimation", stream7);
			BinaryFormatter binaryFormatter6 = new BinaryFormatter();
			Stream stream8 = new MemoryStream();
			binaryFormatter6.Serialize(stream8, ImageAnimationList);
			zipHelper.SetData("imageanimation", stream8);
			BinaryFormatter binaryFormatter7 = new BinaryFormatter();
			Stream stream9 = new MemoryStream();
			binaryFormatter7.Serialize(stream9, DataAnimationList);
			zipHelper.SetData("dataanimation", stream9);
			BinaryFormatter binaryFormatter8 = new BinaryFormatter();
			Stream stream10 = new MemoryStream();
			binaryFormatter8.Serialize(stream10, DataStatusTextColorEffectAnimationList);
			zipHelper.SetData("datastatustextcoloreffectanimation", stream10);
			BinaryFormatter binaryFormatter9 = new BinaryFormatter();
			Stream stream11 = new MemoryStream();
			binaryFormatter9.Serialize(stream11, InputDataList);
			zipHelper.SetData("inputdata", stream11);
			BinaryFormatter binaryFormatter10 = new BinaryFormatter();
			Stream stream12 = new MemoryStream();
			binaryFormatter10.Serialize(stream12, RWDataList);
			zipHelper.SetData("rwdata", stream12);
			BinaryFormatter binaryFormatter11 = new BinaryFormatter();
			Stream stream13 = new MemoryStream();
			binaryFormatter11.Serialize(stream13, CommonButtonGroupList);
			zipHelper.SetData("commonbuttongroup", stream13);
			BinaryFormatter binaryFormatter12 = new BinaryFormatter();
			Stream stream14 = new MemoryStream();
			binaryFormatter12.Serialize(stream14, CommonButtonList);
			zipHelper.SetData("commonbutton", stream14);
			BinaryFormatter binaryFormatter13 = new BinaryFormatter();
			Stream stream15 = new MemoryStream();
			binaryFormatter13.Serialize(stream15, PressButtonList);
			zipHelper.SetData("pressbutton", stream15);
			BinaryFormatter binaryFormatter14 = new BinaryFormatter();
			Stream stream16 = new MemoryStream();
			binaryFormatter14.Serialize(stream16, SwitchList);
			zipHelper.SetData("switch", stream16);
			BinaryFormatter binaryFormatter15 = new BinaryFormatter();
			Stream stream17 = new MemoryStream();
			binaryFormatter15.Serialize(stream17, TabModuleButtonParaList);
			zipHelper.SetData("tabmodulepara", stream17);
			BinaryFormatter binaryFormatter16 = new BinaryFormatter();
			Stream stream18 = new MemoryStream();
			binaryFormatter16.Serialize(stream18, TabModuleButtonList);
			zipHelper.SetData("tabmodulebutton", stream18);
			BinaryFormatter binaryFormatter17 = new BinaryFormatter();
			Stream stream19 = new MemoryStream();
			binaryFormatter17.Serialize(stream19, PopupButtonList);
			zipHelper.SetData("popupbutton", stream19);
			BinaryFormatter binaryFormatter18 = new BinaryFormatter();
			Stream stream20 = new MemoryStream();
			binaryFormatter18.Serialize(stream20, EventScriptList);
			zipHelper.SetData("eventscript", stream20);
			BinaryFormatter binaryFormatter19 = new BinaryFormatter();
			Stream stream21 = new MemoryStream();
			binaryFormatter19.Serialize(stream21, PieChartItemList);
			zipHelper.SetData("piechart", stream21);
			BinaryFormatter binaryFormatter20 = new BinaryFormatter();
			Stream stream22 = new MemoryStream();
			binaryFormatter20.Serialize(stream22, AssociateNumericalList);
			zipHelper.SetData("numericals", stream22);
			BinaryFormatter binaryFormatter21 = new BinaryFormatter();
			Stream stream23 = new MemoryStream();
			binaryFormatter21.Serialize(stream23, ProductFlowElementList);
			zipHelper.SetData("productflows", stream23);
			BinaryFormatter binaryFormatter22 = new BinaryFormatter();
			Stream stream24 = new MemoryStream();
			binaryFormatter22.Serialize(stream24, MovableProductFlowElementList);
			zipHelper.SetData("movableproductflows", stream24);
			BinaryFormatter binaryFormatter23 = new BinaryFormatter();
			Stream stream25 = new MemoryStream();
			binaryFormatter23.Serialize(stream25, DashBoardChartItemList);
			zipHelper.SetData("dashboard", stream25);
			BinaryFormatter binaryFormatter24 = new BinaryFormatter();
			Stream stream26 = new MemoryStream();
			binaryFormatter24.Serialize(stream26, LineChartItemList);
			zipHelper.SetData("linechart", stream26);
			BinaryFormatter binaryFormatter25 = new BinaryFormatter();
			Stream stream27 = new MemoryStream();
			binaryFormatter25.Serialize(stream27, BarChartItemList);
			zipHelper.SetData("barchart", stream27);
			BinaryFormatter binaryFormatter26 = new BinaryFormatter();
			Stream stream28 = new MemoryStream();
			binaryFormatter26.Serialize(stream28, LineBarChartItemList);
			zipHelper.SetData("linebarchart", stream28);
			BinaryFormatter binaryFormatter27 = new BinaryFormatter();
			Stream stream29 = new MemoryStream();
			binaryFormatter27.Serialize(stream29, ScatterPlotChartItemList);
			zipHelper.SetData("scatterplotchart", stream29);
			BinaryFormatter binaryFormatter28 = new BinaryFormatter();
			Stream stream30 = new MemoryStream();
			binaryFormatter28.Serialize(stream30, ParameterReportItemtList);
			zipHelper.SetData("parameterreport", stream30);
			BinaryFormatter binaryFormatter29 = new BinaryFormatter();
			Stream stream31 = new MemoryStream();
			binaryFormatter29.Serialize(stream31, TDDesignerItemList);
			zipHelper.SetData("tdview", stream31);
			BinaryFormatter binaryFormatter30 = new BinaryFormatter();
			Stream stream32 = new MemoryStream();
			binaryFormatter30.Serialize(stream32, AlarmGroupItemList);
			zipHelper.SetData("alarmgroup", stream32);
			BinaryFormatter binaryFormatter31 = new BinaryFormatter();
			Stream stream33 = new MemoryStream();
			binaryFormatter31.Serialize(stream33, AlarmTagItemList);
			zipHelper.SetData("alarmtag", stream33);
			DirectoryInfo directoryInfo = new DirectoryInfo(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(FilePath), "imgs"));
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			string fileName = System.IO.Path.GetFileName(FilePath);
			string text = System.IO.Path.Combine(directoryInfo.FullName, fileName);
			if (Directory.Exists(text))
			{
				foreach (string item8 in Directory.EnumerateFiles(text))
				{
					File.Delete(item8);
				}
			}
			else
			{
				Directory.CreateDirectory(text);
			}
			BinaryFormatter binaryFormatter32 = new BinaryFormatter();
			using (Stream stream34 = new MemoryStream())
			{
				List<string> list = new List<string>();
				foreach (ImageInfo image in ImageList)
				{
					byte[] array = new byte[0];
					switch (System.IO.Path.GetExtension(image.FileName).ToLower())
					{
					case ".emf":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Emf);
						break;
					case ".exif":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Exif);
						break;
					case ".gif":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Gif);
						break;
					case ".ico":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Icon);
						break;
					case ".jpg":
					case ".jpeg":
					case ".jpe":
					case ".jfif":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Jpeg);
						break;
					case ".png":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Png);
						break;
					case ".tif":
					case ".tiff":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Tiff);
						break;
					case ".wmf":
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Wmf);
						break;
					default:
						array = SYCConvert.BitmapToByteArray(image.Bitmap, ImageFormat.Bmp);
						break;
					}
					using Stream stream35 = new MemoryStream();
					ImageItem graph = new ImageItem
					{
						FileName = image.FileName,
						DataByte = array
					};
					string path = System.IO.Path.Combine(text, image.FileName);
					if (!File.Exists(path))
					{
						File.WriteAllBytes(path, array);
					}
					binaryFormatter32.Serialize(stream35, graph);
					string text2 = "image_" + image.FileName;
					zipHelper.SetData(text2, stream35);
					list.Add(text2);
				}
				binaryFormatter32.Serialize(stream34, list);
				zipHelper.SetData("imagelist", stream34);
			}
			BinaryFormatter binaryFormatter33 = new BinaryFormatter();
			Stream stream36 = new MemoryStream();
			List<string> list2 = new List<string>();
			foreach (MediaInfo media in MediaList)
			{
				list2.Add(media.FileName);
			}
			binaryFormatter33.Serialize(stream36, list2);
			zipHelper.SetData("medialist", stream36);
			using (ScmsDbContext scmsDbContext = new ScmsDbContext())
			{
				List<SCMSChildMenu> list3 = scmsDbContext.SCMSChildMenu.Where((SCMSChildMenu l) => l.SCMSChildMenuKey == FileName).ToList();
				List<SCMSRight> list4 = (from _003C_003Eh__TransparentIdentifier0 in scmsDbContext.SCMSRight.Join(scmsDbContext.SCMSChildMenu, (SCMSRight sCMSRight4) => sCMSRight4.SCMSChildMenuID, (SCMSChildMenu sCMSChildMenu) => sCMSChildMenu.SCMSChildMenuID, (SCMSRight r2, SCMSChildMenu cm3) => new
					{
						r = r2,
						cm = cm3
					})
					where _003C_003Eh__TransparentIdentifier0.cm.SCMSChildMenuKey == FileName && _003C_003Eh__TransparentIdentifier0.r.SCMSChildMenuID != _003C_003Eh__TransparentIdentifier0.r.SCMSModelRightID
					select _003C_003Eh__TransparentIdentifier0.r).ToList();
				List<SCMSRight> list5 = new List<SCMSRight>();
				foreach (AuthorityControlClass ac in AuthorityControlList)
				{
					if (ac.IsAuthorityControl)
					{
						foreach (SCMSChildMenu cm in list3)
						{
							SCMSRight sCMSRight = list4.FirstOrDefault((SCMSRight l) => l.SCMSChildMenuID == cm.SCMSChildMenuID && l.SCMSModelRightName == ac.ElementName);
							if (sCMSRight == null)
							{
								sCMSRight = new SCMSRight
								{
									SCMSRightID = Guid.NewGuid(),
									SCMSChildMenuID = cm.SCMSChildMenuID,
									SCMSModelRightID = ac.AuthorityID,
									SCMSModelRightName = ac.ElementName,
									SCMSModelRightDescribe = ac.ElementName
								};
								scmsDbContext.SCMSRight.Add(sCMSRight);
							}
						}
						continue;
					}
					foreach (SCMSChildMenu cm2 in list3)
					{
						SCMSRight rr = list4.FirstOrDefault((SCMSRight l) => l.SCMSChildMenuID == cm2.SCMSChildMenuID && l.SCMSModelRightName == ac.ElementName);
						if (rr != null)
						{
							SCMSRight sCMSRight2 = scmsDbContext.SCMSRight.SingleOrDefault((SCMSRight l) => l.SCMSRightID == rr.SCMSRightID);
							if (sCMSRight2 != null)
							{
								list5.Add(sCMSRight2);
								scmsDbContext.SCMSRight.Remove(sCMSRight2);
							}
						}
					}
				}
				foreach (SCMSRight r in list4)
				{
					if (AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.AuthorityID == r.SCMSModelRightID && l.ElementName == r.SCMSModelRightName) == null)
					{
						SCMSRight sCMSRight3 = scmsDbContext.SCMSRight.SingleOrDefault((SCMSRight l) => l.SCMSRightID == r.SCMSRightID);
						if (sCMSRight3 != null)
						{
							list5.Add(sCMSRight3);
							scmsDbContext.SCMSRight.Remove(sCMSRight3);
						}
					}
				}
				scmsDbContext.SaveChanges();
				if (list5.Count > 0)
				{
					foreach (SCMSRight aaa in list5)
					{
						List<SCMSUserRight> list6 = scmsDbContext.SCMSUserRight.Where((SCMSUserRight l) => l.SCMSRightID == aaa.SCMSRightID).ToList();
						if (list6.Count > 0)
						{
							scmsDbContext.SCMSUserRight.RemoveRange(list6);
						}
					}
					foreach (SCMSRight aaa2 in list5)
					{
						List<SCMSRoleRight> list7 = scmsDbContext.SCMSRoleRight.Where((SCMSRoleRight l) => l.SCMSRightID == aaa2.SCMSRightID).ToList();
						if (list7.Count > 0)
						{
							scmsDbContext.SCMSRoleRight.RemoveRange(list7);
						}
					}
					scmsDbContext.SaveChanges();
				}
			}
			BinaryFormatter binaryFormatter34 = new BinaryFormatter();
			Stream stream37 = new MemoryStream();
			binaryFormatter34.Serialize(stream37, AuthorityControlList);
			zipHelper.SetData("authoritycontrollist", stream37);
			BinaryFormatter binaryFormatter35 = new BinaryFormatter();
			Stream stream38 = new MemoryStream();
			binaryFormatter35.Serialize(stream38, KeyboardControlList);
			zipHelper.SetData("keyboardcontrollist", stream38);
			BinaryFormatter binaryFormatter36 = new BinaryFormatter();
			Stream stream39 = new MemoryStream();
			binaryFormatter36.Serialize(stream39, ComboBoxList);
			zipHelper.SetData("comboboxlist", stream39);
			BinaryFormatter binaryFormatter37 = new BinaryFormatter();
			Stream stream40 = new MemoryStream();
			binaryFormatter37.Serialize(stream40, AssociateDateTimePickerList);
			zipHelper.SetData("associatedatetimepickerlist", stream40);
			BinaryFormatter binaryFormatter38 = new BinaryFormatter();
			Stream stream41 = new MemoryStream();
			binaryFormatter38.Serialize(stream41, OutputButtonList);
			zipHelper.SetData("outputbuttonlist", stream41);
			BinaryFormatter binaryFormatter39 = new BinaryFormatter();
			Stream stream42 = new MemoryStream();
			binaryFormatter39.Serialize(stream42, TextImportList);
			zipHelper.SetData("textimportlist", stream42);
			BinaryFormatter binaryFormatter40 = new BinaryFormatter();
			Stream stream43 = new MemoryStream();
			binaryFormatter40.Serialize(stream43, QueryButtonList);
			zipHelper.SetData("querybuttonlist", stream43);
			BinaryFormatter binaryFormatter41 = new BinaryFormatter();
			Stream stream44 = new MemoryStream();
			binaryFormatter41.Serialize(stream44, PrintingButtonList);
			zipHelper.SetData("printingbuttonlist", stream44);
			BinaryFormatter binaryFormatter42 = new BinaryFormatter();
			Stream stream45 = new MemoryStream();
			binaryFormatter42.Serialize(stream45, AssociateNumericalList);
			zipHelper.SetData("associatenumericallist", stream45);
			BinaryFormatter binaryFormatter43 = new BinaryFormatter();
			Stream stream46 = new MemoryStream();
			binaryFormatter43.Serialize(stream46, FlowPipeAnimationList);
			zipHelper.SetData("flowpipe", stream46);
			BinaryFormatter binaryFormatter44 = new BinaryFormatter();
			Stream stream47 = new MemoryStream();
			binaryFormatter44.Serialize(stream47, TankAnimationList);
			zipHelper.SetData("tank", stream47);
			BinaryFormatter binaryFormatter45 = new BinaryFormatter();
			Stream stream48 = new MemoryStream();
			binaryFormatter45.Serialize(stream48, MatrixGridAnimationList);
			zipHelper.SetData("matrixgrid", stream48);
			BinaryFormatter binaryFormatter46 = new BinaryFormatter();
			Stream stream49 = new MemoryStream();
			binaryFormatter46.Serialize(stream49, MatrixGridSetAnimationList);
			zipHelper.SetData("matrixgridset", stream49);
			if (!string.IsNullOrEmpty(argPath))
			{
				zipHelper.Save(argPath);
				result = true;
				ModifiedState = true;
			}
			else if (!string.IsNullOrEmpty(FilePath))
			{
				zipHelper.Save(FilePath);
				result = true;
			}
			foreach (object child3 in CurrentCanvas.Children)
			{
				if (!(child3 is ContentControl))
				{
					continue;
				}
				ContentControl contentControl3 = (ContentControl)child3;
				if (!(contentControl3.Content is Grid))
				{
					continue;
				}
				Grid grid3 = (Grid)contentControl3.Content;
				foreach (ProductFlowWraper item9 in grid3.Children.OfType<ProductFlowWraper>())
				{
					item9.DataContext = dictionary[item9];
				}
				foreach (AlarmUserControl item10 in grid3.Children.OfType<AlarmUserControl>())
				{
					item10.DataContext = dictionary[item10];
				}
				foreach (DataTextBox item11 in grid3.Children.OfType<DataTextBox>())
				{
					if (item11.GetType().Equals(typeof(DataTextBox)))
					{
						item11.IsReadOnly = true;
					}
				}
				foreach (RWTextBox item12 in grid3.Children.OfType<RWTextBox>())
				{
					item12.IsReadOnly = true;
				}
				foreach (AssociateNumerical item13 in grid3.Children.OfType<AssociateNumerical>())
				{
					item13.SetAllEnable(enable: false);
				}
				foreach (MatrixGrid item14 in grid3.Children.OfType<MatrixGrid>())
				{
					if (item14 is MatrixGridSet)
					{
						MatrixGridSet argMatrixGrid = item14 as MatrixGridSet;
						BuildMatrixGridSet(argMatrixGrid);
					}
					else
					{
						BuildMatrixGrid(item14);
					}
					item14.IsEnabled = false;
				}
				foreach (StaticText item15 in grid3.Children.OfType<StaticText>())
				{
					item15.IsReadOnly = false;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error($"保存界面{(string.IsNullOrEmpty(argPath) ? FilePath : argPath)}失败", exception);
		}
		return result;
	}

	private void BuildMatrixGrid(MatrixGrid argMatrixGrid)
	{
		MatrixGridAnimationItem matrixGridAnimationItem = MatrixGridAnimationList.FirstOrDefault((MatrixGridAnimationItem l) => l.ElementName == argMatrixGrid.Name);
		if (matrixGridAnimationItem == null)
		{
			argMatrixGrid.SetDefaultMatrixGridDatas();
			return;
		}
		argMatrixGrid.CanRefreshMatrixGrid = false;
		argMatrixGrid.TotalRow = matrixGridAnimationItem.Row;
		argMatrixGrid.RowGroupAmount = 1;
		argMatrixGrid.RefreshMatrixGridRowDatas();
		argMatrixGrid.TotalColumn = matrixGridAnimationItem.Column;
		argMatrixGrid.ColumnGroupAmount = matrixGridAnimationItem.MatrixGridList.Count;
		argMatrixGrid.RefreshMatrixGridColumnDatas();
		MatrixGridDataCollection matrixGridDataCollection = new MatrixGridDataCollection();
		foreach (MatrixGridDataItem matrixGridData2 in matrixGridAnimationItem.MatrixGridDatas)
		{
			MatrixGridData matrixGridData = new MatrixGridData
			{
				Row = matrixGridData2.Row,
				Column = matrixGridData2.Column,
				TagValue = matrixGridData2.TagName,
				FillColor = "#E9EFFD",
				FontColor = "#333333",
				CellType = CellType.MatrixGridText
			};
			if (matrixGridData2.CellType == 1)
			{
				matrixGridData.FillColor = "#D5E0FA";
				matrixGridData.FontColor = "#333333";
				matrixGridData.CellType = CellType.MatrixGridReadWriteUpDown;
			}
			matrixGridDataCollection.Add(matrixGridData);
		}
		argMatrixGrid.MatrixGridDatas = matrixGridDataCollection;
		argMatrixGrid.CanRefreshMatrixGrid = true;
		argMatrixGrid.RefreshMatrixGrid();
	}

	private void BuildMatrixGridSet(MatrixGridSet argMatrixGrid)
	{
		MatrixGridSetAnimationItem matrixGridSetAnimationItem = MatrixGridSetAnimationList.FirstOrDefault((MatrixGridSetAnimationItem l) => l.ElementName == argMatrixGrid.Name);
		if (matrixGridSetAnimationItem == null)
		{
			argMatrixGrid.SetDefaultMatrixGridDatas(1);
			return;
		}
		argMatrixGrid.CanRefreshMatrixGrid = false;
		argMatrixGrid.TotalRow = matrixGridSetAnimationItem.Row;
		argMatrixGrid.RowGroupAmount = 1;
		argMatrixGrid.RefreshMatrixGridRowDatas();
		argMatrixGrid.TotalColumn = matrixGridSetAnimationItem.Column;
		argMatrixGrid.ColumnGroupAmount = matrixGridSetAnimationItem.MatrixGridSetAmount;
		argMatrixGrid.RefreshMatrixGridColumnDatas();
		MatrixGridDataCollection matrixGridDataCollection = new MatrixGridDataCollection();
		foreach (MatrixGridDataItem matrixGridData in matrixGridSetAnimationItem.MatrixGridDatas)
		{
			MatrixGridData item = new MatrixGridData
			{
				Row = matrixGridData.Row,
				Column = matrixGridData.Column,
				TagValue = matrixGridData.TagName,
				FillColor = "#FBD7C8",
				FontColor = "#333333",
				CellType = CellType.MatrixGridReadWriteUpDown
			};
			matrixGridDataCollection.Add(item);
		}
		argMatrixGrid.MatrixGridDatas = matrixGridDataCollection;
		argMatrixGrid.CanRefreshMatrixGrid = true;
		argMatrixGrid.RefreshMatrixGrid();
	}

	public bool SaveAs(string argPath)
	{
		return SaveView(argPath);
	}

	private void CloseView()
	{
	}

	public void SelectAll()
	{
		if (CurrentCanvas == null)
		{
			return;
		}
		foreach (object child in CurrentCanvas.Children)
		{
			if (child is ContentControl)
			{
				ContentControl contentControl = child as ContentControl;
				Selector.SetIsSelected(contentControl, isSelected: true);
				ContentControlList.Add(contentControl);
			}
		}
		int count = ContentControlList.Count;
		OnRaiseSelectAmount(count);
		if (count > 1)
		{
			SetCanCombine(0);
		}
		else if (count > 0)
		{
			SetCanCombine(2);
		}
		RefreshContentControlListSelectAllRectangle();
	}

	public bool Copy()
	{
		if (ContentControlList != null && ContentControlList.Count > 0)
		{
			CopyToClipboard(ContentControlList);
			return true;
		}
		return false;
	}

	public void CopySingle(ContentControl argContentControl)
	{
		if (argContentControl != null)
		{
			CopyToClipboard(argContentControl);
		}
	}

	public bool Paste(bool argIsNeedMove = true)
	{
		try
		{
			List<ContentControl> contentControlListPasteFromClipboard = GetContentControlListPasteFromClipboard();
			if (contentControlListPasteFromClipboard.Count > 0)
			{
				if (CurrentSelectCanvasContentControl != null)
				{
					DevelopmentViewModel.EditorViewModel.SaveChange();
				}
				double num = 0.0;
				double num2 = 0.0;
				if (argIsNeedMove)
				{
					num = AddContentControlRightMove;
					num2 = AddContentControlBottomMove;
					if (HasSelectAllRectangle)
					{
						double selectAllRectangleLeft = SelectAllRectangleLeft;
						double selectAllRectangleTop = SelectAllRectangleTop;
						double num3 = SelectAllRectangleRight - SelectAllRectangleLeft;
						double num4 = SelectAllRectangleBottom - SelectAllRectangleTop;
						if (selectAllRectangleLeft + num + num3 >= CurrentCanvas.ActualWidth)
						{
							num = CurrentCanvas.ActualWidth - num3 - selectAllRectangleLeft;
						}
						if (selectAllRectangleTop + num2 + num4 >= CurrentCanvas.ActualHeight)
						{
							num2 = CurrentCanvas.ActualHeight - num4 - selectAllRectangleTop;
						}
					}
					else if (CurrentSelectCanvasContentControl != null)
					{
						double left = Canvas.GetLeft(CurrentSelectCanvasContentControl);
						double top = Canvas.GetTop(CurrentSelectCanvasContentControl);
						if (left + num + CurrentSelectCanvasContentControl.Width >= CurrentCanvas.ActualWidth)
						{
							num = CurrentCanvas.ActualWidth - CurrentSelectCanvasContentControl.Width - left;
						}
						if (top + num2 + CurrentSelectCanvasContentControl.Height >= CurrentCanvas.ActualHeight)
						{
							num2 = CurrentCanvas.ActualHeight - CurrentSelectCanvasContentControl.Height - top;
						}
					}
				}
				ClearContentControlList();
				MainCanvasAddCopyContentControls(contentControlListPasteFromClipboard, num, num2);
				if (ContentControlList.Count > 0)
				{
					CopyToClipboard(ContentControlList);
					if (ContentControlList.Count == 1)
					{
						CurrentSelectCanvasContentControl = ContentControlList.FirstOrDefault();
						DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(CurrentSelectCanvasContentControl);
					}
					else if (ContentControlList.Count > 1)
					{
						CurrentSelectCanvasContentControl = null;
						DevelopmentViewModel.EditorViewModel.RefreshEditContentControl(ContentControlList);
						RefreshSelectAllRectangle();
					}
				}
				return true;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("粘贴控件出现异常", exception);
		}
		return false;
	}

	public bool PasteSingle(bool argIsNeedMove = true)
	{
		try
		{
			ContentControl contentControlPasteFromClipboard = GetContentControlPasteFromClipboard();
			if (contentControlPasteFromClipboard != null)
			{
				FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement(contentControlPasteFromClipboard);
				if (contentControlFrameworkElement == null)
				{
					return false;
				}
				FrameworkElement frameworkElement = null;
				if (contentControlFrameworkElement is AlarmUserControl)
				{
					AlarmUserControl obj = contentControlFrameworkElement as AlarmUserControl;
					AlarmUserControl alarmUserControl = new AlarmUserControl
					{
						Name = typeof(AlarmUserControl).Name
					};
					obj.StyleCopyTo(alarmUserControl);
					frameworkElement = alarmUserControl;
				}
				else
				{
					frameworkElement = XamlCloneFrameworkElement(contentControlFrameworkElement);
				}
				PasteImage(frameworkElement);
				double num = Canvas.GetLeft(contentControlPasteFromClipboard);
				double num2 = Canvas.GetTop(contentControlPasteFromClipboard);
				if (argIsNeedMove)
				{
					num += AddContentControlRightMove;
					num2 += AddContentControlBottomMove;
				}
				num = CheckElementCanvasLeft(num, contentControlFrameworkElement.Width);
				num2 = CheckElementCanvasTop(num2, contentControlFrameworkElement.Height);
				string argNewControlName = MainCanvasAddFrameworkElementUnSelect(frameworkElement, contentControlPasteFromClipboard, num, num2, contentControlPasteFromClipboard.Width, contentControlPasteFromClipboard.Height);
				CopyAnimationInfo(contentControlFrameworkElement, argNewControlName, frameworkElement);
				ModifiedState = true;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("粘贴控件出现异常", exception);
		}
		return false;
	}

	private void PasteImage(FrameworkElement argEle)
	{
		if (argEle.GetType() == typeof(StaticImage))
		{
			StaticImage staticImage = argEle as StaticImage;
			string name = ((staticImage.Tag != null) ? staticImage.Tag.ToString() : "");
			if (string.IsNullOrEmpty(name))
			{
				return;
			}
			if (ImageList != null)
			{
				if (ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == name) != null)
				{
					return;
				}
				FileInfo fileInfo = FileHelper.GetFile(AppDomain.CurrentDomain.BaseDirectory + "./Images/", ".*").SingleOrDefault((FileInfo l) => System.IO.Path.GetFileNameWithoutExtension(l.Name) == name);
				if (fileInfo != null && PasteAddImageToImageList(fileInfo.FullName))
				{
					return;
				}
			}
			BitmapImage value = new BitmapImage(new Uri("/Image/Picture.png", UriKind.Relative));
			ImageBehavior.SetAnimatedSource(staticImage, value);
			staticImage.SetValue(FrameworkElement.TagProperty, null);
		}
		else
		{
			if (!(argEle.GetType() == typeof(System.Windows.Controls.Image)))
			{
				return;
			}
			System.Windows.Controls.Image image = argEle as System.Windows.Controls.Image;
			string name2 = ((image.Tag != null) ? image.Tag.ToString() : "");
			if (string.IsNullOrEmpty(name2))
			{
				return;
			}
			if (ImageList != null)
			{
				if (ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == name2) != null)
				{
					return;
				}
				FileInfo fileInfo2 = FileHelper.GetFile(AppDomain.CurrentDomain.BaseDirectory + "./Images/", ".*").SingleOrDefault((FileInfo l) => System.IO.Path.GetFileNameWithoutExtension(l.Name) == name2);
				if (fileInfo2 != null && PasteAddImageToImageList(fileInfo2.FullName))
				{
					return;
				}
			}
			BitmapImage value2 = new BitmapImage(new Uri("/Image/Picture.png", UriKind.Relative));
			ImageBehavior.SetAnimatedSource(image, value2);
			image.SetValue(FrameworkElement.TagProperty, null);
		}
	}

	private bool PasteAddImageToImageList(string argPath)
	{
		if (!string.IsNullOrEmpty(argPath))
		{
			string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(argPath);
			string fileName = System.IO.Path.GetFileName(argPath);
			string filename = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + fileName;
			try
			{
				Bitmap bitmap = new Bitmap(filename);
				string uri = "pack://siteoforigin:,,,/Images/" + fileName;
				ImageInfo item = new ImageInfo
				{
					ImageName = fileNameWithoutExtension,
					FileName = fileName,
					Uri = uri,
					Bitmap = bitmap
				};
				ImageList.Add(item);
				return true;
			}
			catch (Exception ex)
			{
				SYCLog.ErrorFormatted("复制控件导入<{0}>图片文件失败！{1}", fileNameWithoutExtension, ex.ToString());
			}
		}
		return false;
	}

	public bool Cut()
	{
		if (ContentControlList != null && ContentControlList.Count > 0)
		{
			ModifiedState = true;
			CopyToClipboard(ContentControlList, argIsCut: true);
			MainCanvasRemoveFrameworkElement(ContentControlList);
			return true;
		}
		return false;
	}

	public void Redo()
	{
		ClearContentControlList();
		UndoBuff.RedoCommand();
		DevelopmentViewModel.EditorViewModel.Load();
	}

	public void Undo()
	{
		ClearContentControlList();
		UndoBuff.UndoCommand();
		DevelopmentViewModel.EditorViewModel.Load();
	}

	private void SetZIndex(UIElement argEle, int argIndex)
	{
		if (argIndex >= MaxZIndex)
		{
			MaxZIndex = argIndex + 1;
		}
		if (argIndex <= MinZIndex)
		{
			MinZIndex = argIndex - 1;
		}
		Panel.SetZIndex(argEle, argIndex);
	}

	private void SetZIndex(List<ContentControl> argList, int argIndex)
	{
		if (argList == null)
		{
			return;
		}
		foreach (ContentControl arg in argList)
		{
			SetZIndex(arg, argIndex);
		}
	}

	private void SetTopZIndex(Dictionary<int, List<ContentControl>> argDic, int argMaxIndex, bool argIsNeedRefreshCanvasContentControl = false)
	{
		if (argDic == null)
		{
			return;
		}
		if (argIsNeedRefreshCanvasContentControl)
		{
			int num = argDic.Count();
			foreach (UIElement child in CurrentCanvas.Children)
			{
				if (child is ContentControl)
				{
					int zIndex = GetZIndex(child);
					if (zIndex > argMaxIndex)
					{
						SetZIndex(child, zIndex + num);
					}
				}
			}
		}
		IOrderedEnumerable<KeyValuePair<int, List<ContentControl>>> orderedEnumerable = argDic.OrderBy((KeyValuePair<int, List<ContentControl>> l) => l.Key);
		int num2 = 0;
		foreach (KeyValuePair<int, List<ContentControl>> item in orderedEnumerable)
		{
			SetZIndex(item.Value, argMaxIndex + num2);
			num2++;
		}
	}

	private void SetBottomZIndex(Dictionary<int, List<ContentControl>> argDic, int argMinIndex, bool argIsNeedRefreshCanvasContentControl = false)
	{
		if (argDic == null)
		{
			return;
		}
		if (argIsNeedRefreshCanvasContentControl)
		{
			int num = argDic.Count();
			foreach (UIElement child in CurrentCanvas.Children)
			{
				if (child is ContentControl)
				{
					int zIndex = GetZIndex(child);
					if (zIndex < argMinIndex)
					{
						SetZIndex(child, zIndex - num);
					}
				}
			}
		}
		IOrderedEnumerable<KeyValuePair<int, List<ContentControl>>> orderedEnumerable = argDic.OrderByDescending((KeyValuePair<int, List<ContentControl>> l) => l.Key);
		int num2 = 0;
		foreach (KeyValuePair<int, List<ContentControl>> item in orderedEnumerable)
		{
			SetZIndex(item.Value, argMinIndex - num2);
			num2++;
		}
	}

	private int GetZIndex(UIElement argEle)
	{
		return Panel.GetZIndex(argEle);
	}

	private Dictionary<int, List<ContentControl>> GetMaxZIndex(List<ContentControl> argList, ref int argMaxZIndex)
	{
		new List<ContentControl>();
		Dictionary<int, List<ContentControl>> dictionary = new Dictionary<int, List<ContentControl>>();
		argMaxZIndex = int.MinValue;
		if (argList != null)
		{
			foreach (ContentControl arg in argList)
			{
				int zIndex = GetZIndex(arg);
				if (zIndex > argMaxZIndex)
				{
					argMaxZIndex = zIndex;
				}
				if (!dictionary.ContainsKey(zIndex))
				{
					dictionary[zIndex] = new List<ContentControl>();
				}
				dictionary[zIndex].Add(arg);
			}
		}
		return dictionary;
	}

	private Dictionary<int, List<ContentControl>> GetMinZIndex(List<ContentControl> argList, ref int argMinZIndex)
	{
		new List<ContentControl>();
		Dictionary<int, List<ContentControl>> dictionary = new Dictionary<int, List<ContentControl>>();
		argMinZIndex = int.MaxValue;
		if (argList != null)
		{
			foreach (ContentControl arg in argList)
			{
				int zIndex = GetZIndex(arg);
				if (zIndex < argMinZIndex)
				{
					argMinZIndex = zIndex;
				}
				if (!dictionary.ContainsKey(zIndex))
				{
					dictionary[zIndex] = new List<ContentControl>();
				}
				dictionary[zIndex].Add(arg);
			}
		}
		return dictionary;
	}

	public void SetTop()
	{
		if (ContentControlList != null && ContentControlList.Count > 0)
		{
			ModifiedState = true;
			List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Panel.ZIndexProperty };
			UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
			MaxZIndex++;
			int argMaxZIndex = 0;
			Dictionary<int, List<ContentControl>> maxZIndex = GetMaxZIndex(ContentControlList, ref argMaxZIndex);
			SetTopZIndex(maxZIndex, MaxZIndex);
			DevelopmentViewModel.EditorViewModel.SaveChange();
		}
	}

	public void SetBottom()
	{
		if (ContentControlList != null && ContentControlList.Count > 0)
		{
			ModifiedState = true;
			List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Panel.ZIndexProperty };
			UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
			MinZIndex--;
			int argMinZIndex = 0;
			Dictionary<int, List<ContentControl>> minZIndex = GetMinZIndex(ContentControlList, ref argMinZIndex);
			SetBottomZIndex(minZIndex, MinZIndex);
			DevelopmentViewModel.EditorViewModel.SaveChange();
		}
		if (HasSelectAllRectangle)
		{
			Panel.SetZIndex(SelectAllRectangleLeftLine, MinZIndex);
			Panel.SetZIndex(SelectAllRectangleTopLine, MinZIndex);
			Panel.SetZIndex(SelectAllRectangleRightLine, MinZIndex);
			Panel.SetZIndex(SelectAllRectangleBottomLine, MinZIndex);
		}
	}

	public void SetLeftAlignment()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.LeftProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double argLeft = 0.0;
		double argTop = 0.0;
		double argWidth = 0.0;
		double argHeight = 0.0;
		if (ContentControlList[0].Tag.ToString() != "Line")
		{
			if (ContentControlList.Count > 0)
			{
				GetRectangle(ContentControlList[0], ref argLeft, ref argTop, ref argWidth, ref argHeight);
				double num2 = argLeft;
				if (!num.HasValue || num2 < num.Value)
				{
					num = num2;
				}
			}
		}
		else
		{
			double num3 = ContentControlList[0].Height;
			if (ContentControlList[0].Height <= 6.0)
			{
				FrameworkElement frameworkElement = (FrameworkElement)(ContentControlList[0].Content as Grid).Children[0];
				_ = frameworkElement.Name;
				num3 = ((Shape)frameworkElement).StrokeThickness;
			}
			RotateTransform rotateTransform = ContentControlList[0].RenderTransform as RotateTransform;
			double num4 = rotateTransform.Angle - Math.Floor(rotateTransform.Angle / 360.0) * 360.0;
			double num5;
			double num6;
			if (num4 >= 90.0 && num4 < 180.0)
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) - num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 0.0 && num4 < 90.0)
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) - num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 180.0 && num4 < 270.0)
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) + num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			else
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) + num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			if (!num.HasValue || num5 < num.Value)
			{
				num = num5;
			}
			if (!num.HasValue || num6 < num.Value)
			{
				num = num6;
			}
		}
		if (num.HasValue)
		{
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (contentControl.Tag.ToString() == "Line")
				{
					RotateTransform rotateTransform2 = contentControl.RenderTransform as RotateTransform;
					double num3 = contentControl.Height;
					if (contentControl.Height <= 6.0)
					{
						FrameworkElement frameworkElement2 = (FrameworkElement)(contentControl.Content as Grid).Children[0];
						_ = frameworkElement2.Name;
						num3 = ((Shape)frameworkElement2).StrokeThickness;
					}
					double num7 = rotateTransform2.Angle - Math.Floor(rotateTransform2.Angle / 360.0) * 360.0;
					if (num7 >= 0.0 && num7 < 90.0)
					{
						double? num8 = num + num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num8);
					}
					else if (num7 >= 90.0 && num7 < 180.0)
					{
						double? num9 = num - ContentControlList[0].Width * Math.Cos(num7 / 180.0 * Math.PI) + num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num9);
					}
					else if (num7 >= 180.0 && num7 < 270.0)
					{
						double? num10 = num - ContentControlList[0].Width * Math.Cos(num7 / 180.0 * Math.PI) - num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num10);
					}
					else
					{
						double? num11 = num - num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num11);
					}
				}
				else
				{
					contentControl.SetValue(Canvas.LeftProperty, num.Value);
					GetRectangle(contentControl, ref argLeft, ref argTop, ref argWidth, ref argHeight);
					double num12 = num.Value - argLeft;
					contentControl.SetValue(Canvas.LeftProperty, num.Value + num12);
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetRightAlignment()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.LeftProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double argLeft = 0.0;
		double argTop = 0.0;
		double argWidth = 0.0;
		double argHeight = 0.0;
		if (ContentControlList[0].Tag.ToString() != "Line")
		{
			if (ContentControlList.Count > 0)
			{
				GetRectangle(ContentControlList[0], ref argLeft, ref argTop, ref argWidth, ref argHeight);
				double num2 = argLeft + argWidth;
				if (!num.HasValue || num2 > num.Value)
				{
					num = num2;
				}
			}
		}
		else
		{
			double num3 = ContentControlList[0].Height;
			if (ContentControlList[0].Height <= 6.0)
			{
				FrameworkElement frameworkElement = (FrameworkElement)(ContentControlList[0].Content as Grid).Children[0];
				_ = frameworkElement.Name;
				num3 = ((Shape)frameworkElement).StrokeThickness;
			}
			RotateTransform rotateTransform = ContentControlList[0].RenderTransform as RotateTransform;
			double num4 = rotateTransform.Angle - Math.Floor(rotateTransform.Angle / 360.0) * 360.0;
			double num5;
			double num6;
			if (num4 >= 90.0 && num4 < 180.0)
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) + num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 0.0 && num4 < 90.0)
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) + num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 180.0 && num4 < 270.0)
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) - num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			else
			{
				num5 = Canvas.GetLeft(ContentControlList[0]) - num3 / 2.0 * Math.Sin(num4 / 180.0 * Math.PI);
				num6 = num5 + ContentControlList[0].Width * Math.Cos(num4 / 180.0 * Math.PI);
			}
			if (!num.HasValue || num5 > num.Value)
			{
				num = num5;
			}
			if (!num.HasValue || num6 > num.Value)
			{
				num = num6;
			}
		}
		if (num.HasValue)
		{
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (contentControl.Tag.ToString() == "Line")
				{
					RotateTransform rotateTransform2 = contentControl.RenderTransform as RotateTransform;
					double num3 = contentControl.Height;
					if (contentControl.Height <= 6.0)
					{
						FrameworkElement frameworkElement2 = (FrameworkElement)(contentControl.Content as Grid).Children[0];
						_ = frameworkElement2.Name;
						num3 = ((Shape)frameworkElement2).StrokeThickness;
					}
					double num7 = rotateTransform2.Angle - Math.Floor(rotateTransform2.Angle / 360.0) * 360.0;
					if (num7 >= 0.0 && num7 < 90.0)
					{
						double? num8 = num - ContentControlList[0].Width * Math.Cos(num7 / 180.0 * Math.PI) - num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num8);
					}
					else if (num7 >= 90.0 && num7 < 180.0)
					{
						double? num9 = num - num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num9);
					}
					else if (num7 >= 180.0 && num7 < 270.0)
					{
						double? num10 = num + num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num10);
					}
					else
					{
						double? num11 = num - ContentControlList[0].Width * Math.Cos(num7 / 180.0 * Math.PI) + num3 / 2.0 * Math.Sin(num7 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.LeftProperty, num11);
					}
				}
				else
				{
					double num12 = num.Value - contentControl.Width;
					contentControl.SetValue(Canvas.LeftProperty, num12);
					GetRectangle(contentControl, ref argLeft, ref argTop, ref argWidth, ref argHeight);
					double num13 = num12 - argLeft;
					contentControl.SetValue(Canvas.LeftProperty, num12 - num13);
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetLeftRightAlignment()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[2]
		{
			FrameworkElement.WidthProperty,
			ContentControl.ContentProperty
		};
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		if (ContentControlList.Count > 0)
		{
			double width = ContentControlList[0].Width;
			if (!num.HasValue || width > num.Value)
			{
				num = width;
			}
		}
		if (num.HasValue)
		{
			foreach (ContentControl contentControl in ContentControlList)
			{
				FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement(contentControl);
				if (!(contentControlFrameworkElement is Line))
				{
					contentControl.SetValue(FrameworkElement.WidthProperty, num.Value);
					if (contentControlFrameworkElement is FlowPipe)
					{
						(contentControlFrameworkElement as FlowPipe).LineLength = contentControl.Width;
					}
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetVerticalAlignmentCenter()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.LeftProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double? num2 = null;
		if (ContentControlList[0].Tag.ToString() != "Line")
		{
			double left = Canvas.GetLeft(ContentControlList[0]);
			if (!num2.HasValue || left < num2.Value)
			{
				num2 = left;
			}
			double num3 = left + ContentControlList[0].Width;
			if (!num.HasValue || num3 > num.Value)
			{
				num = num3;
			}
		}
		else
		{
			double left2 = Canvas.GetLeft(ContentControlList[0]);
			RotateTransform rotateTransform = ContentControlList[0].RenderTransform as RotateTransform;
			double num4 = left2 + ContentControlList[0].Width * Math.Cos(rotateTransform.Angle / 180.0 * Math.PI);
			if (!num2.HasValue || left2 < num2.Value)
			{
				num2 = left2;
			}
			if (!num.HasValue || num4 > num.Value)
			{
				num = num4;
			}
		}
		if (num2.HasValue && num.HasValue)
		{
			double num5 = (num.Value - num2.Value) / 2.0 + num2.Value;
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (contentControl.Tag.ToString() == "Line")
				{
					RotateTransform rotateTransform2 = contentControl.RenderTransform as RotateTransform;
					double num6 = num5 - contentControl.Width / 2.0 * Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI);
					contentControl.SetValue(Canvas.LeftProperty, num6);
				}
				else
				{
					double num7 = num5 - contentControl.Width / 2.0;
					contentControl.SetValue(Canvas.LeftProperty, num7);
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetTopAlignment()
	{
		ModifiedState = true;
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.TopProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double argLeft = 0.0;
		double argTop = 0.0;
		double argWidth = 0.0;
		double argHeight = 0.0;
		if (ContentControlList[0].Tag.ToString() != "Line")
		{
			if (ContentControlList.Count > 0)
			{
				GetRectangle(ContentControlList[0], ref argLeft, ref argTop, ref argWidth, ref argHeight);
				double num2 = argTop;
				if (!num.HasValue || num2 < num.Value)
				{
					num = num2;
				}
			}
		}
		else
		{
			double num3 = ContentControlList[0].Height;
			if (ContentControlList[0].Height <= 6.0)
			{
				FrameworkElement frameworkElement = (FrameworkElement)(ContentControlList[0].Content as Grid).Children[0];
				_ = frameworkElement.Name;
				num3 = ((Shape)frameworkElement).StrokeThickness;
			}
			RotateTransform rotateTransform = ContentControlList[0].RenderTransform as RotateTransform;
			double num4 = rotateTransform.Angle - Math.Floor(rotateTransform.Angle / 360.0) * 360.0;
			double num5 = ((ContentControlList[0].Height <= 6.0) ? 6.0 : ContentControlList[0].Height);
			double num6;
			double num7;
			if (num4 >= 90.0 && num4 < 180.0)
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 + num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 0.0 && num4 < 90.0)
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 - num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 180.0 && num4 < 270.0)
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 + num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			else
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 - num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			if (!num.HasValue || num6 < num.Value)
			{
				num = num6;
			}
			if (!num.HasValue || num7 < num.Value)
			{
				num = num7;
			}
		}
		if (num.HasValue)
		{
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (contentControl.Tag.ToString() == "Line")
				{
					RotateTransform rotateTransform2 = contentControl.RenderTransform as RotateTransform;
					double num3 = contentControl.Height;
					if (contentControl.Height <= 6.0)
					{
						FrameworkElement frameworkElement2 = (FrameworkElement)(contentControl.Content as Grid).Children[0];
						_ = frameworkElement2.Name;
						num3 = ((Shape)frameworkElement2).StrokeThickness;
					}
					double num8 = ((contentControl.Height <= 6.0) ? 6.0 : contentControl.Height);
					double num9 = rotateTransform2.Angle - Math.Floor(rotateTransform2.Angle / 360.0) * 360.0;
					if (num9 >= 0.0 && num9 < 90.0)
					{
						double? num10 = num + num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI) - num8 / 2.0;
						contentControl.SetValue(Canvas.TopProperty, num10);
					}
					else if (num9 >= 90.0 && num9 < 180.0)
					{
						double? num11 = num - num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI) - num8 / 2.0;
						contentControl.SetValue(Canvas.TopProperty, num11);
					}
					else if (num9 >= 180.0 && num9 < 270.0)
					{
						double? num12 = num - ContentControlList[0].Width * Math.Sin(num9 / 180.0 * Math.PI) - num8 / 2.0 - num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num12);
					}
					else
					{
						double? num13 = num - ContentControlList[0].Width * Math.Sin(num9 / 180.0 * Math.PI) - num8 / 2.0 + num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num13);
					}
				}
				else
				{
					contentControl.SetValue(Canvas.TopProperty, num.Value);
					GetRectangle(contentControl, ref argLeft, ref argTop, ref argWidth, ref argHeight);
					double num14 = num.Value - argTop;
					contentControl.SetValue(Canvas.TopProperty, num.Value + num14);
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetBottomAlignment()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.TopProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double argLeft = 0.0;
		double argTop = 0.0;
		double argWidth = 0.0;
		double argHeight = 0.0;
		if (ContentControlList[0].Tag.ToString() != "Line")
		{
			if (ContentControlList.Count > 0)
			{
				GetRectangle(ContentControlList[0], ref argLeft, ref argTop, ref argWidth, ref argHeight);
				double num2 = argTop + argHeight;
				if (!num.HasValue || num2 < num.Value)
				{
					num = num2;
				}
			}
		}
		else
		{
			double num3 = ContentControlList[0].Height;
			if (ContentControlList[0].Height <= 6.0)
			{
				FrameworkElement frameworkElement = (FrameworkElement)(ContentControlList[0].Content as Grid).Children[0];
				_ = frameworkElement.Name;
				num3 = ((Shape)frameworkElement).StrokeThickness;
			}
			RotateTransform rotateTransform = ContentControlList[0].RenderTransform as RotateTransform;
			double num4 = rotateTransform.Angle - Math.Floor(rotateTransform.Angle / 360.0) * 360.0;
			double num5 = ((ContentControlList[0].Height <= 6.0) ? 6.0 : ContentControlList[0].Height);
			double num6;
			double num7;
			if (num4 >= 90.0 && num4 < 180.0)
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 - num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 0.0 && num4 < 90.0)
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 + num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			else if (num4 >= 180.0 && num4 < 270.0)
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 - num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			else
			{
				num6 = Canvas.GetTop(ContentControlList[0]) + num5 / 2.0 + num3 / 2.0 * Math.Cos(num4 / 180.0 * Math.PI);
				num7 = num6 + ContentControlList[0].Width * Math.Sin(num4 / 180.0 * Math.PI);
			}
			if (!num.HasValue || num6 > num.Value)
			{
				num = num6;
			}
			if (!num.HasValue || num7 > num.Value)
			{
				num = num7;
			}
		}
		if (num.HasValue)
		{
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (contentControl.Tag.ToString() == "Line")
				{
					RotateTransform rotateTransform2 = contentControl.RenderTransform as RotateTransform;
					double num3 = contentControl.Height;
					if (contentControl.Height <= 6.0)
					{
						FrameworkElement frameworkElement2 = (FrameworkElement)(contentControl.Content as Grid).Children[0];
						_ = frameworkElement2.Name;
						num3 = ((Shape)frameworkElement2).StrokeThickness;
					}
					double num8 = ((contentControl.Height <= 6.0) ? 6.0 : contentControl.Height);
					double num9 = rotateTransform2.Angle - Math.Floor(rotateTransform2.Angle / 360.0) * 360.0;
					if (num9 >= 0.0 && num9 < 90.0)
					{
						double? num10 = num - ContentControlList[0].Width * Math.Sin(num9 / 180.0 * Math.PI) - num8 / 2.0 - num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num10);
					}
					else if (num9 >= 90.0 && num9 < 180.0)
					{
						double? num11 = num - ContentControlList[0].Width * Math.Sin(num9 / 180.0 * Math.PI) - num8 / 2.0 + num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num11);
					}
					else if (num9 >= 180.0 && num9 < 270.0)
					{
						double? num12 = num + num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI) - num8 / 2.0;
						contentControl.SetValue(Canvas.TopProperty, num12);
					}
					else
					{
						double? num13 = num - num3 / 2.0 * Math.Cos(num9 / 180.0 * Math.PI) - num8 / 2.0;
						contentControl.SetValue(Canvas.TopProperty, num13);
					}
				}
				else
				{
					double num14 = num.Value - contentControl.Height;
					contentControl.SetValue(Canvas.TopProperty, num14);
					GetRectangle(contentControl, ref argLeft, ref argTop, ref argWidth, ref argHeight);
					double num15 = num.Value - argTop;
					contentControl.SetValue(Canvas.TopProperty, num.Value - num15);
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetTopBottomAlignment()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { FrameworkElement.HeightProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		if (ContentControlList.Count > 0)
		{
			double height = ContentControlList[0].Height;
			if (!num.HasValue || height > num.Value)
			{
				num = height;
			}
		}
		if (num.HasValue)
		{
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (!(GetContentControlFrameworkElement(contentControl) is Line))
				{
					contentControl.SetValue(FrameworkElement.HeightProperty, num.Value);
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetHorizontalAlignmentCenter()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.TopProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double? num2 = null;
		if (ContentControlList[0].Tag.ToString() != "Line")
		{
			double top = Canvas.GetTop(ContentControlList[0]);
			if (!num2.HasValue || top < num2.Value)
			{
				num2 = top;
			}
			double num3 = top + ContentControlList[0].Height;
			if (!num.HasValue || num3 > num.Value)
			{
				num = num3;
			}
		}
		else
		{
			double top2 = Canvas.GetTop(ContentControlList[0]);
			RotateTransform rotateTransform = ContentControlList[0].RenderTransform as RotateTransform;
			double num4;
			double num5;
			if (rotateTransform.Angle >= 0.0 && rotateTransform.Angle < 90.0)
			{
				num4 = top2 + ContentControlList[0].Height / 2.0 * Math.Cos(rotateTransform.Angle / 180.0 * Math.PI);
				num5 = num4 + ContentControlList[0].Width * Math.Sin(rotateTransform.Angle / 180.0 * Math.PI);
			}
			else if (rotateTransform.Angle >= 90.0 && rotateTransform.Angle < 180.0)
			{
				num4 = top2 - ContentControlList[0].Height / 2.0 * Math.Cos(rotateTransform.Angle / 180.0 * Math.PI);
				num5 = num4 + ContentControlList[0].Width * Math.Sin(rotateTransform.Angle / 180.0 * Math.PI);
			}
			else if (rotateTransform.Angle >= 180.0 && rotateTransform.Angle < 270.0)
			{
				num4 = top2 - ContentControlList[0].Height / 2.0 * Math.Cos(rotateTransform.Angle / 180.0 * Math.PI);
				num5 = num4 + ContentControlList[0].Width * Math.Sin(rotateTransform.Angle / 180.0 * Math.PI);
			}
			else
			{
				num4 = top2 + ContentControlList[0].Height / 2.0 * Math.Cos(rotateTransform.Angle / 180.0 * Math.PI);
				num5 = num4 + ContentControlList[0].Width * Math.Sin(rotateTransform.Angle / 180.0 * Math.PI);
			}
			if (num4 > num5)
			{
				if (!num2.HasValue || num5 < num2.Value)
				{
					num2 = num5;
				}
				if (!num.HasValue || num4 > num.Value)
				{
					num = num4;
				}
			}
			else
			{
				if (!num2.HasValue || num4 < num2.Value)
				{
					num2 = num4;
				}
				if (!num.HasValue || num5 > num.Value)
				{
					num = num5;
				}
			}
		}
		if (num2.HasValue && num.HasValue)
		{
			double num6 = (num.Value - num2.Value) / 2.0 + num2.Value;
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (contentControl.Tag.ToString() == "Line")
				{
					RotateTransform rotateTransform2 = contentControl.RenderTransform as RotateTransform;
					if (rotateTransform2.Angle >= 0.0 && rotateTransform2.Angle < 90.0)
					{
						double num7 = num6 - contentControl.Width / 2.0 * Math.Sin(rotateTransform2.Angle / 180.0 * Math.PI) - contentControl.Height / 2.0 * Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num7);
					}
					else if (rotateTransform2.Angle >= 90.0 && rotateTransform2.Angle < 180.0)
					{
						double num8 = num6 - contentControl.Width / 2.0 * Math.Sin(rotateTransform2.Angle / 180.0 * Math.PI) + contentControl.Height / 2.0 * Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num8);
					}
					else if (rotateTransform2.Angle >= 180.0 && rotateTransform2.Angle < 270.0)
					{
						double num9 = num6 - contentControl.Width / 2.0 * Math.Sin(rotateTransform2.Angle / 180.0 * Math.PI) + contentControl.Height / 2.0 * Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num9);
					}
					else
					{
						double num10 = num6 - contentControl.Width / 2.0 * Math.Sin(rotateTransform2.Angle / 180.0 * Math.PI) - contentControl.Height / 2.0 * Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI);
						contentControl.SetValue(Canvas.TopProperty, num10);
					}
				}
				else
				{
					double num11 = num6 - contentControl.Height / 2.0;
					contentControl.SetValue(Canvas.TopProperty, num11);
				}
			}
		}
		RefreshSelectAllRectangle();
	}

	public void SetHorizontalAlignmentDistribution()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.LeftProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double? num2 = null;
		double num3 = 0.0;
		double num4 = 0.0;
		Dictionary<ContentControl, double> dictionary = new Dictionary<ContentControl, double>();
		foreach (ContentControl contentControl in ContentControlList)
		{
			num4 += contentControl.Width;
			if (contentControl.Tag.ToString() == "Line")
			{
				RotateTransform rotateTransform = contentControl.RenderTransform as RotateTransform;
				double left = Canvas.GetLeft(contentControl);
				double num5 = left + contentControl.Width * Math.Cos(rotateTransform.Angle / 180.0 * Math.PI);
				double value = (left + num5) / 2.0;
				dictionary[contentControl] = value;
			}
			else
			{
				Canvas.GetLeft(contentControl);
				double value2 = Canvas.GetLeft(contentControl) + contentControl.Width / 2.0;
				dictionary[contentControl] = value2;
			}
		}
		num2 = dictionary.Values.Min();
		num = dictionary.Values.Max();
		if (num2.HasValue && num.HasValue)
		{
			num3 = num.Value - num2.Value;
		}
		if (!num2.HasValue || !num.HasValue)
		{
			return;
		}
		int num6 = ContentControlList.Count - 1;
		if (num6 <= 0)
		{
			return;
		}
		double num7 = num3 / (double)num6;
		double num8 = num2.Value;
		foreach (KeyValuePair<ContentControl, double> item in dictionary.OrderBy((KeyValuePair<ContentControl, double> l) => l.Value))
		{
			if (item.Key.Tag.ToString() == "Line")
			{
				RotateTransform rotateTransform2 = item.Key.RenderTransform as RotateTransform;
				if (rotateTransform2.Angle < 0.0)
				{
					rotateTransform2.Angle += 360.0;
				}
				if ((rotateTransform2.Angle >= 0.0 && rotateTransform2.Angle < 90.0) || (rotateTransform2.Angle > 270.0 && rotateTransform2.Angle < 360.0))
				{
					double num9 = num8 - Math.Abs(item.Key.Width / 2.0 * Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI));
					item.Key.SetValue(Canvas.LeftProperty, num9);
					num8 += num7;
				}
				else
				{
					double num10 = num8 + Math.Abs(item.Key.Width / 2.0 * Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI));
					item.Key.SetValue(Canvas.LeftProperty, num10);
					num8 += num7;
				}
			}
			else
			{
				double num11 = (0.0 - item.Key.Width) / 2.0 + num8;
				item.Key.SetValue(Canvas.LeftProperty, num11);
				num8 += num7;
			}
		}
	}

	public void SetVerticalAlignmentDistribution()
	{
		if (ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		ModifiedState = true;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.TopProperty };
		List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
		UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
		double? num = null;
		double? num2 = null;
		double num3 = 0.0;
		double num4 = 0.0;
		Dictionary<ContentControl, double> dictionary = new Dictionary<ContentControl, double>();
		foreach (ContentControl contentControl in ContentControlList)
		{
			num4 += contentControl.Height;
			if (contentControl.Tag.ToString() == "Line")
			{
				RotateTransform rotateTransform = contentControl.RenderTransform as RotateTransform;
				double top = Canvas.GetTop(contentControl);
				double num5 = top + contentControl.Width * Math.Sin(rotateTransform.Angle / 180.0 * Math.PI);
				double value = (top + num5) / 2.0;
				dictionary[contentControl] = value;
			}
			else
			{
				Canvas.GetTop(contentControl);
				double value2 = Canvas.GetTop(contentControl) + contentControl.Height / 2.0;
				dictionary[contentControl] = value2;
			}
		}
		num2 = dictionary.Values.Min();
		num = dictionary.Values.Max();
		if (num2.HasValue && num.HasValue)
		{
			num3 = num.Value - num2.Value;
		}
		if (!num2.HasValue || !num.HasValue)
		{
			return;
		}
		int num6 = ContentControlList.Count - 1;
		if (num6 <= 0)
		{
			return;
		}
		double num7 = num3 / (double)num6;
		double num8 = num2.Value;
		foreach (KeyValuePair<ContentControl, double> item in dictionary.OrderBy((KeyValuePair<ContentControl, double> l) => l.Value))
		{
			if (item.Key.Tag.ToString() == "Line")
			{
				RotateTransform rotateTransform2 = item.Key.RenderTransform as RotateTransform;
				if (rotateTransform2.Angle < 0.0)
				{
					rotateTransform2.Angle += 360.0;
				}
				if (rotateTransform2.Angle >= 0.0 && rotateTransform2.Angle < 180.0)
				{
					double num9 = num8 - Math.Abs(item.Key.Width / 2.0 * Math.Sin(rotateTransform2.Angle / 180.0 * Math.PI));
					item.Key.SetValue(Canvas.TopProperty, num9);
					num8 += num7;
				}
				else
				{
					double num10 = num8 + Math.Abs(item.Key.Width / 2.0 * Math.Sin(rotateTransform2.Angle / 180.0 * Math.PI));
					item.Key.SetValue(Canvas.TopProperty, num10);
					num8 += num7;
				}
			}
			else
			{
				double num11 = (0.0 - item.Key.Height) / 2.0 + num8;
				item.Key.SetValue(Canvas.TopProperty, num11);
				num8 += num7;
			}
		}
	}

	public void SetTagReplace()
	{
		TagReplaceViewModel viewModel = new TagReplaceViewModel();
		if (!(WindowManager.ShowDialog(viewModel) ?? true))
		{
			return;
		}
		foreach (object child in CurrentCanvas.Children)
		{
			if (!(child is ContentControl))
			{
				continue;
			}
			ContentControl contentControl = (ContentControl)child;
			if (!(contentControl.Content is Grid))
			{
				continue;
			}
			Grid grid = (Grid)contentControl.Content;
			foreach (DataTextBlock tb in grid.Children.OfType<DataTextBlock>())
			{
				DataAnimationItem dataAnimationItem = DataAnimationList.FirstOrDefault((DataAnimationItem l) => l.ElementName == tb.Name);
				if (dataAnimationItem != null)
				{
					tb.Text = dataAnimationItem.TagName;
				}
			}
			foreach (DataTextBox tb2 in grid.Children.OfType<DataTextBox>())
			{
				InputDataItem inputDataItem = InputDataList.FirstOrDefault((InputDataItem l) => l.ElementName == tb2.Name);
				if (inputDataItem != null)
				{
					tb2.Text = inputDataItem.TagName;
				}
			}
			foreach (RWTextBox rw in grid.Children.OfType<RWTextBox>())
			{
				RWDataItem rWDataItem = RWDataList.FirstOrDefault((RWDataItem l) => l.ElementName == rw.Name);
				if (rWDataItem != null)
				{
					rw.Text = rWDataItem.TagName;
				}
			}
			foreach (MatrixGrid item in grid.Children.OfType<MatrixGrid>())
			{
				if (item is MatrixGridSet)
				{
					MatrixGridSet argMatrixGrid = item as MatrixGridSet;
					BuildMatrixGridSet(argMatrixGrid);
				}
				else
				{
					BuildMatrixGrid(item);
				}
				item.IsEnabled = false;
			}
		}
	}

	public void SetCombine()
	{
		bool flag = false;
		switch (CanCombine)
		{
		case 1:
			SYCMessageBox.Show($"未选中控件,组合操作无效！", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			flag = true;
			break;
		case 2:
			SYCMessageBox.Show($"选中控件少于2个,组合操作无效！", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			flag = true;
			break;
		case 3:
			SYCMessageBox.Show($"选中的控件已经是一个组合,组合操作无效！", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			flag = true;
			break;
		}
		if (flag || ContentControlList == null || ContentControlList.Count <= 1)
		{
			return;
		}
		List<string> contentControlNameList = GetContentControlListName(ContentControlList);
		List<ControlGroupItem> list = new List<ControlGroupItem>();
		foreach (ControlGroupItem controlGroup in ControlGroupList)
		{
			if (controlGroup.ElementNameList.Where((string l) => contentControlNameList.Contains(l)).Count() > 0)
			{
				list.Add(controlGroup);
			}
		}
		if (list != null)
		{
			foreach (ControlGroupItem item2 in list)
			{
				ControlGroupList.Remove(item2);
			}
		}
		ControlGroupItem item = new ControlGroupItem
		{
			GroupID = Guid.NewGuid().ToString(),
			ElementNameList = contentControlNameList
		};
		AddSelectControlGroupList.Clear();
		AddSelectControlGroupList.Add(item);
		ControlGroupList.Add(item);
		RemoveGroupRectangle();
		RefreshGroupRectangle(AddSelectControlGroupList);
		SetCanSplit(0);
		SetCanCombine(3);
		int argMaxZIndex = 0;
		Dictionary<int, List<ContentControl>> maxZIndex = GetMaxZIndex(ContentControlList, ref argMaxZIndex);
		SetTopZIndex(maxZIndex, argMaxZIndex, argIsNeedRefreshCanvasContentControl: true);
	}

	public void SetSplit()
	{
		bool flag = false;
		if (CanSplit == 1)
		{
			SYCMessageBox.Show($"未选中组合,拆分操作无效！", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			flag = true;
		}
		if (flag || ContentControlList == null || ContentControlList.Count <= 0)
		{
			return;
		}
		List<string> contentControlNameList = GetContentControlListName(ContentControlList);
		List<ControlGroupItem> list = new List<ControlGroupItem>();
		foreach (ControlGroupItem controlGroup in ControlGroupList)
		{
			if (controlGroup.ElementNameList.Where((string l) => contentControlNameList.Contains(l)).Count() > 0)
			{
				list.Add(controlGroup);
			}
		}
		if (list != null)
		{
			foreach (ControlGroupItem item in list)
			{
				ControlGroupList.Remove(item);
			}
		}
		SetCanCombine(0);
		RemoveGroupRectangle();
	}

	private void RemoveElementFromElementLocationList(string argElementName)
	{
		if (!string.IsNullOrEmpty(argElementName) && ElementLocationList != null)
		{
			ElementLocationList = ElementLocationList.Where((ElementLocation l) => l.ElementName != argElementName).ToList();
		}
	}

	public void UpdateAndAddElementLocationList(ContentControl argContentControl)
	{
		if (argContentControl == null || ElementLocationList == null)
		{
			return;
		}
		FrameworkElement contentControlFrameworkElement = GetContentControlFrameworkElement(argContentControl);
		if (contentControlFrameworkElement != null)
		{
			string name = contentControlFrameworkElement.Name;
			double left = Canvas.GetLeft(argContentControl);
			double top = Canvas.GetTop(argContentControl);
			double value = left + argContentControl.Width;
			double value2 = top + argContentControl.Height;
			double num = Math.Round(left, 0);
			double num2 = Math.Round(top, 0);
			double num3 = Math.Round(value, 0);
			double num4 = Math.Round(value2, 0);
			ElementLocation elementLocation = ElementLocationList.LastOrDefault((ElementLocation l) => l.ElementName == name && l.LineType == LineType.VerticalLeft);
			if (elementLocation == null)
			{
				ElementLocationList.Add(new ElementLocation
				{
					ElementName = name,
					LineType = LineType.VerticalLeft,
					Value = num,
					StartValue = num2,
					EndValue = num4
				});
			}
			else
			{
				elementLocation.Value = num;
				elementLocation.StartValue = num2;
				elementLocation.EndValue = num4;
			}
			elementLocation = ElementLocationList.LastOrDefault((ElementLocation l) => l.ElementName == name && l.LineType == LineType.HorizontalTop);
			if (elementLocation == null)
			{
				ElementLocationList.Add(new ElementLocation
				{
					ElementName = name,
					LineType = LineType.HorizontalTop,
					Value = num2,
					StartValue = num,
					EndValue = num3
				});
			}
			else
			{
				elementLocation.Value = num2;
				elementLocation.StartValue = num;
				elementLocation.EndValue = num3;
			}
			elementLocation = ElementLocationList.LastOrDefault((ElementLocation l) => l.ElementName == name && l.LineType == LineType.VerticalRight);
			if (elementLocation == null)
			{
				ElementLocationList.Add(new ElementLocation
				{
					ElementName = name,
					LineType = LineType.VerticalRight,
					Value = num3,
					StartValue = num2,
					EndValue = num4
				});
			}
			else
			{
				elementLocation.Value = num3;
				elementLocation.StartValue = num2;
				elementLocation.EndValue = num4;
			}
			elementLocation = ElementLocationList.LastOrDefault((ElementLocation l) => l.ElementName == name && l.LineType == LineType.HorizontalBottom);
			if (elementLocation == null)
			{
				ElementLocationList.Add(new ElementLocation
				{
					ElementName = name,
					LineType = LineType.HorizontalBottom,
					Value = num4,
					StartValue = num,
					EndValue = num3
				});
			}
			else
			{
				elementLocation.Value = num4;
				elementLocation.StartValue = num;
				elementLocation.EndValue = num3;
			}
		}
	}

	private Line CreateReferenceLine()
	{
		return new Line
		{
			StrokeThickness = 1.0,
			Fill = System.Windows.Media.Brushes.Blue,
			Stroke = System.Windows.Media.Brushes.DarkBlue
		};
	}

	private void ShowVerticalLeftReferenceLine(double left, double top, double height)
	{
		try
		{
			if (CurrentCanvas != null)
			{
				VerticalLeftLine = CreateReferenceLine();
				VerticalLeftLine.Width = 2.0;
				height += ReferenceLineExtendLength * 2.0;
				VerticalLeftLine.Y2 = height;
				VerticalLeftLine.Height = height;
				Canvas.SetLeft(VerticalLeftLine, left);
				Canvas.SetTop(VerticalLeftLine, top - ReferenceLineExtendLength);
				CurrentCanvas.Children.Add(VerticalLeftLine);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("显示左垂直参考线失败", exception);
		}
	}

	private void ShowVerticalRightReferenceLine(double left, double top, double height)
	{
		try
		{
			if (CurrentCanvas != null)
			{
				VerticalRightLine = CreateReferenceLine();
				VerticalRightLine.Width = 2.0;
				height += ReferenceLineExtendLength * 2.0;
				VerticalRightLine.Y2 = height;
				VerticalRightLine.Height = height;
				Canvas.SetLeft(VerticalRightLine, left);
				Canvas.SetTop(VerticalRightLine, top - ReferenceLineExtendLength);
				CurrentCanvas.Children.Add(VerticalRightLine);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("显示左垂直参考线失败", exception);
		}
	}

	private void ShowHorizontalTopReferenceLine(double left, double top, double width)
	{
		try
		{
			if (CurrentCanvas != null)
			{
				HorizontalTopLine = CreateReferenceLine();
				HorizontalTopLine.Height = 2.0;
				width += ReferenceLineExtendLength * 2.0;
				HorizontalTopLine.X2 = width;
				HorizontalTopLine.Width = width;
				Canvas.SetLeft(HorizontalTopLine, left - ReferenceLineExtendLength);
				Canvas.SetTop(HorizontalTopLine, top);
				CurrentCanvas.Children.Add(HorizontalTopLine);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("显示上水平参考线失败", exception);
		}
	}

	private void ShowHorizontalBottomReferenceLine(double left, double top, double width)
	{
		try
		{
			if (CurrentCanvas != null)
			{
				HorizontalBottomLine = CreateReferenceLine();
				HorizontalBottomLine.Height = 2.0;
				width += ReferenceLineExtendLength * 2.0;
				HorizontalBottomLine.X2 = width;
				HorizontalBottomLine.Width = width;
				Canvas.SetLeft(HorizontalBottomLine, left - ReferenceLineExtendLength);
				Canvas.SetTop(HorizontalBottomLine, top);
				CurrentCanvas.Children.Add(HorizontalBottomLine);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("显示下水平参考线失败", exception);
		}
	}

	private void RemoveReferenceLine(Line argLine)
	{
		try
		{
			if (CurrentCanvas != null && argLine != null)
			{
				CurrentCanvas.Children.Remove(argLine);
				argLine = null;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("隐藏参考线失败", exception);
		}
	}

	private void RemoveReferenceLines()
	{
		try
		{
			if (CurrentCanvas != null)
			{
				RemoveReferenceLine(VerticalLeftLine);
				RemoveReferenceLine(HorizontalTopLine);
				RemoveReferenceLine(VerticalRightLine);
				RemoveReferenceLine(HorizontalBottomLine);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("隐藏所有参考线失败", exception);
		}
	}

	private List<ContentControl> GetContentControl(List<string> argList)
	{
		List<ContentControl> list = new List<ContentControl>();
		if (argList != null && CurrentCanvas != null)
		{
			foreach (object child in CurrentCanvas.Children)
			{
				if (child is ContentControl)
				{
					ContentControl contentControl = child as ContentControl;
					string contentControlName = GetContentControlName(contentControl);
					if (argList.Contains(contentControlName))
					{
						list.Add(contentControl);
					}
				}
			}
		}
		return list;
	}

	private List<string> GetSelectControlGroupListName()
	{
		List<string> list = new List<string>();
		if (SelectControlGroupList != null)
		{
			foreach (ControlGroupItem selectControlGroup in SelectControlGroupList)
			{
				list.AddRange(selectControlGroup.ElementNameList);
			}
		}
		return list;
	}

	private List<string> GetContentControlListName()
	{
		List<string> result = new List<string>();
		if (ContentControlList != null)
		{
			return GetContentControlListName(ContentControlList);
		}
		return result;
	}

	private List<string> GetContentControlListName(List<ContentControl> argList)
	{
		List<string> list = new List<string>();
		if (argList != null)
		{
			foreach (ContentControl arg in argList)
			{
				string contentControlName = GetContentControlName(arg);
				list.Add(contentControlName);
			}
		}
		return list;
	}

	public string GetContentControlName(ContentControl argContentControl)
	{
		try
		{
			if (argContentControl != null)
			{
				object content = argContentControl.Content;
				if (content != null)
				{
					Grid grid = (Grid)content;
					if (grid != null)
					{
						return ((FrameworkElement)grid.Children[0]).Name;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private FrameworkElement GetContentControlFrameworkElement(ContentControl argContentControl)
	{
		try
		{
			if (argContentControl != null)
			{
				object content = argContentControl.Content;
				if (content != null)
				{
					Grid grid = (Grid)content;
					if (grid != null)
					{
						return (FrameworkElement)grid.Children[0];
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void ShowReferenceLine(FrameworkElement argEle)
	{
		if (argEle == null || ContentControlList.Count <= 0)
		{
			return;
		}
		RemoveReferenceLines();
		List<string> removeList = GetContentControlListName();
		IEnumerable<ElementLocation> source = ElementLocationList.Where((ElementLocation l) => !removeList.Contains(l.ElementName));
		double left = Canvas.GetLeft(argEle);
		double top = Canvas.GetTop(argEle);
		double value = left + argEle.Width;
		double value2 = top + argEle.Height;
		double x1 = Math.Round(left, 0);
		double y1 = Math.Round(top, 0);
		double x2 = Math.Round(value, 0);
		double y2 = Math.Round(value2, 0);
		List<ElementLocation> list = source.Where((ElementLocation l) => l.Value == x1 && (l.LineType == LineType.VerticalLeft || l.LineType == LineType.VerticalRight)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num = list.Min((ElementLocation l) => l.StartValue);
			if (y1 < num)
			{
				num = y1;
			}
			double num2 = list.Max((ElementLocation l) => l.EndValue);
			if (y2 > num2)
			{
				num2 = y2;
			}
			ShowVerticalLeftReferenceLine(height: Math.Abs(num - num2), left: x1, top: num);
		}
		list = source.Where((ElementLocation l) => l.Value == x2 && (l.LineType == LineType.VerticalLeft || l.LineType == LineType.VerticalRight)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num3 = list.Min((ElementLocation l) => l.StartValue);
			if (y1 < num3)
			{
				num3 = y1;
			}
			double num4 = list.Max((ElementLocation l) => l.EndValue);
			if (y2 > num4)
			{
				num4 = y2;
			}
			ShowVerticalRightReferenceLine(height: Math.Abs(num3 - num4), left: x2, top: num3);
		}
		list = source.Where((ElementLocation l) => l.Value == y1 && (l.LineType == LineType.HorizontalTop || l.LineType == LineType.HorizontalBottom)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num5 = list.Min((ElementLocation l) => l.StartValue);
			if (x1 < num5)
			{
				num5 = x1;
			}
			double num6 = list.Max((ElementLocation l) => l.EndValue);
			if (x2 > num6)
			{
				num6 = x2;
			}
			ShowHorizontalTopReferenceLine(width: Math.Abs(num5 - num6), left: num5, top: y1);
		}
		list = source.Where((ElementLocation l) => l.Value == y2 && (l.LineType == LineType.HorizontalTop || l.LineType == LineType.HorizontalBottom)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num7 = list.Min((ElementLocation l) => l.StartValue);
			if (x1 < num7)
			{
				num7 = x1;
			}
			double num8 = list.Max((ElementLocation l) => l.EndValue);
			if (x2 > num8)
			{
				num8 = x2;
			}
			double width = Math.Abs(num7 - num8);
			ShowHorizontalBottomReferenceLine(num7, y2, width);
		}
	}

	private void ShowReferenceLine()
	{
		if (ContentControlList.Count <= 0)
		{
			return;
		}
		RemoveReferenceLines();
		List<string> removeList = GetContentControlListName();
		IEnumerable<ElementLocation> source = ElementLocationList.Where((ElementLocation l) => !removeList.Contains(l.ElementName));
		double x1 = Math.Round(SelectAllRectangleLeft, 0);
		double y1 = Math.Round(SelectAllRectangleTop, 0);
		double x2 = Math.Round(SelectAllRectangleRight, 0);
		double y2 = Math.Round(SelectAllRectangleBottom, 0);
		List<ElementLocation> list = source.Where((ElementLocation l) => l.Value == x1 && (l.LineType == LineType.VerticalLeft || l.LineType == LineType.VerticalRight)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num = list.Min((ElementLocation l) => l.StartValue);
			if (y1 < num)
			{
				num = y1;
			}
			double num2 = list.Max((ElementLocation l) => l.EndValue);
			if (y2 > num2)
			{
				num2 = y2;
			}
			ShowVerticalLeftReferenceLine(height: Math.Abs(num - num2), left: x1, top: num);
		}
		list = source.Where((ElementLocation l) => l.Value == x2 && (l.LineType == LineType.VerticalLeft || l.LineType == LineType.VerticalRight)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num3 = list.Min((ElementLocation l) => l.StartValue);
			if (y1 < num3)
			{
				num3 = y1;
			}
			double num4 = list.Max((ElementLocation l) => l.EndValue);
			if (y2 > num4)
			{
				num4 = y2;
			}
			ShowVerticalRightReferenceLine(height: Math.Abs(num3 - num4), left: x2, top: num3);
		}
		list = source.Where((ElementLocation l) => l.Value == y1 && (l.LineType == LineType.HorizontalTop || l.LineType == LineType.HorizontalBottom)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num5 = list.Min((ElementLocation l) => l.StartValue);
			if (x1 < num5)
			{
				num5 = x1;
			}
			double num6 = list.Max((ElementLocation l) => l.EndValue);
			if (x2 > num6)
			{
				num6 = x2;
			}
			ShowHorizontalTopReferenceLine(width: Math.Abs(num5 - num6), left: num5, top: y1);
		}
		list = source.Where((ElementLocation l) => l.Value == y2 && (l.LineType == LineType.HorizontalTop || l.LineType == LineType.HorizontalBottom)).ToList();
		if (list != null && list.Count() > 0)
		{
			double num7 = list.Min((ElementLocation l) => l.StartValue);
			if (x1 < num7)
			{
				num7 = x1;
			}
			double num8 = list.Max((ElementLocation l) => l.EndValue);
			if (x2 > num8)
			{
				num8 = x2;
			}
			double width = Math.Abs(num7 - num8);
			ShowHorizontalBottomReferenceLine(num7, y2, width);
		}
	}

	public void CalculateLayer()
	{
		string[] source = new string[6] { "PieChart", "DashBoardChart", "LineChart", "BarChart", "LineBarChart", "ScatterPlotChart" };
		List<UIElement> list = new List<UIElement>();
		List<UIElement> list2 = new List<UIElement>();
		List<int> list3 = new List<int>();
		foreach (UIElement child in CurrentCanvas.Children)
		{
			if (!(child is ContentControl))
			{
				continue;
			}
			ContentControl contentControl = child as ContentControl;
			GetContentControlName(contentControl);
			object content = contentControl.Content;
			if (content == null)
			{
				continue;
			}
			Grid grid = (Grid)content;
			if (grid == null)
			{
				continue;
			}
			FrameworkElement frameworkElement = (FrameworkElement)grid.Children[0];
			string name = frameworkElement.GetType().Name;
			Console.WriteLine(frameworkElement.Name);
			contentControl.TranslatePoint(default, CurrentCanvas);
			int zIndex = Panel.GetZIndex(child);
			if (!source.Contains(name))
			{
				continue;
			}
			int num = 0;
			if (list3.Contains(Panel.GetZIndex(child)))
			{
				num = 1;
			}
			if (num == 0)
			{
				foreach (UIElement uIElement3 in UIElementList)
				{
					if (Panel.GetZIndex(child) >= Panel.GetZIndex(uIElement3))
					{
						continue;
					}
					list.Clear();
					foreach (UIElement uIElement4 in UIElementList)
					{
						if (Panel.GetZIndex(child) == Panel.GetZIndex(uIElement4) && child != uIElement4)
						{
							if (!list.Contains(child))
							{
								list.Add(child);
							}
							list.Add(uIElement4);
						}
					}
					if (list.Count == 0)
					{
						list.Add(child);
					}
					List<UIElement> list4 = new List<UIElement>();
					foreach (UIElement child2 in CurrentCanvas.Children)
					{
						if (Panel.GetZIndex(child) < Panel.GetZIndex(child2) && Panel.GetZIndex(child2) < Panel.GetZIndex(uIElement3))
						{
							list4.Add(child2);
						}
					}
					list2.Clear();
					foreach (UIElement uIElement5 in UIElementList)
					{
						if (Panel.GetZIndex(uIElement3) == Panel.GetZIndex(uIElement5) && uIElement3 != uIElement5)
						{
							if (!list2.Contains(uIElement3))
							{
								list2.Add(uIElement3);
							}
							list2.Add(uIElement5);
						}
					}
					if (list2.Count == 0)
					{
						list2.Add(uIElement3);
					}
					int num2 = CombineLayer(list, list4, list2);
					if (Panel.GetZIndex(child) == num2)
					{
						foreach (UIElement item in list2)
						{
							SetZIndex(item, num2);
						}
					}
					else
					{
						if (Panel.GetZIndex(uIElement3) != num2)
						{
							continue;
						}
						foreach (UIElement item2 in list)
						{
							SetZIndex(item2, num2);
						}
					}
				}
			}
			list3.Add(zIndex);
		}
	}

	public void GetChartList()
	{
		UIElementList.Clear();
		string[] source = new string[6] { "PieChart", "DashBoardChart", "LineChart", "BarChart", "LineBarChart", "ScatterPlotChart" };
		foreach (UIElement child in CurrentCanvas.Children)
		{
			if (!(child is ContentControl))
			{
				continue;
			}
			ContentControl contentControl = child as ContentControl;
			GetContentControlName(contentControl);
			object content = contentControl.Content;
			if (content == null)
			{
				continue;
			}
			Grid grid = (Grid)content;
			if (grid != null)
			{
				string name = ((FrameworkElement)grid.Children[0]).GetType().Name;
				if (source.Contains(name))
				{
					UIElementList.Add(child);
				}
			}
		}
	}

	public int CombineLayer(List<UIElement> GoalElementList, List<UIElement> ElementList, List<UIElement> UCombineElementList)
	{
		int result = 99999;
		if (ElementList.Count == 0)
		{
			int num = 0;
			List<PanelPosition> list = new List<PanelPosition>();
			foreach (UIElement GoalElement in GoalElementList)
			{
				ContentControl contentControl = GoalElement as ContentControl;
				System.Windows.Point point = contentControl.TranslatePoint(default, CurrentCanvas);
				PanelPosition panelPosition = new PanelPosition();
				panelPosition.leftx = point.X;
				panelPosition.lefty = point.Y;
				panelPosition.rightx = point.X + contentControl.Width;
				panelPosition.righty = point.Y + contentControl.Height;
				list.Add(panelPosition);
			}
			List<PanelPosition> list2 = new List<PanelPosition>();
			foreach (UIElement UCombineElement in UCombineElementList)
			{
				ContentControl contentControl2 = UCombineElement as ContentControl;
				System.Windows.Point point2 = contentControl2.TranslatePoint(default, CurrentCanvas);
				PanelPosition panelPosition2 = new PanelPosition();
				panelPosition2.leftx = point2.X;
				panelPosition2.lefty = point2.Y;
				panelPosition2.rightx = point2.X + contentControl2.Width;
				panelPosition2.righty = point2.Y + contentControl2.Height;
				list2.Add(panelPosition2);
			}
			foreach (PanelPosition item in list)
			{
				foreach (PanelPosition item2 in list2)
				{
					if (PointPostation(item, item2) == 1)
					{
						num = 1;
						break;
					}
				}
			}
			if (num != 1)
			{
				result = Panel.GetZIndex(GoalElementList[0]);
			}
			return result;
		}
		if (ElementList.Count > 0)
		{
			List<PanelPosition> list3 = new List<PanelPosition>();
			foreach (UIElement GoalElement2 in GoalElementList)
			{
				ContentControl contentControl3 = GoalElement2 as ContentControl;
				System.Windows.Point point3 = contentControl3.TranslatePoint(default, CurrentCanvas);
				PanelPosition panelPosition3 = new PanelPosition();
				panelPosition3.leftx = point3.X;
				panelPosition3.lefty = point3.Y;
				panelPosition3.rightx = point3.X + contentControl3.Width;
				panelPosition3.righty = point3.Y + contentControl3.Height;
				list3.Add(panelPosition3);
			}
			List<PanelPosition> list4 = new List<PanelPosition>();
			foreach (UIElement UCombineElement2 in UCombineElementList)
			{
				ContentControl contentControl4 = UCombineElement2 as ContentControl;
				System.Windows.Point point4 = contentControl4.TranslatePoint(default, CurrentCanvas);
				PanelPosition panelPosition4 = new PanelPosition();
				panelPosition4.leftx = point4.X;
				panelPosition4.lefty = point4.Y;
				panelPosition4.rightx = point4.X + contentControl4.Width;
				panelPosition4.righty = point4.Y + contentControl4.Height;
				list4.Add(panelPosition4);
			}
			int num2 = 0;
			for (int i = 0; i < ElementList.Count; i++)
			{
				ContentControl contentControl5 = ElementList[i] as ContentControl;
				System.Windows.Point point5 = contentControl5.TranslatePoint(default, CurrentCanvas);
				PanelPosition panelPosition5 = new PanelPosition();
				panelPosition5.leftx = point5.X;
				panelPosition5.lefty = point5.Y;
				panelPosition5.rightx = point5.X + contentControl5.Width;
				panelPosition5.righty = point5.Y + contentControl5.Height;
				if (num2 == 1)
				{
					continue;
				}
				foreach (PanelPosition item3 in list3)
				{
					num2 = PointPostation(item3, panelPosition5);
					if (num2 == 1)
					{
						break;
					}
				}
			}
			if (num2 == 0)
			{
				return Panel.GetZIndex(UCombineElementList[0]);
			}
			List<int> list5 = new List<int>();
			for (int j = 0; j < ElementList.Count; j++)
			{
				ContentControl contentControl6 = ElementList[j] as ContentControl;
				System.Windows.Point point6 = contentControl6.TranslatePoint(default, CurrentCanvas);
				PanelPosition panelPosition6 = new PanelPosition();
				panelPosition6.leftx = point6.X;
				panelPosition6.lefty = point6.Y;
				panelPosition6.rightx = point6.X + contentControl6.Width;
				panelPosition6.righty = point6.Y + contentControl6.Height;
				int num3 = 0;
				int num4 = 0;
				foreach (PanelPosition item4 in list3)
				{
					num3 = PointPostation(item4, panelPosition6);
					if (num3 == 1)
					{
						break;
					}
				}
				switch (num3)
				{
				case 0:
					foreach (PanelPosition item5 in list4)
					{
						num4 = PointPostation(item5, panelPosition6);
						if (num4 == 1)
						{
							break;
						}
					}
					if (num4 == 1)
					{
						list5.Add(1);
					}
					else
					{
						list5.Add(0);
					}
					break;
				case 1:
					foreach (PanelPosition item6 in list4)
					{
						num4 = PointPostation(item6, panelPosition6);
						if (num4 == 1)
						{
							break;
						}
					}
					if (num4 == 1)
					{
						list5.Add(3);
					}
					else
					{
						list5.Add(2);
					}
					break;
				}
			}
			if (list5.Contains(3))
			{
				return result;
			}
			if (list5.Contains(1) && list5.Contains(2))
			{
				return result;
			}
			if (list5.Contains(2))
			{
				return Panel.GetZIndex(GoalElementList[0]);
			}
			if (list5.Contains(1))
			{
				return Panel.GetZIndex(UCombineElementList[0]);
			}
		}
		return result;
	}

	public int PointPostation(PanelPosition pos1, PanelPosition pos2)
	{
		int result = 0;
		double num = Math.Abs((pos1.leftx + pos1.rightx) / 2.0 - (pos2.leftx + pos2.rightx) / 2.0);
		double num2 = Math.Abs((pos1.lefty + pos1.righty) / 2.0 - (pos2.lefty + pos2.righty) / 2.0);
		double num3 = Math.Abs(pos1.leftx - pos1.rightx);
		double num4 = Math.Abs(pos2.leftx - pos2.rightx);
		double num5 = Math.Abs(pos1.lefty - pos1.righty);
		double num6 = Math.Abs(pos2.lefty - pos2.righty);
		if (num <= (num3 + num4) / 2.0 && num2 <= (num5 + num6) / 2.0)
		{
			result = 1;
		}
		return result;
	}

	public void CalculateLayerReport()
	{
		string[] source = new string[1] { "ParameterReport" };
		List<UIElement> list = new List<UIElement>();
		List<UIElement> list2 = new List<UIElement>();
		List<int> list3 = new List<int>();
		foreach (UIElement child in CurrentCanvas.Children)
		{
			if (!(child is ContentControl))
			{
				continue;
			}
			ContentControl contentControl = child as ContentControl;
			GetContentControlName(contentControl);
			object content = contentControl.Content;
			if (content == null)
			{
				continue;
			}
			Grid grid = (Grid)content;
			if (grid == null)
			{
				continue;
			}
			FrameworkElement frameworkElement = (FrameworkElement)grid.Children[0];
			string name = frameworkElement.GetType().Name;
			Console.WriteLine(frameworkElement.Name);
			contentControl.TranslatePoint(default, CurrentCanvas);
			int zIndex = Panel.GetZIndex(child);
			if (!source.Contains(name))
			{
				continue;
			}
			int num = 0;
			if (list3.Contains(Panel.GetZIndex(child)))
			{
				num = 1;
			}
			if (num == 0)
			{
				foreach (UIElement uIElement3 in UIElementList)
				{
					if (Panel.GetZIndex(child) >= Panel.GetZIndex(uIElement3))
					{
						continue;
					}
					list.Clear();
					foreach (UIElement uIElement4 in UIElementList)
					{
						if (Panel.GetZIndex(child) == Panel.GetZIndex(uIElement4) && child != uIElement4)
						{
							if (!list.Contains(child))
							{
								list.Add(child);
							}
							list.Add(uIElement4);
						}
					}
					if (list.Count == 0)
					{
						list.Add(child);
					}
					List<UIElement> list4 = new List<UIElement>();
					foreach (UIElement child2 in CurrentCanvas.Children)
					{
						if (Panel.GetZIndex(child) < Panel.GetZIndex(child2) && Panel.GetZIndex(child2) < Panel.GetZIndex(uIElement3))
						{
							list4.Add(child2);
						}
					}
					list2.Clear();
					foreach (UIElement uIElement5 in UIElementList)
					{
						if (Panel.GetZIndex(uIElement3) == Panel.GetZIndex(uIElement5) && uIElement3 != uIElement5)
						{
							if (!list2.Contains(uIElement3))
							{
								list2.Add(uIElement3);
							}
							list2.Add(uIElement5);
						}
					}
					if (list2.Count == 0)
					{
						list2.Add(uIElement3);
					}
					int num2 = CombineLayer(list, list4, list2);
					if (Panel.GetZIndex(child) == num2)
					{
						foreach (UIElement item in list2)
						{
							SetZIndex(item, num2);
						}
					}
					else
					{
						if (Panel.GetZIndex(uIElement3) != num2)
						{
							continue;
						}
						foreach (UIElement item2 in list)
						{
							SetZIndex(item2, num2);
						}
					}
				}
			}
			list3.Add(zIndex);
		}
	}

	public void GetChartListReport()
	{
		UIElementList.Clear();
		string[] source = new string[1] { "ParameterReport" };
		foreach (UIElement child in CurrentCanvas.Children)
		{
			if (!(child is ContentControl))
			{
				continue;
			}
			ContentControl contentControl = child as ContentControl;
			GetContentControlName(contentControl);
			object content = contentControl.Content;
			if (content == null)
			{
				continue;
			}
			Grid grid = (Grid)content;
			if (grid != null)
			{
				string name = ((FrameworkElement)grid.Children[0]).GetType().Name;
				if (source.Contains(name))
				{
					UIElementList.Add(child);
				}
			}
		}
	}

	public void BubbleSort()
	{
		for (int i = 0; i < ContentControlList.Count; i++)
		{
			bool flag = false;
			for (int num = ContentControlList.Count - 2; num >= i; num--)
			{
				if (Canvas.GetLeft(ContentControlList[num + 1]) < Canvas.GetLeft(ContentControlList[num]))
				{
					ContentControl value = ContentControlList[num + 1];
					ContentControlList[num + 1] = ContentControlList[num];
					ContentControlList[num] = value;
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
	}

	public void AddLine(Line p)
	{
		CurrentCanvas.Children.Add(p);
	}

	public void DeleteLine(Line p)
	{
		CurrentCanvas.Children.Remove(p);
	}
}
