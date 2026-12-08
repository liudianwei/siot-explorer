using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer;

[ValueConversion(typeof(double), typeof(double))]
public class DigitalToPercentage : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (double)value * 100.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			if (double.TryParse(value.ToString(), out var result))
			{
				return result / 100.0;
			}
			return 1.0;
		}
		try
		{
			return (double)value / 100.0;
		}
		catch
		{
			return 1.0;
		}
	}
}
