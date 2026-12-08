using System;
using System.Globalization;
using System.Windows.Data;

namespace Chart.Model.Converters;

public class NullableFloatConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is float?)
		{
			return value?.ToString() ?? string.Empty;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			float f = 0f;
			if (float.TryParse(value.ToString(), out f))
			{
				return f;
			}
		}
		return null;
	}
}
