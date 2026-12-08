using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SYCCustomControl;

public class ShowImage : Button
{
	public static readonly DependencyProperty ImageProperty;

	public static readonly DependencyProperty LabelNameContentProperty;

	public static readonly DependencyProperty LabelTimeContentProperty;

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

	public string LabelNameContent
	{
		get
		{
			return (string)GetValue(LabelNameContentProperty);
		}
		set
		{
			SetValue(LabelNameContentProperty, value);
		}
	}

	public string LabelTimeContent
	{
		get
		{
			return (string)GetValue(LabelTimeContentProperty);
		}
		set
		{
			SetValue(LabelTimeContentProperty, value);
		}
	}

	static ShowImage()
	{
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(ShowImage), new PropertyMetadata(null));
		LabelNameContentProperty = DependencyProperty.Register("LabelNameContent", typeof(string), typeof(ShowImage), new PropertyMetadata(null));
		LabelTimeContentProperty = DependencyProperty.Register("LabelTimeContent", typeof(string), typeof(ShowImage), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ShowImage), new FrameworkPropertyMetadata(typeof(ShowImage)));
	}
}
