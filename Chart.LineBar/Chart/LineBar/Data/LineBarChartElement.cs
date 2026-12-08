using System;
using System.Drawing;
using System.Linq;
using Chart.LineBar.Attribute;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;

namespace Chart.LineBar.Data;

[Serializable]
public class LineBarChartElement : MultipleDataStatusChart<LineBarVariable, Guid>, IChartWithMultipleSources, IVariablesProvider, IControlControllable, IMultipleDataElement, IMultipleDataStatus, IInfluxQLBuilder, IIdentityElement, IAuxiliary
{
	private bool isSmooth;

	private bool showRangeFill;

	private double rangeOpacity;

	private bool showNumericalPoint;

	private int numericalPoint;

	private bool showColumnBackground;

	private bool isTrend;

	private bool isHistory;

	private Legend legend;

	private AxisPointer axisPointer;

	private bool showTootip;

	private Toolbox toolbox;

	[NonSerialized]
	private AuxiliaryLine currentAuxiliaryLine;

	[NonSerialized]
	private LineBarVariable currentLineBarVariable;

	public static DescribableValue<DataTypes>[] SelectableDataTypes { get; } = new DescribableValue<DataTypes>[2]
	{
		KnowConstCollections.KnowDataTypes.First((DescribableValue<DataTypes> x) => x.Value == DataTypes.Line),
		KnowConstCollections.KnowDataTypes.First((DescribableValue<DataTypes> x) => x.Value == DataTypes.Bar)
	};

	public int NumericalPoint
	{
		get
		{
			return numericalPoint;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			RaisePropertyChanged(ref numericalPoint, value, "NumericalPoint");
		}
	}

	public bool ShowNumericalPoint
	{
		get
		{
			return showNumericalPoint;
		}
		set
		{
			RaisePropertyChanged(ref showNumericalPoint, value, "ShowNumericalPoint");
		}
	}

	public double RangeOpacity
	{
		get
		{
			return rangeOpacity;
		}
		set
		{
			if (value > 100.0)
			{
				value = 100.0;
			}
			if (value < 0.0)
			{
				value = 0.0;
			}
			RaisePropertyChanged(ref rangeOpacity, value, "RangeOpacity");
		}
	}

	public bool ShowRangeFill
	{
		get
		{
			return showRangeFill;
		}
		set
		{
			RaisePropertyChanged(ref showRangeFill, value, "ShowRangeFill");
		}
	}

	public bool IsSmooth
	{
		get
		{
			return isSmooth;
		}
		set
		{
			RaisePropertyChanged(ref isSmooth, value, "IsSmooth");
		}
	}

	public bool ShowColumnBackground
	{
		get
		{
			return showColumnBackground;
		}
		set
		{
			RaisePropertyChanged(ref showColumnBackground, value, "ShowColumnBackground");
		}
	}

	public bool IsTrend
	{
		get
		{
			return isTrend;
		}
		set
		{
			RaisePropertyChanged(ref isTrend, value, "IsTrend");
		}
	}

	public bool IsHistory
	{
		get
		{
			return isHistory;
		}
		set
		{
			RaisePropertyChanged(ref isHistory, value, "IsHistory");
		}
	}

	[NotDeep]
	[ThrowupInnerChanged]
	[Redirect(true, new string[] { "series" })]
	[LineBarChartVariableDecorator]
	public override VariableCollection<LineBarVariable, Guid> Variables
	{
		get
		{
			return base.Variables;
		}
		set
		{
			base.Variables = value;
		}
	}

	[Redirect(true, new string[] { "title" })]
	public ChartTitle Title { get; }

	[Redirect(true, new string[] { "legend" })]
	public Legend Legend
	{
		get
		{
			return legend;
		}
		set
		{
			RaisePropertyChanged(ref legend, value, "Legend");
		}
	}

	[Redirect(true, new string[] { "toolbox" })]
	public Toolbox Toolbox => toolbox ?? (toolbox = new Toolbox());

	[Redirect(true, new string[] { "tooltip", "show" })]
	public bool ShowTootip
	{
		get
		{
			return showTootip;
		}
		set
		{
			RaisePropertyChanged(ref showTootip, value, "ShowTootip");
		}
	}

