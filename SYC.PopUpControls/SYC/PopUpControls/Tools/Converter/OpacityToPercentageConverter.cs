using System;
using System.Globalization;
using System.Windows.Data;

namespace SYC.PopUpControls.Tools.Converter;

[ValueConversion(typeof(byte), typeof(string))]
public class OpacityToPercentageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is byte)
		{
			return $"{(double)(int)(byte)value / 255.0:P0}";
		}
		return "100%";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			if (byte.TryParse(value.ToString().Substring(0, value.ToString().Length - 1), out var a))
			{
				return a;
			}
			return 255;
		}
		return 255;
	}
}
