using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

[ValueConversion(typeof(ColorEntity), typeof(SolidColorBrush))]
public class ColorBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ColorEntity)
		{
			return new SolidColorBrush((ColorEntity)value);
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush)
		{
			return (ColorEntity)((SolidColorBrush)value).Color;
		}
		return Binding.DoNothing;
	}
}