	[Redirect(true, new string[] { })]
	public AxisPointer AxisPointer => axisPointer ?? (axisPointer = new AxisPointer());

	[ThrowupInnerChanged]
	[LineBarLabelDecorator]
	public PointLabel LineLabel { get; }

	[ThrowupInnerChanged]
	[LineBarLabelDecorator]
	public BarLabel BarLabel { get; }

	[Redirect(true, new string[] { "xAxis" })]
	public ChartXAxis XAxis { get; }

	[NotDeep]
	[Redirect(true, new string[] { "yAxis" })]
	[ChartYAxisDecorator]
	[ThrowupInnerChanged]
	public ChartYAxisCollection AxisChartYAxiss { get; }

	[Redirect(true, new string[] { "grid" })]
	public DrawContent DrawContent { get; }

	[NotDeep]
	[NotMonitor]
	public ContrastAxisCollection ContrastAxises { get; }

	[NotDeep]
	[LineBarAuxiliaryLineDecorator]
	public AuxiliaryLineCollection AuxiliaryLines { get; }

	[NotDeep]
	[NotMonitor]
	public AuxiliaryLine CurrentAuxiliaryLine
	{
		get
		{
			return currentAuxiliaryLine;
		}
		set
		{
			RaisePropertyChanged(ref currentAuxiliaryLine, value, "CurrentAuxiliaryLine");
		}
	}

	[NotDeep]
	[NotMonitor]
	public LineBarVariable CurrentLineBarVariable
	{
		get
		{
			return currentLineBarVariable;
		}
		set
		{
			RaisePropertyChanged(ref currentLineBarVariable, value, "CurrentLineBarVariable");
		}
	}

	public LineBarChartElement()
	{
		XAxis = new ChartXAxis
		{
			BoundaryGap = true
		};
		AxisChartYAxiss = new ChartYAxisCollection();
		AxisChartYAxis barYAxis = new AxisChartYAxis
		{
			Adaptive = true,
			Color = ChartElement<LineBarVariable, Guid>.LightAxisxColor,
			FontSize = 14
		};
		AxisChartYAxiss.Add(barYAxis);
		AxisChartYAxis lineYAxis = new AxisChartYAxis
		{
			Adaptive = true,
			Color = ChartElement<LineBarVariable, Guid>.LightAxisxColor,
			FontSize = 14
		};
		AxisChartYAxiss.Add(lineYAxis);
		DrawContent = new DrawContent
		{
			RightMargin = 150f
		};
		AuxiliaryLines = new AuxiliaryLineCollection();
		Title = new ChartTitle
		{
			Color = Color.Black,
			FontSize = 16,
			Position = TitlePosition.Center,
			Show = true,
			Title = "折线柱形图"
		};
		Legend = new Legend
		{
			Color = ChartElement<LineBarVariable, Guid>.LightTitleForegroundColor
		};
		BarLabel = new BarLabel
		{
			FontSize = 14,
			Color = Color.Black,
			Show = false
		};
		LineLabel = new PointLabel
		{
			FontSize = 14,
			Show = true
		};
		ContrastAxises = new ContrastAxisCollection
		{
			new ContrastAxis("柱形Y轴", 0, AxisTypes.Y),
			new ContrastAxis("折线Y轴", 1, AxisTypes.Y)
		};
		ColorSchemeMap[ThemeTypes.Light] = LineBarThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = LineBarThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap[ThemeTypes.Light] = LineBarThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = LineBarThemeColorPalettes.CreateLinearDarkSchemeCollection();
		foreach (FilterControlPicker item in FilterControlPickerMaker.MakeControlPicker(FilterControlPickerTypes.All))
		{
			ControlPickers.Add(item);
		}
		SelectedColorSechemeIndex = 0;
		RangeOpacity = 20.0;
		NumericalPoint = 4;
		ShowRangeFill = true;
		ShowNumericalPoint = true;
		IsSmooth = false;
		ShowBackground = false;
		Title.Show = true;
		Title.Color = ChartElement<LineBarVariable, Guid>.LightTitleForegroundColor;
		RoundSetColor(force: true);
		Subject();
		UpdateSchemes();
	}

