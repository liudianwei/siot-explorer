using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class EllipseLamp : Button
{
	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty IsTwinkleProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

	public double StrokeThickness
	{
		get
		{
			return (double)GetValue(StrokeThicknessProperty);
		}
		set
		{
			SetValue(StrokeThicknessProperty, value);
		}
	}

	public Brush Stroke
	{
		get
		{
			return (Brush)GetValue(StrokeProperty);
		}
		set
		{
			SetValue(StrokeProperty, value);
		}
	}

	public Brush Fill
	{
		get
		{
			return (Brush)GetValue(FillProperty);
		}
		set
		{
			SetValue(FillProperty, value);
		}
	}

	public bool IsTwinkle
	{
		get
		{
			return (bool)GetValue(IsTwinkleProperty);
		}
		set
		{
			SetValue(IsTwinkleProperty, value);
		}
	}

	public DropShadowEffect OuterShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(OuterShadowProperty);
		}
		set
		{
			SetValue(OuterShadowProperty, value);
		}
	}

	public DropShadowEffect InnerShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(InnerShadowProperty);
		}
		set
		{
			value.ShadowDepth = 0.0;
			SetValue(InnerShadowProperty, value);
		}
	}

	public Thickness InnerShadowThickness
	{
		get
		{
			return (Thickness)GetValue(InnerShadowThicknessProperty);
		}
		set
		{
			SetValue(InnerShadowThicknessProperty, value);
		}
	}

	static EllipseLamp()
	{
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(EllipseLamp), new PropertyMetadata(1.0));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(EllipseLamp), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D8D8D8"))));
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(EllipseLamp), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DDDDDD"))));
		IsTwinkleProperty = DependencyProperty.Register("IsTwinkle", typeof(bool), typeof(EllipseLamp), new PropertyMetadata(false));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(EllipseLamp), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(EllipseLamp), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(EllipseLamp), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(EllipseLamp), new FrameworkPropertyMetadata(typeof(EllipseLamp)));
	}

	public void BulidBindData(EllipseLampBindData argData)
	{
		SetBinding(IsTwinkleProperty, new Binding("IsTwinkle")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
		SetBinding(FillProperty, new Binding("Fill")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
	}
}
