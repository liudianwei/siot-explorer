using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer;

[ValueConversion(typeof(bool), typeof(string))]
public class BoolToHasConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return "无";
		}
		if (!(bool)value)
		{
			return "无";
		}
		return "有";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return false;
		}
		if ("有" == (string)value)
		{
			return true;
		}
		return false;
	}
}
