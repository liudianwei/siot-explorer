using System;
using System.Globalization;
using System.Windows.Data;

namespace Chart.Model.Converters;

public abstract class DescribableValueConverter<TValue> : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TValue dst)
		{
			return GetDescribableValue(dst);
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DescribableValue<TValue>)
		{
			return ((DescribableValue<TValue>)value).Value;
		}
		return value;
	}

	protected abstract DescribableValue<TValue> GetDescribableValue(TValue value);
}
