using System.Windows;

namespace SYCCustomControl;

public class TabModuleButton : BaseButton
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

	static TabModuleButton()
	{
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(TabModuleButton), new PropertyMetadata(new CornerRadius(5.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TabModuleButton), new FrameworkPropertyMetadata(typeof(TabModuleButton)));
	}
}
