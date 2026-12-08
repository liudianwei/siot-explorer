using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SYCUserControl;

public class BoolVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool b)
		{
			if (parameter?.ToString() == "rev")
			{
				b = !b;
			}
			return (!b) ? Visibility.Collapsed : Visibility.Visible;
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
