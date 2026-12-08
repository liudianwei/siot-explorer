using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SYCCustomControl;

[ValueConversion(typeof(Thickness), typeof(Thickness))]
public class InnerShadowMarginConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return new Thickness(-12.0);
		}
		Thickness marginThickness = (Thickness)value;
		if (marginThickness.Bottom > 0.0)
		{
			return new Thickness(0.0 - marginThickness.Bottom - 2.0);
		}
		if (marginThickness.Top > 0.0)
		{
			return new Thickness(0.0 - marginThickness.Top - 2.0);
		}
		if (marginThickness.Left > 0.0)
		{
			return new Thickness(0.0 - marginThickness.Left - 2.0);
		}
		if (marginThickness.Right > 0.0)
		{
			return new Thickness(0.0 - marginThickness.Right - 2.0);
		}
		return new Thickness(-12.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
