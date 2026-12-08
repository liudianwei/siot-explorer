using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SYCCustomControl;

public class MiddleControl : Button
{
	public static readonly DependencyProperty InitImageProperty;

	public static readonly DependencyProperty DesignedImageProperty;

	public static readonly DependencyProperty IsInitImageVisibilityProperty;

	public static readonly DependencyProperty ImageStretchProperty;

	public Uri InitImage
	{
		get
		{
			return (Uri)GetValue(InitImageProperty);
		}
		set
		{
			SetValue(InitImageProperty, value);
		}
	}

	public Uri DesignedImage
	{
		get
		{
			return (Uri)GetValue(DesignedImageProperty);
		}
		set
		{
			SetValue(DesignedImageProperty, value);
		}
	}

	public bool IsInitImageVisibility
	{
		get
		{
			return (bool)GetValue(IsInitImageVisibilityProperty);
		}
		set
		{
			SetValue(IsInitImageVisibilityProperty, value);
		}
	}

	public Stretch ImageStretch
	{
		get
		{
			return (Stretch)GetValue(ImageStretchProperty);
		}
		set
		{
			SetValue(ImageStretchProperty, value);
		}
	}

	static MiddleControl()
	{
		InitImageProperty = DependencyProperty.Register("InitImage", typeof(Uri), typeof(MiddleControl), new PropertyMetadata(null));
		DesignedImageProperty = DependencyProperty.Register("DesignedImage", typeof(Uri), typeof(MiddleControl), new PropertyMetadata(null));
		IsInitImageVisibilityProperty = DependencyProperty.Register("IsInitImageVisibility", typeof(bool), typeof(MiddleControl), new PropertyMetadata(true));
		ImageStretchProperty = DependencyProperty.Register("ImageStretch", typeof(Stretch), typeof(MiddleControl), new PropertyMetadata(Stretch.Fill));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MiddleControl), new FrameworkPropertyMetadata(typeof(MiddleControl)));
	}
}
