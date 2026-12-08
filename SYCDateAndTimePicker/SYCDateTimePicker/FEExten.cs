using System.Windows;
using System.Windows.Media;

namespace SYCDateTimePicker;

public static class FEExten
{
	public static T TryFindParent<T>(this DependencyObject child) where T : DependencyObject
	{
		DependencyObject parentObject = child.GetParentObject();
		if (parentObject == null)
		{
			return null;
		}
		if (parentObject is T parent)
		{
			return parent;
		}
		return parentObject.TryFindParent<T>();
	}

	public static DependencyObject GetParentObject(this DependencyObject child)
	{
		if (child == null)
		{
			return null;
		}
		if (child is ContentElement contentElement)
		{
			DependencyObject parent = ContentOperations.GetParent(contentElement);
			if (parent != null)
			{
				return parent;
			}
			if (!(contentElement is FrameworkContentElement fce))
			{
				return null;
			}
			return fce.Parent;
		}
		if (child is FrameworkElement { Parent: { } parent2 })
		{
			return parent2;
		}
		return VisualTreeHelper.GetParent(child);
	}
}
