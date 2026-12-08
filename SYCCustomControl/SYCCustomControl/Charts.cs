using System;
using System.Windows;
using System.Windows.Controls;

namespace SYCCustomControl;

public class Charts : Button
{
	public static readonly DependencyProperty ImageProperty;

	public static readonly DependencyProperty ImageProperty2;

	public static readonly DependencyProperty oVisibilityProperty;

	public static readonly DependencyProperty Text1Property;

	public static readonly DependencyProperty Text2Property;

	public Uri ImageSource
	{
		get
		{
			return (Uri)GetValue(ImageProperty);
		}
		set
		{
			SetValue(ImageProperty, value);
		}
	}

	public Uri ImageSource2
	{
		get
		{
			return (Uri)GetValue(ImageProperty2);
		}
		set
		{
			SetValue(ImageProperty2, value);
		}
	}

	public Visibility oVisibility
	{
		get
		{
			return (Visibility)GetValue(oVisibilityProperty);
		}
		set
		{
			SetValue(oVisibilityProperty, value);
		}
	}

	public string Text1
	{
		get
		{
			return (string)GetValue(Text1Property);
		}
		set
		{
			SetValue(Text1Property, value);
		}
	}

	public string Text2
	{
		get
		{
			return (string)GetValue(Text2Property);
		}
		set
		{
			SetValue(Text2Property, value);
		}
	}

	static Charts()
	{
		ImageProperty = DependencyProperty.Register("ImageSource", typeof(Uri), typeof(Charts), new PropertyMetadata(null));
		ImageProperty2 = DependencyProperty.Register("ImageSource2", typeof(Uri), typeof(Charts), new PropertyMetadata(null));
		oVisibilityProperty = DependencyProperty.Register("oVisibility", typeof(Visibility), typeof(Charts), new PropertyMetadata(Visibility.Visible));
		Text1Property = DependencyProperty.Register("Text1", typeof(string), typeof(Charts), new PropertyMetadata("1、拖拉控件，调整图表控件的大小和位置；"));
		Text2Property = DependencyProperty.Register("Text2", typeof(string), typeof(Charts), new PropertyMetadata("2、双击控件，在弹出窗口进行图表的配置。"));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Charts), new FrameworkPropertyMetadata(typeof(Charts)));
	}
}
