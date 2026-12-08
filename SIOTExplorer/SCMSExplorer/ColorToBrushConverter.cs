using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SCMSExplorer;

[ValueConversion(typeof(Color), typeof(Brush))]
public class ColorToBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is Color)
		{
			try
			{
				return new SolidColorBrush((Color)value);
			}
			catch
			{
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			try
			{
				return ((SolidColorBrush)value).Color;
			}
			catch
			{
			}
		}
		return null;
	}
}
