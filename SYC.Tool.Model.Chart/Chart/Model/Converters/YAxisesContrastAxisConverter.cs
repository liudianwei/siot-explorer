using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class YAxisesContrastAxisConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is IEnumerable<ChartYAxis>)
		{
			IEnumerable<ChartYAxis> axis = (IEnumerable<ChartYAxis>)value;
			return (from x in Enumerable.Range(1, axis.Count())
				select new ContrastAxis(x, AxisTypes.Y)).ToArray();
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
