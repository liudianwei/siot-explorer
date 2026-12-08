using System.Windows;
using System.Windows.Controls;

namespace SYCCustomControl;

public class SkipButton : Button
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

	static SkipButton()
	{
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(SkipButton), new PropertyMetadata(new CornerRadius(5.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SkipButton), new FrameworkPropertyMetadata(typeof(SkipButton)));
	}
}
