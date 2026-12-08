using System;
using Chart.Bar.Attributes;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;

namespace Chart.Bar.Data;

[Serializable]
public class BarChartElement : MultipleDataStatusChart<BarVariable, Guid>, IChartWithMultipleSources, IVariablesProvider, IControlControllable, IMultipleDataElement, IMultipleDataStatus, IInfluxQLBuilder, IIdentityElement, IAuxiliary
{
	private Legend legend;

	private AxisChartYAxis axisChartYAxis;

	[NonSerialized]
	private AuxiliaryLine currentAuxiliaryLine;

	[NonSerialized]
	private BarVariable currentBarVariable;

	[NotDeep]
	[ThrowupInnerChanged]
	[Redirect(true, new string[] { "series" })]
	[BarChartVariableDecorator]
	public override VariableCollection<BarVariable, Guid> Variables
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

	[Redirect(true, new string[] { "label" })]
	public BarLabel Label { get; }

	[Redirect(true, new string[] { "xAxis" })]
	public ChartXAxis XAxis { get; }

	[Redirect(true, new string[] { "yAxis" })]
	[ThrowupInnerChanged]
	[ChartYAxisDecorator]
	public AxisChartYAxis AxisChartYAxis
	{
		get
		{
			return axisChartYAxis;
		}
		set
		{
			RaisePropertyChanged(ref axisChartYAxis, value, "AxisChartYAxis");
		}
	}

	[Redirect(true, new string[] { "grid" })]
	public DrawContent DrawContent { get; }

	[NotDeep]
	[BarAuxiliaryLineDecorator]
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
	public BarVariable CurrentBarVariable
	{
		get
		{
			return currentBarVariable;
		}
		set
		{
			RaisePropertyChanged(ref currentBarVariable, value, "CurrentBarVariable");
		}
	}

	public BarChartElement()
	{
		XAxis = new ChartXAxis
		{
			BoundaryGap = true
		};
		AxisChartYAxis = new AxisChartYAxis
		{
			Adaptive = true,
			Color = ChartElement<BarVariable, Guid>.LightAxisxColor,
			FontSize = 14
		};
		DrawContent = new DrawContent
		{
			RightMargin = 120f
		};
		AuxiliaryLines = new AuxiliaryLineCollection();
		Title = new ChartTitle
		{
			Color = ChartElement<BarVariable, Guid>.LightTitleForegroundColor,
			FontSize = 16,
			Position = TitlePosition.Center,
			Show = true,
			Title = "柱形图"
		};
		Legend = new Legend
		{
			Color = ChartElement<BarVariable, Guid>.LightTitleForegroundColor
		};
		Label = new BarLabel();
		foreach (FilterControlPicker item in FilterControlPickerMaker.MakeControlPicker(FilterControlPickerTypes.All))
		{
			ControlPickers.Add(item);
		}
		ColorSchemeMap[ThemeTypes.Light] = BarThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = BarThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap[ThemeTypes.Light] = BarThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = BarThemeColorPalettes.CreateLinearDarkSchemeCollection();
		SelectedColorSechemeIndex = 0;
		RoundSetColor(force: true);
		Subject();
		UpdateSchemes();
	}

	protected override void OnThemeTypeChanged()
	{
		if (ThemeType == ThemeTypes.Light)
		{
			Label.Color = ChartElement<BarVariable, Guid>.LightTitleForegroundColor;
			Title.Color = ChartElement<BarVariable, Guid>.LightTitleForegroundColor;
			Legend.Color = ChartElement<BarVariable, Guid>.LightTitleForegroundColor;
			XAxis.Color = ChartElement<BarVariable, Guid>.LightAxisxColor;
			AxisChartYAxis axisChartYAxis = AxisChartYAxis;
			AxisChartYAxis axisChartYAxis2 = AxisChartYAxis;
			AxisChartYAxis axisChartYAxis3 = AxisChartYAxis;
			ColorEntity colorEntity = (AxisChartYAxis.Color = ChartElement<BarVariable, Guid>.LightAxisxColor);
			ColorEntity colorEntity3 = (axisChartYAxis3.SplitLineColor = colorEntity);
			ColorEntity axisColor = (axisChartYAxis2.FontColor = colorEntity3);
			axisChartYAxis.AxisColor = axisColor;
		}
		else if (ThemeType == ThemeTypes.Dark)
		{
			Label.Color = ChartElement<BarVariable, Guid>.DarkTitleForegroundColor;
			Title.Color = ChartElement<BarVariable, Guid>.DarkTitleForegroundColor;
			Legend.Color = ChartElement<BarVariable, Guid>.DarkTitleForegroundColor;
			XAxis.Color = ChartElement<BarVariable, Guid>.DarkAxisxColor;
			AxisChartYAxis axisChartYAxis4 = AxisChartYAxis;
			AxisChartYAxis axisChartYAxis5 = AxisChartYAxis;
			AxisChartYAxis axisChartYAxis6 = AxisChartYAxis;
			ColorEntity colorEntity = (AxisChartYAxis.Color = ChartElement<BarVariable, Guid>.DarkAxisxColor);
			ColorEntity colorEntity3 = (axisChartYAxis6.SplitLineColor = colorEntity);
			ColorEntity axisColor = (axisChartYAxis5.FontColor = colorEntity3);
			axisChartYAxis4.AxisColor = axisColor;
		}
		base.OnThemeTypeChanged();
	}

	public void AddDefaulVars()
	{
		Variables.Add(new BarVariable
		{
			No = 1,
			DimensionName = "设计缺陷",
			ValueDigit = 0u,
			Descript = "设备运转频率"
		});
		Variables.Add(new BarVariable
		{
			No = 2,
			DimensionName = "操作失误",
			ValueDigit = 0u,
			Descript = "设备轴承温度"
		});
		Variables.Add(new BarVariable
		{
			No = 3,
			DimensionName = "部件品质",
			ValueDigit = 0u,
			Descript = "设备功率"
		});
	}

	public string GetQL(IServiceProvider provider)
	{
		return this.GetQLString(provider);
	}

	public override void Subject()
	{
		base.Subject();
		AuxiliaryLines.Subject();
		ControlPickers.Subject();
		ColorSchemeMap.Clear();
		ColorSchemeMap[ThemeTypes.Light] = BarThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = BarThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap.Clear();
		LinearSchemeMap[ThemeTypes.Light] = BarThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = BarThemeColorPalettes.CreateLinearDarkSchemeCollection();
	}

	public override void Close()
	{
		base.Close();
		AuxiliaryLines.Dispose();
		ControlPickers.Dispose();
	}
}
