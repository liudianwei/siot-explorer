using System.Windows;
using System.Windows.Controls;

namespace SCMSExplorer;

public class TreeListView : TreeView
{
	public static readonly DependencyProperty ColumnCollectionProperty = DependencyProperty.Register("ColumnCollection", typeof(GridViewColumnCollection), typeof(TreeListView), new PropertyMetadata(null));

	public GridViewColumnCollection ColumnCollection
	{
		get
		{
			return (GridViewColumnCollection)GetValue(ColumnCollectionProperty);
		}
		set
		{
			SetValue(ColumnCollectionProperty, value);
		}
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new TreeListViewItem();
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is TreeListViewItem;
	}
}
