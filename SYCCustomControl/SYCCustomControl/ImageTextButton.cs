using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SYCCustomControl;

public class ImageTextButton : Button
{
	public static readonly DependencyProperty ImageProperty;

	public static readonly DependencyProperty TextMarginProperty;

	public static readonly DependencyProperty ImageMarginProperty;

	public static readonly DependencyProperty TextProperty;

	public ImageSource Image
	{
		get
		{
			return (ImageSource)GetValue(ImageProperty);
		}
		set
		{
			SetValue(ImageProperty, value);
		}
	}

	public Thickness TextMargin
	{
		get
		{
			return (Thickness)GetValue(TextMarginProperty);
		}
		set
		{
			SetValue(TextMarginProperty, value);
		}
	}

	public Thickness ImageMargin
	{
		get
		{
			return (Thickness)GetValue(ImageMarginProperty);
		}
		set
		{
			SetValue(ImageMarginProperty, value);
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

	static ImageTextButton()
	{
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(ImageTextButton), new PropertyMetadata(null));
		TextMarginProperty = DependencyProperty.Register("TextMargin", typeof(Thickness), typeof(ImageTextButton), new PropertyMetadata(default(Thickness)));
		ImageMarginProperty = DependencyProperty.Register("ImageMargin", typeof(Thickness), typeof(ImageTextButton), new PropertyMetadata(new Thickness(0.0, 10.0, 0.0, 0.0)));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(ImageTextButton), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ImageTextButton), new FrameworkPropertyMetadata(typeof(ImageTextButton)));
	}
}
