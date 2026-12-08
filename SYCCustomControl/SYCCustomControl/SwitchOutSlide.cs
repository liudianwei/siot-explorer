using System.Windows;
using System.Windows.Media;

namespace SYCCustomControl;

public class SwitchOutSlide : BaseSwitch
{
	public static readonly DependencyProperty OnStateProperty;

	public static readonly DependencyProperty OffStateProperty;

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

	static SwitchOutSlide()
	{
		OnStateProperty = DependencyProperty.Register("OnState", typeof(Brush), typeof(SwitchOutSlide), new PropertyMetadata(Brushes.White));
		OffStateProperty = DependencyProperty.Register("OffState", typeof(Brush), typeof(SwitchOutSlide), new PropertyMetadata(Brushes.White));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SwitchOutSlide), new FrameworkPropertyMetadata(typeof(SwitchOutSlide)));
	}
}
