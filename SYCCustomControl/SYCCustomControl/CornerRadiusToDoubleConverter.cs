using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SYCCustomControl;

[ValueConversion(typeof(CornerRadius), typeof(double))]
public class CornerRadiusToDoubleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return 0.0;
		}
		return ((CornerRadius)value).TopLeft;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return new CornerRadius((double)value);
	}
}
