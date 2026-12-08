using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SYCCustomControl;

[ValueConversion(typeof(double), typeof(Thickness))]
public class DoubleThicknessConverrter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double num)
		{
			return new Thickness(num, num, num, num);
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
