using System.Windows;
using System.Windows.Controls;

namespace SYCCustomControl;

public class MatrixGridText : Control
{
	public static readonly DependencyProperty TagNameProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty TextDecorationsProperty;

	public int Row { get; set; }

	public int Column { get; set; }

	public string TagName
	{
		get
		{
			return (string)GetValue(TagNameProperty);
		}
		set
		{
			SetValue(TagNameProperty, value);
		}
	}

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

	static MatrixGridText()
	{
		TagNameProperty = DependencyProperty.Register("TagName", typeof(string), typeof(MatrixGridText), new PropertyMetadata(""));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(MatrixGridText), new PropertyMetadata(""));
		TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(MatrixGridText), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MatrixGridText), new FrameworkPropertyMetadata(typeof(MatrixGridText)));
	}
}
