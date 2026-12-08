using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer.Development.Windows.Animation;

internal class GroupNameConverter : IValueConverter
{
	public static readonly GroupNameConverter Instance = new GroupNameConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value.GetHashCode() + parameter.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
