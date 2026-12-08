using System;
using System.Globalization;
using System.Windows.Data;
using Chart.Dashboard.Data;

namespace Chart.Dashboard.Converters;

public class DashboardColorTypeBoolConverter : IValueConverter
{
	public static readonly DashboardColorTypeBoolConverter Instance = new DashboardColorTypeBoolConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DashboardColorTypes && parameter is DashboardColorTypes)
		{
			return (DashboardColorTypes)value == (DashboardColorTypes)parameter;
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool && (bool)value)
		{
			return parameter;
		}
		return Binding.DoNothing;
	}
}
