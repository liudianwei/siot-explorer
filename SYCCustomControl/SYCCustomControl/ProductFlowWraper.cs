using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class ProductFlowWraper : ContentControl
{
	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty StrokeDashArrayProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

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

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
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

	public ProductFlowWraper()
	{
		Background = new SolidColorBrush(Colors.White);
		HorizontalContentAlignment = HorizontalAlignment.Left;
		VerticalContentAlignment = VerticalAlignment.Top;
	}

	static ProductFlowWraper()
	{
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(ProductFlowWraper), new PropertyMetadata(new SolidColorBrush(Colors.White)));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(ProductFlowWraper), new PropertyMetadata((object)null));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(ProductFlowWraper), new PropertyMetadata(1.0));
		StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(ProductFlowWraper), new PropertyMetadata(new DoubleCollection()));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ProductFlowWraper), new PropertyMetadata(new CornerRadius(0.0)));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(ProductFlowWraper), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(ProductFlowWraper), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(ProductFlowWraper), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ProductFlowWraper), new FrameworkPropertyMetadata(typeof(ProductFlowWraper)));
	}
}
