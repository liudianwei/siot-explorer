using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ProtocalManagement;

[ValueConversion(typeof(bool), typeof(Visibility))]
public class NotBoolToVisibilityConverter : IValueConverter
{
	public bool CollapseWhenInvisible { get; set; }

	public Visibility FalseVisible
	{
		get
		{
			if (CollapseWhenInvisible)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Hidden;
		}
	}

	public NotBoolToVisibilityConverter()
		: this(collapsewhenInvisible: true)
	{
	}

	public NotBoolToVisibilityConverter(bool collapsewhenInvisible)
	{
		CollapseWhenInvisible = collapsewhenInvisible;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return Visibility.Visible;
		}
		return ((bool)value) ? FalseVisible : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return true;
		}
		return (Visibility)value != Visibility.Visible;
	}
}
