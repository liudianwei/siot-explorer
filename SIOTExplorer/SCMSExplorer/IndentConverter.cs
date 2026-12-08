using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace SCMSExplorer;

public class IndentConverter : IValueConverter
{
	public virtual double OffsetWidth { get; set; } = 30.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double offsetWidth = OffsetWidth;
		double num = 0.0;
		UIElement uIElement = value as TreeViewItem;
		while (uIElement.GetType() != typeof(TreeView))
		{
			uIElement = (UIElement)VisualTreeHelper.GetParent(uIElement);
			if (uIElement.GetType() == typeof(TreeViewItem))
			{
				num += offsetWidth;
			}
		}
		return new Thickness(0.0 - num, 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
