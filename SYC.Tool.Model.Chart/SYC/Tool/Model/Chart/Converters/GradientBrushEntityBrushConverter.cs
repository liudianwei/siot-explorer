using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media;
using Chart.Model.Identity;

namespace SYC.Tool.Model.Chart.Converters;

public abstract class GradientBrushEntityBrushConverter : IValueConverter
{
	protected abstract GradientBrush CreateBrush();

	public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is GradientBrushEntity)
		{
			GradientBrushEntity entity = (GradientBrushEntity)value;
			GradientBrush gradientBrush = CreateBrush();
			gradientBrush.GradientStops = new GradientStopCollection(entity.GradientStops.Select((GradientStopEntity x) => new GradientStop(x.Color.MediaColor, x.Offset)));
			return gradientBrush;
		}
		return Binding.DoNothing;
	}

	public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
