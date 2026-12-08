using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace SCMSExplorer.Development.Windows.Animation;

[ValueConversion(typeof(bool), typeof(Orientation))]
public class BoolOrientationConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool flag)
		{
			if (parameter?.ToString() == "rev")
			{
				flag = !flag;
			}
			return (!flag) ? Orientation.Vertical : Orientation.Horizontal;
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
