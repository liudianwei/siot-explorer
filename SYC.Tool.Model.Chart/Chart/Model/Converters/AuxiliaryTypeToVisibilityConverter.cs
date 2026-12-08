using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class AuxiliaryTypeToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is AuxiliaryLineTypes)
		{
			bool b = (AuxiliaryLineTypes)value == AuxiliaryLineTypes.Const;
			if (parameter?.ToString() == "rev")
			{
				b = !b;
			}
			return (!b) ? Visibility.Collapsed : Visibility.Visible;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DescribableValue<AuxiliaryLineTypes>)
		{
			return ((DescribableValue<AuxiliaryLineTypes>)value).Value;
		}
		return value;
	}
}
