using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Chart.Model.Datas.Filters;

namespace SYCUserControl;

public class Value2VisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is NumericalComparerTypes)
		{
			return ((NumericalComparerTypes)value != NumericalComparerTypes.Section) ? Visibility.Collapsed : Visibility.Visible;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
