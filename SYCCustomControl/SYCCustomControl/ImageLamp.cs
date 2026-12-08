using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SYCCustomControl;

public class ImageLamp : Button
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

	static ImageLamp()
	{
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(ImageLamp), new PropertyMetadata(null));
		ImageMarginProperty = DependencyProperty.Register("ImageMargin", typeof(Thickness), typeof(ImageLamp), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ImageLamp), new FrameworkPropertyMetadata(typeof(ImageLamp)));
	}
}
