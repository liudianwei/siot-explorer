using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interactivity;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.Expression.Interactivity.Layout;
using SYC.PopUpControls.Extensions;
using SYC.PopUpControls.Models;
using SYC.PopUpControls.Tools;

namespace SYC.PopUpControls.View;

public partial class ColorPickerWindow : Window, INotifyPropertyChanged, IDisposable, IComponentConnector
{
	private ColorDropper _colorDropper;

	private ToggleButton _toggleButtonDropper;

	private RadioButton _radioButtonSolidColor;

	private RadioButton _radioButtonLinerGradient;

	private Border _borderColor;

	private Border _borderPicker;

	private Border _borderDrag;

	private Panel _panelColor;

	private Slider _sliderColor;

	private Slider _sliderOpacity;

	private Grid _gridLinerGradient;

	private Border _areaColorType;

	private Border _areaLinerGradient;

	private Border _areaPalette;

	private Border _areaPreset;

	private bool _disposed;

	private bool _isNeedUpdatePicker = true;

	private bool _isOnDraggingPicker;

	private bool _isNeedUpdateInfo = true;

	private bool _hasSelectedBrush;

	private bool _hasSelectedGradientPoint;

	private bool _isInitLinerGradientPoint;

	private int _selectedGradientPointIndex = -1;

	private BrushType _selectedColorType;

	private const double ColorPanelWidth = 160.0;

	private const double ColorPanelHeight = 160.0;

	private readonly List<string> _colorPresetList = new List<string>
	{
		"#000000", "#333333", "#555454", "#7F7F7F", "#AAAAAA", "#D7D7D7", "#F2F3F2", "#FFFFFF", "#EC808D", "#F8CC91",
		"#FFFA80", "#C9F682", "#7DFAFB", "#81D3F9", "#807FFD", "#C280FF", "#DB392F", "#F29A32", "#FEF730", "#95F309",
		"#76F9FB", "#3FA7F1", "#244AFC", "#8951FE", "#A42920", "#B87324", "#BFC021", "#70B606", "#5AC0C0", "#2D7DB4",
		"#1535BF", "#673ABF", "#6E1911", "#7B4D13", "#808011", "#68823F", "#3A8181", "#1C5478", "#092180", "#432580"
	};

