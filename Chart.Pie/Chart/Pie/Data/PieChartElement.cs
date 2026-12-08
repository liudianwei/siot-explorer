using System;
using System.Drawing;
using System.Linq;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pie.Attriibute;

namespace Chart.Pie.Data;

[Serializable]
public class PieChartElement : MultipleDataStatusChart<PieVariable, Guid>, IChartWithMultipleSources, IVariablesProvider, IControlControllable, IMultipleDataElement, IMultipleDataStatus, IInfluxQLBuilder, IIdentityElement
{
	private bool isShowCircularBackground;

	private ColorEntity circularBackgroundColor;

	private bool isUseVariables2;

	[NonSerialized]
	private PieVariable currentPieVariable;

	[NonSerialized]
	private PieVariable currentPieVariable2;

	private PieLabelLine pieLabelLine;

	private Legend legend;

	private PieTooltip pieTooltip;

	public ColorEntity CircularBackgroundColor
	{
		get
		{
			return circularBackgroundColor;
		}
		set
		{
			RaisePropertyChanged(ref circularBackgroundColor, value, "CircularBackgroundColor");
		}
	}

	public bool IsShowCircularBackground
	{
		get
		{
			return isShowCircularBackground;
		}
		set
		{
			RaisePropertyChanged(ref isShowCircularBackground, value, "IsShowCircularBackground");
		}
	}

	[PieChartVariableDecorator]
	public bool IsUseVariables2
	{
		get
		{
			return isUseVariables2;
		}
		set
		{
			RaisePropertyChanged(ref isUseVariables2, value, "IsUseVariables2");
		}
	}

	[NotDeep]
	[ThrowupInnerChanged]
	[Redirect(true, new string[] { "series" })]
	[PieChartVariableDecorator]
	public override VariableCollection<PieVariable, Guid> Variables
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

	[NotDeep]
	[NotMonitor]
	public PieVariable CurrentPieVariable
	{
		get
		{
			return currentPieVariable;
		}
		set
		{
			RaisePropertyChanged(ref currentPieVariable, value, "CurrentPieVariable");
		}
	}

	[NotDeep]
	[ThrowupInnerChanged]
	[PieChartVariableDecorator]
	public VariableCollection<PieVariable, Guid> Variables2 { get; set; }

	[NotDeep]
	[NotMonitor]
	public PieVariable CurrentPieVariable2
	{
		get
		{
			return currentPieVariable2;
		}
		set
		{
			RaisePropertyChanged(ref currentPieVariable2, value, "CurrentPieVariable2");
		}
	}

	[ThrowupInnerChanged]
	[PieConfigurationDecorator]
	public PieConfiguration PieConfiguration { get; }

	[Redirect(true, new string[] { "title" })]
	public ChartTitle Title { get; }