	protected override void OnThemeTypeChanged()
	{
		if (ThemeType == ThemeTypes.Light)
		{
			BarLabel.Color = ChartElement<LineBarVariable, Guid>.LightTitleForegroundColor;
			LineLabel.Color = ChartElement<LineBarVariable, Guid>.LightTitleForegroundColor;
			Title.Color = ChartElement<LineBarVariable, Guid>.LightTitleForegroundColor;
			Legend.Color = ChartElement<LineBarVariable, Guid>.LightTitleForegroundColor;
			XAxis.Color = ChartElement<LineBarVariable, Guid>.LightAxisxColor;
			foreach (ChartYAxis item in AxisChartYAxiss)
			{
				ColorEntity colorEntity = (item.SplitLineColor = ChartElement<LineBarVariable, Guid>.LightAxisxColor);
				ColorEntity colorEntity3 = (item.FontColor = colorEntity);
				ColorEntity color = (item.AxisColor = colorEntity3);
				item.Color = color;
			}
		}
		else if (ThemeType == ThemeTypes.Dark)
		{
			BarLabel.Color = ChartElement<LineBarVariable, Guid>.DarkTitleForegroundColor;
			LineLabel.Color = ChartElement<LineBarVariable, Guid>.DarkTitleForegroundColor;
			Title.Color = ChartElement<LineBarVariable, Guid>.DarkTitleForegroundColor;
			Legend.Color = ChartElement<LineBarVariable, Guid>.DarkTitleForegroundColor;
			XAxis.Color = ChartElement<LineBarVariable, Guid>.DarkAxisxColor;
			foreach (ChartYAxis item2 in AxisChartYAxiss)
			{
				ColorEntity colorEntity = (item2.SplitLineColor = ChartElement<LineBarVariable, Guid>.DarkAxisxColor);
				ColorEntity colorEntity3 = (item2.FontColor = colorEntity);
				ColorEntity color = (item2.AxisColor = colorEntity3);
				item2.Color = color;
			}
		}
		base.OnThemeTypeChanged();
	}

	public void AddDefaulVars()
	{
		LineBarVariable var = new LineBarVariable();
		LineBarVariable lineBarVariable = var;
		string dimensionName = (var.Descript = "平均温度");
		lineBarVariable.DimensionName = dimensionName;
		var.DataType = DataTypes.Bar;
		Variables.Add(var);
		var = new LineBarVariable();
		LineBarVariable lineBarVariable2 = var;
		dimensionName = (var.Descript = "蒸发量");
		lineBarVariable2.DimensionName = dimensionName;
		Variables.Add(var);
		var = new LineBarVariable();
		LineBarVariable lineBarVariable3 = var;
		dimensionName = (var.Descript = "降水量");
		lineBarVariable3.DimensionName = dimensionName;
		Variables.Add(var);
	}

	public string GetQL(IServiceProvider provider)
	{
		return this.GetQLString(provider);
	}

	public override void Subject()
	{
		base.Subject();
		ControlPickers.Subject();
		AuxiliaryLines.Subject();
		AxisChartYAxiss.Subject();
		ColorSchemeMap.Clear();
		ColorSchemeMap[ThemeTypes.Light] = LineBarThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = LineBarThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap.Clear();
		LinearSchemeMap[ThemeTypes.Light] = LineBarThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = LineBarThemeColorPalettes.CreateLinearDarkSchemeCollection();
	}

	public override void Close()
	{
		base.Close();
		ControlPickers.Dispose();
		AuxiliaryLines.Dispose();
		AxisChartYAxiss.Dispose();
	}

	protected override void RoundSetVariableLinear(VariableInfoBase<Guid> variable, GradientBrushEntity entity)
	{
		if (variable is LineBarVariable && ((LineBarVariable)variable).DataType == DataTypes.Bar)
		{
			base.RoundSetVariableLinear(variable, entity);
		}
	}
}
