using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SCMSExplorer.Pages.Puppages;

public class TriggerTypeVisiablityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value?.ToString();
		string text2 = parameter?.ToString();
		return (!(text == text2)) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
