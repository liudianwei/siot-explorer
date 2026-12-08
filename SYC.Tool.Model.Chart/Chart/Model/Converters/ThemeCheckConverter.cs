using System;
using System.Globalization;
using System.Windows.Data;

namespace Chart.Model.Converters;

public class ThemeCheckConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int)
		{
			int index = 0;
			if (int.TryParse(parameter?.ToString(), out index))
			{
				return (int)value == index;
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool && (bool)value)
		{
			return parameter;
		}
		return value;
	}
}
