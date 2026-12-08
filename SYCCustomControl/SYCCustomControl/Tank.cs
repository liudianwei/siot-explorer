using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace SYCCustomControl;

public class Tank : Control
{
	public class AuxiliaryLineInfo
	{
		public string ID { get; set; }

		public string Name { get; set; }

		public Line Line { get; set; }

		public double Value { get; set; }
	}

	public static readonly DependencyProperty TankTextProperty;

	public static readonly DependencyProperty TankTextFontSizeProperty;

	public static readonly DependencyProperty TankTextForegroundProperty;

	public static readonly DependencyProperty TankWallFillProperty;

	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty LiquidFillProperty;

	public static readonly DependencyProperty TankWallProperty;

	public static readonly DependencyProperty TankOrientationProperty;

	public static readonly DependencyProperty TankLiquidHeightProperty;

	public static readonly DependencyProperty TankLiquidMinProperty;

	public static readonly DependencyProperty TankLiquidMaxProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

	private Ellipse ellipseTop;

	private Ellipse ellipseBottom;

	private Border borderCentre;

	private Border borderTank;

	private Grid gridTank;

	private Grid gridTankLiquid;

	private Grid gridAuxiliaryLine;

	private int AuxiliaryLineAddCount;

	private Dictionary<string, AuxiliaryLineInfo> AuxiliaryLineDic = new Dictionary<string, AuxiliaryLineInfo>();

	public string TankText
	{
		get
		{
			return (string)GetValue(TankTextProperty);
		}
		set
		{
			SetValue(TankTextProperty, value);
		}
	}

	public double TankTextFontSize
	{
		get
		{
			return (double)GetValue(TankTextFontSizeProperty);
		}
		set
		{
			SetValue(TankTextFontSizeProperty, value);
		}
	}

	public Brush TankTextForeground
	{
		get
		{
			return (Brush)GetValue(TankTextForegroundProperty);
		}
		set
		{
			SetValue(TankTextForegroundProperty, value);
		}
	}

	public Brush TankWallFill
	{
		get
		{
			return (Brush)GetValue(TankWallFillProperty);
		}
		set
		{
			SetValue(TankWallFillProperty, value);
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

	public Brush LiquidFill
	{
		get
		{
			return (Brush)GetValue(LiquidFillProperty);
		}
		set
		{
			SetValue(LiquidFillProperty, value);
		}
	}

	public double TankWall
	{
		get
		{
			return (double)GetValue(TankWallProperty);
		}
		set
		{
			SetValue(TankWallProperty, value);
		}
	}

	public TankOrientation TankOrientation
	{
		get
		{
			return (TankOrientation)GetValue(TankOrientationProperty);
		}
		set
		{
			SetValue(TankOrientationProperty, value);
		}
	}

	public double TankLiquidHeight
	{
		get
		{
			return (double)GetValue(TankLiquidHeightProperty);
		}
		set
		{
			SetValue(TankLiquidHeightProperty, value);
		}
	}

	public double TankLiquidMin
	{
		get
		{
			return (double)GetValue(TankLiquidMinProperty);
		}
		set
		{
			SetValue(TankLiquidMinProperty, value);
		}
	}

	public double TankLiquidMax
	{
		get
		{
			return (double)GetValue(TankLiquidMaxProperty);
		}
		set
		{
			SetValue(TankLiquidMaxProperty, value);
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

	private static void OnTankWallPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Tank tank)
		{
			tank.RefreshTankWall();
			tank.RefreshAuxiliaryLine();
		}
	}

	private static void OnTankOrientationPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Tank tank)
		{
			tank.RefreshTankOrientation();
			tank.RefreshAuxiliaryLine();
		}
	}

