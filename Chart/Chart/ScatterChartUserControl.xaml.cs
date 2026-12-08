using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using CefSharp;
using CefSharp.Wpf;
using Newtonsoft.Json;

namespace Chart;

public partial class ScatterChartUserControl : UserControl, IDisposable, IComponentConnector
{
	public class CallbackObjectForJs
	{
		public Action action;

		public CallbackObjectForJs(Action argAction)
		{
			action = argAction;
		}

		public void getChartData(IJavascriptCallback success)
		{
			if (action != null)
			{
				action();
			}
		}
	}

	public static readonly DependencyProperty ValProperty = DependencyProperty.Register("Val", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(ValPropertyChanged));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(TitlePropertyChanged));

	public static readonly DependencyProperty TitlePositionProperty = DependencyProperty.Register("TitlePosition", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(TitlePositionPropertyChanged));

	public static readonly DependencyProperty TitleFontColorProperty = DependencyProperty.Register("TitleFontColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(TitleFontColorPropertyChanged));

	public static readonly DependencyProperty TitleFontSizeProperty = DependencyProperty.Register("TitleFontSize", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(TitleFontSizePropertyChanged));

	public static readonly DependencyProperty OrientProperty = DependencyProperty.Register("Orient", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(OrientPropertyChanged));

	public static readonly DependencyProperty LegendLeftProperty = DependencyProperty.Register("LegendLeft", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LegendLeftPropertyChanged));

	public static readonly DependencyProperty LegendTopProperty = DependencyProperty.Register("LegendTop", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LegendTopPropertyChanged));

	public static readonly DependencyProperty LegendRightProperty = DependencyProperty.Register("LegendRight", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LegendRightPropertyChanged));

	public static readonly DependencyProperty LegendBottomProperty = DependencyProperty.Register("LegendBottom", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LegendBottomPropertyChanged));

	public static readonly DependencyProperty LabelfontSizeProperty = DependencyProperty.Register("LabelfontSize", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LabelfontSizePropertyChanged));

	public static readonly DependencyProperty LabelShowProperty = DependencyProperty.Register("LabelShow", typeof(bool), typeof(ScatterChartUserControl), new PropertyMetadata(LabelShowPropertyChanged));

	public static readonly DependencyProperty LabelFormatterProperty = DependencyProperty.Register("LabelFormatter", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LabelFormatterPropertyChanged));

	public static readonly DependencyProperty ToolTipmProperty = DependencyProperty.Register("ToolTipm", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(ToolTipmPropertyChanged));

	public static readonly DependencyProperty ToolTipShowProperty = DependencyProperty.Register("ToolTipShow", typeof(bool), typeof(ScatterChartUserControl), new PropertyMetadata(ToolTipShowPropertyChanged));

	public static readonly DependencyProperty MinProperty = DependencyProperty.Register("Min", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(MinPropertyChanged));

	public static readonly DependencyProperty MaxProperty = DependencyProperty.Register("Max", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(MaxPropertyChanged));

	public static readonly DependencyProperty YNameProperty = DependencyProperty.Register("YName", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YNamePropertyChanged));

	public static readonly DependencyProperty YSplitNumberProperty = DependencyProperty.Register("YSplitNumber", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YSplitNumberPropertyChanged));

	public static readonly DependencyProperty YNameLocationProperty = DependencyProperty.Register("YNameLocation", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YNameLocationPropertyChanged));

	public static readonly DependencyProperty YNameTextStylecolorProperty = DependencyProperty.Register("YNameTextStylecolor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YNameTextStylecolorPropertyChanged));

	public static readonly DependencyProperty YNameTextStylefontSizeProperty = DependencyProperty.Register("YNameTextStylefontSize", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YNameTextStylefontSizePropertyChanged));

	public static readonly DependencyProperty LineStyleColorProperty = DependencyProperty.Register("LineStyleColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LineStyleColorPropertyChanged));

	public static readonly DependencyProperty LineStyleTypeProperty = DependencyProperty.Register("LineStyleType", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LineStyleTypePropertyChanged));

	public static readonly DependencyProperty LineNameProperty = DependencyProperty.Register("LineName", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(LineNamePropertyChanged));

	public static readonly DependencyProperty XDataProperty = DependencyProperty.Register("XData", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(XDataPropertyChanged));

	public static readonly DependencyProperty YIdProperty = DependencyProperty.Register("YId", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YIdPropertyChanged));

	public static readonly DependencyProperty AddNewProperty = DependencyProperty.Register("AddNew", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(AddNewPropertyChanged));

	public static readonly DependencyProperty ThemeItemProperty = DependencyProperty.Register("ThemeItem", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(ThemeItemPropertyChanged));

	public static readonly DependencyProperty PageWidthProperty = DependencyProperty.Register("PageWidth", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(PageWidthPropertyChanged));

	public static readonly DependencyProperty PageHeightProperty = DependencyProperty.Register("PageHeight", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(PageHeightPropertyChanged));

	public static readonly DependencyProperty LegendShowProperty = DependencyProperty.Register("LegendShow", typeof(bool), typeof(ScatterChartUserControl), new PropertyMetadata(LegendShowPropertyChanged));

	public static readonly DependencyProperty BackGroundColorProperty = DependencyProperty.Register("BackGroundColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(BackGroundColorPropertyChanged));

	public static readonly DependencyProperty XSplitLineShowProperty = DependencyProperty.Register("XSplitLineShow", typeof(bool), typeof(ScatterChartUserControl), new PropertyMetadata(XSplitLineShowPropertyChanged));

	public static readonly DependencyProperty XSplitLineColorProperty = DependencyProperty.Register("XSplitLineColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(XSplitLineColorPropertyChanged));

	public static readonly DependencyProperty YSplitLineShowProperty = DependencyProperty.Register("YSplitLineShow", typeof(bool), typeof(ScatterChartUserControl), new PropertyMetadata(YSplitLineShowPropertyChanged));

	public static readonly DependencyProperty YSplitLineColorProperty = DependencyProperty.Register("YSplitLineColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YSplitLineColorPropertyChanged));

	public static readonly DependencyProperty AxisPointerLineColorProperty = DependencyProperty.Register("AxisPointerLineColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(AxisPointerLineColorPropertyChanged));

	public static readonly DependencyProperty AxisPointerLineTypeProperty = DependencyProperty.Register("AxisPointerLineType", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(AxisPointerLineTypePropertyChanged));

	public static readonly DependencyProperty YAxisProperty = DependencyProperty.Register("YAxis", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YAxisPropertyChanged));

	public static readonly DependencyProperty XAxisTextFontProperty = DependencyProperty.Register("XAxisTextFont", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(XAxisTextFontPropertyChanged));

	public static readonly DependencyProperty XAxisTextColorProperty = DependencyProperty.Register("XAxisTextColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(XAxisTextColorPropertyChanged));

	public static readonly DependencyProperty XAxisTextFontSizeProperty = DependencyProperty.Register("XAxisTextFontSize", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(XAxisTextFontSizePropertyChanged));

	public static readonly DependencyProperty XAxisTextFontWidghtProperty = DependencyProperty.Register("XAxisTextFontWidght", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(XAxisTextFontWidghtPropertyChanged));

	public static readonly DependencyProperty XAxisTextFontRotateProperty = DependencyProperty.Register("XAxisTextFontRotate", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(XAxisTextFontRotatePropertyChanged));

	public static readonly DependencyProperty YAxisTextFontProperty = DependencyProperty.Register("YAxisTextFont", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YAxisTextFontPropertyChanged));

	public static readonly DependencyProperty YAxisTextColorProperty = DependencyProperty.Register("YAxisTextColor", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YAxisTextColorPropertyChanged));

	public static readonly DependencyProperty YAxisTextFontSizeProperty = DependencyProperty.Register("YAxisTextFontSize", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YAxisTextFontSizePropertyChanged));

	public static readonly DependencyProperty YAxisTextFontWidghtProperty = DependencyProperty.Register("YAxisTextFontWidght", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YAxisTextFontWidghtPropertyChanged));

	public static readonly DependencyProperty YAxisTextFontRotateProperty = DependencyProperty.Register("YAxisTextFontRotate", typeof(string), typeof(ScatterChartUserControl), new PropertyMetadata(YAxisTextFontRotatePropertyChanged));

	private bool IsChartInitialized;

	private bool IsUCLoaded;

	private object obj = new object();

	public string ChartOption = "";

	[Browsable(true)]
	[Category("Appearance")]
	[Description("仪表盘值")]
	public string Val
	{
		get
		{
			return (string)GetValue(ValProperty);
		}
		set
		{
			SetValue(ValProperty, value);
			SetVal(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("标题")]
	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
			SetTitle(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("标题位置")]
	public string TitlePosition
	{
		get
		{
			return (string)GetValue(TitlePositionProperty);
		}
		set
		{
			SetValue(TitlePositionProperty, value);
			SetTitlePosition(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("标题颜色")]
	public string TitleFontColor
	{
		get
		{
			return (string)GetValue(TitleFontColorProperty);
		}
		set
		{
			SetValue(TitleFontColorProperty, value);
			setTitleFontColor(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("标题字号")]
	public string TitleFontSize
	{
		get
		{
			return (string)GetValue(TitleFontSizeProperty);
		}
		set
		{
			SetValue(TitleFontSizeProperty, value);
			setTitleFontSize(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("图例方向")]
	public string Orient
	{
		get
		{
			return (string)GetValue(OrientProperty);
		}
		set
		{
			SetValue(OrientProperty, value);
			SetLegendorient(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("单位")]
	public string LegendLeft
	{
		get
		{
			return (string)GetValue(LegendLeftProperty);
		}
		set
		{
			SetValue(LegendLeftProperty, value);
			SetLegendLeft(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("单位")]
	public string LegendTop
	{
		get
		{
			return (string)GetValue(LegendTopProperty);
		}
		set
		{
			SetValue(LegendTopProperty, value);
			SetLegendTop(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("单位")]
	public string LegendRight
	{
		get
		{
			return (string)GetValue(LegendRightProperty);
		}
		set
		{
			SetValue(LegendRightProperty, value);
			SetLegendRight(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("单位")]
	public string LegendBottom
	{
		get
		{
			return (string)GetValue(LegendBottomProperty);
		}
		set
		{
			SetValue(LegendBottomProperty, value);
			SetLegendBottom(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("最大值")]
	public string LabelfontSize
	{
		get
		{
			return (string)GetValue(LabelfontSizeProperty);
		}
		set
		{
			SetValue(LabelfontSizeProperty, value);
			SetLabelfontSize(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("刻度数")]
	public bool LabelShow
	{
		get
		{
			return (bool)GetValue(LabelShowProperty);
		}
		set
		{
			SetValue(LabelShowProperty, value);
			SetLabelShow(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("气泡提示")]
	public string LabelFormatter
	{
		get
		{
			return (string)GetValue(LabelFormatterProperty);
		}
		set
		{
			SetValue(LabelFormatterProperty, value);
			SetLabelFormatter(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("数值描述")]
	public string ToolTipm
	{
		get
		{
			return (string)GetValue(ToolTipmProperty);
		}
		set
		{
			SetValue(ToolTipmProperty, value);
			SetToolTip(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public bool ToolTipShow
	{
		get
		{
			return (bool)GetValue(ToolTipShowProperty);
		}
		set
		{
			SetValue(ToolTipShowProperty, value);
			SetToolTipShow(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("气泡提示")]
	public string Min
	{
		get
		{
			return (string)GetValue(MinProperty);
		}
		set
		{
			SetValue(MinProperty, value);
			SetYmin(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("数值描述")]
	public string Max
	{
		get
		{
			return (string)GetValue(MaxProperty);
		}
		set
		{
			SetValue(MaxProperty, value);
			SetYmax(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YName
	{
		get
		{
			return (string)GetValue(YNameProperty);
		}
		set
		{
			SetValue(YNameProperty, value);
			SetYname(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YSplitNumber
	{
		get
		{
			return (string)GetValue(YSplitNumberProperty);
		}
		set
		{
			SetValue(YSplitNumberProperty, value);
			SetYsplitNumber(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YNameLocation
	{
		get
		{
			return (string)GetValue(YNameLocationProperty);
		}
		set
		{
			SetValue(YNameLocationProperty, value);
			SetYnameLocation(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YNameTextStylecolor
	{
		get
		{
			return (string)GetValue(YNameTextStylecolorProperty);
		}
		set
		{
			SetValue(YNameTextStylecolorProperty, value);
			SetYnameTextStylecolor(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YNameTextStylefontSize
	{
		get
		{
			return (string)GetValue(YNameTextStylefontSizeProperty);
		}
		set
		{
			SetValue(YNameTextStylefontSizeProperty, value);
			SetYnameTextStylefontSize(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string LineStyleColor
	{
		get
		{
			return (string)GetValue(LineStyleColorProperty);
		}
		set
		{
			SetValue(LineStyleColorProperty, value);
			SetLineStyleColor(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string LineStyleType
	{
		get
		{
			return (string)GetValue(LineStyleTypeProperty);
		}
		set
		{
			SetValue(LineStyleTypeProperty, value);
			SetLineStyleType(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string LineName
	{
		get
		{
			return (string)GetValue(LineNameProperty);
		}
		set
		{
			SetValue(LineNameProperty, value);
			SetLineName(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string XData
	{
		get
		{
			return (string)GetValue(XDataProperty);
		}
		set
		{
			SetValue(XDataProperty, value);
			SetXAxis(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YId
	{
		get
		{
			return (string)GetValue(YIdProperty);
		}
		set
		{
			SetValue(YIdProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string AddNew
	{
		get
		{
			return (string)GetValue(AddNewProperty);
		}
		set
		{
			SetValue(AddNewProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string ThemeItem
	{
		get
		{
			return (string)GetValue(ThemeItemProperty);
		}
		set
		{
			SetValue(ThemeItemProperty, value);
			ChangeTheme(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string PageWidth
	{
		get
		{
			return (string)GetValue(PageWidthProperty);
		}
		set
		{
			SetValue(PageWidthProperty, value);
			SetPageWidth(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string PageHeight
	{
		get
		{
			return (string)GetValue(PageHeightProperty);
		}
		set
		{
			SetValue(PageHeightProperty, value);
			SetPageHeight(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public bool LegendShow
	{
		get
		{
			return (bool)GetValue(LegendShowProperty);
		}
		set
		{
			SetValue(LegendShowProperty, value);
			SetLegendShow(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string BackGroundColor
	{
		get
		{
			return (string)GetValue(BackGroundColorProperty);
		}
		set
		{
			SetValue(BackGroundColorProperty, value);
			SetBackGroundColor(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public bool XSplitLineShow
	{
		get
		{
			return (bool)GetValue(XSplitLineShowProperty);
		}
		set
		{
			SetValue(XSplitLineShowProperty, value);
			SetXSplitLineShow(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string XSplitLineColor
	{
		get
		{
			return (string)GetValue(XSplitLineColorProperty);
		}
		set
		{
			SetValue(XSplitLineColorProperty, value);
			SetXSplitLineColor(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public bool YSplitLineShow
	{
		get
		{
			return (bool)GetValue(YSplitLineShowProperty);
		}
		set
		{
			SetValue(YSplitLineShowProperty, value);
			SetYSplitLineShow(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YSplitLineColor
	{
		get
		{
			return (string)GetValue(YSplitLineColorProperty);
		}
		set
		{
			SetValue(YSplitLineColorProperty, value);
			SetYSplitLineColor(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string AxisPointerLineColor
	{
		get
		{
			return (string)GetValue(AxisPointerLineColorProperty);
		}
		set
		{
			SetValue(AxisPointerLineColorProperty, value);
			SetAxisPointerLineColor(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string AxisPointerLineType
	{
		get
		{
			return (string)GetValue(AxisPointerLineTypeProperty);
		}
		set
		{
			SetValue(AxisPointerLineTypeProperty, value);
			SetAxisPointerLineType(value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YAxis
	{
		get
		{
			return (string)GetValue(YAxisProperty);
		}
		set
		{
			SetValue(YAxisProperty, value);
			SetYAxis(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string XAxisTextFont
	{
		get
		{
			return (string)GetValue(XAxisTextFontProperty);
		}
		set
		{
			SetValue(XAxisTextFontProperty, value);
			SetXAxisTextFont(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string XAxisTextColor
	{
		get
		{
			return (string)GetValue(XAxisTextColorProperty);
		}
		set
		{
			SetValue(XAxisTextColorProperty, value);
			SetXAxisTextColor(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string XAxisTextFontSize
	{
		get
		{
			return (string)GetValue(XAxisTextFontSizeProperty);
		}
		set
		{
			SetValue(XAxisTextFontSizeProperty, value);
			SetXAxisTextFontSize(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string XAxisTextFontWidght
	{
		get
		{
			return (string)GetValue(XAxisTextFontWidghtProperty);
		}
		set
		{
			SetValue(XAxisTextFontWidghtProperty, value);
			SetXAxisTextFontWidght(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string XAxisTextFontRotate
	{
		get
		{
			return (string)GetValue(XAxisTextFontRotateProperty);
		}
		set
		{
			SetValue(XAxisTextFontRotateProperty, value);
			SetXAxisTextFontRotate(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YAxisTextFont
	{
		get
		{
			return (string)GetValue(YAxisTextFontProperty);
		}
		set
		{
			SetValue(YAxisTextFontProperty, value);
			SetYAxisTextFont(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YAxisTextColor
	{
		get
		{
			return (string)GetValue(YAxisTextFontProperty);
		}
		set
		{
			SetValue(YAxisTextFontProperty, value);
			SetYAxisTextColor(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YAxisTextFontSize
	{
		get
		{
			return (string)GetValue(YAxisTextFontProperty);
		}
		set
		{
			SetValue(YAxisTextFontProperty, value);
			SetYAxisTextFontSize(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YAxisTextFontWidght
	{
		get
		{
			return (string)GetValue(YAxisTextFontWidghtProperty);
		}
		set
		{
			SetValue(YAxisTextFontWidghtProperty, value);
			SetYAxisTextFontWidght(YId, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("表盘颜色")]
	public string YAxisTextFontRotate
	{
		get
		{
			return (string)GetValue(YAxisTextFontRotateProperty);
		}
		set
		{
			SetValue(YAxisTextFontRotateProperty, value);
			SetYAxisTextFontRotate(YId, value);
		}
	}

	public static void ValPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetVal(tmp.ToString());
			}
		}
	}

	public static void TitlePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetTitle(tmp.ToString());
			}
		}
	}

	public static void TitlePositionPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetTitlePosition(tmp.ToString());
			}
		}
	}

	public static void TitleFontColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.setTitleFontColor(tmp.ToString());
			}
		}
	}

	public static void TitleFontSizePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.setTitleFontSize(tmp.ToString());
			}
		}
	}

	public static void OrientPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLegendorient(tmp.ToString());
			}
		}
	}

	public static void LegendLeftPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLegendLeft(tmp.ToString());
			}
		}
	}

	public static void LegendTopPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLegendTop(tmp.ToString());
			}
		}
	}

	public static void LegendRightPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLegendRight(tmp.ToString());
			}
		}
	}

	public static void LegendBottomPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLegendBottom(tmp.ToString());
			}
		}
	}

	public static void LabelfontSizePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLabelfontSize(tmp.ToString());
			}
		}
	}

	public static void LabelShowPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLabelShow((bool)tmp);
			}
		}
	}

	public static void LabelFormatterPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLabelFormatter(tmp.ToString());
			}
		}
	}

	public static void ToolTipmPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetToolTip(tmp.ToString());
			}
		}
	}

	public static void ToolTipShowPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetToolTipShow((bool)tmp);
			}
		}
	}

	public static void MinPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYmin(uc.YId, tmp.ToString());
			}
		}
	}

	public static void MaxPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYmax(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YNamePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYname(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YSplitNumberPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYsplitNumber(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YNameLocationPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYnameLocation(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YNameTextStylecolorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYnameTextStylecolor(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YNameTextStylefontSizePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYnameTextStylefontSize(uc.YId, tmp.ToString());
			}
		}
	}

	public static void LineStyleColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLineStyleColor(uc.YId, tmp.ToString());
			}
		}
	}

	public static void LineStyleTypePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLineStyleType(uc.YId, tmp.ToString());
			}
		}
	}

	public static void LineNamePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLineName(uc.YId, tmp.ToString());
			}
		}
	}

	public static void XDataPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXAxis(tmp.ToString());
			}
		}
	}

	public static void YIdPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false })
		{
			_ = e.NewValue;
		}
	}

	public static void AddNewPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false })
		{
			_ = e.NewValue;
		}
	}

	public static void ThemeItemPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.ChangeTheme(tmp.ToString());
			}
		}
	}

	public static void PageWidthPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetPageWidth(tmp.ToString());
			}
		}
	}

	public static void PageHeightPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetPageHeight(tmp.ToString());
			}
		}
	}

	public static void LegendShowPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetLegendShow((bool)tmp);
			}
		}
	}

	public static void BackGroundColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetBackGroundColor(tmp.ToString());
			}
		}
	}

	public static void XSplitLineShowPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXSplitLineShow((bool)tmp);
			}
		}
	}

	public static void XSplitLineColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXSplitLineColor(tmp.ToString());
			}
		}
	}

	public static void YSplitLineShowPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYSplitLineShow((bool)tmp);
			}
		}
	}

	public static void YSplitLineColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYSplitLineColor(tmp.ToString());
			}
		}
	}

	public static void AxisPointerLineColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetAxisPointerLineColor(tmp.ToString());
			}
		}
	}

	public static void AxisPointerLineTypePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetAxisPointerLineType(tmp.ToString());
			}
		}
	}

	public static void YAxisPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYAxis(uc.YId, tmp.ToString());
			}
		}
	}

	public static void XAxisTextFontPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXAxisTextFont(uc.YId, tmp.ToString());
			}
		}
	}

	public static void XAxisTextColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXAxisTextColor(uc.YId, tmp.ToString());
			}
		}
	}

	public static void XAxisTextFontSizePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXAxisTextFontSize(uc.YId, tmp.ToString());
			}
		}
	}

	public static void XAxisTextFontWidghtPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXAxisTextFontWidght(uc.YId, tmp.ToString());
			}
		}
	}

	public static void XAxisTextFontRotatePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetXAxisTextFontRotate(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YAxisTextFontPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYAxisTextFont(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YAxisTextColorPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYAxisTextColor(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YAxisTextFontSizePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYAxisTextFontSize(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YAxisTextFontWidghtPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYAxisTextFontWidght(uc.YId, tmp.ToString());
			}
		}
	}

	public static void YAxisTextFontRotatePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is ScatterChartUserControl { IsUCLoaded: not false, IsChartInitialized: not false } uc)
		{
			object tmp = e.NewValue;
			if (tmp != null)
			{
				uc.SetYAxisTextFontRotate(uc.YId, tmp.ToString());
			}
		}
	}

	public ScatterChartUserControl()
	{
		InitializeComponent();
		try
		{
			if (!ChromBrowser.IsBrowserInitialized)
			{
				Action action = () =>
				{
					SetChartInitialized();
				};
				CefSharpSettings.LegacyJavascriptBindingEnabled = true;
				ChromBrowser.JavascriptObjectRepository.Register("jsObj", (object)new CallbackObjectForJs(action), true, (BindingOptions)null);
				string path1 = AppDomain.CurrentDomain.BaseDirectory;
				ChromBrowser.Address = path1 + "\\chart\\ScatterChart.html";
			}
		}
		catch (Exception)
		{
			string path2 = AppDomain.CurrentDomain.BaseDirectory;
			ChromBrowser.Address = path2 + "\\chart\\ScatterChart.html";
		}
	}

	public void Dispose()
	{
		if (ChromBrowser != null)
		{
			ChromBrowser.Dispose();
			ChromBrowser = null;
		}
	}

	public void SetChartInitialized()
	{
		IsChartInitialized = true;
		RefreshChart();
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		IsUCLoaded = true;
		RefreshChart();
	}

	public void RefreshChart()
	{
		lock (obj)
		{
			if (IsChartInitialized && IsUCLoaded)
			{
				((DispatcherObject)(object)ChromBrowser).Dispatcher.Invoke(OnRefreshChart);
			}
		}
	}

	public void OnRefreshChart()
	{
		string result = JsonConvert.SerializeObject(new ScatterChartItem
		{
			LabelfontSize = LabelfontSize,
			LabelFormatter = LabelFormatter,
			LabelShow = LabelShow,
			LegendBottom = LegendBottom,
			LegendLeft = LegendLeft,
			LegendRight = LegendRight,
			LegendTop = LegendTop,
			Orient = Orient,
			Val = Val,
			Title = Title,
			TitleFontColor = TitleFontColor,
			TitleFontSize = TitleFontSize,
			TitlePosition = TitlePosition,
			ToolTipm = ToolTipm,
			ToolTipShow = ToolTipShow,
			PageWidth = PageWidth,
			PageHeight = PageHeight,
			BackGroundColor = BackGroundColor,
			LegendShow = LegendShow,
			XSplitLineShow = XSplitLineShow,
			XSplitLineColor = XSplitLineColor,
			YSplitLineShow = YSplitLineShow,
			YSplitLineColor = YSplitLineColor,
			AxisPointerLineColor = AxisPointerLineColor,
			AxisPointerLineType = AxisPointerLineType,
			YAxis = YAxis,
			XAxisTextFont = XAxisTextFont,
			XAxisTextColor = XAxisTextColor,
			XAxisTextFontSize = XAxisTextFontSize,
			XAxisTextFontWidght = XAxisTextFontWidght,
			XAxisTextFontRotate = XAxisTextFontRotate,
			YAxisTextFont = YAxisTextFont,
			YAxisTextColor = YAxisTextColor,
			YAxisTextFontSize = YAxisTextFontSize,
			YAxisTextFontWidght = YAxisTextFontWidght,
			YAxisTextFontRotate = YAxisTextFontRotate
		});
		InitIsSetChart(result);
	}

	public void GetDashBoardChartOption()
	{
		Task<JavascriptResponse> t = WebBrowserExtensions.EvaluateScriptAsync((IWebBrowser)(object)ChromBrowser, "getoption()", (TimeSpan?)null);
		t.Wait();
		if (t.Result.Result != null)
		{
			ChartOption = t.Result.Result.ToString();
			Console.WriteLine("初始化表头成功");
		}
	}

	public void InitIsSetChart(string parastring)
	{
		if (ChromBrowser != null)
		{
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "initIsSetChart", new object[1] { parastring });
		}
	}

	public void SetTitle(string title)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setTitle", new object[1] { title });
	}

	public void SetTitlePosition(string titleposition)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setTitlePosition", new object[1] { titleposition });
	}

	public void setTitleFontColor(string titlefontcolor)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setTitleFontColor", new object[1] { titlefontcolor });
	}

	public void setTitleFontSize(string titlefontsize)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setTitleFontSize", new object[1] { titlefontsize });
	}

	public void SetVal(string val)
	{
		try
		{
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setValue", new object[1] { val });
		}
		catch
		{
		}
	}

	public void SetLegendorient(string orient)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLegendorient", new object[1] { orient });
	}

	public void SetLegendLeft(string leftvalue)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLegendLeft", new object[1] { leftvalue });
	}

	public void SetLegendTop(string topvalue)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLegendTop", new object[1] { topvalue });
	}

	public void SetLegendRight(string rightvalue)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLegendRight", new object[1] { rightvalue });
	}

	public void SetLegendBottom(string bottomvalue)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLegendBottom", new object[1] { bottomvalue });
	}

	public void SetRadius(string radius)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setRadius", new object[1] { radius });
	}

	public void SetLabelfontSize(string fontsize)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLabelfontSize", new object[1] { fontsize });
	}

	public void SetLabelShow(bool isshowlabel)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLabelShow", new object[1] { isshowlabel });
	}

	public void SetLabelFormatter(string formatter)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLabelFormatter", new object[1] { formatter });
	}

	public void SetToolTip(string tiptext)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setToolTip", new object[1] { tiptext });
	}

	public void SetToolTipShow(bool ishowtool)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setToolTipShow", new object[1] { ishowtool });
	}

	public void SetYmin(string id, string ymin)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYmin", new object[2] { id, ymin });
	}

	public void SetYmax(string id, string ymax)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYmax", new object[2] { id, ymax });
	}

	public void SetYname(string id, string yname)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYname", new object[2] { id, yname });
	}

	public void SetYsplitNumber(string id, string ysplitNumbe)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYsplitNumber", new object[2] { id, ysplitNumbe });
	}

	public void SetYnameLocation(string id, string ynameLocation)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYnameLocation", new object[2] { id, ynameLocation });
	}

	public void SetYnameTextStylecolor(string id, string ynameTextStylecolor)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYnameTextStylecolor", new object[2] { id, ynameTextStylecolor });
	}

	public void SetYnameTextStylefontSize(string id, string ynameTextStylefontSize)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYnameTextStylefontSize", new object[2] { id, ynameTextStylefontSize });
	}

	public void AddYAxis(string yAxisId)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addYAxis", new object[1] { yAxisId });
	}

	public void SetLineStyleColor(string id, string LineStyleColor)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLineStyleColor", new object[2] { id, LineStyleColor });
	}

	public void SetLineStyleType(string id, string LineStyleType)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLineStyleType", new object[2] { id, LineStyleType });
	}

	public void SetLineName(string id, string LineName)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLineName", new object[2] { id, LineName });
	}

	public void SetXAxis(string XData)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXAxis", new object[1] { XData });
	}

	public void ChangeTheme(string theme)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "changeTheme", new object[1] { theme });
	}

	public void SetPageWidth(string theme)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setPageWidth", new object[1] { theme });
	}

	public void SetPageHeight(string theme)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "SetPageHeight", new object[1] { theme });
	}

	public void SetBackGroundColor(string color)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setBackgroundColor", new object[1] { color });
	}

	public void SetLegendShow(bool islengedshow)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setLegendShow", new object[1] { islengedshow });
	}

	public void SetXSplitLineShow(bool isshow)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXSplitLineShow", new object[1] { isshow });
	}

	public void SetXSplitLineColor(string linecolor)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXSplitLineColor", new object[1] { linecolor });
	}

	public void SetYSplitLineShow(bool isshow)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYSplitLineShow", new object[1] { isshow });
	}

	public void SetYSplitLineColor(string linecolor)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYSplitLineColor", new object[1] { linecolor });
	}

	public void SetAxisPointerLineColor(string color)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setAxisPointerLineColor", new object[1] { color });
	}

	public void SetAxisPointerLineType(string types)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setAxisPointerLineType", new object[1] { types });
	}

	public void SetYAxis(string id, string ydata)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYAxis", new object[2] { id, ydata });
	}

	public void SetXAxisTextFont(string id, string xfont)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXAxisTextFont", new object[2] { id, xfont });
	}

	public void SetXAxisTextColor(string id, string xcolor)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXAxisTextColor", new object[2] { id, xcolor });
	}

	public void SetXAxisTextFontSize(string id, string xfontsize)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXAxisTextFontSize", new object[2] { id, xfontsize });
	}

	public void SetXAxisTextFontWidght(string id, string xfontwidght)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXAxisTextFontWidght", new object[2] { id, xfontwidght });
	}

	public void SetXAxisTextFontRotate(string id, string xrotate)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setXAxisTextFontRotate", new object[2] { id, xrotate });
	}

	public void SetYAxisTextFont(string id, string yfont)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYAxisTextFont", new object[2] { id, yfont });
	}

	public void SetYAxisTextColor(string id, string ycolor)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYAxisTextColor", new object[2] { id, ycolor });
	}

	public void SetYAxisTextFontSize(string id, string yfontsize)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYAxis", new object[2] { id, yfontsize });
	}

	public void SetYAxisTextFontWidght(string id, string yfontwidght)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYAxis", new object[2] { id, yfontwidght });
	}

	public void SetYAxisTextFontRotate(string id, string yrotate)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYAxis", new object[2] { id, yrotate });
	}

	public void DeleteSeries(string id)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "setYAxis", new object[1] { id });
	}

	public void DeleteAllSeries(string id)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "deleteAllSeries", new object[1] { id });
	}

	public void HideSeries(string id)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "hideSeries", new object[1] { id });
	}

	public void ShowSeries(string id)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "showSeries", new object[1] { id });
	}
}
