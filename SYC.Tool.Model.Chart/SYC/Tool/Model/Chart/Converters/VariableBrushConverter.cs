using System;
using System.Globalization;
using System.Windows.Data;
using Chart.Model.Identity;

namespace SYC.Tool.Model.Chart.Converters;

public class VariableBrushConverter<TId> : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is VariableInfoBase<TId>)
		{
			return ((VariableInfoBase<TId>)value).CreateBrush();
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
