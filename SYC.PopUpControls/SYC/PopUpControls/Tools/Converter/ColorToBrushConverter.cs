using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SYC.PopUpControls.Tools.Converter;

[ValueConversion(typeof(Color), typeof(SolidColorBrush))]
public class ColorToBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Color)
		{
			return new SolidColorBrush((Color)value);
		}
		return new SolidColorBrush(Colors.White);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush)
		{
			return ((SolidColorBrush)value).Color;
		}
		return Colors.White;
	}
}
