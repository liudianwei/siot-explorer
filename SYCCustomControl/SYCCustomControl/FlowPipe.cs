using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class FlowPipe : Control
{
	private delegate void FlowDelegate();

	public static readonly DependencyProperty LineStrokeProperty;

	public static readonly DependencyProperty LineStrokeDashOffsetProperty;

	public static readonly DependencyProperty LineLengthProperty;

	public static readonly DependencyProperty LineStrokeDashArrayProperty;

	public static readonly DependencyProperty LineMarginProperty;

	public static readonly DependencyProperty LineStrokeThicknessProperty;

	public static readonly DependencyProperty LineVisibilityProperty;

	public static readonly DependencyProperty FlowSpeedProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

	private object objLock = new object();

	private Thread P_th;

	public bool isFlow;

	private int time = 1000;

	public Brush LineStroke
	{
		get
		{
			return (Brush)GetValue(LineStrokeProperty);
		}
		set
		{
			SetValue(LineStrokeProperty, value);
		}
	}

	public double LineStrokeDashOffset
	{
		get
		{
			return (double)GetValue(LineStrokeDashOffsetProperty);
		}
		set
		{
			SetValue(LineStrokeDashOffsetProperty, value);
		}
	}

	public double LineLength
	{
		get
		{
			return (double)GetValue(LineLengthProperty);
		}
		set
		{
			SetValue(LineLengthProperty, value);
		}
	}

	public DoubleCollection LineStrokeDashArray
	{
		get
		{
			return (DoubleCollection)GetValue(LineStrokeDashArrayProperty);
		}
		set
		{
			SetValue(LineStrokeDashArrayProperty, value);
		}
	}

	public Thickness LineMargin
	{
		get
		{
			return (Thickness)GetValue(LineMarginProperty);
		}
		set
		{
			SetValue(LineMarginProperty, value);
		}
	}

	public double LineStrokeThickness
	{
		get
		{
			return (double)GetValue(LineStrokeThicknessProperty);
		}
		set
		{
			SetValue(LineStrokeThicknessProperty, value);
		}
	}

	public Visibility LineVisibility
	{
		get
		{
			return (Visibility)GetValue(LineVisibilityProperty);
		}
		set
		{
			SetValue(LineVisibilityProperty, value);
		}
	}

	public FlowSpeed FlowSpeed
	{
		get
		{
			return (FlowSpeed)GetValue(FlowSpeedProperty);
		}
		set
		{
			SetValue(FlowSpeedProperty, value);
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

	private int Speed { get; set; } = 2;

	private static void OnLineStrokeDashArrayPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private static void OnLineStrokeThicknessPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is FlowPipe fp)
		{
			try
			{
				double top = (double)e.NewValue / 2.0;
				Thickness margin = new Thickness(0.0, top, 0.0, 0.0);
				fp.LineMargin = margin;
			}
			catch
			{
			}
		}
	}

	private static void OnFlowSpeedPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is FlowPipe fp)
		{
			fp.RefreshFlowSpeed();
		}
	}

	public FlowPipe()
	{
		Loaded += FlowPipe_Loaded;
		Unloaded += FlowPipe_Unloaded;
	}

	private void FlowPipe_Unloaded(object sender, RoutedEventArgs e)
	{
		FlowStop();
	}

	private void FlowPipe_Loaded(object sender, RoutedEventArgs e)
	{
		if (Fill == null)
		{
			Fill = new LinearGradientBrush
			{
				StartPoint = new Point(0.0, 0.5),
				EndPoint = new Point(1.0, 0.5),
				GradientStops = new GradientStopCollection
				{
					new GradientStop((Color)ColorConverter.ConvertFromString("#858A93"), 0.0),
					new GradientStop((Color)ColorConverter.ConvertFromString("#DEE2E8"), 0.5),
					new GradientStop((Color)ColorConverter.ConvertFromString("#858A93"), 1.0)
				},
				RelativeTransform = new RotateTransform(90.0, 0.5, 0.5)
			};
		}
		RefreshFlowSpeed();
	}

	~FlowPipe()
	{
		FlowStop();
	}

	static FlowPipe()
	{
		LineStrokeProperty = DependencyProperty.Register("LineStroke", typeof(Brush), typeof(FlowPipe), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7A7A7A"))));
		LineStrokeDashOffsetProperty = DependencyProperty.Register("LineStrokeDashOffset", typeof(double), typeof(FlowPipe), new PropertyMetadata(0.0));
		LineLengthProperty = DependencyProperty.Register("LineLength", typeof(double), typeof(FlowPipe), new PropertyMetadata(180.0));
		LineStrokeDashArrayProperty = DependencyProperty.Register("LineStrokeDashArray", typeof(DoubleCollection), typeof(FlowPipe), new PropertyMetadata(new DoubleCollection { 8.0, 7.0 }, OnLineStrokeDashArrayPropertyChangedCallback));
		LineMarginProperty = DependencyProperty.Register("LineMargin", typeof(Thickness), typeof(FlowPipe), new PropertyMetadata(new Thickness(0.0, 1.5, 0.0, 0.0)));
		LineStrokeThicknessProperty = DependencyProperty.Register("LineStrokeThickness", typeof(double), typeof(FlowPipe), new PropertyMetadata(3.0, OnLineStrokeThicknessPropertyChangedCallback));
		LineVisibilityProperty = DependencyProperty.Register("LineVisibility", typeof(Visibility), typeof(FlowPipe), new PropertyMetadata(Visibility.Visible));
		FlowSpeedProperty = DependencyProperty.Register("FlowSpeed", typeof(FlowSpeed), typeof(FlowPipe), new PropertyMetadata(FlowSpeed.Level0, OnFlowSpeedPropertyChangedCallback));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(FlowPipe), new PropertyMetadata(new CornerRadius(0.0)));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(FlowPipe), new PropertyMetadata(0.0));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(FlowPipe), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D8D8D8"))));
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(FlowPipe), new PropertyMetadata());
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(FlowPipe), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(FlowPipe), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(FlowPipe), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FlowPipe), new FrameworkPropertyMetadata(typeof(FlowPipe)));
	}

	public void RefreshFlowSpeed()
	{
		if (FlowSpeed == FlowSpeed.Level0)
		{
			FlowStop();
		}
		else if (FlowSpeed == FlowSpeed.ForwardLevel3)
		{
			SetFlow(400);
			FlowStart();
		}
		else if (FlowSpeed == FlowSpeed.ForwardLevel2)
		{
			SetFlow();
			FlowStart();
		}
		else if (FlowSpeed == FlowSpeed.ForwardLevel1)
		{
			SetFlow(2000);
			FlowStart();
		}
		else if (FlowSpeed == FlowSpeed.BackwardLevel1)
		{
			SetFlow(2000, argIsForward: false);
			FlowStart();
		}
		else if (FlowSpeed == FlowSpeed.BackwardLevel2)
		{
			SetFlow(1000, argIsForward: false);
			FlowStart();
		}
		else if (FlowSpeed == FlowSpeed.BackwardLevel3)
		{
			SetFlow(400, argIsForward: false);
			FlowStart();
		}
	}

	public void SetFlow(int argTime = 1000, bool argIsForward = true)
	{
		time = argTime;
		if (argIsForward)
		{
			Speed = Math.Abs(Speed);
		}
		else
		{
			Speed = -Math.Abs(Speed);
		}
	}

	public void FlowStop()
	{
		if (!isFlow)
		{
			return;
		}
		lock (objLock)
		{
			try
			{
				if (isFlow)
				{
					isFlow = false;
					if (P_th != null)
					{
						P_th.Abort();
						P_th = null;
					}
				}
			}
			catch
			{
			}
		}
	}

	public void FlowStart()
	{
		if (isFlow)
		{
			return;
		}
		lock (objLock)
		{
			if (isFlow)
			{
				return;
			}
			P_th = new Thread(() =>
			{
				while (isFlow)
				{
					Dispatcher.BeginInvoke(new FlowDelegate(Flow));
					Thread.Sleep(time);
				}
			});
			P_th.IsBackground = true;
			isFlow = true;
			P_th.Start();
		}
	}

	private void Flow()
	{
		if (LineStrokeDashOffset > 100.0)
		{
			LineStrokeDashOffset = 0.0;
		}
		LineStrokeDashOffset -= Speed;
	}
}
