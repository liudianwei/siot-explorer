using System.Windows;

namespace SYCCustomControl;

public class SwitchButton : BaseSwitch
{
	public static readonly DependencyProperty CornerRadiusProperty;

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	static SwitchButton()
	{
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(SwitchButton), new PropertyMetadata(new CornerRadius(5.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SwitchButton), new FrameworkPropertyMetadata(typeof(SwitchButton)));
	}
}
