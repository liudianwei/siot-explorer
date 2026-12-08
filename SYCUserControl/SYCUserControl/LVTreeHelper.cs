using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace SYCUserControl;

public class LVTreeHelper
{
	public static T GetAncestor<T>(DependencyObject source) where T : DependencyObject
	{
		if (source == null)
		{
			return null;
		}
		do
		{
			source = VisualTreeHelper.GetParent(source);
		}
		while (source != null && !(source is T));
		return source as T;
	}

	public static T GetAncestor<T>(MouseEventArgs e, IInputElement relativeTo) where T : DependencyObject
	{
		Point pos = e.GetPosition(relativeTo);
		HitTestResult hitResult = VisualTreeHelper.HitTest(relativeTo as Visual, pos);
		if (hitResult != null)
		{
			return GetAncestor<T>(hitResult.VisualHit);
		}
		return null;
	}

	public static T FindVisualParent<T>(DependencyObject obj) where T : class
	{
		while (obj != null)
		{
			if (obj is T)
			{
				return obj as T;
			}
			obj = VisualTreeHelper.GetParent(obj);
		}
		return null;
	}

	public static int GetDepth<T>(T item) where T : DependencyObject
	{
		int depth = 0;
		while ((item = GetAncestor<T>(item)) != null)
		{
			depth++;
		}
		return depth;
	}

	private static DependencyObject GetParent(DependencyObject element)
	{
		DependencyObject parent = ((!(element is Visual visual)) ? null : VisualTreeHelper.GetParent(visual));
		if (parent == null)
		{
			if (element is FrameworkElement fe)
			{
				parent = fe.Parent;
				if (parent == null)
				{
					parent = fe.TemplatedParent;
				}
			}
			else if (element is FrameworkContentElement fce)
			{
				parent = fce.Parent;
				if (parent == null)
				{
					parent = fce.TemplatedParent;
				}
			}
		}
		return parent;
	}

	public static bool IsDescendantOf(DependencyObject element, DependencyObject parent)
	{
		while (element != null)
		{
			if (element == parent)
			{
				return true;
			}
			element = GetParent(element);
		}
		return false;
	}
}
