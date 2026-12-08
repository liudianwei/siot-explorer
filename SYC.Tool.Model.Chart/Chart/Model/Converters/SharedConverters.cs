using System;
using System.Windows.Data;
using SYC.Tool.Model.Chart.Converters;

namespace Chart.Model.Converters;

public static class SharedConverters
{
	public static IValueConverter TimeTypeConverter { get; } = new TimeTypeConverter();

	public static IValueConverter TimeSettingConverter { get; } = new TimeSettingConverter();

	public static IValueConverter DataSourceConverter { get; } = new DataSourceConverter();

	public static IValueConverter ValueMethodConverter { get; } = new ValueMethodConverter();

	public static IValueConverter XAxisSettingConverter { get; } = new XAxisSettingConverter();

	public static IValueConverter FilterTypeConverter { get; } = new FilterTypeConverter();

	public static IValueConverter DataTypeDescConverter { get; } = new DataTypeDescConverter();

	public static IValueConverter ColorBrushConverter { get; } = new ColorBrushConverter();

	public static IValueConverter EntityBrushConverter { get; } = new EntityBrushConverter();

	public static IValueConverter LeftTitlePositionConverter { get; } = new LeftTitlePositionConverter();

	public static IValueConverter CenterTitlePositionConverter { get; } = new CenterTitlePositionConverter();

	public static IValueConverter RightTitlePositionConverter { get; } = new RightTitlePositionConverter();

	public static IValueConverter StringValueConverter { get; } = new StringValueConverter();

	public static IValueConverter RightLegendConverter { get; } = new RightLegendConverter();

	public static IValueConverter LeftLegendConverter { get; } = new LeftLegendConverter();

	public static IValueConverter BottomLegendConverter { get; } = new BottomLegendConverter();

	public static IValueConverter TopLegendConverter { get; } = new TopLegendConverter();

	public static IValueConverter CenterLegendConverter { get; } = new CenterLegendConverter();

	public static IValueConverter LeftTopLegendConverter { get; } = new LeftTopLegendConverter();

	public static IValueConverter LeftBottomLegendConverter { get; } = new LeftBottomLegendConverter();

	public static IValueConverter RightBottomLegendConverter { get; } = new RightBottomLegendConverter();

	public static IValueConverter RightTopLegendConverter { get; } = new RightTopLegendConverter();

	public static IValueConverter HorizontallyLegendConverter { get; } = new HorizontallyLegendConverter();

	public static IValueConverter VerticallyLegendConverter { get; } = new VerticallyLegendConverter();

	public static IValueConverter TopCenterLegendConverter { get; } = new TopCenterLegendConverter();

	public static IValueConverter BottomCenterLegendConverter { get; } = new BottomCenterLegendConverter();

	public static IValueConverter LeftCenterLegendConverter { get; } = new LeftCenterLegendConverter();

	public static IValueConverter RightCenterLegendConverter { get; } = new RightCenterLegendConverter();

	public static IValueConverter ThemeCheckConverter { get; } = new ThemeCheckConverter();

	public static IValueConverter VariablesToVariableNamesConverter { get; } = new VariablesToVariableNamesConverter();

	public static IValueConverter AuxiliaryTypeConverter { get; } = new AuxiliaryTypeConverter();

	public static IValueConverter AuxiliaryTypeToVisibilityConverter { get; } = new AuxiliaryTypeToVisibilityConverter();

	public static IValueConverter YAxisesContrastAxisConverter { get; } = new YAxisesContrastAxisConverter();

	public static IValueConverter NullableFloatConverter { get; } = new NullableFloatConverter();

	public static IValueConverter DataTypeConverter { get; } = new DataTypeConverter();

	public static IValueConverter NumericalComparerTypeConverter { get; } = new NumericalComparerTypeConverter();

	public static IValueConverter LinearBrushEntityBrushConverter { get; } = new LinearBrushEntityBrushConverter();

	public static IValueConverter IntVariableBrushConverter { get; } = new VariableBrushConverter<int>();

	public static IValueConverter GuidVariableBrushConverter { get; } = new VariableBrushConverter<Guid>();

	public static IValueConverter ThemeTypeBoolConverter { get; } = new ThemeTypeBoolConverter();
}
