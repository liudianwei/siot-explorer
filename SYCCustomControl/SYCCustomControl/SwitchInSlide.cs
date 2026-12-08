using System.Windows;
using System.Windows.Media;

namespace SYCCustomControl;

public class SwitchInSlide : BaseSwitch
{
	public static readonly DependencyProperty OnStateProperty;

	public static readonly DependencyProperty OffStateProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public Brush OnState
	{
		get
		{
			return (Brush)GetValue(OnStateProperty);
		}
		set
		{
			SetValue(OnStateProperty, value);
		}
	}

	public Brush OffState
	{
		get
		{
			return (Brush)GetValue(OffStateProperty);
		}
		set
		{
			SetValue(OffStateProperty, value);
		}
	}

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

	static SwitchInSlide()
	{
		OnStateProperty = DependencyProperty.Register("OnState", typeof(Brush), typeof(SwitchInSlide), new PropertyMetadata(Brushes.White));
		OffStateProperty = DependencyProperty.Register("OffState", typeof(Brush), typeof(SwitchInSlide), new PropertyMetadata(Brushes.White));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(SwitchInSlide), new PropertyMetadata(new CornerRadius(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SwitchInSlide), new FrameworkPropertyMetadata(typeof(SwitchInSlide)));
	}
}
