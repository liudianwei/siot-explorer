using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SCMSExplorer;

[ValueConversion(typeof(DateTime), typeof(Brush))]
public class AuthTimeToColorConverter : IValueConverter
{
	private static readonly Brush NormalBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#838383"));

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DateTime dateTime && (dateTime - DateTime.Now).TotalDays < 30.0)
		{
			return Brushes.Red;
		}
		return NormalBrush;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
