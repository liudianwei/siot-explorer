using System;
using System.Linq;
using System.Windows.Media;
using Chart.Dashboard.Attributes;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Newtonsoft.Json;

namespace Chart.Dashboard.Data;

[Serializable]
public class DashboardChartElement : ChartElement<DashboardVariable, Guid>, IControlControllable, IMultipleDataElement
{
	private static readonly Color DashboardDarkBackground = Color.FromArgb(10, 0, 0, 0);

	private static readonly Color DashboardLightBackground = Color.FromArgb(10, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private static readonly Color DetailDarkBackground = Colors.White;

	private static readonly Color DetailLightBackground = Color.FromArgb(byte.MaxValue, byte.MaxValue, 174, 125);

	public static DescribableValue<DataSourceTypes>[] SelectableSources = new DescribableValue<DataSourceTypes>[2]
	{
		new DescribableValue<DataSourceTypes>("实时数据", DataSourceTypes.Realy),
		new DescribableValue<DataSourceTypes>("外部数据", DataSourceTypes.External)
	};

	public static readonly ColorEntity VariableLightColor = Colors.Black;

	public static readonly ColorEntity VariableDarkColor = Colors.White;

	private DashboardLabel label;

	private DashboardColorTypes colorType;

	private bool showRingBackground;

	private ColorEntity detailColor;

	public ColorEntity DetailColor
	{
		get
		{
			return detailColor;
		}
		set
		{
			RaisePropertyChanged(ref detailColor, value, "DetailColor");
		}
	}

	public bool ShowRingBackground
	{
		get
		{
			return showRingBackground;
		}
		set
		{
			RaisePropertyChanged(ref showRingBackground, value, "ShowRingBackground");
		}
	}

	public DashboardColorTypes ColorType
	{
		get
		{
			return colorType;
		}
		set
		{
			RaisePropertyChanged(ref colorType, value, "ColorType");
			DashboardRange range = Variable.Range;
			switch (value)
			{
			case DashboardColorTypes.Monochrome:
				range.ExcessScale = 0;
				range.WarnScale = 0;
				range.NormalScale = 100;
				break;
			case DashboardColorTypes.Multicolor:
				range.NormalScale = 20;
				range.WarnScale = 20;
				range.ExcessScale = 60;
				if (SelectedColorScheme != null)
				{
					range.NormalColor = SelectedColorScheme.RoundGet(0);
					range.ExcessColor = SelectedColorScheme.RoundGet(1);
					range.WarnColor = SelectedColorScheme.RoundGet(2);
				}
				break;
			}
		}
	}

	[Redirect(true, new string[] { "title" })]
	public DashboardChartTitle Title { get; }

	[NotDeep]
	[NotMonitor]
	public ExternalData ExternalData { get; }

	[Redirect(true, new string[] { "tooltip", "formatter" })]
	[ThrowupInnerChanged]
	[DashboardLabelDecorator]
	public DashboardLabel Label
	{
		get
		{
			return label;
		}
		set
		{
			RaisePropertyChanged(ref label, value, "Label");
		}
	}

	[NotMonitor]
	public override VariableCollection<DashboardVariable, Guid> Variables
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

	[JsonIgnore]
	public override ColorScheme SelectedColorScheme => base.SelectedColorScheme;

	[Redirect(true, new string[] { "series" })]
	[ThrowupInnerChanged]
	[DashboardVariableDecorator]
	public DashboardVariable Variable => Variables.First();

	public DashboardChartElement()
	{
		Variables.Add(new DashboardVariable
		{
			VariableName = ChartElement<DashboardVariable, Guid>.DefaultVariableName,
			Descript = "工件的完成率",
			DimensionName = "完成率",
			Unit = "%",
			ValueDigit = 0u,
			Value = 50f,
			Color = VariableLightColor
		});
		Label = new DashboardLabel();
		Width = 597.0;
		Height = 381.0;
		DataSource = SelectableSources[0];
		BackgroundColor = Colors.White;
		Title = new DashboardChartTitle
		{
			Title = "仪表盘",
			Color = ChartElement<DashboardVariable, Guid>.LightTitleForegroundColor
		};
		ExternalData = new ExternalData();
		foreach (FilterControlPicker item in FilterControlPickerMaker.MakeControlPicker(FilterControlPickerTypes.All))
		{
			ControlPickers.Add(item);
		}
		ColorSchemeMap[ThemeTypes.Light] = DashboardThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = DashboardThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap[ThemeTypes.Light] = DashboardThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = DashboardThemeColorPalettes.CreateLinearDarkSchemeCollection();
		DetailColor = DetailLightBackground;
		ColorType = DashboardColorTypes.Monochrome;
		ShowRingBackground = true;
		UpdateSchemes();
		FlushColorSchemeNotNotify();
		Subject();
		SelectedLinearSchemeIndex = 0;
		UpdateSchemes();
	}

	public override void Subject()
	{
		base.Subject();
		ExternalData.FilterSettingItems.Subject();
		CurrentColorChanged -= OnChartElementCurrentColorChanged;
		ColorSchemeMap.Clear();
		ColorSchemeMap[ThemeTypes.Light] = DashboardThemeColorPalettes.CreateLightColorSchemeCollection();
		ColorSchemeMap[ThemeTypes.Dark] = DashboardThemeColorPalettes.CreateDarkColorSchemeCollection();
		LinearSchemeMap.Clear();
		LinearSchemeMap[ThemeTypes.Light] = DashboardThemeColorPalettes.CreateLinearLightSchemeCollection();
		LinearSchemeMap[ThemeTypes.Dark] = DashboardThemeColorPalettes.CreateLinearDarkSchemeCollection();
	}

	public override void Close()
	{
		base.Close();
		ExternalData.FilterSettingItems.Dispose();
	}

	protected override void OnThemeTypeChanged()
	{
		if (ThemeType == ThemeTypes.Dark)
		{
			Variable.Color = VariableDarkColor;
			Title.Color = ChartElement<DashboardVariable, Guid>.DarkTitleForegroundColor;
			DetailColor = DetailDarkBackground;
			Variable.Range.ScaleColor = DashboardRange.defaultScaleDarkColor;
		}
		else
		{
			Variable.Color = VariableLightColor;
			Title.Color = ChartElement<DashboardVariable, Guid>.LightTitleForegroundColor;
			DetailColor = DetailLightBackground;
			Variable.Range.ScaleColor = DashboardRange.defaultScaleLightColor;
		}
		base.OnThemeTypeChanged();
	}

	protected override void RoundSetLinear(VariableCollection<DashboardVariable, Guid> variables)
	{
		Variable.Range.NormalLinearColor = (LinearBrushEntity)RoundGetLinear(0);
	}

	protected override void OnSelectedLinearSchemeIndexFail(int index)
	{
	}
}
