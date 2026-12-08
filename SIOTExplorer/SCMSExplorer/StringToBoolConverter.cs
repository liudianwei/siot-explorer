using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer;

public class StringToBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return false;
		}
		if (value.ToString() == "1")
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(bool)value)
		{
			return "0";
		}
		return "1";
	}
}
