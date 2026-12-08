using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer;

public class StringIsNullConverter : IValueConverter
{
	public string NullString { get; set; } = "-";

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (string.IsNullOrEmpty(value?.ToString()))
		{
			return NullString;
		}
		return value?.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value?.ToString() == NullString)
		{
			return null;
		}
		return value?.ToString();
	}
}
