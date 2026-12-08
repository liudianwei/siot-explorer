using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SYCUserControl;

public partial class TreeButtonUC : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ShowContentProperty = DependencyProperty.Register("ShowContent", typeof(string), typeof(TreeButtonUC), new PropertyMetadata(null));

	public static readonly DependencyProperty ButtonHeightProperty = DependencyProperty.Register("ButtonHeight", typeof(double), typeof(TreeButtonUC), new PropertyMetadata(30.0));

	public static readonly DependencyProperty TreeItemsProperty = DependencyProperty.Register("TreeItems", typeof(List<TreeItem>), typeof(TreeButtonUC), new PropertyMetadata(null));

	public static readonly DependencyProperty SelectedPopupItemProperty = DependencyProperty.Register("SelectedPopupItem", typeof(TreeItem), typeof(TreeButtonUC), new PropertyMetadata(null));

	public static readonly RoutedEvent ItemSelectEvent = EventManager.RegisterRoutedEvent("ItemSelect", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(TreeButtonUC));

	public string ShowContent
	{
		get
		{
			return (string)GetValue(ShowContentProperty);
		}
		set
		{
			SetValue(ShowContentProperty, value);
		}
	}

	public double ButtonHeight
	{
		get
		{
			return (double)GetValue(ButtonHeightProperty);
		}
		set
		{
			SetValue(ButtonHeightProperty, value);
		}
	}

	public List<TreeItem> TreeItems
	{
		get
		{
			return (List<TreeItem>)GetValue(TreeItemsProperty);
		}
		set
		{
			SetValue(TreeItemsProperty, value);
		}
	}

	public TreeItem SelectedPopupItem
	{
		get
		{
			return (TreeItem)GetValue(SelectedPopupItemProperty);
		}
		set
		{
			SetValue(SelectedPopupItemProperty, value);
		}
	}

	public event RoutedEventHandler ItemSelect
	{
		add
		{
			AddHandler(ItemSelectEvent, value);
		}
		remove
		{
			RemoveHandler(ItemSelectEvent, value);
		}
	}

	public TreeButtonUC()
	{
		InitializeComponent();
		Width = 180.0;
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		popup.IsOpen = false;
		popup.IsOpen = true;
	}

	private void treeView_Selected(object sender, RoutedEventArgs e)
	{
		if (!(e.OriginalSource is TreeViewItem treeViewItem))
		{
			ShowContent = "";
			return;
		}
		SelectedPopupItem = treeViewItem.DataContext as TreeItem;
		if (SelectedPopupItem == null)
		{
			ShowContent = "";
		}
		else if (ShowContent != SelectedPopupItem.Name)
		{
			ShowContent = SelectedPopupItem.Name;
			RaiseItemSelectEvent();
			popup.IsOpen = false;
		}
	}

	private void RaiseItemSelectEvent()
	{
		RoutedEventArgs args = new RoutedEventArgs(ItemSelectEvent, this);
		RaiseEvent(args);
	}
}
