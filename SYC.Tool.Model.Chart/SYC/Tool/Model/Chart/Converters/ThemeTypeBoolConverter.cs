using System;
using System.Globalization;
using System.Windows.Data;
using Chart.Model.Identity;

namespace SYC.Tool.Model.Chart.Converters;

public class ThemeTypeBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ThemeTypes && parameter is ThemeTypes)
		{
			return (ThemeTypes)value == (ThemeTypes)parameter;
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool && (bool)value && parameter is ThemeTypes)
		{
			return (ThemeTypes)parameter;
		}
		return Binding.DoNothing;
	}
}
