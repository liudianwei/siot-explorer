using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using ProductFlow.Settings;

namespace ProductFlow.Converters;

[ValueConversion(typeof(ProductInterval), typeof(Thickness))]
public class ProductIntervalConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ProductInterval)
		{
			ProductInterval interval = (ProductInterval)value;
			return new Thickness(interval.ColumnInterval.Value, interval.RowInterval.Value, interval.ColumnInterval.Value, interval.RowInterval.Value);
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
