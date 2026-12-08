using System.Windows;

namespace SYCCustomControl;

public class PopupButton : BaseButton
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

	static PopupButton()
	{
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(PopupButton), new PropertyMetadata(new CornerRadius(5.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PopupButton), new FrameworkPropertyMetadata(typeof(PopupButton)));
	}
}
