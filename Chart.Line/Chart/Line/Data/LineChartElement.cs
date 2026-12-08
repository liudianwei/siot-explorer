using System;
using System.Drawing;
using System.Linq;
using Chart.Line.Attributes;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;

namespace Chart.Line.Data;

[Serializable]
public class LineChartElement : MultipleDataStatusChart<LineVariable, Guid>, IChartWithMultipleSources, IVariablesProvider, IControlControllable, IMultipleDataElement, IMultipleDataStatus, IInfluxQLBuilder, IIdentityElement, IAuxiliary
{
	private bool isSmooth;

	private Legend legend;

	private ContrastAxis currentAxis;

	[NonSerialized]
	private AuxiliaryLine currentAuxiliaryLine;

	[NonSerialized]
	private LineVariable currentLineVariable;

	private AxisPointer axisPointer;

	private bool showTootip;

	private bool showRangeFill;

	private double rangeOpacity;

	private bool showNumericalPoint;

	private int numericalPoint;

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
	public AxisPointer AxisPointer
	{
		get
		{
			if (axisPointer == null)
			{
				axisPointer = new AxisPointer();
				RaisePropertyChanged("AxisPointer");
			}
			return axisPointer;
		}
	}

	[NotDeep]
	[NotMonitor]
	public LineVariable CurrentLineVariable
	{
		get
		{
			return currentLineVariable;
		}
		set
		{
			RaisePropertyChanged(ref currentLineVariable, value, "CurrentLineVariable");
		}
	}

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
	public ContrastAxis CurrentAxis
	{
		get
		{
			return currentAxis;
		}
		set
		{
			RaisePropertyChanged(ref currentAxis, value, "CurrentAxis");
		}
	}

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

	[Redirect(true, new string[] { "title" })]
	public LineChartTitle Title { get; }

	[NotDeep]
	[Redirect(true, new string[] { "yAxis" })]
	[ChartYAxisDecorator]
	public ChartYAxisCollection YAxises { get; }

	[ThrowupInnerChanged]
	[LineLabelDecorator]
	public PointLabel Label { get; }

	[NotDeep]
	[LineAuxiliaryLineDecorator(Order = -1)]
	public AuxiliaryLineCollection AuxiliaryLines { get; }

	[NotDeep]
	[NotMonitor]
	public ContrastAxisCollection ContrastAxises { get; }

	[Redirect(true, new string[] { "xAxis" })]
	public ChartXAxis XAxis { get; }

	[Redirect(true, new string[] { "grid" })]
	public DrawContent DrawContent { get; }

	[Redirect(true, new string[] { "toolbox" })]
	public LineToolbox Toolbox { get; }

	[NotDeep]
	[ThrowupInnerChanged]
	[Redirect(true, new string[] { "series" })]
	[LineChartVariableDecorator]
	public override VariableCollection<LineVariable, Guid> Variables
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

	public LineChartElement()
	{
		ShowTootip = true;
		YAxises = new ChartYAxisCollection();
		AuxiliaryLines = new AuxiliaryLineCollection();
		ContrastAxises = new ContrastAxisCollection
		{
			new ContrastAxis(1, AxisTypes.Y)
		};
		Title = new LineChartTitle
		{
			Title = "折线图"
		};
		Label = new PointLabel();
		XAxis = new ChartXAxis
		{
			BoundaryGap = true
		};
		DrawContent = new DrawContent();
		Legend = new Legend
		{
			Color = ChartElement<LineVariable, Guid>.LightTitleForegroundColor
		};
		foreach (FilterControlPicker item in FilterControlPickerMaker.MakeControlPicker(FilterControlPickerTypes.All))
		{
			ControlPickers.Add(item);
		}
		ColorSchemeMap[ThemeTypes.Light] = LineThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = LineThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap[ThemeTypes.Light] = LineThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = LineThemeColorPalettes.CreateLinearDarkSchemeCollection();
		SelectedColorSechemeIndex = 0;
		RangeOpacity = 20.0;
		NumericalPoint = 4;
		IsSmooth = false;
		ShowRangeFill = true;
		ShowNumericalPoint = true;
		RoundSetColor(force: true);
		Subject();
		YAxises.Add(new AxisChartYAxis
		{
			Color = ChartElement<LineVariable, Guid>.LightAxisxColor,
			Adaptive = true
		});
		Toolbox = new LineToolbox();
		UpdateSchemes();
	}

