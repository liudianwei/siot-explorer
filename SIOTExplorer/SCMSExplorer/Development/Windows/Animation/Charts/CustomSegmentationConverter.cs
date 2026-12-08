using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public class CustomSegmentationConverter : IValueConverter
{
	public static readonly CustomSegmentationConverter Instance = new CustomSegmentationConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value?.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int result = 0;
		if (int.TryParse(value?.ToString(), out result))
		{
			return result;
		}
		return 1;
	}
}
