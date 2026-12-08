using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace SCMSExplorer.Pages.Puppages;

public class IndentConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 30.0;
		double num2 = 0.0;
		UIElement uIElement = value as TreeViewItem;
		while (uIElement.GetType() != typeof(TreeView))
		{
			uIElement = (UIElement)VisualTreeHelper.GetParent(uIElement);
			if (uIElement.GetType() == typeof(TreeViewItem))
			{
				num2 += num;
			}
		}
		return new Thickness(0.0 - num2, 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