	public override void Subject()
	{
		base.Subject();
		YAxises.Subject();
		AuxiliaryLines.Subject();
		ControlPickers.Subject();
		ColorSchemeMap.Clear();
		ColorSchemeMap[ThemeTypes.Light] = LineThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = LineThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap.Clear();
		LinearSchemeMap[ThemeTypes.Light] = LineThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = LineThemeColorPalettes.CreateLinearDarkSchemeCollection();
	}

	public override void Close()
	{
		base.Close();
		YAxises.Dispose();
		AuxiliaryLines.Dispose();
		ControlPickers.Dispose();
	}

	protected override void OnThemeTypeChanged()
	{
		if (ThemeType == ThemeTypes.Light)
		{
			Title.Color = ChartElement<LineVariable, Guid>.LightTitleForegroundColor;
			Legend.Color = ChartElement<LineVariable, Guid>.LightTitleForegroundColor;
			XAxis.Color = ChartElement<LineVariable, Guid>.LightAxisxColor;
			Label.Color = ChartElement<LineVariable, Guid>.LightTitleForegroundColor;
			foreach (ChartYAxis yAxise in YAxises)
			{
				ColorEntity colorEntity = (yAxise.SplitLineColor = ChartElement<LineVariable, Guid>.LightAxisxColor);
				ColorEntity colorEntity3 = (yAxise.FontColor = colorEntity);
				ColorEntity color = (yAxise.AxisColor = colorEntity3);
				yAxise.Color = color;
			}
		}
		else if (ThemeType == ThemeTypes.Dark)
		{
			Title.Color = ChartElement<LineVariable, Guid>.DarkTitleForegroundColor;
			Legend.Color = ChartElement<LineVariable, Guid>.DarkTitleForegroundColor;
			XAxis.Color = ChartElement<LineVariable, Guid>.DarkAxisxColor;
			Label.Color = ChartElement<LineVariable, Guid>.DarkTitleForegroundColor;
			foreach (ChartYAxis yAxise2 in YAxises)
			{
				ColorEntity colorEntity = (yAxise2.SplitLineColor = ChartElement<LineVariable, Guid>.DarkAxisxColor);
				ColorEntity colorEntity3 = (yAxise2.FontColor = colorEntity);
				ColorEntity color = (yAxise2.AxisColor = colorEntity3);
				yAxise2.Color = color;
			}
		}
		base.OnThemeTypeChanged();
	}

	public LineVariable MakeDefaultVar()
	{
		return new LineVariable
		{
			CurrentAxis = ContrastAxises.First(),
			Color = Color.Black
		};
	}

	public void AddDefaulVars()
	{
		LineVariable var = MakeDefaultVar();
		LineVariable lineVariable = var;
		string dimensionName = (var.Descript = "湿度");
		lineVariable.DimensionName = dimensionName;
		Variables.Add(var);
		var = MakeDefaultVar();
		LineVariable lineVariable2 = var;
		dimensionName = (var.Descript = "温度");
		lineVariable2.DimensionName = dimensionName;
		Variables.Add(var);
		var = MakeDefaultVar();
		LineVariable lineVariable3 = var;
		dimensionName = (var.Descript = "液位");
		lineVariable3.DimensionName = dimensionName;
		Variables.Add(var);
	}

	public string GetQL(IServiceProvider provider)
	{
		return this.GetQLString(provider);
	}
}