	private readonly List<ColorRange> _colorRangeList = new List<ColorRange>
	{
		new ColorRange
		{
			Color1 = System.Windows.Media.Color.FromRgb(byte.MaxValue, 0, 0),
			Color2 = System.Windows.Media.Color.FromRgb(byte.MaxValue, 0, byte.MaxValue)
		},
		new ColorRange
		{
			Color1 = System.Windows.Media.Color.FromRgb(byte.MaxValue, 0, byte.MaxValue),
			Color2 = System.Windows.Media.Color.FromRgb(0, 0, byte.MaxValue)
		},
		new ColorRange
		{
			Color1 = System.Windows.Media.Color.FromRgb(0, 0, byte.MaxValue),
			Color2 = System.Windows.Media.Color.FromRgb(0, byte.MaxValue, byte.MaxValue)
		},
		new ColorRange
		{
			Color1 = System.Windows.Media.Color.FromRgb(0, byte.MaxValue, byte.MaxValue),
			Color2 = System.Windows.Media.Color.FromRgb(0, byte.MaxValue, 0)
		},
		new ColorRange
		{
			Color1 = System.Windows.Media.Color.FromRgb(0, byte.MaxValue, 0),
			Color2 = System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, 0)
		},
		new ColorRange
		{
			Color1 = System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, 0),
			Color2 = System.Windows.Media.Color.FromRgb(byte.MaxValue, 0, 0)
		}
	};

	private readonly List<System.Windows.Media.Color> _colorSeparateList = new List<System.Windows.Media.Color>
	{
		System.Windows.Media.Color.FromRgb(byte.MaxValue, 0, 0),
		System.Windows.Media.Color.FromRgb(byte.MaxValue, 0, byte.MaxValue),
		System.Windows.Media.Color.FromRgb(0, 0, byte.MaxValue),
		System.Windows.Media.Color.FromRgb(0, byte.MaxValue, byte.MaxValue),
		System.Windows.Media.Color.FromRgb(0, byte.MaxValue, 0),
		System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, 0)
	};

	private byte m_ChannelA;

	private byte m_ChannelR;

	private byte m_ChannelG;

	private byte m_ChannelB;

	private SolidColorBrush m_BackColor;

	private SolidColorBrush m_SelectedSolidColorWithoutOpacity;

	private SolidColorBrush m_SelectedSolidColor;

	private LinearGradientBrush m_SelectedLinerGradient;

	private double m_SelectedLinerGradientRotateAngle;

	private GradientStopCollection m_gradientStopList;

	public byte ChannelA
	{
		get
		{
			return m_ChannelA;
		}
		set
		{
			if (m_ChannelA != value)
			{
				m_ChannelA = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ChannelA"));
			}
		}
	}

	public byte ChannelR
	{
		get
		{
			return m_ChannelR;
		}
		set
		{
			if (m_ChannelR != value)
			{
				m_ChannelR = value;
				ChannelColorChanged("R");
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ChannelR"));
			}
		}
	}

	public byte ChannelG
	{
		get
		{
			return m_ChannelG;
		}
		set
		{
			if (m_ChannelG != value)
			{
				m_ChannelG = value;
				ChannelColorChanged("G");
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ChannelG"));
			}
		}
	}

	public byte ChannelB
	{
		get
		{
			return m_ChannelB;
		}
		set
		{
			if (m_ChannelB != value)
			{
				m_ChannelB = value;
				ChannelColorChanged("B");
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ChannelB"));
			}
		}
	}

	public SolidColorBrush BackColor
	{
		get
		{
			return m_BackColor;
		}
		set
		{
			if (m_BackColor != value)
			{
				m_BackColor = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("BackColor"));
			}
		}
	}

	public SolidColorBrush SelectedSolidColorWithoutOpacity
	{
		get
		{
			return m_SelectedSolidColorWithoutOpacity;
		}
		set
		{
			if (m_SelectedSolidColorWithoutOpacity != value)
			{
				m_SelectedSolidColorWithoutOpacity = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelectedSolidColorWithoutOpacity"));
			}
		}
	}

	public SolidColorBrush SelectedSolidColor
	{
		get
		{
			return m_SelectedSolidColor;
		}
		set
		{
			if (value != m_SelectedSolidColor)
			{
				m_SelectedSolidColor = value;
				SelectedSolidColorChanged();
				if (!_isInitLinerGradientPoint)
				{
					ChangeBrush();
				}
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelectedSolidColor"));
			}
		}
	}

	public LinearGradientBrush SelectedLinerGradient
	{
		get
		{
			return m_SelectedLinerGradient;
		}
		set
		{
			if (value != m_SelectedLinerGradient)
			{
				RemoveLinerGradientPoint(isAll: true);
				m_SelectedLinerGradient = value;
				SelectedLinerGradientChanged();
				ChangeBrush();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelectedLinerGradient"));
			}
		}
	}

	public double SelectedLinerGradientRotateAngle
	{
		get
		{
			return m_SelectedLinerGradientRotateAngle;
		}
		set
		{
			if (value != m_SelectedLinerGradientRotateAngle)
			{
				m_SelectedLinerGradientRotateAngle = value;
				ChangeBrush();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelectedLinerGradientRotateAngle"));
			}
		}
	}

	public GradientStopCollection GradientStopList
	{
		get
		{
			return m_gradientStopList;
		}
		set
		{
			if (value != m_gradientStopList)
			{
				m_gradientStopList = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("GradientStopList"));
			}
		}
	}

	public System.Windows.Media.Brush SelectedBrush { get; set; }

	public bool HasSelectedBrush => _hasSelectedBrush;

	public bool CanDispose { get; } = true;

	public event PropertyChangedEventHandler PropertyChanged;

	public event BrushChangedEventHandler SelectedBrushChanged;

	public ColorPickerWindow()
	{
		InitializeComponent();
		Init();
	}

	public ColorPickerWindow(bool isOnlySolidColor)
	{
		InitializeComponent();
		Init(isOnlySolidColor);
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		((Window)sender).DataContext = this;
		if (Interop.GetCursorPos(out var cursorPos))
		{
			float zoomRatio = Graphics.FromHwnd(IntPtr.Zero).DpiX / 96f;
			cursorPos.X = (int)((float)cursorPos.X / zoomRatio);
			cursorPos.Y = (int)((float)cursorPos.Y / zoomRatio);
			double systemHeight = SystemParameters.PrimaryScreenHeight;
			Top = (((double)(cursorPos.Y + 10) + Height > systemHeight) ? (systemHeight - Height) : ((double)(cursorPos.Y + 10)));
			Left = (((double)cursorPos.X - Width - 20.0 < 0.0) ? 0.0 : ((double)cursorPos.X - Width - 20.0));
		}
		else
		{
			WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
		_hasSelectedBrush = false;
	}

	private void Init(bool isOnlySolidColor = false)
	{
		_borderColor = PART_BorderColor;
		_borderDrag = PART_BorderDrag;
		_borderPicker = PART_BorderPicker;
		_panelColor = PART_PanelColor;
		_sliderColor = PART_SliderColor;
		_sliderOpacity = PART_SliderOpacity;
		_toggleButtonDropper = PART_ButtonDropper;
		_radioButtonSolidColor = PART_ButtonSolidColor;
		_radioButtonLinerGradient = PART_ButtonLinerGradient;
		_gridLinerGradient = PART_GridLinerGradient;
		_areaColorType = PART_AreaColorType;
		_areaLinerGradient = PART_AreaLinerGradient;
		_areaPalette = PART_AreaPalette;
		_areaPreset = PART_AreaPreset;
		_areaPalette.Visibility = Visibility.Collapsed;
		_areaLinerGradient.Visibility = Visibility.Collapsed;
		ChangeBrushType(BrushType.SolidColor);
		if (isOnlySolidColor)
		{
			_areaColorType.Visibility = Visibility.Collapsed;
		}
		_selectedColorType = BrushType.SolidColor;
		SetSolidColor(System.Windows.Media.Brushes.White);
		BackColor = System.Windows.Media.Brushes.Red;
		SetLinerGradient();
		_panelColor.Children.Clear();
		foreach (string item in _colorPresetList)
		{
			_panelColor.Children.Add(CreateColorButton(item));
		}
		new LinearGradientBrush();
		if (_borderDrag != null)
		{
			MouseDragElementBehavior behavior = new MouseDragElementBehavior();
			behavior.DragFinished += MouseDragElementBehavior_OnDragFinished;
			behavior.DragBegun += MouseDragElementBehavior_OnDragging;
			behavior.Dragging += MouseDragElementBehavior_OnDragging;
			Interaction.GetBehaviors(_borderDrag).Add(behavior);
		}
	}

	private Button CreateColorButton(string colorStr)
	{
		object color = System.Windows.Media.ColorConverter.ConvertFromString(colorStr) ?? ((object)default(System.Windows.Media.Color));
		SolidColorBrush brush = new SolidColorBrush((System.Windows.Media.Color)color);
		Button button = new Button();
		button.Style = FindResource("ColorButton") as Style;
		button.Background = brush;
		button.Width = 20.0;
		button.Height = 20.0;
		button.Click += (object s, RoutedEventArgs e) =>
		{
			SelectedSolidColor = brush;
			ChannelA = byte.MaxValue;
		};
		return button;
	}

	internal void SetSolidColor(SolidColorBrush brush = null)
	{
		if (brush == null)
		{
			SelectedSolidColor = System.Windows.Media.Brushes.White;
			return;
		}
		SelectedSolidColor = brush;
		ChangeBrushType(BrushType.SolidColor);
	}

	private void SelectedSolidColorChanged()
	{
		if (_isNeedUpdateInfo)
		{
			_isNeedUpdateInfo = false;
			ChannelR = SelectedSolidColor.Color.R;
			ChannelG = SelectedSolidColor.Color.G;
			ChannelB = SelectedSolidColor.Color.B;
			ChannelA = SelectedSolidColor.Color.A;
			_isNeedUpdateInfo = true;
		}
		UpdateStatus(SelectedSolidColor.Color);
		SelectedSolidColorWithoutOpacity = new SolidColorBrush(System.Windows.Media.Color.FromRgb(SelectedSolidColor.Color.R, SelectedSolidColor.Color.G, SelectedSolidColor.Color.B));
		if (_hasSelectedGradientPoint)
		{
			GradientStopList[_selectedGradientPointIndex].Color = SelectedSolidColor.Color;
		}
	}

	private void ChannelColorChanged(string tag)
	{
		if (_isNeedUpdateInfo)
		{
			_isNeedUpdateInfo = false;
			System.Windows.Media.Color color = SelectedSolidColor.Color;
			switch (tag)
			{
			case "R":
				SelectedSolidColor = new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, ChannelR, color.G, color.B));
				break;
			case "G":
				SelectedSolidColor = new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, ChannelG, color.B));
				break;
			case "B":
				SelectedSolidColor = new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, ChannelB));
				break;
			}
			_isNeedUpdateInfo = true;
		}
	}

	private void UpdateStatus(System.Windows.Media.Color color)
	{
		if (_isOnDraggingPicker || _sliderColor == null)
		{
			return;
		}
		byte r = color.R;
		byte g = color.G;
		byte b = color.B;
		List<byte> list = new List<byte> { r, g, b };
		byte max = list.Max();
		byte min = list.Min();
		if (min == max)
		{
			if (r != g || b != g)
			{
				BackColor = System.Windows.Media.Brushes.Red;
				_isNeedUpdateInfo = false;
				if (!_sliderColor.IsMouseOver && !_sliderOpacity.IsMouseOver)
				{
					_sliderColor.Value = 0.0;
				}
				_isNeedUpdateInfo = true;
			}
		}
		else
		{
			int maxIndex = list.IndexOf(max);
			int minIndex = list.IndexOf(min);
			int commonIndex = 3 - maxIndex - minIndex;
			if (commonIndex == 3)
			{
				BackColor = System.Windows.Media.Brushes.Red;
				_isNeedUpdateInfo = false;
				if (!_sliderColor.IsMouseOver && !_sliderOpacity.IsMouseOver)
				{
					_sliderColor.Value = 0.0;
				}
				_isNeedUpdateInfo = true;
			}
			else
			{
				byte common = list[commonIndex];
				list[maxIndex] = byte.MaxValue;
				list[minIndex] = 0;
				common = (list[commonIndex] = (byte)((double)(255 * (min - common)) / (double)(min - max)));
				BackColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(list[0], list[1], list[2]));
				list[commonIndex] = 0;
				int cIndex = _colorSeparateList.IndexOf(System.Windows.Media.Color.FromRgb(list[0], list[1], list[2]));
				int direc = 0;
				int sub;
				if (cIndex < 5 && cIndex > 0)
				{
					List<byte> list2 = _colorSeparateList[cIndex + 1].ToList();
					List<byte> prevColorList = _colorSeparateList[cIndex - 1].ToList();
					if (list2[minIndex] > 0)
					{
						byte b3 = prevColorList[commonIndex];
						direc = 1;
						sub = b3 - common;
					}
					else
					{
						sub = common;
					}
				}
				else if (cIndex == 0)
				{
					sub = common;
					if (minIndex == 2)
					{
						sub = 255 - common;
						direc = -5;
					}
				}
				else
				{
					sub = 255 - common;
				}
				double scale = (double)sub / 255.0;
				double scaleTotal = (double)(cIndex - direc) + scale;
				_isNeedUpdateInfo = false;
				if (!_sliderColor.IsMouseOver && !_sliderOpacity.IsMouseOver)
				{
					_sliderColor.Value = scaleTotal;
				}
				_isNeedUpdateInfo = true;
			}
		}
		Matrix matrix = _borderPicker.RenderTransform.Value;
		double x = ((max == 0) ? 0.0 : ((1.0 - (double)(int)min / (double)(int)max) * 160.0));
		double y = (1.0 - (double)(int)max / 255.0) * 160.0;
		if (_isNeedUpdatePicker)
		{
			_borderPicker.RenderTransform = new MatrixTransform(matrix.M11, matrix.M12, matrix.M21, matrix.M22, x, y);
		}
	}

	private void UpdateColorWhenDrag(System.Windows.Point p)
	{
		Matrix matrix = _borderPicker.RenderTransform.Value;
		if (p.X < 0.0)
		{
			p.X = 0.0;
		}
		else if (p.X > 160.0)
		{
			p.X = 160.0;
		}
		if (p.Y < 0.0)
		{
			p.Y = 0.0;
		}
		else if (p.Y > 160.0)
		{
			p.Y = 160.0;
		}
		if (_isNeedUpdatePicker)
		{
			_borderPicker.RenderTransform = new MatrixTransform(matrix.M11, matrix.M12, matrix.M21, matrix.M22, p.X, p.Y);
		}
		double scaleX = p.X / 160.0;
		double scaleY = 1.0 - p.Y / 160.0;
		System.Windows.Media.Color colorYLeft = System.Windows.Media.Color.FromRgb((byte)(255.0 * scaleY), (byte)(255.0 * scaleY), (byte)(255.0 * scaleY));
		System.Windows.Media.Color colorYRight = System.Windows.Media.Color.FromRgb((byte)((double)(int)BackColor.Color.R * scaleY), (byte)((double)(int)BackColor.Color.G * scaleY), (byte)((double)(int)BackColor.Color.B * scaleY));
		int subR = colorYLeft.R - colorYRight.R;
		int subG = colorYLeft.G - colorYRight.G;
		int subB = colorYLeft.B - colorYRight.B;
		System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb((byte)_sliderOpacity.Value, (byte)((double)(int)colorYLeft.R - (double)subR * scaleX), (byte)((double)(int)colorYLeft.G - (double)subG * scaleX), (byte)((double)(int)colorYLeft.B - (double)subB * scaleX));
		SelectedSolidColor = new SolidColorBrush(color);
	}

	internal void SetLinerGradient(LinearGradientBrush brush = null)
	{
		if (brush == null)
		{
			LinearGradientBrush newBrush = new LinearGradientBrush();
			newBrush.GradientStops.Add(new GradientStop(Colors.White, 0.0));
			newBrush.GradientStops.Add(new GradientStop(Colors.Black, 1.0));
			SelectedLinerGradient = newBrush;
		}
		else
		{
			LinearGradientBrush newBrush2 = brush.Clone();
			newBrush2.GradientStops = brush.GradientStops;
			SelectedLinerGradient = newBrush2;
			ChangeBrushType(BrushType.LinerGradient);
		}
	}

	private void SelectedLinerGradientChanged()
	{
		SelectedLinerGradient.StartPoint = new System.Windows.Point(0.0, 0.5);
		SelectedLinerGradient.EndPoint = new System.Windows.Point(1.0, 0.5);
		GradientStopCollection gradientStopCollection = SelectedLinerGradient.GradientStops.Clone();
		SelectedLinerGradient.GradientStops.Clear();
		GradientStopList = SelectedLinerGradient.GradientStops;
		foreach (GradientStop point in gradientStopCollection)
		{
			AddLinerGradientPoint(point);
		}
		if (SelectedLinerGradient.RelativeTransform is RotateTransform)
		{
			SelectedLinerGradientRotateAngle = ((RotateTransform)SelectedLinerGradient.RelativeTransform).Angle;
			SelectedLinerGradient.RelativeTransform = new RotateTransform(0.0);
		}
	}

	private void AddLinerGradientPoint(GradientStop newPoint)
	{
		if (GradientStopList.Count <= 10)
		{
			GradientStopList.Add(newPoint);
			Slider linerGradientPoint = new Slider();
			linerGradientPoint.Height = 30.0;
			linerGradientPoint.Width = 170.0;
			linerGradientPoint.Tag = GradientStopList.Count - 1;
			linerGradientPoint.Style = FindResource("ColorPointSlider") as Style;
			linerGradientPoint.PreviewMouseLeftButtonDown += SliderLinerGradientPoint_Click;
			Binding foreground = new Binding($"GradientStopList[{GradientStopList.Count - 1}].Color");
			foreground.Converter = FindResource("ColorToBrushConverter") as IValueConverter;
			Binding value = new Binding($"GradientStopList[{GradientStopList.Count - 1}].Offset");
			linerGradientPoint.SetBinding(Control.ForegroundProperty, foreground);
			linerGradientPoint.SetBinding(RangeBase.ValueProperty, value);
			_gridLinerGradient.Children.Add(linerGradientPoint);
		}
	}

	private void RemoveLinerGradientPoint(bool isAll = false)
	{
		if (GradientStopList == null || GradientStopList.Count <= 0)
		{
			return;
		}
		if (isAll)
		{
			int count = GradientStopList.Count;
			for (int i = 0; i < count; i++)
			{
				RemoveLinerGradientPoint();
			}
			return;
		}
		if (_hasSelectedGradientPoint && _selectedGradientPointIndex == GradientStopList.Count - 1)
		{
			_hasSelectedGradientPoint = false;
			_selectedGradientPointIndex = -1;
		}
		GradientStopList.RemoveAt(GradientStopList.Count - 1);
		_gridLinerGradient.Children.RemoveAt(_gridLinerGradient.Children.Count - 1);
	}

	private void ChangeBrush()
	{
		_hasSelectedBrush = true;
		switch (_selectedColorType)
		{
		case BrushType.SolidColor:
			SelectedBrush = SelectedSolidColor;
			if (SelectedSolidColor != null && IsLoaded)
			{
				SelectedBrushChanged?.Invoke(this, new BrushChangedEventArgs(SelectedSolidColor));
			}
			break;
		case BrushType.LinerGradient:
		{
			LinearGradientBrush newBrush = SelectedLinerGradient.Clone();
			newBrush.RelativeTransform = new RotateTransform(SelectedLinerGradientRotateAngle, 0.5, 0.5);
			newBrush.GradientStops = SelectedLinerGradient.GradientStops;
			SelectedBrush = newBrush;
			if (IsLoaded)
			{
				SelectedBrushChanged?.Invoke(this, new BrushChangedEventArgs(newBrush));
			}
			break;
		}
		}
	}

	private void ChangeBrushType(BrushType type)
	{
		switch (type)
		{
		case BrushType.SolidColor:
			if (!(_radioButtonSolidColor.IsChecked is bool) || _radioButtonSolidColor.IsChecked == false)
			{
				_radioButtonSolidColor.IsChecked = true;
			}
			_areaLinerGradient.Visibility = Visibility.Collapsed;
			_selectedColorType = BrushType.SolidColor;
			ChangeBrush();
			break;
		case BrushType.LinerGradient:
			if (!(_radioButtonLinerGradient.IsChecked is bool) || _radioButtonLinerGradient.IsChecked == false)
			{
				_radioButtonLinerGradient.IsChecked = true;
			}
			_areaLinerGradient.Visibility = Visibility.Visible;
			_selectedColorType = BrushType.LinerGradient;
			ChangeBrush();
			break;
		}
	}

	private void SliderColor_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (_isNeedUpdateInfo && IsLoaded)
		{
			int index = Math.Min(5, (int)Math.Floor(e.NewValue));
			double sub = e.NewValue - (double)index;
			System.Windows.Media.Color color = _colorRangeList[index].GetColor(sub);
			BackColor = new SolidColorBrush(color);
			Matrix matrix = _borderPicker.RenderTransform.Value;
			_isNeedUpdatePicker = false;
			UpdateColorWhenDrag(new System.Windows.Point(matrix.OffsetX, matrix.OffsetY));
			_isNeedUpdatePicker = true;
		}
	}

	private void SliderOpacity_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (_isNeedUpdateInfo && IsLoaded)
		{
			System.Windows.Media.Color color = SelectedSolidColor.Color;
			if (color.A != (byte)_sliderOpacity.Value)
			{
				SelectedSolidColor = new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)_sliderOpacity.Value, color.R, color.G, color.B));
			}
		}
	}

	private void MouseDragElementBehavior_OnDragging(object sender, MouseEventArgs e)
	{
		System.Windows.Point p = e.GetPosition(_borderColor);
		_isOnDraggingPicker = true;
		UpdateColorWhenDrag(p);
		_isOnDraggingPicker = false;
	}

	private void MouseDragElementBehavior_OnDragFinished(object sender, MouseEventArgs e)
	{
		_borderDrag.RenderTransform = new MatrixTransform();
	}

	private void SliderLinerGradientPoint_Click(object sender, RoutedEventArgs e)
	{
		_isInitLinerGradientPoint = true;
		Slider linerGradientPoint = sender as Slider;
		if (!AttachProperty.GetIsSelected(linerGradientPoint))
		{
			if (_hasSelectedGradientPoint)
			{
				AttachProperty.SetIsSelected(_gridLinerGradient.Children[_selectedGradientPointIndex + 1], value: false);
				_selectedGradientPointIndex = -1;
				_hasSelectedGradientPoint = false;
			}
			AttachProperty.SetIsSelected(linerGradientPoint, value: true);
			_selectedGradientPointIndex = (int)linerGradientPoint.Tag;
			SelectedSolidColor = new SolidColorBrush(GradientStopList[_selectedGradientPointIndex].Color);
			_hasSelectedGradientPoint = true;
		}
		_isInitLinerGradientPoint = false;
	}

	private void BorderLinerGradientBrush_LeftButtonClick(object sender, MouseButtonEventArgs e)
	{
		GradientStop clickPoint = new GradientStop(Colors.White, e.GetPosition(sender as Border).X / ((Border)_gridLinerGradient.Children[0]).Width);
		AddLinerGradientPoint(clickPoint);
		ChangeBrush();
	}

	private void BorderLinerGradientBrush_RightButtonClick(object sender, MouseButtonEventArgs e)
	{
		if (GradientStopList.Count > 1)
		{
			RemoveLinerGradientPoint();
			ChangeBrush();
		}
	}

	private void ToggleButtonDropper_Click(object sender, RoutedEventArgs e)
	{
		if (_colorDropper == null)
		{
			_colorDropper = new ColorDropper(this);
		}
		_colorDropper.Update(_toggleButtonDropper.IsChecked.Value);
	}

	private void ButtonRotate_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		Button btnRotate = sender as Button;
		System.Windows.Point mousePosition = e.GetPosition(btnRotate.Parent as Border);
		SelectedLinerGradientRotateAngle = Math.Atan2(mousePosition.Y - btnRotate.ActualHeight / 2.0, mousePosition.X - btnRotate.ActualWidth / 2.0) * 180.0 / Math.PI + 180.0;
	}

	private void ButtonRotate_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			Button btnRotate = sender as Button;
			System.Windows.Point mousePosition = e.GetPosition(btnRotate.Parent as Border);
			SelectedLinerGradientRotateAngle = Math.Atan2(mousePosition.Y - btnRotate.ActualHeight / 2.0, mousePosition.X - btnRotate.ActualWidth / 2.0) * 180.0 / Math.PI + 180.0;
		}
	}

	private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			_sliderOpacity.Focus();
		}
	}

	private void RadioButtonSolidColor_Checked(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			ChangeBrushType(BrushType.SolidColor);
		}
	}

	private void RadioButtonLinerGradient_Checked(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			ChangeBrushType(BrushType.LinerGradient);
		}
	}

	private void RadioButtonPalette_Checked(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			_areaPalette.Visibility = Visibility.Visible;
			_areaPreset.Visibility = Visibility.Collapsed;
		}
	}

	private void RadioButtonPreset_Checked(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			_areaPreset.Visibility = Visibility.Visible;
			_areaPalette.Visibility = Visibility.Collapsed;
		}
	}

	private void TextBoxHex_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if ((e.Source as TextBox).Text.Length > 9)
		{
			e.Handled = true;
			return;
		}
		Regex re = new Regex("[^0-9A-Fa-f#]+");
		e.Handled = re.IsMatch(e.Text);
	}

	private void TextBoxChannel_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if ((e.Source as TextBox).Text.Length > 3)
		{
			e.Handled = true;
			return;
		}
		Regex re = new Regex("[^0-9]+");
		e.Handled = re.IsMatch(e.Text);
	}

	private void GridWindow_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void ButtonClose_Click(object sender, RoutedEventArgs e)
	{
		Dispose();
	}

	protected override void OnDeactivated(EventArgs e)
	{
		base.OnDeactivated(e);
		if (!_toggleButtonDropper.IsChecked.Value)
		{
			Dispose();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				_colorDropper?.Update(isShow: false);
				Window.GetWindow(this)?.Close();
			}));
			_disposed = true;
		}
	}
}
