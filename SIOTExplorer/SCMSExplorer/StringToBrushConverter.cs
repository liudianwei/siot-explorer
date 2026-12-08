using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SCMSExplorer;

[ValueConversion(typeof(string), typeof(Brush))]
public class StringToBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is string)
		{
			try
			{
				string text = value as string;
				return (Brush)new BrushConverter().ConvertFromString(text);
			}
			catch
			{
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			try
			{
				return ((Brush)value).ToString();
			}
			catch
			{
			}
		}
		return null;
	}
}