	private static void OnTankLiquidHeightChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Tank tank)
		{
			tank.RefreshTankLiquidHeight();
		}
	}

	private static void OnTankLiquidMinPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Tank tank)
		{
			tank.RefreshTankLiquidHeight();
			tank.RefreshAuxiliaryLine();
		}
	}

	private static void OnTankLiquidMaxPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Tank tank)
		{
			tank.RefreshTankLiquidHeight();
			tank.RefreshAuxiliaryLine();
		}
	}

	private static void OnStrokeThicknessPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Tank tank)
		{
			tank.RefreshStrokeThickness();
		}
	}

	static Tank()
	{
		TankTextProperty = DependencyProperty.Register("TankText", typeof(string), typeof(Tank), new PropertyMetadata());
		TankTextFontSizeProperty = DependencyProperty.Register("TankTextFontSize", typeof(double), typeof(Tank), new PropertyMetadata(20.0));
		TankTextForegroundProperty = DependencyProperty.Register("TankTextForeground", typeof(Brush), typeof(Tank), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#393939"))));
		TankWallFillProperty = DependencyProperty.Register("TankWallFill", typeof(Brush), typeof(Tank), new PropertyMetadata());
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(Tank), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D5E5F4"))));
		LiquidFillProperty = DependencyProperty.Register("LiquidFill", typeof(Brush), typeof(Tank), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16DAEA"))));
		TankWallProperty = DependencyProperty.Register("TankWall", typeof(double), typeof(Tank), new PropertyMetadata(20.0, OnTankWallPropertyChangedCallback));
		TankOrientationProperty = DependencyProperty.Register("TankOrientation", typeof(TankOrientation), typeof(Tank), new PropertyMetadata(TankOrientation.Up, OnTankOrientationPropertyChangedCallback));
		TankLiquidHeightProperty = DependencyProperty.Register("TankLiquidHeight", typeof(double), typeof(Tank), new PropertyMetadata(30.0, OnTankLiquidHeightChangedCallback));
		TankLiquidMinProperty = DependencyProperty.Register("TankLiquidMin", typeof(double), typeof(Tank), new PropertyMetadata(0.0, OnTankLiquidMinPropertyChangedCallback));
		TankLiquidMaxProperty = DependencyProperty.Register("TankLiquidMax", typeof(double), typeof(Tank), new PropertyMetadata(100.0, OnTankLiquidMaxPropertyChangedCallback));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(Tank), new PropertyMetadata(new CornerRadius(6.0)));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(Tank), new PropertyMetadata(0.0, OnStrokeThicknessPropertyChangedCallback));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(Tank), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D8D8D8"))));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(Tank), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(Tank), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(Tank), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Tank), new FrameworkPropertyMetadata(typeof(Tank)));
	}

	public Tank()
	{
		TankWallFill = new LinearGradientBrush
		{
			StartPoint = new Point(0.0, 0.0),
			EndPoint = new Point(1.0, 0.0),
			GradientStops = new GradientStopCollection
			{
				new GradientStop((Color)ColorConverter.ConvertFromString("#B4B4B4"), 0.0),
				new GradientStop((Color)ColorConverter.ConvertFromString("#D0CECE"), 0.25),
				new GradientStop((Color)ColorConverter.ConvertFromString("#A29EA2"), 0.75),
				new GradientStop((Color)ColorConverter.ConvertFromString("#C4C4C4"), 1.0)
			}
		};
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ellipseTop = Template.FindName("ellipseTop", this) as Ellipse;
		ellipseBottom = Template.FindName("ellipseBottom", this) as Ellipse;
		borderCentre = Template.FindName("borderCentre", this) as Border;
		borderTank = Template.FindName("borderTank", this) as Border;
		gridTank = Template.FindName("gridTank", this) as Grid;
		gridTank.SizeChanged += GridTank_SizeChanged;
		gridTankLiquid = Template.FindName("gridTankLiquid", this) as Grid;
		gridAuxiliaryLine = Template.FindName("gridAuxiliaryLine", this) as Grid;
		Loaded += Tank_Loaded;
		SizeChanged += Tank_SizeChanged;
	}

	private void GridTank_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		RefreshAuxiliaryLine();
	}

	private void Tank_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		RefreshTankLiquidHeight();
	}

	private void Tank_Loaded(object sender, RoutedEventArgs e)
	{
		RefreshTankWall();
		RefreshStrokeThickness();
		RefreshTankOrientation();
		RefreshTankLiquidHeight();
		RefreshAuxiliaryLine();
	}

	public void RefreshTankWall()
	{
		double height = (TankWall * 1.75 - TankWall) * 2.0;
		if (ellipseTop != null)
		{
			ellipseTop.Height = height;
		}
		if (ellipseBottom != null)
		{
			ellipseBottom.Height = height;
		}
		if (borderTank != null)
		{
			borderTank.Margin = new Thickness(TankWall);
		}
		if (height == 0.0)
		{
			if (borderCentre != null)
			{
				borderCentre.BorderThickness = new Thickness(StrokeThickness);
			}
		}
		else if (borderCentre != null)
		{
			borderCentre.BorderThickness = new Thickness(StrokeThickness, 0.0, StrokeThickness, 0.0);
		}
	}

	public void RefreshStrokeThickness()
	{
		if ((TankWall * 1.75 - TankWall) * 2.0 == 0.0)
		{
			if (borderCentre != null)
			{
				borderCentre.BorderThickness = new Thickness(StrokeThickness);
			}
		}
		else if (borderCentre != null)
		{
			borderCentre.BorderThickness = new Thickness(StrokeThickness, 0.0, StrokeThickness, 0.0);
		}
	}

	public void RefreshTankOrientation()
	{
		if (gridTankLiquid != null)
		{
			switch (TankOrientation)
			{
			case TankOrientation.Up:
				gridTankLiquid.Width = double.NaN;
				gridTankLiquid.HorizontalAlignment = HorizontalAlignment.Stretch;
				gridTankLiquid.VerticalAlignment = VerticalAlignment.Bottom;
				break;
			case TankOrientation.Down:
				gridTankLiquid.Width = double.NaN;
				gridTankLiquid.HorizontalAlignment = HorizontalAlignment.Stretch;
				gridTankLiquid.VerticalAlignment = VerticalAlignment.Top;
				break;
			case TankOrientation.Left:
				gridTankLiquid.Height = double.NaN;
				gridTankLiquid.HorizontalAlignment = HorizontalAlignment.Right;
				gridTankLiquid.VerticalAlignment = VerticalAlignment.Stretch;
				break;
			case TankOrientation.Right:
				gridTankLiquid.Height = double.NaN;
				gridTankLiquid.HorizontalAlignment = HorizontalAlignment.Left;
				gridTankLiquid.VerticalAlignment = VerticalAlignment.Stretch;
				break;
			}
			RefreshTankLiquidHeight();
		}
	}

	public void RefreshTankLiquidHeight()
	{
		if (gridTank == null)
		{
			return;
		}
		double gridheight = gridTank.ActualHeight;
		double gridwidth = gridTank.ActualWidth;
		double value = TankLiquidHeight;
		if (value > TankLiquidMax)
		{
			value = TankLiquidMax;
		}
		if (value < TankLiquidMin)
		{
			value = TankLiquidMin;
		}
		if (gridTankLiquid != null)
		{
			switch (TankOrientation)
			{
			case TankOrientation.Up:
			{
				double height4 = (value - TankLiquidMin) / (TankLiquidMax - TankLiquidMin) * gridheight;
				gridTankLiquid.Height = height4;
				break;
			}
			case TankOrientation.Down:
			{
				double height3 = (value - TankLiquidMin) / (TankLiquidMax - TankLiquidMin) * gridheight;
				gridTankLiquid.Height = height3;
				break;
			}
			case TankOrientation.Left:
			{
				double height2 = (value - TankLiquidMin) / (TankLiquidMax - TankLiquidMin) * gridwidth;
				gridTankLiquid.Width = height2;
				break;
			}
			case TankOrientation.Right:
			{
				double height = (value - TankLiquidMin) / (TankLiquidMax - TankLiquidMin) * gridwidth;
				gridTankLiquid.Width = height;
				break;
			}
			}
		}
	}

	public bool AddAuxiliaryLine(string argID, double argValue, Brush argLineStroke)
	{
		if (string.IsNullOrEmpty(argID))
		{
			return false;
		}
		if (AuxiliaryLineDic.ContainsKey(argID))
		{
			return false;
		}
		AuxiliaryLineAddCount++;
		Line line = new Line
		{
			Name = "line" + AuxiliaryLineAddCount,
			Stroke = argLineStroke,
			StrokeDashArray = new DoubleCollection { 3.0, 2.0 },
			StrokeThickness = 2.0
		};
		AuxiliaryLineDic[argID] = new AuxiliaryLineInfo
		{
			ID = argID,
			Name = line.Name,
			Line = line,
			Value = argValue
		};
		UpdateAuxiliaryLine(line, argValue);
		return true;
	}

	public bool AddAuxiliaryLine(string argID, double argValue, string argLineStrokeColor)
	{
		SolidColorBrush stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(argLineStrokeColor));
		return AddAuxiliaryLine(argID, argValue, stroke);
	}

	public bool DeleteAuxiliaryLine(string argID)
	{
		if (!AuxiliaryLineDic.ContainsKey(argID))
		{
			return false;
		}
		AuxiliaryLineInfo al = AuxiliaryLineDic[argID];
		if (al != null)
		{
			gridAuxiliaryLine?.Children.Remove(al.Line);
		}
		AuxiliaryLineDic.Remove(argID);
		return true;
	}

	private void UpdateAuxiliaryLine(Line argLine, double argValue = 0.0)
	{
		if (gridTank == null)
		{
			return;
		}
		if (argValue > TankLiquidMax || argValue < TankLiquidMin)
		{
			argLine.Visibility = Visibility.Collapsed;
		}
		else
		{
			argLine.Visibility = Visibility.Visible;
		}
		double gridheight = gridTank.ActualHeight;
		double gridwidth = gridTank.ActualWidth;
		double value2 = TankLiquidMax - TankLiquidMin;
		if (value2 == 0.0)
		{
			value2 = 1.0;
		}
		switch (TankOrientation)
		{
		case TankOrientation.Up:
		{
			argLine.VerticalAlignment = VerticalAlignment.Bottom;
			double height3 = (argValue - TankLiquidMin) / value2 * gridheight;
			if (double.IsNaN(height3))
			{
				height3 = 0.0;
			}
			argLine.Margin = new Thickness(0.0, 0.0, 0.0, height3);
			argLine.X2 = gridwidth;
			argLine.Y2 = 0.0;
			break;
		}
		case TankOrientation.Down:
		{
			argLine.VerticalAlignment = VerticalAlignment.Top;
			double height2 = (argValue - TankLiquidMin) / value2 * gridheight;
			if (double.IsNaN(height2))
			{
				height2 = 0.0;
			}
			argLine.Margin = new Thickness(0.0, height2, 0.0, 0.0);
			argLine.X2 = gridwidth;
			argLine.Y2 = 0.0;
			break;
		}
		case TankOrientation.Left:
		{
			argLine.HorizontalAlignment = HorizontalAlignment.Right;
			double height4 = (argValue - TankLiquidMin) / value2 * gridwidth;
			if (double.IsNaN(height4))
			{
				height4 = 0.0;
			}
			argLine.Margin = new Thickness(0.0, 0.0, height4, 0.0);
			argLine.X2 = 0.0;
			argLine.Y2 = gridheight;
			break;
		}
		case TankOrientation.Right:
		{
			argLine.HorizontalAlignment = HorizontalAlignment.Left;
			double height = (argValue - TankLiquidMin) / value2 * gridwidth;
			if (double.IsNaN(height))
			{
				height = 0.0;
			}
			argLine.Margin = new Thickness(height, 0.0, 0.0, 0.0);
			argLine.X2 = 0.0;
			argLine.Y2 = gridheight;
			break;
		}
		}
		if (gridAuxiliaryLine != null && gridAuxiliaryLine.Children.OfType<Line>().SingleOrDefault((Line l) => l.Name == argLine.Name) == null)
		{
			gridAuxiliaryLine.Children.Add(argLine);
		}
	}

	public void RefreshAuxiliaryLine()
	{
		foreach (KeyValuePair<string, AuxiliaryLineInfo> item in AuxiliaryLineDic)
		{
			UpdateAuxiliaryLine(item.Value.Line, item.Value.Value);
		}
	}

	public void SetAuxiliaryLineStroke(string argID, string argLineStrokeColor)
	{
		if (AuxiliaryLineDic.ContainsKey(argID))
		{
			AuxiliaryLineInfo al = AuxiliaryLineDic[argID];
			Dispatcher.Invoke(() =>
			{
				al.Line.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(argLineStrokeColor));
			});
		}
	}

	public void SetAuxiliaryLineValue(string argID, double argValue)
	{
		if (AuxiliaryLineDic.ContainsKey(argID) && AuxiliaryLineDic[argID].Value != argValue)
		{
			AuxiliaryLineInfo al = AuxiliaryLineDic[argID];
			al.Value = argValue;
			Dispatcher.Invoke(() =>
			{
				UpdateAuxiliaryLine(al.Line, argValue);
			});
		}
	}
}
