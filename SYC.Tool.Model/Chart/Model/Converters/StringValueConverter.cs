using System;
using System.Globalization;
using System.Windows.Data;
using Chart.Model.Helpers;

namespace Chart.Model.Converters;

public class StringValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			Type type = value.GetType();
			if (TypeHelper.IsIntegerType(type))
			{
				if (TypeHelper.IsUnSignType(type))
				{
					return new StringValue((ulong)System.Convert.ChangeType(value, typeof(ulong)));
				}
				return new StringValue((long)System.Convert.ChangeType(value, typeof(long)));
			}
			if (TypeHelper.IsSingleType(type))
			{
				return new StringValue((decimal)System.Convert.ChangeType(value, typeof(decimal)));
			}
			if (type.IsEquivalentTo(typeof(string)))
			{
				return new StringValue(value.ToString());
			}
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is StringValue)
		{
			return ((StringValue)value).Origin;
		}
		return value;
	}
}
