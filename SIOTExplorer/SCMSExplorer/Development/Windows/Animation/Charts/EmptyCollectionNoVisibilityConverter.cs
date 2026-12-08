using System;
using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public class EmptyCollectionNoVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is IEnumerable)
		{
			int num = 0;
			IEnumerator enumerator = ((IEnumerable)value).GetEnumerator();
			while (enumerator.MoveNext())
			{
				num++;
			}
			bool flag = num != 0;
			if (parameter?.ToString() == "rev")
			{
				flag = !flag;
			}
			return (!flag) ? Visibility.Collapsed : Visibility.Visible;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
