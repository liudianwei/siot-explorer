using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace SCMSExplorer;

public class TreeViewLineMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null || values.Length < 2)
		{
			return false;
		}
		TreeViewItem container = (TreeViewItem)values[1];
		ItemsControl itemsControl = ItemsControl.ItemsControlFromItemContainer(container);
		if (itemsControl == null || itemsControl.ItemContainerGenerator == null || itemsControl.Items == null)
		{
			return false;
		}
		return itemsControl.ItemContainerGenerator.IndexFromContainer(container) == itemsControl.Items.Count - 1;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return new object[2] { false, false };
	}
}
