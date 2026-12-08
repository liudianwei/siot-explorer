using System;
using System.Globalization;
using System.Windows.Data;
using Chart.Model;

namespace SYCUserControl;

public class StringValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is StringValue)
		{
			return ((StringValue)value).Origin;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			return new StringValue(value.ToString());
		}
		return StringValue.Empty;
	}
}
