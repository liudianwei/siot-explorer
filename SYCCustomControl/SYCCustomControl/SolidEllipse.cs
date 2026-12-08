using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class SolidEllipse : Control
{
	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty StrokeDashArrayProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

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

	public DoubleCollection StrokeDashArray
	{
		get
		{
			return (DoubleCollection)GetValue(StrokeDashArrayProperty);
		}
		set
		{
			SetValue(StrokeDashArrayProperty, value);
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

	static SolidEllipse()
	{
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(SolidEllipse), new PropertyMetadata((object)null));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(SolidEllipse), new PropertyMetadata((object)null));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(SolidEllipse), new PropertyMetadata(1.0));
		StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(SolidEllipse), new PropertyMetadata(new DoubleCollection()));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(SolidEllipse), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(SolidEllipse), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(SolidEllipse), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SolidEllipse), new FrameworkPropertyMetadata(typeof(SolidEllipse)));
	}
}
