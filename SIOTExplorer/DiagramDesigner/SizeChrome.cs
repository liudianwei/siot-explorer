using System.Windows;
using System.Windows.Controls;

namespace DiagramDesigner;

public class SizeChrome : Control
{
	static SizeChrome()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SizeChrome), new FrameworkPropertyMetadata(typeof(SizeChrome)));
	}
}
