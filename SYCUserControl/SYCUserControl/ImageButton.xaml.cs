using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SYCUserControl;

public partial class ImageButton : UserControl, IComponentConnector
{
	private bool IsClicking;

	public static readonly DependencyProperty IsEnableProperty = DependencyProperty.Register("IsEnable", typeof(bool), typeof(ImageButton), new PropertyMetadata(true));

	public static readonly DependencyProperty ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(ImageButton), new PropertyMetadata(null));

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

	public ImageButton()
	{
		InitializeComponent();
	}

	private void UserControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (IsEnable)
		{
			IsClicking = true;
			btnImage.Margin = new Thickness(13.0, 6.0, 13.0, 6.0);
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
			btnImage.Margin = new Thickness(2.0, 2.0, 2.0, 2.0);
		}
	}

	private void UserControl_MouseEnter(object sender, MouseEventArgs e)
	{
		if (IsEnable)
		{
			btnImage.Margin = new Thickness(2.0, 2.0, 2.0, 2.0);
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
			btnImage.Margin = new Thickness(2.0, 2.0, 2.0, 2.0);
		}
		MainBorder.Visibility = Visibility.Hidden;
	}
}
