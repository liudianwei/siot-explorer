using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SYCCustomControl;

public class ImageButton : Button
{
	public static readonly DependencyProperty ImageProperty;

	public static readonly DependencyProperty ImageMarginProperty;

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

	static ImageButton()
	{
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(ImageButton), new PropertyMetadata(null));
		ImageMarginProperty = DependencyProperty.Register("ImageMargin", typeof(Thickness), typeof(ImageButton), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ImageButton), new FrameworkPropertyMetadata(typeof(ImageButton)));
	}
}
