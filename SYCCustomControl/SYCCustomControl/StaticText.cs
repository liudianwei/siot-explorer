using System.Windows;
using System.Windows.Controls;

namespace SYCCustomControl;

public class StaticText : TextBox
{
	static StaticText()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(StaticText), new FrameworkPropertyMetadata(typeof(StaticText)));
	}
}
