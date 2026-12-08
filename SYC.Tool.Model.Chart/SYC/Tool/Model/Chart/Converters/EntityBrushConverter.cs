using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media;
using Chart.Model.Identity;

namespace SYC.Tool.Model.Chart.Converters;

public class EntityBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ColorEntity)
		{
			return new SolidColorBrush(((ColorEntity)value).MediaColor);
		}
		if (value is LinearBrushEntity)
		{
			LinearBrushEntity entity = (LinearBrushEntity)value;
			return new LinearGradientBrush
			{
				GradientStops = new GradientStopCollection(entity.GradientStops.Select((GradientStopEntity x) => new GradientStop(x.Color, x.Offset)))
			};
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush)
		{
			return (ColorEntity)((SolidColorBrush)value).Color;
		}
		if (value is LinearGradientBrush)
		{
			LinearGradientBrush brush = (LinearGradientBrush)value;
			if (brush.GradientStops != null)
			{
				return new LinearBrushEntity(brush.GradientStops.Select((GradientStop x) => new GradientStopEntity(x.Color, x.Offset)));
			}
			new LinearBrushEntity();
		}
		return Binding.DoNothing;
	}
}
