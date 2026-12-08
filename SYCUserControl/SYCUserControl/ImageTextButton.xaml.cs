using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SYCUserControl;

public partial class ImageTextButton : UserControl, IComponentConnector
{
	private bool IsClicking;

	public static readonly DependencyProperty IsEnableProperty = DependencyProperty.Register("IsEnable", typeof(bool), typeof(ImageTextButton), new PropertyMetadata(true));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(ImageTextButton), new PropertyMetadata(null));

	public static readonly DependencyProperty TextFamilyProperty = DependencyProperty.Register("TextFamily", typeof(FontFamily), typeof(ImageTextButton), new PropertyMetadata(new FontFamily(new Uri("pack://application:,,,/"), "./Resources/#思源黑体 CN Normal")));

	public static readonly DependencyProperty TextSizeProperty = DependencyProperty.Register("TextSize", typeof(double), typeof(ImageTextButton), new PropertyMetadata(18.0));

	public static readonly DependencyProperty TextColorProperty = DependencyProperty.Register("TextColor", typeof(Brush), typeof(ImageTextButton), new PropertyMetadata(Brushes.White));

	public static readonly DependencyProperty ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(ImageTextButton), new PropertyMetadata(null));

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置或获取控件可用状态")]
	public bool IsEnable
	{
		get
		{
			return (bool)GetValue(IsEnableProperty);
		}
		set
		{
			SetValue(IsEnableProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置或获取控件文本")]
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

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置或获取控件文本字体")]
	public FontFamily TextFamily
	{
		get
		{
			return (FontFamily)GetValue(TextFamilyProperty);
		}
		set
		{
			SetValue(TextFamilyProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置或获取控件文本字体大小")]
	public double TextSize
	{
		get
		{
			return (double)GetValue(TextSizeProperty);
		}
		set
		{
			SetValue(TextSizeProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置或获取控件文本字体颜色")]
	public Brush TextColor
	{
		get
		{
			return (Brush)GetValue(TextColorProperty);
		}
		set
		{
			SetValue(TextColorProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置或获取控件图片")]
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

	public event EventHandler Click;

	public ImageTextButton()
	{
		InitializeComponent();
	}

	private void UserControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (IsEnable)
		{
			IsClicking = true;
			btnImage.Margin = new Thickness(13.0, 6.0, 13.0, 28.0);
		}
	}

	private void UserControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (IsEnable && IsClicking)
		{
			IsClicking = false;
			if (Click != null)
			{
				Click(this, null);
			}
			btnImage.Margin = new Thickness(2.0, 2.0, 2.0, 24.0);
		}
	}

	private void UserControl_MouseEnter(object sender, MouseEventArgs e)
	{
		if (IsEnable)
		{
			btnImage.Margin = new Thickness(2.0, 2.0, 2.0, 24.0);
		}
		MainBorder.Visibility = Visibility.Visible;
	}

	private void UserControl_MouseLeave(object sender, MouseEventArgs e)
	{
		if (IsEnable)
		{
			if (IsClicking)
			{
				IsClicking = false;
			}
			btnImage.Margin = new Thickness(2.0, 2.0, 2.0, 24.0);
		}
		MainBorder.Visibility = Visibility.Hidden;
	}
}
