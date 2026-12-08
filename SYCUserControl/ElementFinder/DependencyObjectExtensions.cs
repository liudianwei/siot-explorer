using System;
using System.Windows;
using System.Windows.Media;

namespace ElementFinder;

internal static class DependencyObjectExtensions
{
	public static DependencyObject FindElement(this DependencyObject target, Predicate<DependencyObject> condition)
	{
		int count = VisualTreeHelper.GetChildrenCount(target);
		for (int i = 0; i < count; i++)
		{
			DependencyObject val = VisualTreeHelper.GetChild(target, i);
			if (condition(val))
			{
				return val;
			}
			val = val.FindElement(condition);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}
}
