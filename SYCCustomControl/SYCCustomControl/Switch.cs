using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SYCCustomControl;

public class Switch : CheckBox
{
	public static readonly DependencyProperty OffTextProperty;

	public static readonly DependencyProperty OnTextProperty;

	public static readonly DependencyProperty OnForegroundProperty;

	public static readonly DependencyProperty OnBackgroundProperty;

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

	static Switch()
	{
		OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(Switch), new PropertyMetadata("Off"));
		OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(Switch), new PropertyMetadata("On"));
		OnForegroundProperty = DependencyProperty.Register("OnForeground", typeof(Brush), typeof(Switch), new PropertyMetadata(Brushes.WhiteSmoke));
		OnBackgroundProperty = DependencyProperty.Register("OnBackground", typeof(Brush), typeof(Switch), new PropertyMetadata(Brushes.LimeGreen));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Switch), new FrameworkPropertyMetadata(typeof(Switch)));
	}
}
