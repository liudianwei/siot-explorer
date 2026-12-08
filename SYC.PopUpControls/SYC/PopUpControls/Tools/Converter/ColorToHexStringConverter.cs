using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SYC.PopUpControls.Tools.Converter;

[ValueConversion(typeof(SolidColorBrush), typeof(string))]
public class ColorToHexStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush)
		{
			Color color = ((SolidColorBrush)value).Color;
			if (color.A >= byte.MaxValue)
			{
				return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
			}
			return $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
		}
		return "";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			try
			{
				object color = ColorConverter.ConvertFromString(value.ToString());
				if (color is Color)
				{
					return new SolidColorBrush((Color)color);
				}
			}
			catch
			{
				return new SolidColorBrush();
			}
			return new SolidColorBrush();
		}
		return new SolidColorBrush();
	}
}
