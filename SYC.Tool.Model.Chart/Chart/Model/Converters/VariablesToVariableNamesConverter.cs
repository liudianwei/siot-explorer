using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class VariablesToVariableNamesConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is IEnumerable<VariableInfoBase>)
		{
			return ((IEnumerable<VariableInfoBase>)value).Select((VariableInfoBase v) => v.VariableName).ToArray();
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
