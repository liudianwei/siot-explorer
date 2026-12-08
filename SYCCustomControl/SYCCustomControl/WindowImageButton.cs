using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SYCCustomControl;

public class WindowImageButton : Button
{
	public static readonly DependencyProperty ImageProperty;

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

	static WindowImageButton()
	{
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(WindowImageButton), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowImageButton), new FrameworkPropertyMetadata(typeof(WindowImageButton)));
	}
}
