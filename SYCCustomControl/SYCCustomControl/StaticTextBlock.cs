using System.Windows;
using System.Windows.Controls;

namespace SYCCustomControl;

public class StaticTextBlock : Button
{
	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty TextDecorationsProperty;

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public TextDecorationCollection TextDecorations
	{
		get
		{
			return (TextDecorationCollection)GetValue(TextDecorationsProperty);
		}
		set
		{
			SetValue(TextDecorationsProperty, value);
		}
	}

	static StaticTextBlock()
	{
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(StaticTextBlock), new PropertyMetadata(null));
		TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(StaticTextBlock), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(StaticTextBlock), new FrameworkPropertyMetadata(typeof(StaticTextBlock)));
	}
}
