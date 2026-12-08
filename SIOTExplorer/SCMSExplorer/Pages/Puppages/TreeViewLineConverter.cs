using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace SCMSExplorer.Pages.Puppages;

public class TreeViewLineConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		TreeViewItem container = (TreeViewItem)value;
		ItemsControl itemsControl = ItemsControl.ItemsControlFromItemContainer(container);
		return itemsControl.ItemContainerGenerator.IndexFromContainer(container) == itemsControl.Items.Count - 1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return false;
	}
}
