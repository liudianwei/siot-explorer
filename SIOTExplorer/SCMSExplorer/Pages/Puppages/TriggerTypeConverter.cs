using System;
using System.Globalization;
using System.Windows.Data;

namespace SCMSExplorer.Pages.Puppages;

public class TriggerTypeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value?.ToString();
		string text2 = parameter?.ToString();
		return text == text2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			if (parameter == null)
			{
				return null;
			}
			return int.Parse(parameter?.ToString());
		}
		return -1;
	}
}
