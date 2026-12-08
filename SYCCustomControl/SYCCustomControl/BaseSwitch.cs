using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class BaseSwitch : CheckBox
{
	public static readonly DependencyProperty OffTextProperty;

	public static readonly DependencyProperty OnTextProperty;

	public static readonly DependencyProperty OnForegroundProperty;

	public static readonly DependencyProperty OffForegroundProperty;

	public static readonly DependencyProperty OnBackgroundProperty;

	public static readonly DependencyProperty OffBackgroundProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

	public string OffText
	{
		get
		{
			return (string)GetValue(OffTextProperty);
		}
		set
		{
			SetValue(OffTextProperty, value);
		}
	}

	public string OnText
	{
		get
		{
			return (string)GetValue(OnTextProperty);
		}
		set
		{
			SetValue(OnTextProperty, value);
		}
	}

	public Brush OnForeground
	{
		get
		{
			return (Brush)GetValue(OnForegroundProperty);
		}
		set
		{
			SetValue(OnForegroundProperty, value);
		}
	}

	public Brush OffForeground
	{
		get
		{
			return (Brush)GetValue(OffForegroundProperty);
		}
		set
		{
			SetValue(OffForegroundProperty, value);
		}
	}

	public Brush OnBackground
	{
		get
		{
			return (Brush)GetValue(OnBackgroundProperty);
		}
		set
		{
			SetValue(OnBackgroundProperty, value);
		}
	}

	public Brush OffBackground
	{
		get
		{
			return (Brush)GetValue(OffBackgroundProperty);
		}
		set
		{
			SetValue(OffBackgroundProperty, value);
		}
	}

	public DropShadowEffect OuterShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(OuterShadowProperty);
		}
		set
		{
			SetValue(OuterShadowProperty, value);
		}
	}

	public DropShadowEffect InnerShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(InnerShadowProperty);
		}
		set
		{
			value.ShadowDepth = 0.0;
			SetValue(InnerShadowProperty, value);
		}
	}

	public Thickness InnerShadowThickness
	{
		get
		{
			return (Thickness)GetValue(InnerShadowThicknessProperty);
		}
		set
		{
			SetValue(InnerShadowThicknessProperty, value);
		}
	}

	static BaseSwitch()
	{
		OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(BaseSwitch), new PropertyMetadata("Off"));
		OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(BaseSwitch), new PropertyMetadata("On"));
		OnForegroundProperty = DependencyProperty.Register("OnForeground", typeof(Brush), typeof(BaseSwitch), new PropertyMetadata(Brushes.White));
		OffForegroundProperty = DependencyProperty.Register("OffForeground", typeof(Brush), typeof(BaseSwitch), new PropertyMetadata(Brushes.White));
		OnBackgroundProperty = DependencyProperty.Register("OnBackground", typeof(Brush), typeof(BaseSwitch), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDDDDDD"))));
		OffBackgroundProperty = DependencyProperty.Register("OffBackground", typeof(Brush), typeof(BaseSwitch), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDDDDDD"))));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(BaseSwitch), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(BaseSwitch), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(BaseSwitch), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BaseSwitch), new FrameworkPropertyMetadata(typeof(BaseSwitch)));
	}
}
