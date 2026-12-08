using System;
using System.Windows;
using System.Windows.Controls;

namespace SYCUserControl;

public class SimplePanel : Panel
{
	protected override Size MeasureOverride(Size availableSize)
	{
		Size maxSize = default;
		foreach (UIElement child in InternalChildren)
		{
			if (child != null)
			{
				child.Measure(availableSize);
				maxSize.Width = Math.Max(maxSize.Width, child.DesiredSize.Width);
				maxSize.Height = Math.Max(maxSize.Height, child.DesiredSize.Height);
			}
		}
		return maxSize;
	}

	protected override Size ArrangeOverride(Size arrangeSize)
	{
		foreach (UIElement internalChild in InternalChildren)
		{
			internalChild?.Arrange(new Rect(arrangeSize));
		}
		return arrangeSize;
	}
}