	[ThrowupInnerChanged]
	[PieLabelLineDecorator]
	public PieLabelLine PieLabelLine
	{
		get
		{
			return pieLabelLine;
		}
		set
		{
			RaisePropertyChanged(ref pieLabelLine, value, "PieLabelLine");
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

	[ThrowupInnerChanged]
	[PieLabelDecorator]
	public PieLabel Label { get; }

	[Redirect(true, new string[] { "tooltip" })]
	[ThrowupInnerChanged]
	[PieTooltipDecorator]
	public PieTooltip PieTooltip
	{
		get
		{
			return pieTooltip;
		}
		set
		{
			RaisePropertyChanged(ref pieTooltip, value, "PieTooltip");
		}
	}

	public PieChartElement()
	{
		Variables2 = new VariableCollection<PieVariable, Guid>();
		PieConfiguration = new PieConfiguration();
		Title = new ChartTitle
		{
			Color = Color.FromArgb(-13421773),
			FontSize = 16,
			Position = TitlePosition.Center,
			Show = true,
			Title = "饼图"
		};
		PieLabelLine = new PieLabelLine();
		Legend = new Legend
		{
			Position = LegendPositions.RightCenter
		};
		Label = new PieLabel();
		PieTooltip = new PieTooltip();
		foreach (FilterControlPicker item in FilterControlPickerMaker.MakeControlPicker(FilterControlPickerTypes.All))
		{
			ControlPickers.Add(item);
		}
		ColorSchemeMap[ThemeTypes.Light] = PieThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = PieThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap[ThemeTypes.Light] = PieThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = PieThemeColorPalettes.CreateLinearDarkSchemeCollection();
		RealtimeData.XAxisSetting = XAxisSettings.Variable;
		RealtimeData.TimeType = TimeTypes.Now;
		StatisticsData.XAxisSetting = XAxisSettings.Variable;
		CircularBackgroundColor = Color.White;
		SelectedColorSechemeIndex = 0;
		RoundSetColor(force: true);
		Subject();
		UpdateSchemes();
	}

	public override string[] GetVariables()
	{
		if (IsUseVariables2)
		{
			return Variables2.Select((PieVariable x) => x.VariableName).ToArray();
		}
		return base.GetVariables();
	}

	public override VariableCollection<PieVariable, Guid> GetVariableCollection()
	{
		if (IsUseVariables2)
		{
			return Variables2;
		}
		return base.GetVariableCollection();
	}

	public void AddDefaulVars()
	{
		Variables.Add(new PieVariable
		{
			No = 1,
			DimensionName = "设计缺陷",
			ValueDigit = 0u,
			Descript = "设备运转频率"
		});
		Variables.Add(new PieVariable
		{
			No = 2,
			DimensionName = "操作失误",
			ValueDigit = 0u,
			Descript = "设备轴承温度"
		});
		Variables.Add(new PieVariable
		{
			No = 3,
			DimensionName = "部件品质",
			ValueDigit = 0u,
			Descript = "设备功率"
		});
	}

	protected override void OnChartElementCurrentLinearChanged(ChartElement<PieVariable, Guid> obj)
	{
		VariableCollection<PieVariable, Guid> variables = obj?.Variables;
		if (IsUseVariables2)
		{
			variables = Variables2;
		}
		if (variables != null)
		{
			RoundSetLinear(variables);
		}
	}

	public override void RoundSetColor(bool force)
	{
		if (IsUseVariables2)
		{
			RoundSetColor(Variables2, force);
		}
		else
		{
			base.RoundSetColor(force);
		}
	}

	public void AddDefaulVars2()
	{
		Variables2.Add(new PieVariable
		{
			No = 1,
			ValueDigit = 0u,
			DimensionName = "配置图例",
			Color = Color.FromArgb(-23645)
		});
	}

	public string GetQL(IServiceProvider provider)
	{
		return this.GetQLString(provider);
	}

	protected override void OnThemeTypeChanged()
	{
		if (ThemeType == ThemeTypes.Light)
		{
			ChartTitle title = Title;
			ColorEntity color = (Legend.Color = ChartElement<PieVariable, Guid>.LightTitleForegroundColor);
			title.Color = color;
		}
		else if (ThemeType == ThemeTypes.Dark)
		{
			ChartTitle title2 = Title;
			ColorEntity color = (Legend.Color = ChartElement<PieVariable, Guid>.DarkTitleForegroundColor);
			title2.Color = color;
		}
		base.OnThemeTypeChanged();
	}

	public override void Subject()
	{
		base.Subject();
		ControlPickers.Subject();
		CurrentColorChanged += BarChartElement_CurrentColorChanged;
		ColorSchemeMap.Clear();
		ColorSchemeMap[ThemeTypes.Light] = PieThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = PieThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap.Clear();
		LinearSchemeMap[ThemeTypes.Light] = PieThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = PieThemeColorPalettes.CreateLinearDarkSchemeCollection();
	}

	private void BarChartElement_CurrentColorChanged(ChartElement<PieVariable, Guid> obj)
	{
		RoundSetColor(Variables2, force: true);
	}

	public override void Close()
	{
		base.Close();
		ControlPickers.Dispose();
		CurrentColorChanged -= BarChartElement_CurrentColorChanged;
	}
}
