using System.Windows;

namespace SYCCustomControl;

public class PressButton : BaseButton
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

	static PressButton()
	{
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(PressButton), new PropertyMetadata(new CornerRadius(5.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PressButton), new FrameworkPropertyMetadata(typeof(PressButton)));
	}
}
