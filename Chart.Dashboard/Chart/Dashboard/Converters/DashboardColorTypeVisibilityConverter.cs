using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Chart.Dashboard.Data;

namespace Chart.Dashboard.Converters;

public class DashboardColorTypeVisibilityConverter : IValueConverter
{
	public static readonly DashboardColorTypeVisibilityConverter Instance = new DashboardColorTypeVisibilityConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DashboardColorTypes && parameter is DashboardColorTypes)
		{
			return ((DashboardColorTypes)value != (DashboardColorTypes)parameter) ? Visibility.Collapsed : Visibility.Visible;
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Visibility && (Visibility)value == Visibility.Visible)
		{
			return parameter;
		}
		return Binding.DoNothing;
	}
}
