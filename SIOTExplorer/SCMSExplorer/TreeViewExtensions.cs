using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SCMSExplorer;

public class TreeViewExtensions : DependencyObject
{
	public static readonly DependencyProperty EnableMultiSelectProperty = DependencyProperty.RegisterAttached("EnableMultiSelect", typeof(bool), typeof(TreeViewExtensions), new FrameworkPropertyMetadata(false)
	{
		PropertyChangedCallback = EnableMultiSelectChanged,
		BindsTwoWayByDefault = true
	});

	public static DependencyProperty SelectedItemsProperty = DependencyProperty.RegisterAttached("SelectedItems", typeof(IList), typeof(TreeViewExtensions), new PropertyMetadata(null));

	private static readonly DependencyProperty AnchorItemProperty = DependencyProperty.RegisterAttached("AnchorItem", typeof(TreeViewItem), typeof(TreeViewExtensions), new PropertyMetadata(null));

	public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(TreeViewExtensions), new PropertyMetadata(false)
	{
		PropertyChangedCallback = RealSelectedChanged
	});

	public static bool GetEnableMultiSelect(DependencyObject obj)
	{
		return (bool)obj.GetValue(EnableMultiSelectProperty);
	}

	public static void SetEnableMultiSelect(DependencyObject obj, bool value)
	{
		obj.SetValue(EnableMultiSelectProperty, value);
	}

	public static IList GetSelectedItems(DependencyObject obj)
	{
		return (IList)obj.GetValue(SelectedItemsProperty);
	}

	public static void SetSelectedItems(DependencyObject obj, IList value)
	{
		obj.SetValue(SelectedItemsProperty, value);
	}

	private static TreeViewItem GetAnchorItem(DependencyObject obj)
	{
		return (TreeViewItem)obj.GetValue(AnchorItemProperty);
	}

	private static void SetAnchorItem(DependencyObject obj, TreeViewItem value)
	{
		obj.SetValue(AnchorItemProperty, value);
	}

	public static bool GetIsSelected(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsSelectedProperty);
	}

	public static void SetIsSelected(DependencyObject obj, bool value)
	{
		obj.SetValue(IsSelectedProperty, value);
	}

	private static void EnableMultiSelectChanged(DependencyObject s, DependencyPropertyChangedEventArgs args)
	{
		TreeView treeView = (TreeView)s;
		bool flag = (bool)args.OldValue;
		bool flag2 = (bool)args.NewValue;
		if (flag)
		{
			treeView.RemoveHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(ItemClicked));
			treeView.RemoveHandler(UIElement.KeyDownEvent, new KeyEventHandler(KeyDown));
		}
		if (flag2)
		{
			treeView.AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(ItemClicked), handledEventsToo: true);
			treeView.AddHandler(UIElement.KeyDownEvent, new KeyEventHandler(KeyDown));
		}
	}

	private static TreeView GetTree(TreeViewItem item)
	{
		Func<DependencyObject, DependencyObject> func = (DependencyObject o) => VisualTreeHelper.GetParent(o);
		FrameworkElement arg = item;
		while (!(func(arg) is TreeView))
		{
			arg = (FrameworkElement)func(arg);
		}
		return (TreeView)func(arg);
	}

	private static void RealSelectedChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		TreeViewItem treeViewItem = (TreeViewItem)sender;
		IList selectedItems = GetSelectedItems(GetTree(treeViewItem));
		if (selectedItems == null)
		{
			return;
		}
		if (GetIsSelected(treeViewItem))
		{
			try
			{
				selectedItems.Add(treeViewItem.DataContext);
				return;
			}
			catch (ArgumentException)
			{
				return;
			}
		}
		selectedItems.Remove(treeViewItem.DataContext);
	}

	private static void KeyDown(object sender, KeyEventArgs e)
	{
		TreeView tree = (TreeView)sender;
		if (e.Key != Key.A || e.KeyboardDevice.Modifiers != ModifierKeys.Control)
		{
			return;
		}
		foreach (TreeViewItem expandedTreeViewItem in GetExpandedTreeViewItems(tree))
		{
			SetIsSelected(expandedTreeViewItem, value: true);
		}
		e.Handled = true;
	}

	private static void ItemClicked(object sender, MouseButtonEventArgs e)
	{
		TreeViewItem treeViewItem = FindTreeViewItem(e.OriginalSource);
		if (treeViewItem == null)
		{
			return;
		}
		TreeView tree = (TreeView)sender;
		switch (e.ChangedButton)
		{
		case MouseButton.Right:
			if ((Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) == 0)
			{
				if (GetIsSelected(treeViewItem))
				{
					UpdateAnchorAndActionItem(tree, treeViewItem);
				}
				else
				{
					MakeSingleSelection(tree, treeViewItem);
				}
			}
			break;
		case MouseButton.Left:
			if ((Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) != (ModifierKeys.Control | ModifierKeys.Shift))
			{
				if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
				{
					MakeToggleSelection(tree, treeViewItem);
				}
				else if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
				{
					MakeAnchorSelection(tree, treeViewItem, clearCurrent: true);
				}
				else
				{
					MakeSingleSelection(tree, treeViewItem);
				}
			}
			break;
		}
	}

	private static TreeViewItem FindTreeViewItem(object obj)
	{
		if (!(obj is DependencyObject dependencyObject))
		{
			return null;
		}
		if (dependencyObject is TreeViewItem)
		{
			return (TreeViewItem)dependencyObject;
		}
		return FindTreeViewItem(VisualTreeHelper.GetParent(dependencyObject));
	}

	private static IEnumerable<TreeViewItem> GetExpandedTreeViewItems(ItemsControl tree)
	{
		for (int i = 0; i < tree.Items.Count; i++)
		{
			TreeViewItem item = (TreeViewItem)tree.ItemContainerGenerator.ContainerFromIndex(i);
			if (item == null)
			{
				continue;
			}
			yield return item;
			if (!item.IsExpanded)
			{
				continue;
			}
			foreach (TreeViewItem expandedTreeViewItem in GetExpandedTreeViewItems(item))
			{
				yield return expandedTreeViewItem;
			}
		}
	}

	private static void MakeAnchorSelection(TreeView tree, TreeViewItem actionItem, bool clearCurrent)
	{
		if (GetAnchorItem(tree) == null)
		{
			List<TreeViewItem> selectedTreeViewItems = GetSelectedTreeViewItems(tree);
			if (selectedTreeViewItems.Count > 0)
			{
				SetAnchorItem(tree, selectedTreeViewItems[selectedTreeViewItems.Count - 1]);
			}
			else
			{
				SetAnchorItem(tree, GetExpandedTreeViewItems(tree).Skip(3).FirstOrDefault());
			}
			if (GetAnchorItem(tree) == null)
			{
				return;
			}
		}
		TreeViewItem anchorItem = GetAnchorItem(tree);
		IEnumerable<TreeViewItem> expandedTreeViewItems = GetExpandedTreeViewItems(tree);
		bool flag = false;
		foreach (TreeViewItem item in expandedTreeViewItems)
		{
			bool flag2 = item == anchorItem || item == actionItem;
			if (flag2)
			{
				flag = !flag;
			}
			if (flag | flag2)
			{
				SetIsSelected(item, value: true);
				continue;
			}
			if (clearCurrent)
			{
				SetIsSelected(item, value: false);
				continue;
			}
			break;
		}
	}

	private static List<TreeViewItem> GetSelectedTreeViewItems(TreeView tree)
	{
		return (from i in GetExpandedTreeViewItems(tree)
			where GetIsSelected(i)
			select i).ToList();
	}

	private static void MakeSingleSelection(TreeView tree, TreeViewItem item)
	{
		foreach (TreeViewItem expandedTreeViewItem in GetExpandedTreeViewItems(tree))
		{
			if (expandedTreeViewItem != null)
			{
				if (expandedTreeViewItem != item)
				{
					SetIsSelected(expandedTreeViewItem, value: false);
				}
				else
				{
					SetIsSelected(expandedTreeViewItem, value: true);
				}
			}
		}
		UpdateAnchorAndActionItem(tree, item);
	}

	private static void MakeToggleSelection(TreeView tree, TreeViewItem item)
	{
		SetIsSelected(item, !GetIsSelected(item));
		UpdateAnchorAndActionItem(tree, item);
	}

	private static void UpdateAnchorAndActionItem(TreeView tree, TreeViewItem item)
	{
		SetAnchorItem(tree, item);
	}
}
