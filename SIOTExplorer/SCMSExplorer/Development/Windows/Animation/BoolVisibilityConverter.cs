using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SCMSExplorer.Development.Windows.Animation;

[ValueConversion(typeof(bool), typeof(Visibility))]
public class BoolVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool flag)
		{
			if (parameter?.ToString() == "rev")
			{
				flag = !flag;
			}
			return (!flag) ? Visibility.Collapsed : Visibility.Visible;
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
