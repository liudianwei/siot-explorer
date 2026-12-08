using System.Windows;

namespace SYCCustomControl;

public class SwitchText : BaseSwitch
{
	static SwitchText()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SwitchText), new FrameworkPropertyMetadata(typeof(SwitchText)));
	}
}
