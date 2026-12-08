using System.Windows;
using System.Windows.Controls;

namespace DiagramDesigner;

public class ResizeRotateLineChrome : Control
{
	static ResizeRotateLineChrome()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ResizeRotateLineChrome), new FrameworkPropertyMetadata(typeof(ResizeRotateLineChrome)));
	}
}
