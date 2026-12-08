using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer;

public class EqualsToBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return value == parameter;
		}
		return value.ToString() == parameter.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(bool)value)
		{
			return null;
		}
		return parameter.ToString();
	}
}
