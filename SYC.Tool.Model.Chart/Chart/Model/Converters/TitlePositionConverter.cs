using System;
using System.Globalization;
using System.Windows.Data;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

public abstract class TitlePositionConverter : IValueConverter
{
	public TitlePosition TargetPosition { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TitlePosition)
		{
			return (TitlePosition)value == TargetPosition;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool && (bool)value)
		{
			return TargetPosition;
		}
		return null;
	}
}
