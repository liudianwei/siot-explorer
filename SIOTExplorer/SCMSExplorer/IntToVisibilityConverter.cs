using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SCMSExplorer;

[ValueConversion(typeof(Enum), typeof(Visibility))]
public class IntToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((int)value != int.Parse(parameter.ToString())) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
