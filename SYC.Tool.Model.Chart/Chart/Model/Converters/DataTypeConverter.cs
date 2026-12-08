using System;
using System.Globalization;
using System.Windows.Data;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class DataTypeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DataTypes)
		{
			return (int)value;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int)
		{
			return (DataTypes)value;
		}
		return null;
	}
}
