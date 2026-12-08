using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SYCUserControl;

public class BoolToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool isTrue = false;
		if (!bool.TryParse(value.ToString(), out isTrue))
		{
			return Visibility.Collapsed;
		}
		if (isTrue)
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((Visibility)value == Visibility.Visible)
		{
			return true;
		}
		return false;
	}
}
