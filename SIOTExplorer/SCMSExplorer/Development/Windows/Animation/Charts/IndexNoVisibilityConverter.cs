using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public class IndexNoVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int)
		{
			int result = 0;
			if (int.TryParse(parameter?.ToString(), out result))
			{
				return (result == (int)value) ? Visibility.Collapsed : Visibility.Visible;
			}
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
