using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer.Development;

public class ImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return "pack://siteoforigin:,,,/Images/" + value.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
